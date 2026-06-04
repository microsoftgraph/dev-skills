# Dev Skills for Microsoft Graph
[Agency](https://aka.ms/agency) plugin that builds Microsoft Graph applications using minimal and purpose-built SDKs using [Kiota](https://aka.ms/kiota). The skills contained in the plugin will identify the use case, determine the necessary API endpoints, generate a custom SDK, and write the application code to call the SDK.

## Run plugin
Once inside agency, install the plugin.
```bash
/plugin install <dev-skills path> 
```
Restart the copilot session so that the plugins and skills are visible.
```bash
/plugin list
```
Should have `dev-skills` listed. 
```bash
/skills list
```
Should include `endpoint-resolver`, `generate-sdk`, `identify-use-case`, and `write-app-code`.

## Sample Prompt
```
Generate a new .NET console app that makes a user sign in interactively on the browser to then send an automatic email with modular microsoft graph sdk.
```

## Testing Individual Skills
Can use the `endpoint-resolver-tester` agent to test the `endpoint-resolver` skill. Inside agency, run
```bash
/agent
```
and select `endpoint-resolver-tester` custom agent. Fire up the agent by writing 
```bash
run tests
```