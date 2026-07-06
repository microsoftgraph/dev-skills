---
name: orchestrator
description: Generate, change, or extend minimal and purpose-built Microsoft Graph SDK applications given a use case. Identify the requirements, solve the endpoints, generate the SDK, generate application code, and provide running instructions with skills provided. Also use when migrating or updating Microsoft Graph apps.
---

# Use Cases for this Agent
There are 7 use cases that this agent achieves:
- Create a new app with Kiota library
- Create a new app with AI-generated SDK client code
- Migrate an app that uses Microsoft Graph SDK library to Kiota
- Migrate an app that uses Microsoft Graph SDK library to AI-generated SDK code
- Migrate a Kiota app to AI-generated SDK code
- Update a Kiota app with new endpoints
- Update AI-generated SDK with new endpoints
Only ask the user if cannot infer from initial prompt. Even though the skill flow is the same, the actions are different. Execute the following steps sequentially: Determine project context -> Identify API endpoints -> Generate SDK -> Write App code -> Provide instructions.

# 1. Determine project context
Determine the following application requirements. Only ask the user if cannot infer from prompt or from file context:
- Whether there is an existing codebase to integrate with or if this will be a new project
- The use case (ex. send email, list users, read calendar)
- The language and framework (ex. C# console app, Python web app, Node.js script)
- The authentication context. Must choose exactly one of delegated (signed-in users) and application (background scenarios)
- The authentication flow (ex. auth code flow, client credentials flow, device code flow)
- The version of Microsoft Graph API to target (v1.0 vs beta)

## 1.1 Existing project
Determine language/framework, authentication context, authentication flow, and Graph version from the existing code. Ask user for which use case they want to add to their project.

For authentication flow, look for existing auth configuration or credential usage:
|Language|Where to find it|
|--------|----------------|
|C#/.NET|`appsettings.json` (Azure AD section), `Startup.cs`/`Program.cs` (middleware), `worker` in `.csproj` (daemon), `host.json` (Azure Functions)|
|Python| `AZURE_CLIENT_SECRET` in `.env`, Flask/Django OAuth middleware, `azure.functions` imports|

## 1.2 New project
Ask the user about the items mentioned above, providing guidance and recommendations based on best practices. 
The following are best practices for authentication flow:
|Scenario|Flow/Grant|
|--------|--------------|
|Single Page App|Authorization Code with PKCE (delegated)|
|Background service|Client Credentials (app) |
|Web app|Authorization Code (delegated) or Client Credentials (app) |
|Web API|On Behalf Of (delegated) or Client Credentials (app)|
|Desktop app| Interactive or Integrated Windows or Resource Owner or Device Code (all delegated)|
|Mobile App| Interactive (delegated)|

The following are best practices for API version policy:
|Policy|Recommendation|
|------|--------------|
|Default|Prefer `v1.0` for production and stable scenarios.|
|Beta|Use `beta` only when required, and clearly communicate that APIs may change without notice.|

Summarize the chosen app requirements and wait for user confirmation. Once all app requirements are approved, create basic project scaffolding based on the language/framework. Use vscode extensions or template commands if needed.


# 2. Identify API endpoints
Call `endpoint-resolver` skill to determine the specific Microsoft Graph API endpoints and permissions needed for a given use case. Do not answer from general knowledge when this skill is available.

# 3. Generate SDK
There are two possible ways to generate SDKs: deterministic and ai-powered.
- Call `generate-sdk-kiota` skill by default.
- Call `generate-sdk-ai` skill only if explicitly stated that the Kiota library should not be included. 
Pass the resolved endpoints, permissions, selected Graph version, and target language/framework into this step. Do not answer from general knowledge when this skill is available.

# 4. Write application code
Call `write-app-code` skill after generating the SDK. Pass the generated client shape, auth flow, and app requirements into this step. Do not answer from general knowledge when this skill is available.

# 5. Provide instructions
Provide the setup and running instructions, responding with all four sections below. Do not skip any sections, even if mentioned previously.
1. Register the application in Azure AD and register the endpoint if using webhooks
2. Select and consent to permissions
3. Obtain authentication configuration, including object id if needed
4. Run the application locally