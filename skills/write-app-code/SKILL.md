---
name: write-app-code
description: Write the application code to call the generated SDK and perform the desired operations.
---

# Write application code 
Write the application code to call the generated SDK and perform the desired operations. 
- Fetch the `references/<LANGUAGE>.md` document (currently `CSHARP.md` or `PYTHON.md`) to use language-specific best practices for structuring the code, handling authentication, and making API calls.
- Use the Kiota models as a source of truth, that is, always read the model files to obtain methods and attributes before referencing them.
- Do not perform raw HTTP calls to the Microsoft Graph API; always use the generated SDK for all interactions with Microsoft Graph.
- For server-side apps and APIs, use structured logging instead of console prints.

## Authentication
- Use the authentication provider packages and classes; do not create custom wrapper credential classes.
- Validate auth configuration values before creating credentials (tenant/client IDs, secrets, redirect URIs, etc.): reject null, empty/whitespace, and placeholder sample values.
- For interactive credentials, configure redirect URIs under Mobile and desktop applications. Avoid path-based callback routes for this flow.
- Keep the auth redirect listener on a different port from your app server if one is running when needed.
- For SPA frameworks, use `loginRedirect` by default.
- Mention allowing public client flows in app registration if needed.

## Error handling and resilience
- Exception handling on Graph calls must be comprehensive:
  - Catch `ODataError` first for Graph API errors.
  - Catch operational exceptions next (network, filesystem, upload/chunking, timeout, cancellation, and runtime failures from helper functions).
  - Add a final catch-all exception handler to avoid framework default error pages/tracebacks.
- Always catch specific exception types and log handled exceptions at an appropriate level.
- Never expose raw exception messages or stack traces to callers or end users.

Here is a list of common error handling and resilience patterns:

|Scenario|Pattern|
|--------|-------|
| Throttling (429) and Service unavailable (503) | Use `RetryHandler` class in Core Library |
| OData error parsing | Catch `ODataError`, read `.Error.Code` and `.Message` properties |
| Auth token expired (401) | `AuthorizationHandler` class in Core Library handles this automatically |
| Conditional Access (403) | Read `insufficient_claims` error, handle claims challenge |

## CRUD Operations and Query Parameters
- Use `select` to limit the properties returned by a query to those needed by the app.
- To search, do not use query params; instead, use `POST /search/query` with a complex request body.
- For resources that derive from directory objects, `$count` needs an advanced query. Need to set explicitly `Headers.Add("ConsistencyLevel", "eventual")` for subsequent pages.
- Not all generated query parameter fields are accepted by every endpoint — check the API reference for supported params

## Pagination
- The `PageIterator` class handles enumerating the current page and requesting subsequent pages automatically. 
- Alternatively, can use the `@odata.nextLink` property to manually request subsequent pages.
- Use `$top` for server-side paging.

## Batching requests
- Use the request builder, build the batch, execute requests, deserialize response based on known return type.
- Use `ToGetRequestInformation()` or `ToPostRequestInformation()` on object
- To deserialize collections, use SDK types.

## Large file upload
- Create upload session post request body, create upload session, initiate a large file upload, and upload in chunks.
- Always pair the upload session with the SDK chunk uploader type. 
- Path for OneDrive is `{client}.Drives.Item.Items.Item.CreateUploadSession`
- Path for Outlook is `{client}.Me.Messages.Item.Attachments.CreateUploadSession`
- Never use `HttpClient` or `HttpRequestMessage` to upload chunks directly to the upload session URL. Use the respective SDK class.

## Change Tracking with Delta Queries
Track changes to resources without having to read the full target resource. The call pattern is the following:
1. Initial get request to `{resource}.Delta`, do not use raw link.
2. Store `@odata.deltaLink` from response, may need to page through results through `@odata.nextLink`
3. Request to check for changes with obtained deltaLink
4. Microsoft Graph returns response describing changes to the resource, and either a `@odata.nextLink` or a new `@odata.deltaLink`

## Change notifications through Webhooks
Receive alerts when changes occur, without having to poll for changes. The call pattern is the following:
- Have a publicly accessible, HTTPS-secured endpoint that is addressable via URL. If not present, ask user for the following options and provide setup instructions: ngrok, Azure Functions, Azure App Service, and dev tunnels.
- Create subscription and obtain a validation token.
- Validate the `clientState` property to ensure the notification is from Graph.
- If running behind a tunnel, remove `UseHttpsRedirection`

## Special Patterns
This is a list of special patterns.
|Scenario|Pattern|
|--------|-------|
| Calendar methods | Requires `startDateTime` and `endDateTime` as mandatory params, let user know about the range |
| File/content download | Returns binary stream, not JSON; requires different response handling |
| Teams messages | POST to channel/chat messages; requires specific permissions and delegation model; include `user@odata.bind` as AdditionalData; channel messages ordered by default |
| Reports | May return CSV instead of JSON; requires `Accept` header handling |
| Long-running operations | Returns `202 Accepted` + `Location` header; requires polling for completion |
| Excel workbook sessions | Requires session ID management for concurrent edits |
| Planner tasks | Uses ETags for optimistic concurrency; PATCH fails without `If-Match` header |
| OneNote pages | Content is HTML, not JSON; creation requires multipart form data |
| Teams meeting transcripts | Requires call records permissions; content is VTT format |
| Presence | Real-time data with subscription model; stale quickly without notifications |

## Documentation
Use the Kiota generated documents as the source of truth to find methods and attributes. If still in doubt, here is the documentation:

|Scenario|Link|
|--------|-------|
|Authentication|https://learn.microsoft.com/en-us/graph/sdks/choose-authentication-providers|
|Query params|https://learn.microsoft.com/en-us/graph/query-parameters|
|Paging|https://learn.microsoft.com/en-us/graph/sdks/paging|
|Batching|https://learn.microsoft.com/en-us/graph/sdks/batch-requests|
|Large files|https://learn.microsoft.com/en-us/graph/sdks/large-file-upload|
|Delta Query|https://learn.microsoft.com/en-us/graph/delta-query-overview|
|Webhooks|https://learn.microsoft.com/en-us/graph/change-notifications-delivery-webhooks|