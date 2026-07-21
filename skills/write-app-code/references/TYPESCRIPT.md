# TypeScript

## Packages
| Package | Purpose |
|---------|---------|
|`@azure/identity`| Create a credential |
|`@microsoft/kiota-bundle`| Kiota runtime and authentication |
|`@microsoft/msgraph-sdk-core`| Helpers for batching, page iteration, large file upload |

## Authentication
Use `AzureIdentityAuthenticationProvider`
|Flow|Class|
|----|-----|
|Authorization Code| `AuthorizationCodeCredential` |
|Client Certificate| `ClientCertificateCredential`|
|Client Secret| `ClientSecretCredential`|
|On-behalf-of| `OnBehalfOfCredential`|
|Device Code| `DeviceCodeCredential`|
|Interactive provider|`InteractiveBrowserCredential`|
|Username Password|`UsernamePasswordCredential`|

## Error Handling
- Use a structured logger instead of console.error / console.log.
- Catch API-specific errors (e.g., GraphError, RestError, or SDK error types) and log relevant request details.
- Validate configuration and startup inputs early; throw/catch Error (or custom validation errors) for invalid settings.
- Catch authentication/token acquisition errors from the auth library and provide actionable logs.
- Add centralized error handling to prevent raw stack traces or framework error pages from reaching users.
- Log exceptions with structured context and avoid exposing sensitive details in user-facing messages.

## Query Parameters
- Methods: `get()`, `post()`, `patch()`, `delete()`
- Example:
    await client.users.get({ queryParameters: { top: 10 } });

## Pagination
Use `PageIterator` from `msgraph-sdk-core.tasks`
- Construct `PageIterator` and can use async methods like `iterate()` and `resume()`.
- Alternatively, use `fetch(data["@odata.nextLink"])` to manually request subsequent pages.

## Batching
Use the classes from `msgraph-sdk-core.content`
| Class | Constructor |
|-------|-------------|
| `BatchRequestBuilder` | `(RequestAdapter, ErrorMappings)` | 
| `BatchRequestContentCollection` |  `(RequestAdapter, ErrorMappings, batchLimit)` | 

## Large File Upload
Use both classes from `msgraph-sdk-core.tasks`
- `UploadSession` to create and manage upload session
- `LargeFileUploadTask` to handle chunking and retries automatically

## Webhooks
- `client.subscriptions.post(subscription)` must return a validation token
- `client.subscriptions.bySubscriptionId(id).patch(subscription)` to renew before expiration
- `client.subscriptions.bySubscriptionId(id).delete()` to delete