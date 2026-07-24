#nullable enable

using System.Collections.Generic;
using System.Text.Json.Serialization;
internal sealed record NormalizedOpenApiDocument(
    string Source,
    string? Title,
    string? Version,
    string? Description,
    int EndpointCount,
    int SchemaCount,
    EndpointFilter AppliedFilter,
    List<NormalizedEndpoint> Endpoints,
    List<NormalizedSchemaEntry> Schemas);

internal sealed record EndpointFilter(
    List<string> ExactPaths,
    List<string> PathPrefixes,
    List<string> Methods,
    List<string> OperationIds,
    List<string> Tags)
{
    [property: JsonIgnore]
    public bool HasFilters =>
        ExactPaths.Count > 0 ||
        PathPrefixes.Count > 0 ||
        Methods.Count > 0 ||
        OperationIds.Count > 0 ||
        Tags.Count > 0;
}

internal sealed record NormalizedEndpoint(
    string Method,
    string Path,
    string? OperationId,
    string? Summary,
    string? Description,
    List<string>? Tags,
    List<NormalizedParameter>? Parameters,
    NormalizedRequestBody? RequestBody,
    List<NormalizedResponse>? Responses);

internal sealed record NormalizedParameter(
    string Name,
    string? Location,
    bool Required,
    string? Description,
    NormalizedSchema? Schema,
    string? ReferenceId);

internal sealed record NormalizedRequestBody(
    string? Description,
    bool Required,
    string? ReferenceId,
    List<NormalizedMediaType>? Content);

internal sealed record NormalizedResponse(
    string StatusCode,
    string? Description,
    string? ReferenceId,
    List<NormalizedMediaType>? Content);

internal sealed record NormalizedMediaType(
    string ContentType,
    NormalizedSchema? Schema);

internal sealed record NormalizedSchemaEntry(
    string Name,
    NormalizedSchema Schema);

internal sealed record NormalizedSchema(
    string? Type,
    string? Format,
    string? Description,
    bool IsNullable,
    string? ReferenceId,
    List<string>? EnumValues,
    List<string>? RequiredProperties,
    [property: JsonIgnore]
    List<string>? DiscriminatorReferenceIds,
    Dictionary<string, NormalizedSchema>? Properties,
    NormalizedSchema? Items,
    List<NormalizedSchema>? AllOf,
    List<NormalizedSchema>? AnyOf,
    List<NormalizedSchema>? OneOf)
{
    internal static NormalizedSchema Empty { get; } = new(
        null, null, null, false, null, null, null, null, null, null, null, null, null);
}