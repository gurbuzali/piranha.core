---
id: project-guidelines
description: Team-level conventions for working in the Piranha CMS repository — workflow, C# and front-end conventions, architecture patterns, testing approach and known debt.
priority: P0
---

# Project Guidelines

> Guidelines specific to this repository, extracted from the code, tests, scripts and CI as they are today. They complement `overall-guidelines.md`. Each rule describes what the existing code does; follow the surrounding file when a case is not covered.

## Development Workflow

### Branching and Pull Requests

- Work on a feature branch and send a pull request from it; never commit to the default branch (`CONTRIBUTING.md`).
- Upstream's default branch is `master` and the CI workflows trigger on it. This checkout's default branch is `main`. Which one is the pull-request base is an open item in `user-project-description.md`; `.aura/settings.json` has no `git.base_branch` set.

### Issue Tracking

- AURA tracks work items with beads (`br`). No `.beads/` directory exists yet; `/aura.tasks` creates it with the first brief.
- Upstream uses GitHub issues and pull requests.

### Session Protocol

- Follow the AURA lifecycle: `/aura.brief` → `/aura.plan` → `/aura.tasks` → `/aura.execute` → `/aura.review`. Session completion follows `skill:aura.lifecycle` § Session Completion Handoff.
- Before scoping or planning, read `codebase-intelligence/risk-areas.md` and `dependency-graph.md` for the code being touched.

## Coding Conventions

### C#

- **File header**: every file starts with the MIT / .NET Foundation header (see `overall-guidelines.md` § Compliance & Legal).
- **Namespaces**: file-scoped (`namespace Piranha.Services;`) in hand-written code. EF-generated migration files use block-scoped namespaces; leave generated files as generated.
- **Namespace follows the package, not always the folder.** `core/Piranha/Services/Internal/*.cs` is `Piranha.Services`; EF repositories in `data/Piranha.Data.EF/Repositories` are `Piranha.Repositories`; EF entities are `Piranha.Data`. Match the neighbors.
- **Usings**: `ImplicitUsings` is on (`Directory.Build.targets`); do not add `using System;`, `System.Linq`, `System.Threading.Tasks` and the like.
- **Nullable reference types are off.** Do not add `?` annotations on reference types or `#nullable enable` in a single file; optional dependencies are expressed as `= null` defaults and checked at runtime.
- **Fields**: private fields are `_camelCase` and `readonly` where possible, assigned in the constructor.
- **Braces**: Allman style (opening brace on its own line), braces on every `if`, even single statements.
- **Async**: I/O methods are `async Task` with the `Async` suffix on the public service API (`GetByIdAsync`, `SaveAsync`). Library code in `core/Piranha` and `data/` awaits with `.ConfigureAwait(false)`; Manager and controller code does not. Repository methods do not carry the `Async` suffix (`_repo.GetAll(...)`).
- **Visibility**: service and cache implementations are `internal sealed` behind public interfaces (`IAliasService` / `AliasService`). `InternalsVisibleTo` exposes them to the data and test projects.
- **XML docs**: every public and most internal members have `/// <summary>`, `<param>` and `<returns>`. CS1591 is suppressed in most projects, so a missing comment does not fail the build; write it anyway.
- **Errors**: argument problems throw `ArgumentException`; model validation throws `System.ComponentModel.DataAnnotations.ValidationException`; invalid state throws `InvalidOperationException`. Lookups return `null` for "not found" rather than throwing.
- **JSON**: Newtonsoft.Json is the serializer for fields, blocks and the Manager API. Do not mix in `System.Text.Json` for persisted content.
- **No linter or formatter is configured.** Match the file you are editing.

### Manager API controllers

- Attributes in this order: `[Area("Manager")]`, `[Route("manager/api/<name>")]`, `[Authorize(Policy = Permission.Admin)]`, `[ApiController]`, `[AutoValidateAntiforgeryToken]`; each action then narrows with its own `[Authorize(Policy = Permission.<X>)]`.
- Controllers stay thin: they call a Manager service (`core/Piranha.Manager/Services`) that builds the view model from `IApi`, and return a model carrying a `StatusMessage`.
- Every new user-visible string goes through `ManagerLocalizer` and a `.resx` entry.

