# Special Patterns

## Pagination
- The `PageIterator` class handles enumerating the current page and requesting subsequent pages automatically. 
- Alternatively, can use the `@odata.nextLink` property to manually request subsequent pages.
- Use `$top` for server-side paging.
- Docs: [Paging](https://learn.microsoft.com/en-us/graph/sdks/paging)

## Batching requests
- Use the request builder, build the batch, execute requests, deserialize response based on known return type, with SDK classes.
- Use `ToGetRequestInformation()` or `ToPostRequestInformation()` on object
- Docs: [Batching](https://learn.microsoft.com/en-us/graph/sdks/batch-requests)

## Large file upload
- Create upload session and upload in chunks with SDK classes.
- Path for OneDrive is `{client}.Drives.Item.Items.Item.CreateUploadSession`
- Path for Outlook is `{client}.Me.Messages.Item.Attachments.CreateUploadSession`
- Chunk size must be a multiple of 320 KiB.
- Docs: [Large files](https://learn.microsoft.com/en-us/graph/sdks/large-file-upload)

## Change Tracking with Delta Queries
Use pagination to handle delta queries.
1. Start with a get request to `{resource}.Delta`; avoid starting from a raw link unless resuming a previously stored delta token.
2. Store `@odata.deltaLink` from response, may need to page through results through `@odata.nextLink`
3. Request to check for changes with obtained deltaLink
4. Microsoft Graph returns response describing changes to the resource, and either a `@odata.nextLink` or a new `@odata.deltaLink`

Docs: [Delta Query](https://learn.microsoft.com/en-us/graph/delta-query-overview)

## Change notifications through Webhooks
- Have a publicly accessible endpoint.
- Create subscription and obtain a validation token.
- Validate the `clientState` property to ensure the notification is from Graph.
- If running behind a tunnel, remove `UseHttpsRedirection`
- Docs: [Webhooks](https://learn.microsoft.com/en-us/graph/change-notifications-delivery-webhooks)
