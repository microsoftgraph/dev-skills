---
name: generate-sdk-kiota
description: |
  USE FOR: Generate or update a minimal, deterministic Microsoft Graph SDK with Kiota from resolved endpoints. Install, check version, generate or update SDK, check generated models.
  DO NOT USE FOR: Generating SDK nondeterministically with model knowledge.
  INVOKES: None.
---

# Generate API client code
Generate client code with Kiota. Docs: [Kiota usage](https://learn.microsoft.com/en-us/openapi/kiota/using).

Verify Kiota is installed:
```bash
kiota --version
```
If missing, install globally:
```bash
dotnet tool install --global Microsoft.OpenApi.Kiota
```

## API endpoints in Kiota
- Use glob paths; replace `{id}` placeholders with `*` (never keep `{}` in include paths).
- Always prefer exact endpoints with `--include-path <path>`.
- Use `--include-path <path>/**` only when all descendants are explicitly required.

## Existing Project
If `kiota-lock.json` exists, read `includePatterns`, add new endpoints, then update from the project directory:
```bash
kiota update --output <client path>
```

If migrating from the complete Microsoft Graph SDK package (ex. `Microsoft.Graph`):
1. Identify which Graph endpoints the existing code calls.
2. Remove the full SDK package.
3. Use `kiota generate` for the same paths.


## New Project
Generate with one `--include-path` per endpoint. For later changes, prefer `kiota update` over full regeneration.
```bash
kiota generate --language <csharp|python|typescript|java|go|php> --openapi "https://aka.ms/msgraph/dev-skills/openapi-<v1/beta>" --include-path <path> --include-path <path> --output ./GraphClient --class-name GraphServiceClient --namespace-name MyApp.GraphClient
```
Get required dependencies with:
```bash
kiota info -d "https://aka.ms/msgraph/dev-skills/openapi-<v1/beta>" -l <language>
```

## Check Generated Models
Ensure models were generated; avoid reading contents unless required.
Common failure: endpoints with trailing parentheses (ex. `/me/calendarView/delta()`).