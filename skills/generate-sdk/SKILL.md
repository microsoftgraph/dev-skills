---
name: generate-sdk
description: use Kiota to generate a minimal, purpose-built SDK for Microsoft Graph given the API endpoints.
---

# Generate API client code
Generate the client code with Kiota, whose documentation can be found [here](https://learn.microsoft.com/en-us/openapi/kiota/using). Make sure that Kiota is installed with
```bash
kiota --version
```
If not found, you can install Kiota as a global .NET tool with the following command.
```bash
dotnet tool install --global Microsoft.OpenApi.Kiota
```

## API endpoints in Kiota
- Kiota takes in API paths in glob format, replacing `{id}` in the endpoint with `*`. For example, if the endpoint is `/me/todo/lists/{todoTaskListId}/tasks/{todoTaskId}/checklistItems`, you would run Kiota with `/me/todo/lists/*/tasks/*/checklistItems`. 
- `{path}/**` only generates sub-resource builders and omits the methods on the parent resource, so make sure to also include the parent resource path if you need those methods.
 

## Existing Project
### Already Using Kiota
Look for `kiota-lock.json` file in the existing project, and use the `"includePatterns"` entry to determine which API paths are already included in the generated client. Add the new endpoints to the list of include patterns and run the following command in the project directory to update the generated client with the new endpoints.
```bash
kiota update --output <client path>
```
### Migration from Packaged SDKs
If the project currently uses `Microsoft.Graph`, `msgraph-sdk-python`, or `@microsoft/microsoft-graph-client`:
1. Identify which Graph endpoints the existing code calls.
2. Remove the full SDK package.
3. Use `kiota generate` for those same paths. 


## New Project
Run the following command, using `--include-path` for each endpoint that you want to include in the generated SDK. Make sure to specify the output path and other relevant parameters such as class name and namespace. For any subsequent changes, use the `kiota update` command from above instead of regenerating the SDK.
```bash
kiota generate --language <csharp|python|typescript|java|go|php> --openapi https://aka.ms/graph/<v1.0|beta>/openapi.yaml --include-path <path> --include-path <path> --output ./src/graph-client --class-name GraphServiceClient --namespace-name MyApp.GraphClient
```
Use the `kiota info` command to get the list of dependencies you need to add to the project.
```bash
kiota info -d "https://aka.ms/graph/<v1.0|beta>/openapi.yaml" -l <language>
```

## When done
Call the `write-app-code` skill to continue.