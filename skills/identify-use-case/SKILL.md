---
name: identify-use-case
description: Identify the specific use case and requirements for the Microsoft Graph API integration. This step is crucial for generating a minimal and purpose-built SDK that only includes what is necessary for the use case.
---

# Determine project context
The goal is to determine the following things:
1. Whether there is an existing codebase to integrate with or if this will be a new project
2. The use case (ex. send email, list users, read calendar)
3. The language and framework (ex. C# console app, Python web app, Node.js script)
4. The authentication context (delegated vs application permissions)
5. The authentication flow (ex. auth code flow, client credentials flow, device code flow)
6. The version of Microsoft Graph API to target (v1.0 vs beta)

First read the current folder for any existing projects or code that the user has already created. If there is an existing project, ask if they want to integrate the generated SDK into that project or create a new one.

## Existing project
Determine language/framework, authentication context, authentication flow, and Graph version from the existing code. Ask user for which use case they want to add to their project.

For authentication flow, look for existing auth configuration or credential usage:
|Language|Where to find it|
|--------|----------------|
|C#/.NET|`appsettings.json` (Azure AD section), `Startup.cs`/`Program.cs` (middleware), `worker` in `.csproj` (daemon), `host.json` (Azure Functions)|
|Python| `AZURE_CLIENT_SECRET` in `.env`, Flask/Django OAuth middleware, `azure.functions` imports|

## New project
Ask the user about the items mentioned above, providing guidance and recommendations based on best practices.  Create basic project scaffolding based on the language/framework they choose.

The following are best practices for authentication flow:
|Phrasing|Recommendation|
|--------|--------------|
|Background service|`ClientSecretCredential` or `ClientCertificateCredential`|
|Web app|`AuthorizationCodeCredential`|
|CLI/IoT tool|`DeviceCodeCredential`|
|Interactive/browser|`InteractiveBrowserCredential`|
|Azure function|`ManagedIdentityCredential`|
|On-behalf-of middle tier|`OnBehalfOfCredential`|
|Script|`ClientSecretCredential` or `DeviceCodeCredential`|

More documentation found at [Choose authentication providers](https://learn.microsoft.com/en-us/graph/sdks/choose-authentication-providers?tabs=csharp)

The following are best practices for API version policy:
|Policy|Recommendation|
|------|--------------|
|Default|Prefer `v1.0` for production and stable scenarios.|
|Beta|Use `beta` only when required, and clearly communicate that APIs may change without notice.|
## When done
Call the `endpoint-resolver` skill to continue.