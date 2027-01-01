# Api.Client.Jira

[![Build & Pack](https://github.com/D9bolic/D9bolic.Api.Client.Jira/actions/workflows/build.yml/badge.svg)](https://github.com/D9bolic/D9bolic.Api.Client.Jira/actions/workflows/build.yml)

**Strongly typed .NET clients for the Atlassian Jira REST API - generated at compile time, published as NuGet packages.**

These packages are produced by the [D9bolic API client generator](https://github.com/D9bolic/D9bolic.Api.Client): a `.client` file describing the Jira OpenAPI document is compiled into fully typed resource classes, request/response wrappers and a middleware pipeline. Nothing runs at runtime beyond your own code - the generated client ships inside the package.

Part of the [D9bolic](https://github.com/D9bolic) suite. Generator reference: [`docs/Generator.md`](https://github.com/D9bolic/D9bolic.Api.Client/blob/main/docs/Generator.md).

## Packages

| Package | What it is |
|---|---|
| `D9bolic.Atlassian.Jira.API.Client` | Jira Core REST API client (issues, projects, users, fields, transitions...) |
| `D9bolic.Atlassian.Jira.Agile.API.Client` | Jira Agile (boards) REST API client; built on top of the Core client |

Both are MIT-licensed and target `net10.0`.

## Install

```xml
<PackageReference Include="D9bolic.Atlassian.Jira.API.Client" Version="0.0.1" />
```

## Usage

The generated facade exposes one property per controller:

```csharp
var jira = new JiraClient(settings);

var issue = await jira.Issues.GetAsync("PROJ-123");
await jira.Issues.PostCommentAsync("PROJ-123", "Done.");
```

Authentication, base URL and timeouts live in the settings object passed to the constructor; cross-cutting behaviour (retries, logging, headers) plugs into the middleware pipeline described in the [generator docs](https://github.com/D9bolic/D9bolic.Api.Client/blob/main/docs/Generator.md).

## Build locally

```powershell
dotnet build Api.Client.Jira.sln -c Release
```

Packages land in `artifacts/`. Building requires the generator as a submodule (`Api.Client`) - it is wired up automatically on clone.

## License

MIT - see [LICENSE](LICENSE). Use it however you like: commercial, private or open source, no strings attached.