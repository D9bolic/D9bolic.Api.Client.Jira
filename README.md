# Api.Client.Jira

Part of the D9bolic suite, split out from the monorepo (init commit: "monorepo segregation").

## Layout

- `src/` - product projects (nesting preserved)
- `tests/` - unit and integration tests
- `.azure-pipelines/` - CI pipelines (Azure DevOps YAML)
- `docs/` - product documentation (moved from the monorepo wiki)

## Build

```powershell
dotnet restore Api.Client.Jira.sln
dotnet build Api.Client.Jira.sln -p:SkipServiceCommands=true
dotnet test Api.Client.Jira.sln
```

Cross-repository dependencies are declared as git submodules (see `.gitmodules` once populated).
