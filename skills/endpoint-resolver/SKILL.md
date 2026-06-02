---
name: endpoint-resolver
description: Determine the specific Microsoft Graph API endpoints and permissions needed for a given use case.
---

# 2. Determine API paths and permissions
Based on the use case and authentication context, determine the specific Microsoft Graph API endpoints that need to be called and the minimum permissions required to call those endpoints. Use the permissions matrix as a reference to find the least-privilege permissions for the user's scenario.

## Permissions Matrix — Scenario to Minimum Permissions

1. Find the developer's scenario in the table below
2. Use the **delegated** permission if a user is signed in
3. Only use the **application** permission for background/daemon scenarios
4. Permissions marked with 🔒 require **admin consent**
5. Always prefer the least-privilege option

## User & Profile
Refer to the table below for common scenarios. For more details, visit the [User and Profile Documentation](https://learn.microsoft.com/en-us/graph/api/resources/user?view=graph-rest-1.0).

| Scenario | Endpoint | Min Delegated | Min Application |
|----------|----------|-----------------|----------------|
| Read my profile | `/me` | `User.Read` | N/A |
| Read any user's profile | `/users/{id\|userPrincipalName}` | `User.ReadBasic.All` | `User.Read.All` 🔒 |
| Update any user's profile | `/users/{id\|userPrincipalName}` | `User.ReadWrite` | `User.ManageIdentities.All` 🔒 |
| Get my photo | `/me/photo/$value` | `User.Read` | N/A |
| List all users | `/users` | `User.ReadBasic.All` | `User.Read.All` 🔒 |

## Mail

| Scenario | Endpoint | Min Delegated | Min Application |
|----------|----------|-----------------|----------------|
| Read user's mail | `/me/messages` | `Mail.Read` | `Mail.Read` 🔒 |
| Send mail as user | `/me/sendMail` | `Mail.Send` | `Mail.Send` 🔒 |
| Read/write mail | `/me/messages` | `Mail.ReadWrite` | `Mail.ReadWrite` 🔒 |
| Read shared mailbox | `/me/mailFolders/inbox/messages` | `Mail.Read.Shared` | `Mail.Read` 🔒 |

## Calendar

| Scenario | Endpoint | Min Delegated | Min Application |
|----------|----------|-----------------|----------------|
| Read user's calendar | `/me/calendar` | `Calendars.Read` | `Calendars.Read` 🔒 |
| Create/update events | `/me/events` | `Calendars.ReadWrite` | `Calendars.ReadWrite` 🔒 |
| Read free/busy info | `/me/calendar/getSchedule` | `Calendars.Read` | `Calendars.Read` 🔒 |
| Read shared calendars | `/me/calendar/calendarView` | `Calendars.Read.Shared` | `Calendars.Read` 🔒 |

## Files (OneDrive / SharePoint)
[Files documentation](https://learn.microsoft.com/en-us/graph/api/resources/drive?view=graph-rest-1.0)
| Scenario | Endpoint | Min Delegated | Min Application |
|----------|----------|-----------------|----------------|
| Read user's files | `/me/drive/root/children` | `Files.Read` | `Files.Read.All` 🔒 |
| Read/write user's files | `/me/drive` | `Files.ReadWrite` | `Files.ReadWrite.All` 🔒 |
| Read all site files | `/sites` | `Files.Read.All` | `Files.Read.All` 🔒 |
| Read SharePoint sites | `/sites` | `Sites.Read.All` 🔒 | `Sites.Read.All` 🔒 |
| Read/write SharePoint | `/sites` | `Sites.ReadWrite.All` 🔒 | `Sites.ReadWrite.All` 🔒 |
| **Site-specific access (RSC)** | `/sites/{site-id}` | `Sites.Selected` | `Sites.Selected` | Per-site consent |

**Prefer RSC (`Sites.Selected`)** over tenant-wide `Sites.Read.All` when accessing specific sites.

## Teams

| Scenario | Endpoint | Min Delegated | Min Application |
|----------|----------|-----------------|----------------|
| List joined teams | `/me/joinedTeams` | `Team.ReadBasic.All` | `Team.ReadBasic.All` 🔒 |
| Read team info | `/teams/{team-id}` | `Team.ReadBasic.All` | `Team.ReadBasic.All` 🔒 |
| Read channel messages | `/teams/{team-id}/channels/{channel-id}/messages` | `ChannelMessage.Read.All` 🔒 | `ChannelMessage.Read.All` 🔒 |
| Send channel message | `/teams/{team-id}/channels/{channel-id}/messages` | `ChannelMessage.Send` | N/A (delegated only) |
| Read chat messages | `/chats/{chat-id}/messages` | `Chat.Read` | `Chat.Read.All` 🔒 |
| **Team-specific access (RSC)** | `/teams/{team-id}` | Per-team RSC | Per-team RSC | Team owner consent |

**Prefer RSC** for Teams integrations when possible — team owners can consent without admin involvement.

## Groups

| Scenario | Min Delegated | Min Application | Admin Consent? |
|----------|--------------|-----------------|----------------|
| Read group info | `Group.Read.All` 🔒 | `Group.Read.All` 🔒 | Yes |
| Read/write groups | `Group.ReadWrite.All` 🔒 | `Group.ReadWrite.All` 🔒 | Yes |
| Read group members | `GroupMember.Read.All` 🔒 | `GroupMember.Read.All` 🔒 | Yes |

## Planner

| Scenario | Min Delegated | Min Application | Admin Consent? |
|----------|--------------|-----------------|----------------|
| Read user's tasks | `Tasks.Read` | `Tasks.Read.All` 🔒 | App: Yes |
| Create/update tasks | `Tasks.ReadWrite` | `Tasks.ReadWrite.All` 🔒 | App: Yes |

## Change Tracking

| Scenario | Min Delegated | Min Application | Admin Consent? |
|----------|--------------|-----------------|----------------|
| Subscribe to change notifications | Same as the resource being watched | Same as the resource | Depends on resource |
| Delta queries | Same as the resource being queried | Same as the resource | Depends on resource |

## General Guidance

1. **Always start with the narrowest scope** — you can widen later with incremental consent
2. **Avoid `Directory.Read.All` and `Directory.ReadWrite.All`** — these are very broad
3. **Application permissions grant tenant-wide access** — this is a big deal. Minimize them.
4. **Use RSC for Teams and SharePoint** whenever the scenario supports it
5. **Document WHY each permission is needed** — this helps admin consent decisions
6. **Review permissions quarterly** — remove any that are no longer used