---
name: write-app-code
description: Write the application code to call the generated SDK and perform the desired operations. Provide instructions on how to register the application in Azure AD, set up permissions, and run the application.
---

# 4. Write application code
Write the application code to call the generated SDK and perform the desired operations.

## Packages
**Authentication**
 | Language | Package | Purpose |
|----------|---------|---------|
| C# | `Microsoft.Identity.Client` (MSAL.NET) | Interactive, confidential client, device code flows |
| C# | `Azure.Identity` | Managed identity, DefaultAzureCredential, cloud-native flows |

**Kiota runtime**
(this seems to come from kiota info command)
| Language | Packages |
|----------|----------|
| C# | `Microsoft.Kiota.Abstractions`, `Microsoft.Kiota.Http.HttpClientLibrary`, `Microsoft.Kiota.Serialization.Json`, `Microsoft.Kiota.Authentication.Azure` |

**Graph Core Helpers (for batching, page iteration, large file upload)**
| Language | Package |
|----------|---------|
| C# | `Microsoft.Graph.Core` |

## Graph 

# 5. Give running instructions to user
Provide instructions on how to register the application in Azure AD (if it is a new project), set up the necessary permissions, and run the application with the generated SDK.