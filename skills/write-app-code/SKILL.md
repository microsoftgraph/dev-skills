---
name: write-app-code
description: |
  USE FOR: Write app code with the generated SDK: validate exports, implement auth, and apply patterns.
  DO NOT USE FOR: Non-Microsoft Graph scenarios.
  INVOKES: None.
---

# SDK API validation
Verify SDK exports with a minimal compiling sample (auth + one Graph call).

# Write application code 
- Use SDK models/methods/attributes for Graph calls; avoid raw HTTP.
- Load `references/<LANGUAGE>.md` for language guidance: [CSharp](references/CSHARP.md), [Python](references/PYTHON.md), [Typescript](references/TYPESCRIPT.md).

## Authentication
- Use authentication provider packages/classes; avoid custom credential wrappers unless required.
- For interactive credentials, avoid path-based callback routes.
- If an app server is running, use a different port for the auth redirect listener.
- For SPA frameworks, default to `loginRedirect`.
- Mention enabling public client flows in app registration when needed.
- Docs: [Authentication](https://learn.microsoft.com/en-us/graph/sdks/choose-authentication-providers)

## Error handling and resilience
- Handle Graph-call exceptions in order: `ODataError`, operational errors (filesystem, etc), then a final catch-all.
- Catch specific exception types where practical and log appropriately; do not expose raw exceptions.

## CRUD Operations and Query Parameters
- Use `select` to return only required properties.
- For search, prefer `POST /search/query` with a complex body.
- For directory-derived resources, `$count` needs an advanced query; set `Headers.Add("ConsistencyLevel", "eventual")` for subsequent pages.
- Generated query-parameter fields are not always valid per endpoint; verify supported params in the API reference.
- Docs: [Query Params](https://learn.microsoft.com/en-us/graph/query-parameters)

## Special patterns
Load [Special Patterns](references/PATTERNS.md) for pagination, batching, large file uploads, delta queries, and webhooks.

## Calling Patterns
|Scenario|Pattern|
|--------|-------|
| Calendar methods | `startDateTime` and `endDateTime` are required; communicate range |
| File/content download | Response is binary stream, not JSON; use stream handling |
| Teams messages | POST to channel/chat messages; include `user@odata.bind` in AdditionalData |
