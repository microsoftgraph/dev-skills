# Python

## Packages
| Package | Purpose |
|---------|---------|
| `azure-identity` | Preferred credential source for app auth flows |
| `msal` | Optional fallback only when the user explicitly requests MSAL-specific flows |
| `microsoft-kiota-abstractions`, `microsoft-kiota-http`, `microsoft-kiota-serialization-json`, `microsoft-kiota-authentication-azure` | Kiota runtime |
| `msgraph-core` | Helpers for batching, page iteration, large file upload |

## Authentication
Default to `azure.identity` credential classes mentioned below:

|Flow|Class|
|----|-----|
|Authorization Code| `AuthorizationCodeCredential`|
|Client Certificate| `CertificateCredential`|
|Client Secret| `ClientSecretCredential`|
|On-behalf-of| `OnBehalfOfCredential`|
|Device Code| `DeviceCodeCredential`|
|Integrated Windows| N/A |
|Interactive Provider| `InteractiveBrowserCredential`|
|Username Password| `UsernamePasswordCredential`|

## Error handling
- Use the standard `logging` module for logging errors instead of `print()`.
- `except ODataError` for Graph API failures.
- `except (RuntimeError, OSError, IOError, TimeoutError)` for helper/runtime, filesystem, and timeout failures.
- `except requests.RequestException` when using `requests` for upload/session-related HTTP calls.
- Final `except Exception` fallback to prevent framework default traceback pages.
- Run your entire async work in a single `asyncio.run()` call

## Query parameters
- Methods: `get()`, `post()`, `patch()`, `delete()`
```python
.{method}(request_configuration=RequestConfiguration)
```

## Pagination
- No built-in page iterator
- Use `.with_url({object}.odata_next_link).get()` to manually request subsequent pages.

## Batching
- A single request is `BatchRequestItem`.
- For independent requests, use `BatchRequestContentCollection` and `add_request()`
- For dependent requests, reference existing request IDs in the `depends_on` parameter of `add_request()`
- `BatchResponseContent` and `BatchResponseItem` to parse responses.

## Large File Upload
- `CreateUploadSessionPostRequestBody`
- `create_upload_session.post()`
- `LargeFileUploadSession`
- `LargeFileUploadTask`

## Webhooks
- `client.subscriptions.post(request_body)` must return a validation token.
- `client.subscriptions.by_subscription_id(<subscription_id>).patch(request_body)` to renew before expiration
- `client.subscriptions.by_subscription_id(<subscription_id>).delete()` to delete