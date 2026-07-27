# TypeScript

## Guidance
- For SPA frameworks, default to `loginRedirect`.
- Use `async`/`await` consistently; all graph calls return Promises.
- Singleton the graphClient in application-level code.
- Build a minimal runnable flow first, then refine. Avoid repeated SDK-shape probes once core calls compile.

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
```typescript
import type { ODataError } from './GraphClient/models/oDataErrors/index.js';

function getGraphErrorMessage(error: ODataError): string {
  return error.message ?? error.errorEscaped?.message ?? 'Unknown Graph error';
}
```

## Query Parameters
```typescript
const response = await graphClient.me.events.get({
    queryParameters: {
        select: ['id', 'subject', 'start', 'end', 'location', 'bodyPreview', 'isOnlineMeeting'],
        orderby: ['start/dateTime'],
        top: 15,
    },
});
```

## Pagination
```typescript
import { PageIterator } from "@microsoft/msgraph-sdk-core/tasks";
const firstPage = await graphClient.me.messages.get();
const pageIterator = new PageIterator(graphClient,firstPage,
  (message: Message) => {
    allMessages.push(message);
    return true; // return false to stop early
  }
);
await pageIterator.iterate();
```

## Batching
```typescript
import { BatchRequestContentCollection } from "@microsoft/msgraph-sdk-core/content";
const batchContent = new BatchRequestContentCollection(graphClient);
const meRequest = graphClient.me.toGetRequestInformation();
const messagesRequest = graphClient.me.messages.toGetRequestInformation();
const meRequestId = await batchContent.addBatchRequestStep(meRequest);
const messagesRequestId = await batchContent.addBatchRequestStep(messagesRequest);
const batchResponse = await graphClient.batch.post(batchContent);
const me = await batchResponse.getResponseById(meRequestId);
const messages = await batchResponse.getResponseById(messagesRequestId);
```

## Large File Upload
```typescript
import { LargeFileUploadTask } from "@microsoft/msgraph-sdk-core/tasks";
const uploadSession = await path.post();
const uploadTask = new LargeFileUploadTask(requestAdapter, uploadSession,fileStream,{rangeSize: 320 * 1024});
const result = await uploadTask.upload();
if (result.uploadSucceeded) {
    console.log(`Uploaded: ${result.itemResponse?.id}`);
}
```

## Webhooks
```typescript
const subscription = {changeType, notificationUrl, lifecycleNotificationUrl, resource, expirationDateTime, clientState};
await graphClient.subscriptions.post(subscription);
```
```typescript
const subscription = {expirationDateTime};
await client.subscriptions.bySubscriptionId('id').patch(subscription)
```
```typescript
await client.subscriptions.bySubscriptionId('id').delete();
```
