# C#

## Guidance
- Use `async`/`await` throughout; all graph SDK calls are async.
- Register the Graph client as a singleton (it caches tokens internally).
- Inject `IRequestAdapter` directly into the Worker

## Packages
| Package | Purpose |
|---------|---------|
| `Azure.Identity` | Managed identity, DefaultAzureCredential, cloud-native flows |
| `Microsoft.Identity.Client` (MSAL.NET) | Interactive, confidential client, device code flows |
| `Microsoft.Kiota.Abstractions`, `Microsoft.Kiota.Http.HttpClientLibrary`, `Microsoft.Kiota.Serialization.Json`, `Microsoft.Kiota.Authentication.Azure` | Kiota runtime |
| [Microsoft.Graph.Core](https://github.com/microsoftgraph/msgraph-sdk-dotnet-core/tree/main/src/Microsoft.Graph.Core) | Helpers for batching, page iteration, large file upload |

## Authentication
```csharp
using Azure.Identity;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Authentication.Azure;
using Microsoft.Kiota.Http.HttpClientLibrary;

var credential = new InteractiveBrowserCredential(new InteractiveBrowserCredentialOptions
{
    TenantId = TenantId,
    ClientId = ClientId,
    RedirectUri = RedirectUri,
});
var authProvider = new AzureIdentityAuthenticationProvider(credential, scopes: scopes);
var requestAdapter = new HttpClientRequestAdapter(authProvider);
```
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
- Catch `ODataError` from the client `Models.ODataErrors` namespace for Graph API failures.
- Catch `ArgumentException` for invalid credential inputs during startup.
- Catch `CredentialUnavailableException` and `AuthenticationFailedException` from `Azure.Identity`.
- Add a final catch-all exception handler so startup/runtime failures do not surface as raw framework error pages.

## Query parameters
 ```csharp
var messages = await graphClient.Me.Messages.GetAsync(config =>
{
    config.QueryParameters.Filter = "isRead eq false";
    config.QueryParameters.Select = new[] { "subject", "from", "receivedDateTime" };
    config.QueryParameters.Top = 25;
    config.QueryParameters.Orderby = new[] { "receivedDateTime desc" };
});
 ```

## Pagination
```csharp
using Microsoft.Graph;

var messages = await graphClient.Me.Messages.GetAsync();

var allMessages = new List<Message>();
var pageIterator = PageIterator<Message, MessageCollectionResponse>
    .CreatePageIterator(graphClient, messages, (msg) =>
    {
        allMessages.Add(msg);
        return true; // return false to stop early
    });

await pageIterator.IterateAsync();
```

## Batching
Inject a `Batch` property on `Microsoft.Graph` namespace.
```csharp
using Microsoft.Graph.Core.Requests;

namespace Microsoft.Graph;

public partial class GraphServiceClient
{
    private BatchRequestBuilder? _batch;

    /// <summary>
    /// Microsoft Graph batching helper backed by the shared Kiota RequestAdapter.
    /// </summary>
    public BatchRequestBuilder Batch => _batch ??= new BatchRequestBuilder(RequestAdapter);
}
```
```csharp
using Microsoft.Graph;

var batchRequestContent = new BatchRequestContentCollection(requestAdapter);
var meRequest = await batchRequestContent.AddBatchRequestStepAsync(
    graphClient.Me.ToGetRequestInformation());
var batchResponse = await graphClient.Batch.PostAsync(batchRequestContent);
var me = await batchResponse.GetResponseByIdAsync<User>(meRequest);
```

## Large File Upload
```csharp
using Microsoft.Graph;

var uploadSession = await path.PostAsync();
var uploadTask = new LargeFileUploadTask<T>(uploadSession, stream, 320 * 1024, requestAdapter);
var result = await uploadTask.UploadAsync();
if (result.UploadSucceeded) { Console.WriteLine($"Uploaded: {result.ItemResponse?.Id}"); }
```

```csharp
using Microsoft.Graph;

public partial class UploadSession : IUploadSession
{
}
```

## Webhooks
```csharp
var requestBody = new Subscription(ChangeType, NotificationUrl, LifecycleNotificationUrl, Resource, ExpirationDateTime, ClientState);
var result = await graphClient.Subscriptions.PostAsync(requestBody);
```
```csharp
var requestBody = new Subscription(ExpirationDateTime);
var result = await graphClient.Subscriptions["{subscription-id}"].PatchAsync(requestBody);
```
```csharp
await graphClient.Subscriptions["{subscription-id}"].DeleteAsync();
```