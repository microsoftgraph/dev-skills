# Dev Skills for Microsoft Graph
[Agency](https://aka.ms/agency) plugin that builds Microsoft Graph applications using minimal and purpose-built SDKs using [Kiota](https://aka.ms/kiota). The skills contained in the plugin will identify the use case, determine the necessary API endpoints, generate a custom SDK, and write the application code to call the SDK.

## Run plugin
Once inside Agency, install the plugin:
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
Should include `endpoint-resolver`, `generate-sdk`, and `write-app-code`.

## Sample Prompt
```
Generate a new .NET background service named InactiveUsers that runs every hour and lists all users in the tenant that have not signed in within the last 30 days with modular Microsoft Graph SDKs.
```

## Evals with Waza
Evals are conducted with [Waza](https://github.com/microsoft/waza). The `/evals` folder contains evaluation tasks, schemas, scripts, and results. Evals include unit tests for `endpoint-resolver` skill, as well as integration tests for the entire agent workflow.

To run the evals on the entire agent workflow, use `waza run`:
```bash
waza run evals/eval.yaml -v -o evals/claude-opus-4.7.json --model claude-opus-4.7
```

To view results on the web dashboard use `waza serve`:
```bash
waza serve --results-dir evals
```