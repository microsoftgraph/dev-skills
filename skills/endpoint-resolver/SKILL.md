---
name: endpoint-resolver
description: Determine the specific Microsoft Graph API endpoints and permissions needed for a given use case.
---

# Determine API paths and permissions
Based on the use case and authentication context, determine the specific Microsoft Graph API endpoints that need to be called and the minimum permissions required to call those endpoints. 
- Use the delegated permission if a user is signed in. Only use the application permission for background/daemon scenarios as they grant tentant-wide access.
- Permissions marked with 🔒 require admin consent.
- Avoid `Directory.Read.All` and `Directory.ReadWrite.All` — these are very broad.
- Document why each permission is needed — this helps admin consent decisions.
- For beta endpoints, change the documentation URL from 1.0 to beta and check for any differences in permissions or endpoint structure.
- The following are forbidden endpoints as they are not contained in the schema and have helper SDK classes: `$batch`

## Steps to follow
1. Check if the use case is listed in the tables below. If not, proceed.
2. Visit the documentation sites listed for each section and browse to the relevant method page.
3. Obtain the endpoint from the `HTTP request` section and the least privileged permissions from the `Permissions` section on the method page.
4. If not sure if the permissions require admin consent, consult the [Permissions Reference](https://learn.microsoft.com/en-us/graph/permissions-reference?view=graph-rest-1.0) and refer to the `AdminConsentRequired` field.
5. Construct the table with scenario, endpoint, min delegated, and min application, including admin consent and Resource-Specific consent (RSC) if needed.
6. Double check that there is no lower-privilege permission that fulfills the task.

## User & Profile
Access users through Microsoft Graph in two ways:
- Signed-in users can use `/me` to access their own profile, which does not work with application permissions. `User.Read` and `User.ReadWrite` permissions suffice for the `/me` endpoint, except for the password field. 
- To access other users, use `/users/{id | userPrincipalName}`.

| Scenario | Endpoint | Min Delegated | Min Application |
|----------|----------|-----------------|----------------|
| Get signed-in user's manager | `/me/manager` | `User.Read` | N/A |
| List users in the organization | `/users` | `User.ReadBasic.All` | `User.Read.All` 🔒 |
| Update a user's profile | `/users/{id}` | `User.ReadWrite.All` 🔒 | `User.ManageIdentities.All` 🔒 |
| Get a user's profile photo | `/users/{id}/photo/$value` | `ProfilePhoto.Read.All` 🔒 | `ProfilePhoto.Read.All` 🔒 |

Further documentation found at [User Resource type](https://learn.microsoft.com/en-us/graph/api/resources/user?view=graph-rest-1.0)

## Mail
Mail API requests are performed on behalf of a user, that is, `/users/{id}` or `/me`.
| Scenario | Endpoint | Min Delegated | Min Application |
|----------|----------|-----------------|----------------|
| Read signed-in user's mail | `/me/messages` | `Mail.ReadBasic` | N/A |
| Send mail as signed-in user | `/me/sendMail` | `Mail.Send` | N/A |
| Write a new draft message for signed-in user | `/me/messages` | `Mail.ReadWrite` | N/A |
| List mail folders of signed-in user | `/me/mailFolders` | `Mail.ReadBasic` | N/A |
| Read any user's mail | `/users/{id}/messages` | N/A | `Mail.ReadBasic.All` 🔒 | 

Further documentation found at [Outlook mail rest API](https://learn.microsoft.com/en-us/graph/api/resources/mail-api-overview?view=graph-rest-1.0)

## Calendar
| Scenario | Endpoint | Min Delegated | Min Application |
|----------|----------|-----------------|----------------|
| View my calendar events | `/me/calendar` | `Calendars.ReadBasic` | N/A |
| Read my free/busy info | `/me/calendar/getSchedule` | `Calendars.ReadBasic` | N/A |
| Create an event on someone else's calendar | `/users/{id}/events` | `Calendars.ReadWrite` | `Calendars.ReadWrite`🔒 |

Further documentation found at [Calendars and Events](https://learn.microsoft.com/en-us/graph/api/resources/calendar-overview?view=graph-rest-1.0)

## Files (OneDrive / SharePoint)
| Scenario | Endpoint | Min Delegated | Min Application |
|----------|----------|-----------------|----------------|
| Read the contents of root folder from my OneDrive | `/me/drive/root/children` | `Files.Read` | N/A |
| Get Tenant's root SharePoint  | `/sites/root` | `Sites.Read.All` | `Sites.Read.All` 🔒 |
| Access a subset of site collections with Site-specific access | `/sites/{site-id}/permissions` | `Sites.Selected` `Sites.FullControl.All` 🔒 (RSC) | `Sites.Selected` `Sites.FullControl.All` 🔒 (RSC) |

Further documentation found at [Working with Files](https://learn.microsoft.com/en-us/graph/api/resources/onedrive?view=graph-rest-1.0),  [Working with Shrepoint Sites](https://learn.microsoft.com/en-us/graph/api/resources/sharepoint?view=graph-rest-1.0), and [RSC for Sharepoint](https://learn.microsoft.com/en-us/sharepoint/dev/sp-add-ins-modernize/understanding-rsc-for-msgraph-and-sharepoint-online) 

## Microsoft Teams
| Scenario | Endpoint | Min Delegated | Min Application |
|----------|----------|-----------------|----------------|
| List my joined teams | `/me/joinedTeams` | `Team.ReadBasic.All` | N/A |
| Read team info | `/teams/{team-id}` | `Team.ReadBasic.All` | `TeamSettings.Read.Group` (RSC) |
| Read channel messages | `/teams/{team-id}/channels/{channel-id}/messages` | `ChannelMessage.Read.All` 🔒 | `ChannelMessage.Read.Group` (RSC) |
| Read my messages of a teams chat | `/me/chats/{chat-id}/messages` | `Chat.Read` | N/A |

Can only use Teams RSC for Teams applications on teams, channels, chats, and meetings with application permissions. Teams RSC permissions always end with `Group` and `Chat`.
For non Teams app, use tenant-wide access with `All`. Further documentation found at [Microsoft Graph Teams API](https://learn.microsoft.com/en-us/graph/api/resources/teams-api-overview?view=graph-rest-1.0), and [RSC for teams](https://learn.microsoft.com/en-us/microsoftteams/platform/graph-api/rsc/resource-specific-consent)

## Groups

| Scenario | Endpoint | Min Delegated | Min Application |
|----------|--------------|-----------------|----------------|
| Read group info | `/groups/{id}` | `Group-NestingSupport.ReadWrite.All` 🔒 | `Group-NestingSupport.ReadWrite.All` 🔒 |
| List group members | `/groups/{id}/members` | `GroupMember.Read.All` 🔒 | `GroupMember.Read.All` 🔒 |

Further documentation found at [Manage Groups](https://learn.microsoft.com/en-us/graph/api/resources/groups-overview?view=graph-rest-1.0&tabs=http)

## To-do tasks

| Scenario | Endpoint | Min Delegated | Min Application |
|----------|--------------|-----------------|----------------|
| Read my todo tasks | `/me/todo/lists/{todoTaskListId}/tasks` | `Tasks.Read` | N/A |

Further documentation found at [To Do API](https://learn.microsoft.com/en-us/graph/api/resources/todo-overview?view=graph-rest-1.0)

## More documentation
- [Change notifications](https://learn.microsoft.com/en-us/graph/api/resources/change-notifications-api-overview?view=graph-rest-1.0)
- [Customer booking](https://learn.microsoft.com/en-us/graph/api/resources/booking-api-overview?view=graph-rest-1.0)
- [Education](https://learn.microsoft.com/en-us/graph/api/resources/education-overview?view=graph-rest-1.0)
- [Employee Engagement](https://learn.microsoft.com/en-us/graph/api/resources/engagement-api-overview?view=graph-rest-1.0)
- [Identity and Network Access](https://learn.microsoft.com/en-us/graph/api/resources/identity-network-access-overview?view=graph-rest-1.0&preserve-view=true)
- [OneNote](https://learn.microsoft.com/en-us/graph/api/resources/onenote-api-overview?view=graph-rest-1.0)
- [Partner Billing Reports](https://learn.microsoft.com/en-us/graph/api/resources/partners-billing-api-overview?view=graph-rest-1.0)
- [Security](https://learn.microsoft.com/en-us/graph/api/resources/security-api-overview?view=graph-rest-1.0)
- [Planner](https://learn.microsoft.com/en-us/graph/api/resources/planner-overview?view=graph-rest-1.0)
- [Workbooks and Charts](https://learn.microsoft.com/en-us/graph/api/resources/excel?view=graph-rest-1.0)
