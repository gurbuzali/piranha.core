# Test-Infrastructure Readiness — Piranha CMS (piranha.core)

> Human-readable companion to the machine-readable sibling `.aura/artifacts/codebase-intelligence/test-infrastructure.json`
> (which conforms to `references/test-infrastructure.schema.json`, `schema_version: "1.0"`). The `.json` is the
> authoritative parse target for consumers; this report is the human narrative.
>
> **Advisory only** — this assessment recommends a "improve testing first" workstream; it never blocks or gates transformation.

- **Project state:** brownfield
- **Generated:** 2026-12-09T19:15:12Z

## 1. Coverage tool

- **Present:** yes
- **Tool:** coverlet (coverlet.msbuild 6.0.2 + coverlet.collector 6.0.2)
- **Coverage level:** not obtainable (no report in the checkout; the suite was not run to produce one)
- **Evidence:**
  - test/Piranha.Tests/Piranha.Tests.csproj, test/Piranha.Manager.Tests/Piranha.Manager.Tests.csproj and test/Piranha.AspNetCore.Identity.Tests/Piranha.AspNetCore.Identity.Tests.csproj each reference coverlet.msbuild 6.0.2 and coverlet.collector 6.0.2
  - .github/workflows/dotnet.yml:25 runs `dotnet test -f net9.0 ... /p:CollectCoverage=true /p:CoverletOutputFormat="json,lcov"` and line 26-30 uploads ./coverage/lcov.net9.0.info to Coveralls
  - test.sh:1 is the local equivalent
  - no coverage report exists in the checkout (no coverage/ directory), so the level is not recorded; the suite was not run to produce one

## 2. Coverage gaps

