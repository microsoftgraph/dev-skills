# Dev Skills for Microsoft Graph
[Agency](https://aka.ms/agency) and Copilot CLI plugin that builds Microsoft Graph applications using minimal and purpose-built SDKs using [Kiota](https://aka.ms/kiota) or a generated API client. The skills contained in the plugin will identify the use case, determine the necessary API endpoints, generate a custom SDK, and write the application code to call the SDK.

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

## Sample Prompt
```
Generate a new .NET background service named InactiveUsers that runs every hour and lists all users in the tenant that have not signed in within the last 30 days with modular Microsoft Graph SDKs using Kiota.
```

## Evals with Waza
Evals are conducted with [Waza](https://github.com/microsoft/waza). The `/evals` folder contains evaluation tasks, schemas, scripts, and results. 

Evals include the following:
- Unit evals for the `endpoint-resolver` skill
- Full workflow evals for brand-new applications
- Full workflow evals for existing apps that are modified

For instance, to run the evals on brand-new applications, use the following command:
```bash
waza run evals\new-apps\eval.yaml -v -o evals\new-apps\results.json --model claude-opus-4.7 
```

To view results on the web dashboard use `waza serve`:
```bash
waza serve --results-dir evals
```