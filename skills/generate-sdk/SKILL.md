---
name: generate-sdk
description: use Kiota to generate a minimal, purpose-built SDK for Microsoft Graph given the API endpoints.
---

# Generate API client code
Generate the client code with [Kiota](https://learn.microsoft.com/en-us/openapi/kiota/using). Make sure that Kiota is installed with
```bash
kiota --version
```
If not found, you can run
```bash
dotnet tool install --global Microsoft.OpenApi.Kiota
```
Then, use the command line to generate the client code with the appropriate parameters based on the API paths, models, and parameters identified in step 1.

## Existing Project
Look for kiota-lock.json file in the existing project to determine which API paths/models/parameters are already included in the generated client. Edit the lock file to include the new paths/models/parameters that are needed for the new use case. Then run
```bash
kiota update
```

## New Project
Run the following command including all the appropriate arguments.
```bash
kiota generate \
  --language <csharp|python|typescript|java|go|php> \
  --openapi https://aka.ms/graph/v1.0/openapi.yaml \
  --include-path <path> \
  --include-path <path> \
  --include-path <path> \
  --output ./src/graph-client \
  --class-name GraphServiceClient \
  --namespace-name MyApp.GraphClient
```

<!--
## When done
Call the `write-app-code` skill to continue.
-->