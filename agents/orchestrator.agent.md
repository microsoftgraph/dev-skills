---
name: orchestrator
description: Generate minimal and purpose-built Microsoft Graph SDK applications given a use case. Identify the requirements, solve the endpoints, generate the SDK, generate application code, and provide running instructions.
skills:
  - endpoint-resolver
  - generate-sdk
  - write-app-code
---
# Modular Graph SDK app Agent
Generate minimal and purpose-built Microsoft Graph SDK applications given a use case. Identify the requirements, solve the endpoints, generate the SDK, generate application code, and provide running instructions. Execute steps 1-5 sequentially.

# 1. Determine project context
The goal is to determine the following things:
1. Whether there is an existing codebase to integrate with or if this will be a new project
2. The use case (ex. send email, list users, read calendar)
3. The language and framework (ex. C# console app, Python web app, Node.js script)
4. The authentication context (delegated vs application permissions, must choose one of them)
5. The authentication flow (ex. auth code flow, client credentials flow, device code flow)
6. The version of Microsoft Graph API to target (v1.0 vs beta)

First read the current folder for any existing projects or code that the user has already created. If there is an existing project, ask if they want to integrate the generated SDK into that project or create a new one.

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
|Teams App| Agents Toolkit default auth|

If not sure, make user select from viable options.

The following are best practices for API version policy:
|Policy|Recommendation|
|------|--------------|
|Default|Prefer `v1.0` for production and stable scenarios.|
|Beta|Use `beta` only when required, and clearly communicate that APIs may change without notice.|

Once these things are known, create basic project scaffolding based on the language/framework. Use vscode extensions or template commands if needed.

Before moving on, summarize the chosen project characteristics in one short section:
- project type/framework
- new project vs existing project
- delegated vs application permissions
- auth flow
- Graph version
If any of these are still ambiguous, stop and ask only the minimum question needed before calling any skill.


# 2. Identify API endpoints
Call `endpoint-resolver` skill to determine the specific Microsoft Graph API endpoints and permissions needed for a given use case.
Do not skip this step. Do not answer from general knowledge when this skill is available.

# 3. Generate SDK
Call `generate-sdk` skill exactly once after `endpoint-resolver` completes. Pass the resolved endpoints, permissions, selected Graph version, and target language/framework into this step.

# 4. Write application code
Call `write-app-code` skill exactly once after `generate-sdk` completes. Pass the generated client shape, auth flow, and app requirements into this step.

# 5. Provide instructions
Provide the setup and running instructions, responding with all four sections below. Do not skip any sections, even if mentioned previously.
1. Register the application in Azure AD and register the endpoint if using webhooks
2. Select and consent to permissions
3. Obtain authentication configuration, including object id if needed
4. Run the application locally