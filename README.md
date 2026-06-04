# msgraph-client-generator
**Agency plugin that builds Microsoft Graph applications using minimal and purpose-built SDKs.**

## Run
Navigate to the directory where you can access `\msgraph-client-generator` folder
```bash
agency cp
```
```bash
/plugin install ./msgraph-client-generator 
```
Restart the copilot session so that the plugins are visible.
```bash
/plugin list
```
Should have `msgraph-client-generator` in the output. 
```bash
/skills list
```
Should include `endpoint-resolver`, `generate-sdk`, `identify-use-case`, and `write-app-code`.

## Sample Prompt
```
Generate a new .NET console app that makes a user sign in interactively on the browser to then send an automatic email with modular microsoft graph sdk.
```

## Testing
Can use the `endpoint-resolver-tester` agent to test the `endpoint-resolver` skill. Inside agency, run
```bash
\agent
```
and select `endpoint-resolver-tester` custom agent. Fire up the agent by writing 
```bash
run tests
```