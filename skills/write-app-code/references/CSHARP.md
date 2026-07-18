# C#

## Guidance
- Use `async`/`await` throughout; all graph SDK calls are async.
- Register the Graph client as a singleton (it caches tokens internally).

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
 ```csharp
var messages = await graphClient.Me.Messages.GetAsync(config =>
{
    config.QueryParameters.Filter = "isRead eq false";
    config.QueryParameters.Select = ["subject", "from", "receivedDateTime"];
    config.QueryParameters.Top = 25;
    config.QueryParameters.Orderby = ["receivedDateTime desc"];
});
 ```

## Pagination
```csharp
using Microsoft.Graph.Core.Tasks;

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
```csharp
using Microsoft.Graph.Core.Requests;

var batchRequestContent = new BatchRequestContentCollection(graphClient);

var meRequest = await batchRequestContent.AddBatchRequestStepAsync(
    graphClient.Me.ToGetRequestInformation());
var messagesRequest = await batchRequestContent.AddBatchRequestStepAsync(
    graphClient.Me.Messages.ToGetRequestInformation());

var batchResponse = await graphClient.Batch.PostAsync(batchRequestContent);

var me = await batchResponse.GetResponseByIdAsync<User>(meRequest);
var msgs = await batchResponse.GetResponseByIdAsync<MessageCollectionResponse>(messagesRequest);
```

## Large File Upload
```csharp
using Microsoft.Graph.Core.Tasks;

var uploadSession = await path.PostAsync();
var uploadTask = new LargeFileUploadTask<T>(uploadSession, stream, 320*1024, graphClient.RequestAdapter);
var result = await uploadTask.UploadAsync();
if (result.UploadSucceeded) { Console.WriteLine($"Uploaded: {result.ItemResponse?.Id}"); }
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