- **Unprotected behavior (summary):** Tests concentrate on the core library and the SQLite data layer: test/Piranha.Tests holds 497 of the 499 [Fact] tests and references only Piranha, AttributeBuilder, ImageSharp, Local.FileStorage, Data.EF and Data.EF.SQLite. The Manager (100 C# files, 13 controllers, 44 Vue components) has one test. No test project references Piranha.AspNetCore (routing middleware, URL helpers), Piranha.WebApi, Piranha.Azure.BlobStorage, Piranha.Manager.LocalAuth, Piranha.Manager.TinyMCE, or the MySql / PostgreSql / SQLServer data and identity packages. test/Piranha.AspNetCore.Identity.Tests (1 test) is not in Piranha.sln, so the solution-level `dotnet test` that CI runs does not execute it. The JavaScript / Vue front end has no tests.
- **Referenced coverage-gap report:** none — no characterization run exists yet
- **Evidence:**
  - [Fact] count by project: test/Piranha.Tests 497, test/Piranha.Manager.Tests 1 (ManagerScriptingTests.cs), test/Piranha.AspNetCore.Identity.Tests 1; no [Theory] tests
  - .aura/artifacts/codebase-intelligence/dependency-graph.md § Project reference graph: outbound references of the three test projects; core/Piranha.WebApi and core/Piranha.Azure.BlobStorage have 0 inbound references
  - Piranha.sln lists Piranha.Tests and Piranha.Manager.Tests only; .github/workflows/dotnet.yml:25 and dotnet_win.yml run `dotnet test` at the repository root
  - core/Piranha.Manager/package.json declares no test script or test dependency

## 3. Fragility

| Type | Description | Evidence (`file:line`) |
|------|-------------|------------------------|
| concurrency | Every integration test class opens the same SQLite file and the same uploads/ folder; correctness depends on serial execution, which is enforced only by the shared xUnit collection and by passing build/tests.runsettings. The Windows CI job runs `dotnet test --no-build` without that settings file, and xunit.runner.json enables parallel collections. | `test/Piranha.Tests/BaseTests.cs:57`<br>`test/Piranha.Tests/BaseTestsAsync.cs:38`<br>`test/Piranha.Tests/BaseTestsAsync.cs:51`<br>`test/Piranha.Tests/BaseTests.cs:22`<br>`test/Piranha.Tests/Config.cs:15 ([Collection("Integration tests")], used on 40 classes)`<br>`build/tests.runsettings:7`<br>`build/tests.runsettings:9`<br>`test/Piranha.Tests/xunit.runner.json:4`<br>`.github/workflows/dotnet_win.yml:25` |
| order | Tests initialize and read the process-wide static Piranha.App singleton (blocks, fields, modules, hooks); state registered by one test class is visible to every later one in the same test host. | `core/Piranha/App.cs:28`<br>`core/Piranha/App.cs:38`<br>`test/Piranha.Tests/App.cs:25`<br>`test/Piranha.Tests/Blocks.cs:30`<br>`test/Piranha.Tests/Fields.cs:45` |
| time | DateTime.Now is used as fixture data in 27 places without a fixed clock. The sampled uses round-trip the captured value rather than compare against a second clock read, so this is a low-severity flag for review. | `test/Piranha.Tests/Fields.cs:250`<br>`test/Piranha.Tests/Blocks.cs:325`<br>`test/Piranha.Tests/DataModelMapperTests.cs:80`<br>`test/Piranha.Tests/Serializers.cs:85` |

> Heuristic and advisory. No `random` or `external` (network) signal was detected: URLs in the tests are string fixtures, not calls.

## 4. Runtime profile

- **Measured:** no — `not_measured` (scoped runs only)
- **Unit wall-clock:** —
- **Integration wall-clock:** —
- **Slow hotspots:** none recorded
- **Scoped commands:**
  - unit = `DOTNET_ROLL_FORWARD=Major dotnet test test/Piranha.Tests/Piranha.Tests.csproj -f net9.0 -s build/tests.runsettings --filter "FullyQualifiedName~Piranha.Tests.Utils"`
  - integration = `DOTNET_ROLL_FORWARD=Major dotnet test test/Piranha.Tests/Piranha.Tests.csproj -f net9.0 -s build/tests.runsettings --filter "FullyQualifiedName~Piranha.Tests.Services.<TestClass>"`
- **Reason (if not measured):** The full suite was not run during bootstrap, so no per-tier wall-clock is recorded. The suite is runnable on this host: it has only the .NET 10.0.14 runtimes, and the net9.0 test host starts with DOTNET_ROLL_FORWARD=Major (two scoped runs passed: 37 Utils tests in 2 s, 165 page tests on SQLite in 18 s).
- **Evidence:**
  - `dotnet --list-runtimes` on the scan host: Microsoft.NETCore.App 10.0.14 and Microsoft.AspNetCore.App 10.0.14 only
  - Directory.Build.props:3 <TargetFrameworks>net8.0;net9.0</TargetFrameworks>
  - `DOTNET_ROLL_FORWARD=Major dotnet test test/Piranha.Tests/Piranha.Tests.csproj -f net9.0 -s build/tests.runsettings --filter "FullyQualifiedName~Piranha.Tests.Utils"`: Passed 37, Failed 0, 2 s
  - same command with `--filter "FullyQualifiedName~Piranha.Tests.Services.PageTests"`: Passed 165, Failed 0, 18 s

## 5. Prioritized remediation ("improve testing first")

| Rank | Priority | Item | Dimension | Evidence |
|------|----------|------|-----------|----------|
| 1 | high | Add tests for the Manager API controllers and services before changing them (1 test for 100 C# files) | coverage_gaps | test/Piranha.Manager.Tests holds one [Fact] (ManagerScriptingTests.cs); risk-areas.md lists Piranha.Manager.Services.PageService (863 lines) and PageApiController as MEDIUM hubs |
| 2 | medium | Add test/Piranha.AspNetCore.Identity.Tests to Piranha.sln so CI runs it | coverage_gaps | Piranha.sln does not list Piranha.AspNetCore.Identity.Tests; .github/workflows/dotnet.yml:25 runs the solution-level `dotnet test` |
| 3 | medium | Cover Piranha.AspNetCore routing and URL generation, and the Web API controllers; no test project references them | coverage_gaps | dependency-graph.md § Project reference graph: no test project references core/Piranha.AspNetCore or core/Piranha.WebApi; risk-areas.md lists PiranhaUrlExtensions as HIGH and RoutingMiddleware (528 lines) as MEDIUM |
| 4 | medium | Give each integration test class its own SQLite file and uploads folder, and pass build/tests.runsettings in the Windows CI job | fragility | `test/Piranha.Tests/BaseTestsAsync.cs:38`<br>`test/Piranha.Tests/BaseTests.cs:22`<br>`.github/workflows/dotnet_win.yml:25`<br>`test/Piranha.Tests/xunit.runner.json:4` |
| 5 | low | Reset or isolate the static Piranha.App state between test classes | fragility | `core/Piranha/App.cs:28`<br>`test/Piranha.Tests/App.cs:25` |
| 6 | low | Decide whether the Manager front end (Vue 2 components, gulp bundle) needs a test harness; none exists | coverage_gaps | core/Piranha.Manager/package.json declares no test script or test dependency |
| 7 | low | Record a full-suite runtime profile and a local coverage baseline (the suite runs here with DOTNET_ROLL_FORWARD=Major; only scoped runs were made) | runtime_profile | runtime_profile.not_measured = true: full suite not run during bootstrap<br>coverage_tool.level = null: no coverage report in the checkout |

> Recommended pre-transformation ordering. Advisory — never a gate; `skill:strategy-selection` keeps its own per-component testability gate.
