# Contributing to the Microsoft Graph Developer Skills
Thank you for considering a contribution. Please review these guidelines before opening an issue or pull request.

## Contributor License Agreement

A signed [Contributor License Agreement](https://cla.microsoft.com/) is required for all contributions. An automated check will prompt you to review and sign the agreement after you open a pull request.

## File an issue

For large changes, open an issue before starting work. This gives maintainers and contributors an opportunity to discuss the approach, confirm that the proposal is in scope, and identify related work.

## Pull requests

Submit pull requests against the **main** branch. For behavioral changes:

1. Add or update a Waza task that covers the changed behavior.
2. Run the affected task or tasks and confirm that they pass. You do not need to run every evaluation suite unless the change has broad impact.
3. Include a short summary of the command and result in the pull request description.
4. Do not commit verbose Waza logs, generated workspaces, or other temporary evaluation output.

Run full evaluation suites only for changes with broad impact, release validation, or scheduled regression testing. Keep skill instructions focused, testable, and consistent across supported languages.

## Commit message format

Commit messages must follow the [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/) format to support automated releases.

Each commit message consists of a **header**, an optional **body**, and optional **footers**. The header must contain a **type** and a **description**. It may also contain a **scope** for additional context.

```
<type>[optional scope]: <short description>
<BLANK LINE>
<optional body>
<BLANK LINE>
<optional footer(s)>
```

Use one of these commit types:

- **feat** for new features (increments the minor version)
- **fix** for bug fixes (increments the patch version)
- **perf** for performance improvements
- **refactor** for code changes that neither fix a bug nor add a feature
- **test** for adding or correcting tests
- **style** for formatting and other changes that do not affect behavior
- **docs** for documentation changes
- **build** for build system or dependency changes
- **ci** for continuous integration configuration changes
- **chore** for other repository maintenance

Adding a **BREAKING CHANGE:** footer increments the major version.
