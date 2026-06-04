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

## New project
Ask the user for all the items mentioned above. If the user is unsure about any of them, provide guidance and recommendations based on best practices. For example, if they are building a background service, recommend application permissions with client credentials flow. If they want to access user data while they are signed in, recommend delegated permissions with auth code flow. Create basic project scaffolding based on the language/framework they choose.

<!--
## When done
Call the `endpoint-resolver` skill to continue.
-->