### JavaScript / Vue / SCSS (Manager)

- Sources live in `core/Piranha.Manager/assets/src` (`js/`, `js/components/**/*.vue`, `scss/`). `assets/dist` is **build output that is committed and embedded** into the assembly: never edit it by hand, and rebuild it in the same change with `gulp min:js` and `gulp min:css` from `core/Piranha.Manager`.
- Vue 2 options API. Each `.vue` file must start its script with `export default {`; the gulp step compiles it to a global `Vue.component('<file-name>', ...)`, so the file name is the component name. `<style>` blocks in `.vue` files are ignored by the build; put styles in `scss/`.
- Each page script assigns a Vue root instance or helper to the global `piranha` object (`piranha.alias = new Vue({ el: "#alias", ... })`). Files are concatenated by gulp: no bundler, no ES module imports between page scripts.
- Bootstrap 4 classes and jQuery plugins are the UI base; do not introduce another UI framework.
- TinyMCE under `core/Piranha.Manager.TinyMCE/assets/tinymce` is vendored; do not modify it.

### Configuration

- Runtime CMS settings are database params read and written through `Piranha.Config`; add a new setting there with a default, not in `appsettings.json`.
- Host wiring is done through `PiranhaServiceBuilder` / `PiranhaApplicationBuilder` extension methods named `Use<Feature>`; a new package exposes its registration the same way.

## Architecture Decisions

### Key Decisions

| Decision | Choice | Rationale (from the code and `CONTRIBUTING.md`) |
|----------|--------|-----------|
| Packaging | One core package plus opt-in provider packages, all on one version | Lightweight core; host picks database, storage, identity |
| Target frameworks | `net8.0;net9.0` for every project | Set once in `Directory.Build.props` |
| Data access | EF Core behind repository interfaces declared in `core/Piranha` | Core stays free of EF; providers are swappable |
| Migrations | Separate migration set per database provider | Provider-specific SQL types |
| Content schema | Types defined in code with attributes, stored as type definitions | Developer-first modeling, `ContentTypeBuilder` |
| Serialization | Newtonsoft.Json with pluggable `ISerializer` per field type | Custom fields control their storage format |
| Manager UI | Server-rendered Razor shell + Vue 2 components, assets embedded in the assembly | Ships as a single NuGet package, no front-end build for consumers |
| Authorization | One claim-based policy per permission | Host can map permissions to any identity provider |
| Global registries | Static `Piranha.App` | Blocks, fields, modules, hooks available without DI |

### Patterns in Use

- **Facade**: `IApi` aggregates all services; application code depends on `IApi`, not on individual services.
- **Service → repository**: services hold validation, hooks and caching; repositories hold queries. Services call `App.Hooks.OnLoad / OnBeforeSave / OnValidate / OnAfterSave / OnBeforeDelete / OnAfterDelete` around repository calls.
- **Two model hierarchies**: public models in `Piranha.Models`, EF entities in `Piranha.Data`, mapped by `DataModelMapper` and the EF `ContentService`. A new persisted property is added in both, in the mapper, and in a migration for all four providers.
- **Generic and dynamic content**: typed (`Page<T>`) and dynamic (`DynamicPage`) variants are built by `ContentFactory`.
- **Module registration**: each package has a `Module : IModule` registered in `App.Modules`, plus permissions and Manager menu items.
- **Cache levels**: `App.CacheLevel` decides what services cache; a service takes `ICache cache = null`.

## Testing Approach

