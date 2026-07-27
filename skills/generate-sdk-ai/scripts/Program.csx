#nullable enable

#r "nuget: Microsoft.OpenApi, 2.0.0-preview9"
#r "nuget: Microsoft.OpenApi.Readers, 2.0.0-preview9"

#load "OpenApiContracts.cs"
#load "OpenApiIngestor.cs"

using System.Text.Json;
using System.Text.Json.Serialization;

var options = PipelineOptions.Parse(Args.ToArray());

Console.WriteLine("=== NonKiota SDK Pipeline (Script Mode) ===");
Console.WriteLine($"Input OpenAPI          : {options.Input}");
Console.WriteLine($"Output JSON            : {options.OutputPath}");
Console.WriteLine($"Applied filters        : {FormatFilterSummary(options.Filter)}");
Console.WriteLine();

Directory.CreateDirectory(Path.GetDirectoryName(options.OutputPath) ?? ".");

var ingestor = new OpenApiIngestor();
var normalized = await ingestor.IngestAsync(options.Input, options.Filter);

var serializerOptions = new JsonSerializerOptions
{
    WriteIndented = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
};

await using (var outputStream = File.Create(options.OutputPath))
{
    await JsonSerializer.SerializeAsync(outputStream, normalized, serializerOptions);
}

Console.WriteLine($"Wrote normalized JSON to {options.OutputPath}");
Console.WriteLine($"Metadata: endpoints={normalized.Endpoints.Count}, schemas={normalized.Schemas.Count}");
Console.WriteLine();

Console.WriteLine();
Console.WriteLine("=== Summary ===");
Console.WriteLine($"Endpoints extracted   : {normalized.Endpoints.Count}");
Console.WriteLine($"Schemas extracted     : {normalized.Schemas.Count}");
Console.WriteLine($"Output file           : {options.OutputPath}");

return;

static string FormatFilterSummary(EndpointFilter filter)
{
    if (!filter.HasFilters)
    {
        return "none";
    }

    var parts = new List<string>();

    if (filter.ExactPaths.Count > 0)
    {
        parts.Add($"exactPaths={string.Join(',', filter.ExactPaths)}");
    }

    if (filter.PathPrefixes.Count > 0)
    {
        parts.Add($"pathPrefixes={string.Join(',', filter.PathPrefixes)}");
    }

    if (filter.Methods.Count > 0)
    {
        parts.Add($"methods={string.Join(',', filter.Methods)}");
    }

    if (filter.OperationIds.Count > 0)
    {
        parts.Add($"operationIds={string.Join(',', filter.OperationIds)}");
    }

    if (filter.Tags.Count > 0)
    {
        parts.Add($"tags={string.Join(',', filter.Tags)}");
    }

    return string.Join("; ", parts);
}

internal sealed record PipelineOptions(
    string Input,
    string OutputPath,
    EndpointFilter Filter)
{
    private const string DefaultGraphOpenApiUrl = "https://raw.githubusercontent.com/microsoftgraph/msgraph-metadata/master/openapi/v1.0/openapi.yaml";

    internal static PipelineOptions Parse(string[] args)
    {
        var projectRoot = Directory.GetCurrentDirectory();

        var input = DefaultGraphOpenApiUrl;
        var outputPath = Path.GetFullPath(Path.Combine(projectRoot, "graph-me-sendmail.json"));

        var exactPaths = new List<string>();
        var pathPrefixes = new List<string>();
        var methods = new List<string>();
        var operationIds = new List<string>();
        var tags = new List<string>();

        for (var index = 0; index < args.Length; index++)
        {
            var arg = args[index];

            if (arg.Equals("--openapi", StringComparison.OrdinalIgnoreCase))
            {
                input = ReadValue(args, ref index, arg);
            }
            else if (arg.Equals("--normalized-json", StringComparison.OrdinalIgnoreCase))
            {
                outputPath = ResolvePath(projectRoot, ReadValue(args, ref index, arg));
            }
            else if (arg.Equals("--exact-path", StringComparison.OrdinalIgnoreCase))
            {
                exactPaths.Add(ReadValue(args, ref index, arg));
            }
            else if (arg.Equals("--path-prefix", StringComparison.OrdinalIgnoreCase))
            {
                pathPrefixes.Add(ReadValue(args, ref index, arg));
            }
            else if (arg.Equals("--method", StringComparison.OrdinalIgnoreCase))
            {
                methods.Add(ReadValue(args, ref index, arg).ToUpperInvariant());
            }
            else if (arg.Equals("--operation-id", StringComparison.OrdinalIgnoreCase))
            {
                operationIds.Add(ReadValue(args, ref index, arg));
            }
            else if (arg.Equals("--tag", StringComparison.OrdinalIgnoreCase))
            {
                tags.Add(ReadValue(args, ref index, arg));
            }
            else if (arg.Equals("--help", StringComparison.OrdinalIgnoreCase) || arg.Equals("-h", StringComparison.OrdinalIgnoreCase))
            {
                PrintUsageAndExit();
            }
            else
            {
                throw new ArgumentException($"Unknown argument: {arg}");
            }
        }

        var filter = new EndpointFilter(exactPaths, pathPrefixes, methods, operationIds, tags);

        return new PipelineOptions(input, outputPath, filter);
    }

    private static string ReadValue(string[] args, ref int index, string optionName)
    {
        var nextIndex = index + 1;
        if (nextIndex >= args.Length)
        {
            throw new ArgumentException($"Missing value for {optionName}");
        }

        index = nextIndex;
        return args[index];
    }

    private static string ResolvePath(string projectRoot, string path)
    {
        if (Path.IsPathRooted(path))
        {
            return Path.GetFullPath(path);
        }

        return Path.GetFullPath(Path.Combine(projectRoot, path));
    }

    private static void PrintUsageAndExit()
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("  dotnet script .\\Program.csx -- [options]");
        Console.WriteLine();
        Console.WriteLine("Options:");
        Console.WriteLine("  --openapi <url>                OpenAPI YAML URL (HTTP or HTTPS)");
        Console.WriteLine("  --normalized-json <path>       Output normalized JSON file with endpoints + schemas");
        Console.WriteLine("  --exact-path <path>            Exact endpoint path filter (repeatable)");
        Console.WriteLine("  --path-prefix <prefix>         Endpoint path prefix filter (repeatable)");
        Console.WriteLine("  --method <verb>                HTTP method filter (repeatable)");
        Console.WriteLine("  --operation-id <id>            Operation ID filter (repeatable)");
        Console.WriteLine("  --tag <tag>                    Tag filter (repeatable)");
        Console.WriteLine("  --help                         Show this help");

        Environment.Exit(0);
    }
}
