# Python

## Guidance
- Always run in async context for Graph SDK calls, use `asyncio.run()`
- Use `asyncio.gather()` for concurrent but independent Graph calls (mind throttling limits).
- For local interactive auth, avoid path-based callback routes and keep redirect listener on different port from app server.
- Use `from kiota_http.httpx_request_adapter import HttpxRequestAdapter` for request adapters
- For FastAPI, use lifespan events to init GraphServiceClient once and close the credential on shutdown.

## Packages
| Package | Purpose |
|---------|---------|
| `azure-identity` | Preferred credential source for app auth flows |
| `msal` | Optional fallback only when the user explicitly requests MSAL-specific flows |
| `microsoft-kiota-abstractions`, `microsoft-kiota-http`, `microsoft-kiota-serialization-json`, `microsoft-kiota-authentication-azure` | Kiota runtime |
| `msgraph-core` | Helpers for batching, page iteration, large file upload |

## Authentication
Default to `azure.identity.aio` async credential classes mentioned below and close them when done with `await credential.close()`:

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

## Query parameters
```python
from kiota_abstractions.base_request_configuration import RequestConfiguration
query_params = MeRequestBuilder.MeRequestBuilderGetQueryParameters(select=["displayName", "mail", "jobTitle"])
config = RequestConfiguration(query_parameters=query_params)
user = await graph_client.me.get(request_configuration=config)
```

## Pagination
```python
from msgraph_core.tasks.page_iterator import PageIterator

page_iterator = PageIterator(response, request_adapter)
await page_iterator.iterate(callback)
```

## Batching
Wrap the graph client with a batch property.
```python
from msgraph_core.requests.batch_request_builder import BatchRequestBuilder

class GraphClientWithBatch:
    def __init__(self, client: GraphServiceClient) -> None:
        self.client = client
        self._batch_builder: BatchRequestBuilder | None = None

    @property
    def batch(self) -> BatchRequestBuilder:
        """Batch helper backed by the shared Kiota request adapter."""
        if self._batch_builder is None:
            self._batch_builder = BatchRequestBuilder(self.client.request_adapter)
        return self._batch_builder
```
```python
from msgraph_core.requests.batch_request_content_collection import BatchRequestContentCollection

batch = BatchRequestContentCollection()
batch.add_request("me",graph_client.me.to_get_request_information())
batch.add_request("messages",graph_client.me.messages.to_get_request_information())
batch_response = await graph_client.batch.post(batch)
responses = dict(batch_response.get_responses())
me = responses["me"]
messages = responses["messages"]
```

## Large File Upload
```python
from msgraph_core.tasks.large_file_upload import LargeFileUploadTask

upload_task = LargeFileUploadTask(upload_session, request_adapter, stream, max_chunk_size=320*1024)
result = await upload_task.upload()
if result.upload_succeeded:
    print(f"Uploaded: {result.item_response.id}")
```

## Webhooks
```python
request_body = Subscription(change_type, notification_url, lifecycle_notification_url, resource, expiration_date_time, client_state)
result = await graph_client.subscriptions.post(request_body)
```
```python
request_body = Subscription(expiration_date_time)
result = await graph_client.subscriptions.by_subscription_id('subscription-id').patch(request_body)
```
```python
await graph_client.subscriptions.by_subscription_id('subscription-id').delete()
```