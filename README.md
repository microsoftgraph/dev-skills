# Developer Skills for Microsoft Graph
[Copilot CLI](https://github.com/features/copilot/cli/) plugin that builds Microsoft Graph applications using minimal and purpose-built SDKs using [Kiota](https://aka.ms/kiota) or an AI-generated API client. The skills contained in the plugin will do the following: 
1. Identify the use case (`orchestrator`)
2. Determine the necessary API endpoints (`endpoint-resolver`) 
3. Generate a custom SDK (`generate-sdk-kiota`/`generate-sdk-ai`)
4. Write the application code to call the SDK (`write-app-code`)

## Languages Supported
|Language|Frameworks Tested|Kiota SDK|AI-generated SDK|
|--------|-----------------|----------|---------------|
|CSharp|.NET console, ASP.NET Core|✅|✅|
|Python|Console, Flask SPA, Django|✅|✅|
|Typescript|Console, React, Angular|✅|✅|

## Run plugin
Once inside a session, install the plugin:
```bash
/plugin install <dev-skills path> 
```
Restart the Copilot session so that the plugins and skills are visible.
```bash
/plugin list
```
Should have `dev-skills` listed. 
```bash
/skills list
```
Should include `endpoint-resolver`, `generate-sdk-ai`, `generate-sdk-kiota`, `orchestrator`, and `write-app-code`.

## Sample Prompts
### Generate new app with Kiota
```
Generate a new .NET background service named InactiveUsers that runs every hour and lists all users in the tenant that have not signed in within the last 30 days with modular Microsoft Graph SDKs using Kiota.
```
### Generate new app with AI-generated Client
```
Create a new Python Flask application named DailyTasks that reads my inbox and my calendar events of the day and generates a summary of these using an ai generated modular client. 
```
### Modify an existing application to Kiota
```
Migrate the application contained in this folder to use modular SDK with Kiota.
```
### Modify an existing application to AI-generated client
```
Change this app to the SDK for an ai-generated client in this app.
```

## Kiota vs AI-generated SDK
Both approaches produce production-quality code. Their key differences are summarized below.
| Feature | Kiota SDK | AI-generated SDK |
|---------|-----------|------------------|
| Intended use | Extensible, complete clients for an endpoint | Scoped clients for an endpoint |
| Client size | Larger; includes full model graph | Smaller; includes only required models |
| Generation time | Faster | Slower |
| Token consumption | Higher input tokens | Higher output tokens |
| Client updates | Supported via `kiota update` | Requires regeneration |

## Evals with Waza
Evals are conducted with [Waza](https://github.com/microsoft/waza). The `/evals` folder contains evaluation tasks, schemas, scripts, and results. 

Evals include the following:
- Unit evals for the `endpoint-resolver` skill
- Full workflow evals for brand-new applications in dotnet
- Full workflow evals for existing apps that are modified

For instance, to run the evals on brand-new applications, use the following command:
```bash
waza run evals/new-apps/eval.yaml -v -o evals/new-apps/results.json
```

To view results on the web dashboard use `waza serve`:
```bash
waza serve --results-dir evals
```