---
name: write-app-code
description: Write the application code to call the generated SDK and perform the desired operations. Provide instructions on how to register the application in Azure AD, set up permissions, and run the application.
---

# Write application code
Write the application code to call the generated SDK and perform the desired operations. 
- Use language-specific best practices for structuring the code, handling authentication, and making API calls.
- Do not perform raw HTTP calls to the Microsoft Graph API; use the generated SDK for all interactions with Microsoft Graph.
- Make sure to use asynchronous code (`async`/`await`) correctly (ex: run your entire async work in a single `asyncio.run()` call for Python)

## Packages
**Authentication**
 | Language | Package | Purpose |
|----------|---------|---------|
| C# | `Microsoft.Identity.Client` (MSAL.NET) | Interactive, confidential client, device code flows |
| C# | `Azure.Identity` | Managed identity, DefaultAzureCredential, cloud-native flows |
| Python | `msal` | Core MSAL library for token acquisition |
| Python | `azure-identity` | Cloud-native flows, managed identity, DefaultAzureCredential |

**Kiota runtime**
(this seems to come from kiota info command)
| Language | Packages |
|----------|----------|
| C# | `Microsoft.Kiota.Abstractions`, `Microsoft.Kiota.Http.HttpClientLibrary`, `Microsoft.Kiota.Serialization.Json`, `Microsoft.Kiota.Authentication.Azure` |
| Python | `microsoft-kiota-abstractions`, `microsoft-kiota-http`, `microsoft-kiota-serialization-json`, `microsoft-kiota-authentication-azure` |

**Graph Core Helpers (for batching, page iteration, large file upload)**
| Language | Package |
|----------|---------|
| C# | `Microsoft.Graph.Core` |
| Python | `msgraph-core` |

## CRUD Operations and Query Parameters
|Operation|Pattern|
|---------|-------|
|GET full entity|`.GetAsync()`|
|GET count of matching resources|`.GetAsync(config => { config.QueryParameters.Count = true; })`|
|GET related resources|`.GetAsync(config => { config.QueryParameters.Expand = new String []{"relatedResource"}; })`|
|GET filtered results|`.GetAsync(config => { config.QueryParameters.Filter = "property eq 'value'"; })`|
|$format|Not supported by Microsoft Graph (responses are JSON). Use the `Accept` header only for endpoints that explicitly support alternate formats (for example, some reports).|
|GET ordered results|`.GetAsync(config => { config.QueryParameters.OrderBy = new String []{"property asc"}; })`|
|GET search results|`.GetAsync(config => { config.QueryParameters.Search = "\"searchTerm\""; config.QueryParameters.Count = true; config.Headers.Add("ConsistencyLevel", "eventual"); })`|
|GET selected properties|`.GetAsync(config => { config.QueryParameters.Select = new String []{"property1","property2"}; })`|
|GET top results|`.GetAsync(config => { config.QueryParameters.Top = 10; })`|
| POST (create) | `.PostAsync(entity)` |
| PATCH (update) | `.PatchAsync(entity)` |
| DELETE | `.DeleteAsync()` |
| Custom headers | `config.Headers.Add("Prefer", "...")` |
| Advanced queries for directory objects | `config.Headers.Add("ConsistencyLevel", "eventual")` + `$count=true` |

