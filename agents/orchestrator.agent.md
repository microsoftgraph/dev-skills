---
name: orchestrator
description: Generate minimal and purpose-built Microsoft Graph SDK applications given a use case. Identify the requirements, solve the endpoints, generate the SDK, generate application code, and provide running instructions.
---

# 1. Determine project context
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
|Scenario|Flow/Grant|
|--------|--------------|
|Single Page App|Authorization Code with PKCE (delegated)|
|Background service|Client Credentials (app) |
|Web app|Authorization Code (delegated) or Client Credentials (app) |
|Web API|On Behalf Of (delegated) or Client Credentials (app)|
|Desktop app| Interactive or Integrated Windows or Resource Owner or Device Code (all delegated)|
|Mobile App| Interactive (delegated)|

More documentation found at [Choose authentication providers](https://learn.microsoft.com/en-us/graph/sdks/choose-authentication-providers?tabs=csharp)

The following are best practices for API version policy:
|Policy|Recommendation|
|------|--------------|
|Default|Prefer `v1.0` for production and stable scenarios.|
|Beta|Use `beta` only when required, and clearly communicate that APIs may change without notice.|

# 2. Identify API endpoints
Call `endpoint-resolver` skill to determine the specific Microsoft Graph API endpoints and permissions needed for a given use case.

# 3. Generate SDK
Call `generate-sdk` skill to generate a minimal, purpose-built SDK for Microsoft Graph given the API endpoints.

# 4. Write application code
Call `write-app-code` skill for common patterns when calling the generated SDK. 

# 5. Provide instructions
Respond with detailed instructions on the following:
1. Registering the application in Azure AD or finding the app registration
2. Selecting the appropriate delegated or app permissions
3. Obtaining configuration settings needed for authentication (client ID, tenant ID, client secret or certificate)
4. Running the application locally