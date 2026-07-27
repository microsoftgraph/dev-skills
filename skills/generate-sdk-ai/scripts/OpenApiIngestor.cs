#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using Microsoft.OpenApi.Models.Interfaces;
using Microsoft.OpenApi.Models.References;
using Microsoft.OpenApi.Reader;
using Microsoft.OpenApi.Readers;
/// <summary>
/// Handles loading, parsing, normalizing, and transforming OpenAPI documents.
/// This class encapsulates all OpenAPI ingestion logic.
/// </summary>
internal sealed class OpenApiIngestor
{
    // Limit recursive schema expansion so normalized payloads stay readable and bounded. When this depth is reached, nested schemas are kept only as shallow metadata/reference shells.
    private const int MaxSchemaDepth = 3;

    // Only follow discriminator mappings for small polymorphic families.
    private const int MaxDiscriminatorFanout = 2;

    /// <summary>
    /// Loads an OpenAPI document from an HTTP or HTTPS URL, normalizes it, and filters it.
    /// </summary>
    internal async Task<NormalizedOpenApiDocument> IngestAsync(string input, EndpointFilter filter)
    {
        var document = await LoadOpenApiDocumentAsync(input);
        return Normalize(document, input, filter);
    }

    /// <summary>
    /// Loads an OpenAPI document from an HTTP or HTTPS URL.
    /// Accepts YAML format only.
    /// </summary>
    private async Task<OpenApiDocument> LoadOpenApiDocumentAsync(string input)
    {
        var settings = new OpenApiReaderSettings
        {
            LoadExternalRefs = true,
        };

        OpenApiReaderRegistry.RegisterReader(OpenApiConstants.Yaml, new OpenApiYamlReader());

        if (!Uri.TryCreate(input, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException("Only HTTP or HTTPS YAML OpenAPI URLs are supported.");
        }

        settings.BaseUrl = new Uri(uri.GetLeftPart(UriPartial.Path));
        using var httpClient = new HttpClient();
        await using var stream = await httpClient.GetStreamAsync(uri);
        var readResult = await OpenApiDocument.LoadAsync(stream, OpenApiConstants.Yaml, settings, CancellationToken.None);

        if (readResult.Document is null)
        {
            throw new InvalidOperationException($"OpenAPI parsing produced no document. Errors: {FormatErrors(readResult)}");
        }

        if (readResult.Diagnostic?.Errors?.Count > 0)
        {
            Console.Error.WriteLine("OpenAPI parser reported diagnostics:");
            foreach (var error in readResult.Diagnostic.Errors)
            {
                Console.Error.WriteLine($"- {error.Pointer}: {error.Message}");
            }
        }

        readResult.Document.SetReferenceHostDocument();
        readResult.Document.RegisterComponents();
        return readResult.Document;
    }

    /// <summary>
    /// Normalizes an OpenAPI document into a simplified, filterable format.
    /// Includes endpoint extraction, schema collection, and filtering.
    /// </summary>
    private NormalizedOpenApiDocument Normalize(OpenApiDocument document, string source, EndpointFilter filter)
    {
        var endpoints = new List<NormalizedEndpoint>();
        var paths = document.Paths;
        if (paths is null)
        {
            return new NormalizedOpenApiDocument(source, document.Info?.Title, document.Info?.Version, document.Info?.Description, 0, 0, filter, [], []);
        }

        foreach (var pathEntry in paths)
        {
            var pathItem = pathEntry.Value;
            if (pathItem is null)
            {
                continue;
            }

            var sharedParameters = pathItem.Parameters?.Select(NormalizeParameter).ToList() ?? [];
            foreach (var operationEntry in pathItem.Operations)
            {
                var operation = operationEntry.Value;
                var endpoint = new NormalizedEndpoint(
                    Method: operationEntry.Key.ToString().ToUpperInvariant(),
                    Path: pathEntry.Key,
                    OperationId: operation.OperationId,
                    Summary: operation.Summary,
                    Description: operation.Description,
                    Tags: operation.Tags?.Select(tag => tag.Name).Where(name => !string.IsNullOrWhiteSpace(name)).Cast<string>().ToList() ?? [],
                    Parameters: [.. sharedParameters, .. (operation.Parameters?.Select(NormalizeParameter) ?? [])],
                    RequestBody: NormalizeRequestBody(operation.RequestBody),
                    Responses: (operation.Responses ?? [])
                        .Select(response => NormalizeResponse(response.Key, response.Value))
                        .ToList());

                endpoint = PruneEndpoint(endpoint);

                if (MatchesFilter(endpoint, filter))
                {
                    endpoints.Add(endpoint);
                }
            }
        }

        var allSchemas = document.Components?.Schemas?
            .Select(schemaEntry => NormalizeSchemaEntry(schemaEntry.Key, schemaEntry.Value))
            .OrderBy(schema => schema.Name, StringComparer.Ordinal)
            .ToList() ?? [];

        var schemas = filter.HasFilters
            ? FilterSchemasForEndpoints(allSchemas, endpoints)
            : allSchemas;

        return new NormalizedOpenApiDocument(
            Source: source,
            Title: document.Info?.Title,
            Version: document.Info?.Version,
            Description: document.Info?.Description,
            EndpointCount: endpoints.Count,
            SchemaCount: schemas.Count,
            AppliedFilter: filter,
            Endpoints: endpoints,
            Schemas: schemas);
    }

    private bool MatchesFilter(NormalizedEndpoint endpoint, EndpointFilter filter)
    {
        if (!filter.HasFilters)
        {
            return true;
        }

        if (filter.ExactPaths.Count > 0 && !filter.ExactPaths.Contains(endpoint.Path, StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }

        if (filter.PathPrefixes.Count > 0 && !filter.PathPrefixes.Any(prefix => endpoint.Path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        if (filter.Methods.Count > 0 && !filter.Methods.Contains(endpoint.Method, StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }

        if (filter.OperationIds.Count > 0 &&
            (filter.OperationIds.All(operationId => !string.Equals(operationId, endpoint.OperationId, StringComparison.OrdinalIgnoreCase))))
        {
            return false;
        }

        if (filter.Tags.Count > 0 && endpoint.Tags?.Any(tag => filter.Tags.Contains(tag, StringComparer.OrdinalIgnoreCase)) != true)
        {
            return false;
        }

        return true;
    }

    private List<NormalizedSchemaEntry> FilterSchemasForEndpoints(List<NormalizedSchemaEntry> schemas, List<NormalizedEndpoint> endpoints)
    {
        var schemaMap = schemas.ToDictionary(schema => schema.Name, StringComparer.Ordinal);
        var reachableSchemaIds = new HashSet<string>(StringComparer.Ordinal);

        foreach (var endpoint in endpoints)
        {
            CollectReferencedSchemaIdsFromEndpoint(endpoint, reachableSchemaIds);
        }

        var queue = new Queue<string>(reachableSchemaIds.Where(schemaMap.ContainsKey));
        while (queue.Count > 0)
        {
            var schemaId = queue.Dequeue();
            var schemaEntry = schemaMap[schemaId];
            var referencedSchemaIds = new HashSet<string>(StringComparer.Ordinal);
            WalkReferencedSchemaIds(schemaEntry.Schema, referencedSchemaIds);
            foreach (var referencedSchemaId in referencedSchemaIds)
            {
                if (reachableSchemaIds.Add(referencedSchemaId) && schemaMap.ContainsKey(referencedSchemaId))
                {
                    queue.Enqueue(referencedSchemaId);
                }
            }
        }

        return schemas
            .Where(schema => reachableSchemaIds.Contains(schema.Name))
            .ToList();
    }

    private void CollectReferencedSchemaIdsFromEndpoint(NormalizedEndpoint endpoint, HashSet<string> schemaIds)
    {
        foreach (var parameter in endpoint.Parameters ?? [])
        {
            WalkReferencedSchemaIds(parameter.Schema, schemaIds);
        }

        if (endpoint.RequestBody is not null)
        {
            foreach (var content in endpoint.RequestBody.Content ?? [])
            {
                WalkReferencedSchemaIds(content.Schema, schemaIds);
            }
        }

        foreach (var response in endpoint.Responses ?? [])
        {
            foreach (var content in response.Content ?? [])
            {
                WalkReferencedSchemaIds(content.Schema, schemaIds);
            }
        }
    }

    private void WalkReferencedSchemaIds(NormalizedSchema? schema, HashSet<string> schemaIds)
    {
        if (schema is null)
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(schema.ReferenceId))
        {
            var normalizedReferenceId = NormalizeSchemaReferenceId(schema.ReferenceId);
            if (!string.IsNullOrWhiteSpace(normalizedReferenceId))
            {
                schemaIds.Add(normalizedReferenceId);
            }
        }

        if (ShouldFollowDiscriminatorReferences(schema))
        {
            foreach (var discriminatorReference in schema.DiscriminatorReferenceIds ?? [])
            {
                schemaIds.Add(discriminatorReference);
            }
        }

        foreach (var property in schema.Properties?.Values ?? Enumerable.Empty<NormalizedSchema>())
        {
            WalkReferencedSchemaIds(property, schemaIds);
        }

        WalkReferencedSchemaIds(schema.Items, schemaIds);

        foreach (var child in schema.AllOf ?? [])
        {
            WalkReferencedSchemaIds(child, schemaIds);
        }

        foreach (var child in schema.AnyOf ?? [])
        {
            WalkReferencedSchemaIds(child, schemaIds);
        }

        foreach (var child in schema.OneOf ?? [])
        {
            WalkReferencedSchemaIds(child, schemaIds);
        }
    }

    private bool ShouldFollowDiscriminatorReferences(NormalizedSchema schema)
    {
        if (schema.DiscriminatorReferenceIds is null || schema.DiscriminatorReferenceIds.Count == 0)
        {
            return false;
        }

        // Keep small polymorphic families (e.g., recipient -> attendee*) and skip high-fanout roots.
        return schema.DiscriminatorReferenceIds.Count <= MaxDiscriminatorFanout;
    }

    private NormalizedParameter NormalizeParameter(IOpenApiParameter parameter)
    {
        return PruneParameter(parameter switch
        {
            OpenApiParameterReference parameterReference => new NormalizedParameter(
                Name: parameterReference.Target?.Name ?? parameterReference.Reference?.Id ?? "<parameter-ref>",
                Location: parameterReference.Target?.In?.ToString(),
                Required: parameterReference.Target?.Required ?? false,
                Description: parameterReference.Target?.Description,
                Schema: NormalizeSchema(parameterReference.Target?.Schema),
                ReferenceId: parameterReference.Reference?.Id),
            OpenApiParameter concreteParameter => new NormalizedParameter(
                Name: concreteParameter.Name ?? "<parameter>",
                Location: concreteParameter.In?.ToString(),
                Required: concreteParameter.Required,
                Description: concreteParameter.Description,
                Schema: NormalizeSchema(concreteParameter.Schema),
                ReferenceId: null),
            _ => new NormalizedParameter(
                Name: "<unknown-parameter>",
                Location: null,
                Required: false,
                Description: null,
                Schema: null,
                ReferenceId: null),
        });
    }

    private NormalizedRequestBody? NormalizeRequestBody(IOpenApiRequestBody? requestBody)
    {
        return PruneRequestBody(requestBody switch
        {
            null => null,
            OpenApiRequestBodyReference requestBodyReference => new NormalizedRequestBody(
                Description: requestBodyReference.Target?.Description,
                Required: requestBodyReference.Target?.Required ?? false,
                ReferenceId: requestBodyReference.Reference?.Id,
                Content: NormalizeMediaTypes(requestBodyReference.Target?.Content)),
            OpenApiRequestBody concreteRequestBody => new NormalizedRequestBody(
                Description: concreteRequestBody.Description,
                Required: concreteRequestBody.Required,
                ReferenceId: null,
                Content: NormalizeMediaTypes(concreteRequestBody.Content)),
            _ => null,
        });
    }

    private NormalizedResponse NormalizeResponse(string statusCode, IOpenApiResponse response)
    {
        return PruneResponse(response switch
        {
            OpenApiResponseReference responseReference => new NormalizedResponse(
                StatusCode: statusCode,
                Description: responseReference.Target?.Description,
                ReferenceId: responseReference.Reference?.Id,
                Content: NormalizeMediaTypes(responseReference.Target?.Content)),
            OpenApiResponse concreteResponse => new NormalizedResponse(
                StatusCode: statusCode,
                Description: concreteResponse.Description,
                ReferenceId: null,
                Content: NormalizeMediaTypes(concreteResponse.Content)),
            _ => new NormalizedResponse(statusCode, null, null, []),
        });
    }

    private List<NormalizedMediaType> NormalizeMediaTypes(IDictionary<string, OpenApiMediaType>? content)
    {
        if (content is null || content.Count == 0)
        {
            return [];
        }

        return content
            .Select(entry => new NormalizedMediaType(
                ContentType: entry.Key,
                Schema: NormalizeSchema(entry.Value.Schema)))
            .Select(PruneMediaType)
            .ToList();
    }

    private NormalizedSchemaEntry NormalizeSchemaEntry(string name, IOpenApiSchema schema)
    {
        return new NormalizedSchemaEntry(name, NormalizeSchema(schema)!);
    }

    private NormalizedSchema? NormalizeSchema(IOpenApiSchema? schema, int depth = 0)
    {
        if (schema is null)
        {
            return null;
        }

        var expandNested = depth < MaxSchemaDepth;

        return PruneSchema(schema switch
        {
            OpenApiSchemaReference schemaReference => new NormalizedSchema(
                Type: schemaReference.Type?.ToString(),
                Format: schemaReference.Format,
                Description: schemaReference.Description ?? schemaReference.Target?.Description,
                IsNullable: schemaReference.Target?.Type?.HasFlag(JsonSchemaType.Null) ?? false,
                ReferenceId: schemaReference.Reference?.Id,
                EnumValues: ExtractEnumValues(schemaReference.Enum),
                RequiredProperties: [],
                DiscriminatorReferenceIds: ExtractDiscriminatorReferenceIds(schemaReference.Target?.Discriminator),
                Properties: [],
                Items: null,
                AllOf: [],
                AnyOf: [],
                OneOf: []),
            OpenApiSchema concreteSchema => new NormalizedSchema(
                Type: concreteSchema.Type?.ToString(),
                Format: concreteSchema.Format,
                Description: concreteSchema.Description,
                IsNullable: false,
                ReferenceId: null,
                EnumValues: ExtractEnumValues(concreteSchema.Enum),
                RequiredProperties: concreteSchema.Required?.OrderBy(name => name, StringComparer.Ordinal).ToList() ?? [],
                DiscriminatorReferenceIds: ExtractDiscriminatorReferenceIds(concreteSchema.Discriminator),
                Properties: expandNested ? NormalizeSchemaProperties(concreteSchema.Properties, depth + 1) : [],
                Items: expandNested ? NormalizeSchema(concreteSchema.Items, depth + 1) : null,
                AllOf: expandNested ? NormalizeSchemaList(concreteSchema.AllOf, depth + 1) : [],
                AnyOf: expandNested ? NormalizeSchemaList(concreteSchema.AnyOf, depth + 1) : [],
                OneOf: expandNested ? NormalizeSchemaList(concreteSchema.OneOf, depth + 1) : []),
            _ => null,
        });
    }

    private List<string> ExtractDiscriminatorReferenceIds(OpenApiDiscriminator? discriminator)
    {
        if (discriminator?.Mapping is null || discriminator.Mapping.Count == 0)
        {
            return [];
        }

        return discriminator.Mapping.Values
            .Select(NormalizeSchemaReferenceId)
            .Where(referenceId => !string.IsNullOrWhiteSpace(referenceId))
            .Cast<string>()
            .Distinct(StringComparer.Ordinal)
            .ToList();
    }

    private static string? NormalizeSchemaReferenceId(string? referenceId)
    {
        if (string.IsNullOrWhiteSpace(referenceId))
        {
            return null;
        }

        const string componentsPrefix = "#/components/schemas/";
        if (referenceId.StartsWith(componentsPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return referenceId[componentsPrefix.Length..];
        }

        return referenceId;
    }

    private Dictionary<string, NormalizedSchema> NormalizeSchemaProperties(IDictionary<string, IOpenApiSchema>? properties, int depth)
    {
        if (properties is null || properties.Count == 0)
        {
            return [];
        }

        return properties.ToDictionary(
            entry => entry.Key,
            entry => NormalizeSchema(entry.Value, depth) ?? NormalizedSchema.Empty,
            StringComparer.Ordinal);
    }

    private List<NormalizedSchema> NormalizeSchemaList(IList<IOpenApiSchema>? schemas, int depth)
    {
        if (schemas is null || schemas.Count == 0)
        {
            return [];
        }

        return schemas
            .Select(schema => NormalizeSchema(schema, depth))
            .Where(schema => schema is not null)
            .Cast<NormalizedSchema>()
            .ToList();
    }

    private NormalizedParameter PruneParameter(NormalizedParameter parameter)
    {
        return parameter with
        {
            Description = NullIfWhiteSpace(parameter.Description),
            Schema = PruneSchema(parameter.Schema),
        };
    }

    private NormalizedEndpoint PruneEndpoint(NormalizedEndpoint endpoint)
    {
        var tags = NullIfEmpty(endpoint.Tags);
        var parameters = NullIfEmpty(endpoint.Parameters?.Select(PruneParameter).ToList());
        var responses = NullIfEmpty(endpoint.Responses?.Select(PruneResponse).ToList());

        return endpoint with
        {
            OperationId = NullIfWhiteSpace(endpoint.OperationId),
            Summary = NullIfWhiteSpace(endpoint.Summary),
            Description = NullIfWhiteSpace(endpoint.Description),
            Tags = tags,
            Parameters = parameters,
            RequestBody = PruneRequestBody(endpoint.RequestBody),
            Responses = responses,
        };
    }

    private NormalizedRequestBody? PruneRequestBody(NormalizedRequestBody? requestBody)
    {
        if (requestBody is null)
        {
            return null;
        }

        var content = NullIfEmpty(requestBody.Content?.Select(PruneMediaType).ToList());
        return requestBody with
        {
            Description = NullIfWhiteSpace(requestBody.Description),
            ReferenceId = NullIfWhiteSpace(requestBody.ReferenceId),
            Content = content,
        };
    }

    private NormalizedResponse PruneResponse(NormalizedResponse response)
    {
        var content = NullIfEmpty(response.Content?.Select(PruneMediaType).ToList());
        return response with
        {
            Description = NullIfWhiteSpace(response.Description),
            ReferenceId = NullIfWhiteSpace(response.ReferenceId),
            Content = content,
        };
    }

    private NormalizedMediaType PruneMediaType(NormalizedMediaType mediaType)
    {
        return mediaType with
        {
            Schema = PruneSchema(mediaType.Schema),
        };
    }

    private NormalizedSchema? PruneSchema(NormalizedSchema? schema)
    {
        if (schema is null)
        {
            return null;
        }

        var properties = schema.Properties?
            .ToDictionary(entry => entry.Key, entry => PruneSchema(entry.Value) ?? NormalizedSchema.Empty, StringComparer.Ordinal);
        properties = properties is { Count: > 0 } ? properties : null;

        var items = PruneSchema(schema.Items);
        var allOf = NullIfEmpty(schema.AllOf?.Select(item => PruneSchema(item)).Where(item => item is not null).Cast<NormalizedSchema>().ToList());
        var anyOf = NullIfEmpty(schema.AnyOf?.Select(item => PruneSchema(item)).Where(item => item is not null).Cast<NormalizedSchema>().ToList());
        var oneOf = NullIfEmpty(schema.OneOf?.Select(item => PruneSchema(item)).Where(item => item is not null).Cast<NormalizedSchema>().ToList());

        var collapsedAnyOf = CollapseNullableAlternatives(anyOf);
        var collapsedOneOf = CollapseNullableAlternatives(oneOf);
        var normalizedType = NormalizeType(schema.Type, out var isNullableFromType);

        return schema with
        {
            Type = normalizedType,
            Description = NullIfWhiteSpace(schema.Description),
            ReferenceId = NullIfWhiteSpace(schema.ReferenceId),
            EnumValues = NullIfEmpty(schema.EnumValues),
            RequiredProperties = NullIfEmpty(schema.RequiredProperties),
            DiscriminatorReferenceIds = NullIfEmpty(schema.DiscriminatorReferenceIds),
            Properties = properties,
            Items = items,
            AllOf = allOf,
            AnyOf = collapsedAnyOf,
            OneOf = collapsedOneOf,
            IsNullable = schema.IsNullable || isNullableFromType,
        };
    }

    private static List<NormalizedSchema>? CollapseNullableAlternatives(List<NormalizedSchema>? alternatives)
    {
        if (alternatives is null || alternatives.Count == 0)
        {
            return null;
        }

        var kept = alternatives.Where(item => !IsNullPlaceholder(item)).ToList();
        return NullIfEmpty(kept);
    }

    private static bool IsNullPlaceholder(NormalizedSchema schema)
    {
        if (!string.IsNullOrWhiteSpace(schema.ReferenceId))
        {
            return false;
        }

        var type = schema.Type?.Replace(" ", string.Empty, StringComparison.OrdinalIgnoreCase);
        var matchesNullType = string.IsNullOrWhiteSpace(type) ||
            string.Equals(type, "Null", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(type, "Null,Object", StringComparison.OrdinalIgnoreCase);

        return matchesNullType &&
            (schema.Properties is null || schema.Properties.Count == 0) &&
            (schema.AllOf is null || schema.AllOf.Count == 0) &&
            (schema.AnyOf is null || schema.AnyOf.Count == 0) &&
            (schema.OneOf is null || schema.OneOf.Count == 0) &&
            (schema.EnumValues is null || schema.EnumValues.Count == 0) &&
            schema.Items is null;
    }

    private static string? NormalizeType(string? type, out bool isNullable)
    {
        isNullable = false;
        if (string.IsNullOrWhiteSpace(type))
        {
            return null;
        }

        var parts = type
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (parts.RemoveAll(part => string.Equals(part, "Null", StringComparison.OrdinalIgnoreCase)) > 0)
        {
            isNullable = true;
        }

        return parts.Count == 0 ? null : string.Join(", ", parts);
    }

    private static string? NullIfWhiteSpace(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    private static List<T>? NullIfEmpty<T>(List<T>? values)
    {
        return values is { Count: > 0 } ? values : null;
    }

    private List<string> ExtractEnumValues(IList<JsonNode>? enumNodes)
    {
        if (enumNodes is null || enumNodes.Count == 0)
        {
            return [];
        }

        return enumNodes.Select(node => node.ToJsonString()).ToList();
    }

    private static string FormatErrors(ReadResult readResult)
    {
        if (readResult.Diagnostic?.Errors is null || readResult.Diagnostic.Errors.Count == 0)
        {
            return "none";
        }

        return string.Join(Environment.NewLine, readResult.Diagnostic.Errors.Select(error => $"{error.Pointer}: {error.Message}"));
    }
}
