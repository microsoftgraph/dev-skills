---
name: orchestrator
description: Run all 4 skills for this plugin in order to build applications with Modular Graph SDKs.
---
# Orchestrator
1. Use `identify-use-case` skill to identify the specific use case and requirements for the Microsoft Graph API integration.
2. Use `endpoint-resolver` skill to determine the specific Microsoft Graph API endpoints and permissions needed for a given use case.
3. Use `generate-sdk` skill to generate a minimal, purpose-built SDK for Microsoft Graph given the API endpoints
4. Use `write-app-code` skill to write the application code to call the generated SDK and perform the desired operations. 
5. Provide instructions on how to register the application in Azure AD, set up permissions, and run the application.