- xUnit; `[Fact]` tests only. Test classes live in `test/Piranha.Tests`, mirroring the area under test (`Services/`, `Hooks/`, `Utils/`, `AttributeBuilder/`, `ImageSharp/`).
- Database-backed test classes carry `[Collection("Integration tests")]`, derive from `BaseTestsAsync` (or `BaseTests`), create their data in `InitializeAsync` / `Init` and delete it in `DisposeAsync` / `Cleanup`. Ids are generated once into `readonly Guid` fields of the test class so cleanup deletes exactly what was seeded.
- Tests use SQLite (`Filename=./piranha.tests.db`) and local file storage in `uploads/`; both are shared by all classes, so tests run serially through `build/tests.runsettings`. Always pass `-s build/tests.runsettings`.
- Build an `IApi` with the base class's `CreateApi()` helper; do not mock repositories.
- A change to `core/Piranha`, `Piranha.AttributeBuilder`, `Piranha.ImageSharp`, `Piranha.Local.FileStorage` or `data/Piranha.Data.EF` gets tests in `test/Piranha.Tests`. Manager and Identity changes go to their own test projects, which are nearly empty today (one test each): add the first tests rather than skipping them.
- Run the tests related to the change, for example `dotnet test test/Piranha.Tests/Piranha.Tests.csproj -f net9.0 -s build/tests.runsettings --filter "FullyQualifiedName~Piranha.Tests.Services.PageTests"`.
- The project targets `net8.0` and `net9.0`; a machine with only a newer runtime cannot start the test hosts.

## Deployment & Operations

- Releases are cut by publishing a GitHub release; `publish_to_nuget.yml` builds Release, packs the 22 packages listed in `pack.sh`, signs and pushes them. A new package must be added to **both** `pack.sh` and that workflow.
- The version is bumped in one place: `Directory.Build.props` `<Version>`.
- Example sites (`examples/MvcWeb`, `examples/RazorWeb`) are the manual smoke test: `dotnet run` from the example folder, Manager at `/manager`.
- EF migrations are generated per provider project through its `DbFactory` (`IDesignTimeDbContextFactory`).

## Code Review Checklist

- [ ] Related tests pass locally with `-s build/tests.runsettings`
- [ ] New or changed behavior has a test in the matching test project
- [ ] Public API change is additive, or the break is called out in the pull request
- [ ] Entity change has a migration in all four provider packages (data and/or identity) and an updated `DataModelMapper`
- [ ] `core/Piranha.Manager/assets/src` change comes with a rebuilt `assets/dist`
- [ ] New Manager strings are in the neutral `.resx`; translated files untouched
- [ ] New source files carry the license header and XML docs
- [ ] Nothing platform-specific added to core packages
- [ ] No secrets, no new default credentials
- [ ] A change to authentication or authorization says so in the pull request description

## Known Technical Debt

Ranked candidates with evidence are in `codebase-intelligence/tech-debt-map.md` and `test-infrastructure.md`; this table is the short list a contributor should know.

| Item | Impact | Priority |
|------|--------|----------|
| Manager (100 C# files, 13 controllers, 44 Vue components) has one test; `Piranha.AspNetCore` and `Piranha.WebApi` have none | High: UI, routing and API changes are unprotected | P1 |
| Every schema change needs up to eight hand-run migrations (4 data + 4 identity providers) | High: easy to miss a provider | P1 |
| Parallel `Piranha.Models` / `Piranha.Data` hierarchies kept in sync by hand through `DataModelMapper` | High: silent data loss when one side is missed | P1 |
| Static `Piranha.App` singleton shared by code and tests | Medium: order-dependent tests, no isolation | P2 |
| Services and repositories over 800 lines (`PostRepository`, `PageService`, `PostService`, `PageRepository`, Manager `PageService`, EF `ContentService`) and `Utils` (977 lines) | Medium: hard to change safely | P2 |
| `test/Piranha.AspNetCore.Identity.Tests` is not in `Piranha.sln`, so CI does not run it | Medium | P2 |
| Manager front end on Vue 2.6.10, Bootstrap 4.4.1, a custom gulp compile step and a committed bundle | Medium: no upgrade path without a rewrite of the build | P2 |
| All integration tests share one SQLite file; the Windows CI job does not pass the serial run settings | Medium: flaky under parallel runs | P2 |
| No linter, formatter, `.editorconfig` or nullable reference types | Low: style drift, null bugs found at runtime | P3 |
| Stale metadata: `SECURITY.md` lists 10.x as supported, `package.json` says 11.3.0, `.vscode/launch.json` points at `net5.0`, README says .NET 8 only | Low | P3 |
| Namespace cycles `Piranha.Repositories` ↔ `Piranha.Services` and `Piranha.Extend.Fields` ↔ `Piranha.Models` | Low unless packages are split | P3 |