More documentation found at [Customize Microsoft Graph with query parameters](https://learn.microsoft.com/en-us/graph/query-parameters?tabs=csharp)

## Pagination
The `PageIterator` class handles enumerating the current page and requesting subsequent pages automatically. Alternatively, you can use the `@odata.nextLink` property to manually request subsequent pages.

Here are examples of scenarios:
|Scenario|Pattern|
|--------|-------|
| Server-side paging | `$top` query parameter |
| PageIterator | `PageIterator<T>.CreatePageIterator(client, response, callback)` |
| Stop/resume iteration | Return `false` from callback, call `ResumeAsync()` |
| nextLink | `client.Users.WithUrl(nextLink).GetAsync()` |

More documentation found at [Page through a collection using Microsoft Graph SDKs](https://learn.microsoft.com/en-us/graph/sdks/paging?tabs=csharp)

## Batching
The Microsoft Graph SDK provides three classes to work with batch requests and responses.
|Scenario|Pattern|
|--------|-------|
| Independent requests | `ToGetRequestInformation()` or `ToPostRequestInformation()` on object, `BatchRequestContentCollection(client).AddBatchRequestStepAsync(request)` |
| Dependent requests | `BatchRequestContentCollection(client).AddBatchRequestStep(request, dependency array)` |
| Response parsing | `BatchResponseContent.GetResponseByIdAsync<T>(id)` |

More documentation found at [Batch requests in Microsoft Graph SDKs](https://learn.microsoft.com/en-us/graph/sdks/batch-requests?tabs=csharp)

## Large file upload
Can use resumable file uploads to upload files in OneDrive and Outlook.
|Scenario|Pattern|
|--------|-------|
| Create upload session | `.CreateUploadSession.PostAsync(UploadSessionRequestBody)` |
|Chunked upload | `LargeFileUploadTask<T>` |
|Resume upload | `fileUploadTask.ResumeAsync(progress)` |

More documentation found at [Upload large files with Microsoft Graph SDKs](https://learn.microsoft.com/en-us/graph/sdks/large-file-upload?tabs=csharp)

## Change Tracking with Delta Queries
Track changes to resources without having to read the full target resource. The call pattern is the following:
1. Initial request: `client.Users.Delta().GetAsync()`
2. Store `@odata.deltaLink` from response, may need to page through results through `@odata.nextLink`
3. Request to check for changes with obtained deltaLink: `client.Users.WithUrl(deltaLink).GetAsync()`
4. Microsoft Graph returns response describing changes to the resource, and either a `@odata.nextLink` or a new `@odata.deltaLink`.

More documentation found at [Track changes with Microsoft Graph SDKs](https://learn.microsoft.com/en-us/graph/delta-query-overview)

## Change notifications through Webhooks
Receive alerts when changes occur, without having to poll for changes. This skill only delivers notifications through webhooks; let the user know that Azure Event Hubs or Azure Event Grids are not in scope. The call pattern is the following:
1. Have a publicly accessible, HTTPS-secured endpoint that is addressable via URL. If not present, provide instructions on how to set one up with Azure Functions or Azure App Service.
2. Create subscription with `client.Subscriptions.PostAsync(subscription)` with the URL of the endpoint and the resource to subscribe to. When running, make sure that Graph returns a validation token.
3. Use `client.Subscriptions.PatchAsync(request)` to renew subscription before expiration and `client.Subscriptions.DeleteAsync()` to delete subscription.
4. To process the change notifications, parse the request body sent by Graph to the endpoint, and handle the notifications accordingly. Validate the `clientState` property to ensure the notification is from Graph.
5. Use Rich notifications only if explicitly stated. Decrypt `encryptedContent` with certificate.

More documentation found at [Notifications through webhooks](https://learn.microsoft.com/en-us/graph/change-notifications-delivery-webhooks?tabs=csharp)

## Error handling and resilience
Here is a list of common error handling and resilience patterns:
|Scenario|Pattern|
|--------|-------|
| Throttling (429) and Service unavailable (503) | Use `RetryHandler` class in Core Library |
| OData error parsing | Catch `ODataError`, read `.Error.Code` and `.Message` properties |
| Auth token expired (401) | `AuthorizationHandler` class in Core Library handles this automatically |
| Conditional Access (403) | Read `insufficient_claims` error, handle claims challenge |

## Special Patterns
This is a list of special patterns.
|Scenario|Pattern|
|--------|-------|
| Calendar methods | Requires `startDateTime` and `endDateTime` as mandatory params, let user know about the range |
| File/content download | Returns binary stream, not JSON; requires different response handling |
| Teams messages | POST to channel/chat messages; requires specific permissions and delegation model; include `user@odata.bind` as AdditionalData |
| Reports | May return CSV instead of JSON; requires `Accept` header handling |
| Long-running operations | Returns `202 Accepted` + `Location` header; requires polling for completion |
| Excel workbook sessions | Requires session ID management for concurrent edits |
| Planner tasks | Uses ETags for optimistic concurrency; PATCH fails without `If-Match` header |
| OneNote pages | Content is HTML, not JSON; creation requires multipart form data |
| Teams meeting transcripts | Requires call records permissions; content is VTT format |
| Presence | Real-time data with subscription model; stale quickly without notifications |

# Give running instructions to user
Output detailed instructions on the following:
1. Registering the application in Azure AD or finding the app registration
2. Selecting the appropriate permissions
3. Obtaining configuration settings needed for authentication (client ID, tenant ID, client secret or certificate)
4. Running the application locally