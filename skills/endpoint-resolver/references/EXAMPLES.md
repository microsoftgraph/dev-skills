## High-value examples
These are starting points only. Always verify on the method page.

### Users and profile

| Scenario | Auth context | Endpoint | Method | Permission | Admin Consent | Notes |
|----------|--------------|--------|---------------|-----------------|---------------|------------|
| Read signed-in user profile | Delegated | `/me` | GET | `User.Read` | no | N/A |
| Get signed-in user's manager | Delegated | `/me/manager` | GET | `User.Read.All` | no | N/A |
| Get signed-in user's profile photo | Delegated | `/me/photo/$value` | GET | `ProfilePhoto.Read.All` | yes | `User.Read` is also allowed but it is more general than `ProfilePhoto.Read.All` |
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

Note: Use `/me/events` for calendar operations without a date range, while `/me/calendarView` has to have a specific startDateTime/endDateTime window.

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
- [Change notifications](https://learn.microsoft.com/en-us/graph/api/resources/change-notifications-api-overview?view=graph-rest-1.0)
- [Planner](https://learn.microsoft.com/en-us/graph/api/resources/planner-overview?view=graph-rest-1.0)
- [Security](https://learn.microsoft.com/en-us/graph/api/resources/security-api-overview?view=graph-rest-1.0)