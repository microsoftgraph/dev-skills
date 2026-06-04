---
name: endpoint-resolver-tester
description: Test suite for the endpoint-resolver skill
---
# Test `endpoint-resolver`
For each of the following scenarios, use the skill `endpoint-resolver` to determine the relevant endpoints and their permissions. Compare to the actual ones, and do a report in the end of which tests failed and the percentage of successful tests.

| Scenario | Expected endpoints | Expected Min Delegated | Expected Min Application |
|-----------|------------|-----------|-----------|
| Get my own profile picture and my manager | `/me/photo/$value` `/me/manager` | `User.Read` | N/A |
| Change my password | `/me/changePassword` | `User-PasswordProfile.ReadWrite.All` 🔒 | N/A |
| Get created, updated, or deleted users with delta queries | `/users/delta` | `User.Read.All` 🔒 | `User.Read.All` 🔒 |
| A specific user has lost their device, need to reset refresh tokens | `/users/{id}/revokeSignInSessions` | `User.RevokeSessions.All` 🔒 | `User.RevokeSessions.All` 🔒|
| Read the email of a specific person in the organization | `/users/{id}/messages` | N/A | `Mail.ReadBasic.All` 🔒 | 
| Forward a mail message that I got | `/me/messages/{id}/forward` | `Mail.Send` | N/A |
| Write a draft message, update it, and send it for me  | `/me/messages` `/me/messages/{id}` `/me/messages/{id}/send`| `Mail.ReadWrite` `Mail.Send` | N/A |
| Read my calendar | `/me/calendar` | `Calendars.ReadBasic` | N/A |
| Create a new calendar for me | `/me/calendars` | `Calendars.ReadWrite` | N/A |
| Create a new event for a specific user | `/users/{id}/events`| `Calendars.ReadWrite` | `Calendars.ReadWrite` 🔒 |
| Access a DriveItem in my OneDrive | `/me/drive/items/{item-id}` | `Files.Read` | N/A |
| Enumerate subsites under a SharePoint site | `/sites/{site-id}/sites` | `Sites.Read.All` | `Sites.Read.All` 🔒 |
| Get newly created, updated, or deleted SharePoint sites with delta queries | `/sites/delta` | N/A | `Sites.Read.All` 🔒 |
| Create a new teams channel in a team  | `/teams/{team-id}/channels` | `Channel.Create` | `Channel.Create.Group` (RSC) |
| Read the messages on a teams chat of a specific user | `/users/{user-id}/chats/{chat-id}/messages` | `Chat.Read` | `ChatMessage.Read.Chat` 🔒 |
|List all app installations within a teams chat| `/chats/{chat-id}/installedApps` | `TeamsAppInstallation.ReadForChat` | `TeamsAppInstallation.ReadForChat.All` 🔒 |
|Update the properties of a group object| `/groups/{id}` | `Group-NestingSupport.ReadWrite.All` 🔒 | `Group-NestingSupport.ReadWrite.All` 🔒 |
|Delete a group| `/groups/{id}` | `Group.ReadWrite.All` 🔒 | `Group.ReadWrite.All` 🔒 |
|Delete my todo item| `/me/todo/lists/{todoTaskListId}/tasks/{taskId}` | `Tasks.ReadWrite` | N/A |
| Create a checklist item list in my profile | `/me/todo/lists/{todoTaskListId}/tasks/{todoTaskId}/checklistItems` | `Tasks.ReadWrite` | N/A |
