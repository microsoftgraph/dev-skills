# C#

## Packages
| Package | Purpose |
|---------|---------|
| `Azure.Identity` | Managed identity, DefaultAzureCredential, cloud-native flows |
| `Microsoft.Identity.Client` (MSAL.NET) | Interactive, confidential client, device code flows |
| `Microsoft.Kiota.Abstractions`, `Microsoft.Kiota.Http.HttpClientLibrary`, `Microsoft.Kiota.Serialization.Json`, `Microsoft.Kiota.Authentication.Azure` | Kiota runtime |
| [Microsoft.Graph.Core](https://github.com/microsoftgraph/msgraph-sdk-dotnet-core/tree/main/src/Microsoft.Graph.Core) | Helpers for batching, page iteration, large file upload |

## Authentication
Use `AzureIdentityAccessTokenProvider` or `AzureIdentityAuthenticationProvider` from `Microsoft.Graph.Core.Authentication`.
|Flow|Class|
|----|-----|
|Authorization Code| `AuthorizationCodeCredential`|
|Client Certificate| `ClientCertificateCredential`|
|Client Secret| `ClientSecretCredential`|
|On-behalf-of| `OnBehalfOfCredential`|
|Device Code| `DeviceCodeCredential`|
|Integrated Windows| `InteractiveBrowserCredential`|
|Interactive Provider| `InteractiveBrowserCredential`|
|Username Password| `UsernamePasswordCredential`|

## Error handling
- Use `ILogger<T>` for logging errors instead of `Console.WriteLine`.
- Catch `ODataError` for Graph API failures.
- Catch `ArgumentException` for invalid credential inputs during startup.
- Catch `CredentialUnavailableException` and `AuthenticationFailedException` from `Azure.Identity`.
- Add a final catch-all exception handler so startup/runtime failures do not surface as raw framework error pages.

## Query parameters
- Methods: `GetAsync()`, `PostAsync()`, `PatchAsync()`, `DeleteAsync()`
 ```csharp
 .{method}(config => { config.QueryParameters.{parameterName} = {value}; })
 ```

## Pagination
Use `PageIterator<T>` from `Microsoft.Graph.Core.Tasks`
- `PageIterator.CreatePageIterator()` and can use methods like `IterateAsync()` and `ResumeAsync()`.
- Alternatively, use `.WithUrl({object}.OdataNextLink).GetAsync()` to manually request subsequent pages.

## Batching
Use the classes from `Microsoft.Graph.Core.Requests`

| Class | Constructor | Notes |
|-------|-------------|-------|
| `BatchRequestContentCollection` |  `(IRequestAdapter)` | Not  `GraphServiceClient`. Register  `IRequestAdapter` as a separate singleton in DI  — it is `internal` on `BaseRequestBuilder`. |
| `BatchRequestBuilder` | `(IRequestAdapter)` |  Executes the batch via `.PostAsync(collection,  cancellationToken)` |

| Method | Signature | Notes |
|--------|-----------|-------|
| `AddBatchRequestStepAsync` |  `(RequestInformation) → Task<string>` | Returns  a request ID. No `CancellationToken` overload.  |
| `GetResponsesStatusCodesAsync` | `() →  Task<Dictionary<string, HttpStatusCode>>` |  Call this before `GetResponseByIdAsync` to  identify which item failed. |
| `GetResponseByIdAsync<T>` | `(string  requestId) → Task<T>` | `T` must be `IParsable,  new()`. Throws `ServiceException` on non-2xx  without status context. |

## Large File Upload
- `UploadSession` from `Microsoft.Graph.Core.Upload` to create and manage the upload session
- `LargeFileUploadTask<T>` from `Microsoft.Graph.Core.Tasks` to handle chunking, retries, and authentication automatically.

## Webhooks
- `client.Subscriptions.PostAsync(subscription)` must return a validation token.
- `client.Subscriptions.PatchAsync(request)` to renew before expiration
- `client.Subscriptions.DeleteAsync()` to delete