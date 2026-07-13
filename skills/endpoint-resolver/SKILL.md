---
name: endpoint-resolver
description: Determine the exact Microsoft Graph endpoints and least-privileged permissions needed for a given use case and authentication context.
---

# Determine API paths and permissions
Based on the use case and authentication context, determine the exact Microsoft Graph endpoints and least-privileged permissions required.

- Avoid broad directory-wide permissions unless no narrower option exists.
- Document why each permission is required.
- For beta APIs, switch docs from v1.0 to beta and re-check both endpoint shape and permissions.
- Forbidden endpoint: $batch.

## Decision flow
1. Identify resource and operation: read, create, update, delete, or action.
2. Find the exact method page in Microsoft Graph docs.
3. Copy endpoint from HTTP request section.
4. Select the least-privileged permission from Permissions section.
5. Confirm admin consent requirement in permissions reference.
6. Check for narrower alternatives and remove over-scoped permissions.

## Hard validation rules
- Never invent permission names. If a permission string is not present in Microsoft Graph docs or permissions reference, do not use it.
- Keep delegated and application permission naming exact.
- Determine admin consent from permissions reference `AdminConsentRequired`; do not infer from naming patterns.
- If an auth mode is unsupported for an operation, set both Permission and Admin Consent to `N/A`.
- Prefer the least-privileged permission listed on the method page; avoid broader alternatives unless strictly required.
- Copy endpoint shape from the HTTP request section exactly, but treat equivalent documented route variants as acceptable.

## Common failure patterns
- Over-scoped permission selection instead of the least-privileged option.
- Admin consent value inferred from naming instead of `AdminConsentRequired`.
- Choosing a non-canonical endpoint variant without verifying method documentation.
- Treating path placeholder names as semantic differences when path structure is equivalent.

## Output safety checks
- Never substitute a "closest" permission when an auth mode is unsupported; output `N/A`.
- When multiple permissions look similar, match the exact permission family and token from docs (no prefix/suffix substitutions).
- Re-check least privilege at operation level; do not reuse broader CRUD permissions for specialized actions.
- Validate admin consent per selected permission every time, including delegated flows.

## Required output contract
Return a single table with these columns, use N/A for unsupported auth modes:

| Scenario | Endpoint | Method | Permission | Admin Consent | Notes |
|----------|----------|--------|---------------|-----------------|---------------|

## High-value examples to accelerate lookup
These are starting points only. Always verify on the method page.

### Users and profile

| Scenario | Auth context | Endpoint | Method | Permission | Admin Consent | Notes |
|----------|--------------|--------|---------------|-----------------|---------------|------------|
| Read signed-in user profile | Delegated | `/me` | GET | `User.Read` | no | N/A |
| Get signed-in user's manager | Delegated | `/me/manager` | GET | `User.Read.All` | no | N/A |
| Get signed-in user's profile photo | Delegated | `/me/photo/$value` | GET | `User.Read` | no | `User.Read` sufficient for `/me` endpoint |
| List users | Application | `/users` | GET | `User.Read.All` | yes | N/A |
| Update user basic profile | Application | `/users/{id}` | PATCH | `User.ManageIdentities.All` | yes | N/A |

Notes:
- `/me` endpoints are only supported for delegated auth. For application auth, use `/users/{id}` endpoints.

Docs: [Users](https://learn.microsoft.com/en-us/graph/api/resources/user?view=graph-rest-1.0)

### Mail
| Scenario | Auth context | Endpoint | Method | Permission | Admin Consent | Notes |
|----------|--------------|--------|---------------|-----------------|---------------|------------|
| Read signed-in user messages | Delegated | `/me/messages` | GET | `Mail.ReadBasic` | no | N/A |
| Send mail as signed-in user | Delegated | `/me/sendMail` | POST | `Mail.Send` | no | N/A |
| Read any user messages | Application | `/users/{id}/messages` | GET | `Mail.ReadBasic.All` | yes | N/A |

Docs: [Mail overview](https://learn.microsoft.com/en-us/graph/api/resources/mail-api-overview?view=graph-rest-1.0)

### Calendar
| Scenario | Auth context | Endpoint | Method | Permission | Admin Consent | Notes |
|----------|--------------|--------|---------------|-----------------|---------------|------------|
| List signed-in user events | Delegated | `/me/events` | GET | `Calendars.ReadBasic` | no | N/A |
| Create event in user calendar | Application | `/users/{id}/events` | POST | `Calendars.ReadWrite` | yes | N/A |

Docs: [Calendar overview](https://learn.microsoft.com/en-us/graph/api/resources/calendar-overview?view=graph-rest-1.0)

### Files and sites
| Scenario | Auth context | Endpoint | Method | Permission | Admin Consent | Notes |
|----------|--------------|--------|---------------|-----------------|---------------|------------|
| List OneDrive root children | Delegated | `/me/drive/root/children` | GET | `Files.Read` | no | N/A |
| Read tenant root site | Application | `/sites/root` | GET | `Sites.Read.All` | yes | N/A |

Docs: [OneDrive](https://learn.microsoft.com/en-us/graph/api/resources/onedrive?view=graph-rest-1.0), [SharePoint sites](https://learn.microsoft.com/en-us/graph/api/resources/sharepoint?view=graph-rest-1.0)

### Teams
| Scenario | Auth context | Endpoint | Method | Permission | Admin Consent | Notes |
|----------|--------------|--------|---------------|-----------------|---------------|------------|
| List joined teams | Delegated | `/me/joinedTeams` | GET | `Team.ReadBasic.All` | no | N/A |
| Read channel messages | Delegated | `/teams/{team-id}/channels/{channel-id}/messages` | GET | `ChannelMessage.Read.All` | yes | `ChannelMessage.Read.Group` is RSC for application context |

Notes:
- If not in Teams app context, evaluate tenant-wide permissions ending with All.

Docs: [Teams overview](https://learn.microsoft.com/en-us/graph/api/resources/teams-api-overview?view=graph-rest-1.0), [Teams RSC](https://learn.microsoft.com/en-us/microsoftteams/platform/graph-api/rsc/resource-specific-consent)

## Additional references
- [Permissions reference](https://learn.microsoft.com/en-us/graph/permissions-reference?view=graph-rest-1.0)
- [Change notifications](https://learn.microsoft.com/en-us/graph/api/resources/change-notifications-api-overview?view=graph-rest-1.0)
- [Planner](https://learn.microsoft.com/en-us/graph/api/resources/planner-overview?view=graph-rest-1.0)
- [Security](https://learn.microsoft.com/en-us/graph/api/resources/security-api-overview?view=graph-rest-1.0)
