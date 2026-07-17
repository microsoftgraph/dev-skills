# Special Patterns

## Pagination
- The `PageIterator` class handles enumerating the current page and requesting subsequent pages automatically. 
- Alternatively, can use the `@odata.nextLink` property to manually request subsequent pages.
- Use `$top` for server-side paging.
- Docs: [Paging](https://learn.microsoft.com/en-us/graph/sdks/paging)

## Batching requests
- Use the request builder, build the batch, execute requests, deserialize response based on known return type.
- Use `ToGetRequestInformation()` or `ToPostRequestInformation()` on object
- To deserialize collections, use SDK types.
- Docs: [Batching](https://learn.microsoft.com/en-us/graph/sdks/batch-requests)

## Large file upload
- Create upload session post request body, create upload session, initiate a large file upload, and upload in chunks.
- Pair the upload session with the SDK chunk uploader type.
- Path for OneDrive is `{client}.Drives.Item.Items.Item.CreateUploadSession`
- Path for Outlook is `{client}.Me.Messages.Item.Attachments.CreateUploadSession`
- Use SDK uploader classes instead of direct `HttpClient`/`HttpRequestMessage` chunk uploads. If direct HTTP is unavoidable, document the reason.
- Docs: [Large files](https://learn.microsoft.com/en-us/graph/sdks/large-file-upload)

## Change Tracking with Delta Queries
Track changes to resources without having to read the full target resource. The call pattern is the following:
1. Start with a get request to `{resource}.Delta`; avoid starting from a raw link unless resuming a previously stored delta token.
2. Store `@odata.deltaLink` from response, may need to page through results through `@odata.nextLink`
3. Request to check for changes with obtained deltaLink
4. Microsoft Graph returns response describing changes to the resource, and either a `@odata.nextLink` or a new `@odata.deltaLink`

Docs: [Delta Query](https://learn.microsoft.com/en-us/graph/delta-query-overview)

## Change notifications through Webhooks
Receive alerts when changes occur, without having to poll for changes. The call pattern is the following:
- Have a publicly accessible, HTTPS-secured endpoint that is addressable via URL. If not present, ask user for the following options and provide setup instructions: ngrok, Azure Functions, Azure App Service, and dev tunnels.
- Create subscription and obtain a validation token.
- Validate the `clientState` property to ensure the notification is from Graph.
- If running behind a tunnel, remove `UseHttpsRedirection`
- Docs: [Webhooks](https://learn.microsoft.com/en-us/graph/change-notifications-delivery-webhooks)
