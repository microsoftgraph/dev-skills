# Microsoft Graph Developer Skills

A [GitHub Copilot CLI](https://github.com/features/copilot/cli/) plugin for building and modernizing Microsoft Graph applications with minimal, purpose-built API clients.

The plugin turns a natural-language use case into working application code. It identifies the required Microsoft Graph endpoints and least-privileged permissions, generates a focused client with [Kiota](https://aka.ms/kiota) or an AI-assisted workflow, and applies recommended authentication and SDK patterns.

## Why use it?

- Generate only the Microsoft Graph API surface your application needs.
- Resolve exact endpoints and least-privileged delegated or application permissions.
- Create new applications or migrate applications from the full Microsoft Graph SDK.
- Apply patterns for pagination, batching, large file uploads, delta queries, and webhooks.
- Include production-oriented authentication, error handling, and setup guidance.

## Supported languages

| Language | Tested frameworks | Kiota client | AI-generated client |
| --- | --- | :---: | :---: |
| C# | .NET console, ASP.NET Core | Yes | Yes |
| Python | Console, Flask, Django | Yes | Yes |
| TypeScript | Console, React, Angular | Yes | Yes |

## How it works

The `orchestrator` coordinates four specialized skills:

1. `endpoint-resolver` identifies the Microsoft Graph endpoints and least-privileged permissions for the use case.
2. `generate-sdk-kiota` generates or updates a deterministic, modular client with Kiota. This is the default workflow.
3. `generate-sdk-ai` creates a tightly scoped client from normalized Microsoft Graph OpenAPI contracts when explicitly requested.
4. `write-app-code` integrates authentication, application logic, error handling, and setup instructions.

```mermaid
flowchart LR
		A[Describe a Graph use case] --> B[Resolve endpoints and permissions]
		B --> C{Client strategy}
		C -->|Default| D[Generate with Kiota]
		C -->|Explicit request| E[Generate with AI]
		D --> F[Write and configure the app]
		E --> F
```

## Prerequisites

- [GitHub Copilot CLI](https://github.com/features/copilot/cli/), available with all Copilot plans
- A Microsoft Entra tenant and permission to create or use an app registration
- The toolchain for your target language
- [.NET SDK](https://dotnet.microsoft.com/download) and [Kiota](https://learn.microsoft.com/openapi/kiota/install) for the default Kiota workflow

Install Kiota as a global .NET tool if it is not already available:

```bash
dotnet tool install --global Microsoft.OpenApi.Kiota
```

## Installation

Start a Copilot CLI session, then install this repository as a plugin:

```text
/plugin install <path-to-this-repository>
```

Restart the session so Copilot can discover the plugin, then verify the installation:

```text
/plugin list
/skills list
```

The plugin appears as `msgraph-client-generator`. The skills list should include `orchestrator`, `endpoint-resolver`, `generate-sdk-ai`, `generate-sdk-kiota`, and `write-app-code`.

> If installation fails with `Access is denied. (os error 5)`, close processes that are using the repository, including terminals or editor windows opened in that directory, and try again.

## Usage

Describe the application, Microsoft Graph use case, language, and preferred client strategy. Kiota is used unless you explicitly request an AI-generated client.

### Create an application with Kiota

```text
Generate a .NET background service named InactiveUsers that runs every hour
and lists users in the tenant who have not signed in during the last 30 days.
Use a modular Microsoft Graph SDK generated with Kiota.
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

### Create an application with an AI-generated client

```text
Create a Python Flask application named DailyTasks that reads my inbox and
today's calendar events, then generates a summary. Use an AI-generated,
purpose-built Microsoft Graph client.
```

### Modernize an existing application

Run Copilot CLI from the application directory and use one of these prompts:

```text
Migrate this application from the full Microsoft Graph SDK to a modular client generated with Kiota.
```

```text
Replace the Microsoft Graph integration in this application with an AI-generated, purpose-built client.
```

Generated applications include instructions for registering the application in Microsoft Entra ID, granting permissions, configuring authentication, and running the project locally. Review all generated code and requested permissions before deploying it.

## Client strategies

Both strategies are designed to produce focused application clients. Choose based on how you plan to maintain the generated API surface.

| Capability | Kiota | AI-generated client |
| --- | --- | --- |
| Best suited for | Extensible, deterministic clients | Highly scoped clients |
| API surface | Selected endpoint model graph | Models required by the use case |
| Generation speed | Faster | Slower |
| Updating the client | Supported with `kiota update` | Regenerate the client |
| Default strategy | Yes | No, must be requested |

## Evaluation

The [`evals`](evals) directory contains [Waza](https://github.com/microsoft/waza) tasks, graders, schemas, and recorded results. The evaluation suites cover:

- Endpoint and least-privileged permission resolution
- Static checks for modifying existing .NET applications
- End-to-end generation for C#, Python, and TypeScript applications
- Compilation, SDK usage, error handling, and application setup guidance

Example commands:

```bash
# Compare endpoint resolution with and without the skill.
waza run evals/endpoint-resolver/eval.yaml -v \
	-o evals/endpoint-resolver/indiv-results.json \
	--baseline --model claude-sonnet-4.6

# Generate new applications and retain their workspaces for inspection.
waza run evals/new-apps/eval.yaml -v \
	-o evals/new-apps/results.json \
	--keep-workspace

# Explore results in the Waza dashboard.
waza serve --results-dir evals
```

Evaluation output is intended for local inspection. Do not commit verbose logs or generated workspaces unless a maintainer is intentionally refreshing the repository's recorded evaluation results.

Recorded evaluations show the following results. Treat these figures as directional: outcomes vary by model, prompt, toolchain version, and evaluation task.

| Evaluation | General model knowledge | With developer skills |
| --- | :---: | :---: |
| Exact endpoints and least-privileged permissions | 80% | 95% |
| Advanced SDK core patterns | 66% | 96% |
| Applications that run on the first attempt | 55% | 78% |

Models evaluated include MAI Code 1 Flash, Gemini 3.6 Flash, Gemini 3.1 Pro Preview, Claude Opus 4.8, Claude Sonnet 4.6, Claude Haiku 4.5, and GPT 5.5. The strongest results in the recorded evaluations came from Gemini 3.6 Flash, Gemini 3.1 Pro, Claude Opus 4.8, and Claude Sonnet 4.6.

## Project structure

```text
.
|-- .github/plugin/       # Copilot CLI plugin manifest
|-- skills/               # Skill instructions, references, and scripts
|   |-- orchestrator/
|   |-- endpoint-resolver/
|   |-- generate-sdk-kiota/
|   |-- generate-sdk-ai/
|   `-- write-app-code/
`-- evals/                # Waza evaluation suites and recorded results
```

## Contributing

See the [contribution guidelines](CONTRIBUTING.md) and the [Microsoft Open Source Code of Conduct](CODE_OF_CONDUCT.md).

## Security

Generated applications can request access to organizational Microsoft 365 data. Always verify generated endpoints, permissions, authentication flows, and secret handling before use. Grant only the permissions required by the scenario, and do not commit credentials or tenant configuration. To report a vulnerability, follow the [security policy](SECURITY.md).

## License

Copyright (c) Microsoft Corporation. All Rights Reserved. Licensed under the [MIT License](LICENSE.txt). See the [Third Party Notices](THIRD%20PARTY%20NOTICES) for information about third-party dependencies.
