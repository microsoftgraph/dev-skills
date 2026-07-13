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

### Local interactive auth (public client)
- For `InteractiveBrowserCredential`, configure redirect URIs under **Mobile and desktop applications**, not **Web**.
- Use a loopback redirect URI like `http://localhost:8400` (avoid path-based callback routes for this flow).
- Keep the auth redirect listener on a different port from your app server if one is running.
- Enable **Allow public client flows** in app registration Authentication settings.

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
Use `PageIterator` from `msgraph-core.tasks`
- Can use `iterate` and `next` async methods
- Alternatively, use `.with_url({object}.odata_next_link).get()` to manually request subsequent pages.

## Batching
Use classes from `msgraph-core.requests`

| Class | Notes |
|-------|-------|
| `BatchRequestContentCollection` | Initializes collection of requests |
| `BatchRequestBuilder` | Operations to call the batch method |
| `BatchResponseContentCollection` | Collection of responses |

| Method | Signature | Notes |
|--------|-----------|-------|
| `add_request` | (request_id, request)| For dependent requests, reference existing request IDs in the `depends_on` parameter of `add_request()`|
| `responses_status_codes` | () -> dict[str,int] | Call this to identify failed items |
| `get_responses` | () -> list[Tuple[str, BatchResponseContent]] | Get response in collection |

## Large File Upload
- `LargeFileUploadSession` from `msgraph-core.models` to create and manage the upload session.
- `LargeFileUploadTask` from `msgraph-core.tasks` to handle chunking, retries, and authentication automatically.

## Webhooks
- `client.subscriptions.post(request_body)` must return a validation token.
- `client.subscriptions.by_subscription_id(<subscription_id>).patch(request_body)` to renew before expiration
- `client.subscriptions.by_subscription_id(<subscription_id>).delete()` to delete