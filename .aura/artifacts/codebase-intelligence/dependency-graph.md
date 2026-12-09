# Dependency Graph

Companion to `dependency-graph.json`. Source: `code-review-graph` at commit `9df96ffd33bf6b61a3f201f22a2528ff06486898`, scan mode **crg-only**, plus the `<ProjectReference>` / `<PackageReference>` items of the 27 `.csproj` files.

> Method-level call edges only. Class-level Spring DI wiring is not surfaced by either CRG or GitNexus's static analysis.
>
> For this .NET codebase the same limit applies to `Microsoft.Extensions.DependencyInjection`: services are registered in the `AddPiranha*` / `Use*` extension methods and resolved through constructor injection, and none of that wiring is an edge here. GitNexus was not enabled.

## Edge census

| Edge kind | In graph | In `dependency-graph.json` `edges[]` |
| --- | ---: | ---: |
| CALLS | 72426 | 467 (targets resolved to a graph node) |
| IMPORTS_FROM | 2064 | 2064 |
| INHERITS | 557 | 557 |
| CONTAINS | 3284 | 0 (containment, see `component-inventory.md`) |

CRG resolves C# calls lexically: 71959 of 72426 CALLS edges point at a bare method name (`HasColumnType`, `GetByIdAsync`, ...), most of them EF Core fluent calls inside the generated migrations. Treat call-based in-degree as a **lower bound**.

## Project reference graph (authoritative module dependencies)

| Project | References (outbound) | Referenced by (inbound) |
| --- | --- | --- |
| `core/Piranha` | - | 18 |
| `core/Piranha.AspNetCore` | `Piranha`, `Piranha.AspNetCore.Hosting` | 2 |
| `core/Piranha.AspNetCore.Hosting` | `Piranha` | 2 |
| `core/Piranha.AttributeBuilder` | `Piranha` | 3 |
| `core/Piranha.Azure.BlobStorage` | `Piranha` | 0 |
| `core/Piranha.ImageSharp` | `Piranha` | 3 |
| `core/Piranha.Local.FileStorage` | `Piranha` | 3 |
| `core/Piranha.Manager` | `Piranha`, `Piranha.AspNetCore.Hosting`, `Piranha.Manager.Localization` | 6 |
| `core/Piranha.Manager.LocalAuth` | `Piranha`, `Piranha.Manager` | 3 |
| `core/Piranha.Manager.Localization` | - | 2 |
| `core/Piranha.Manager.TinyMCE` | `Piranha.Manager` | 2 |
| `core/Piranha.WebApi` | `Piranha` | 0 |
| `data/Piranha.Data.EF` | `Piranha` | 5 |
| `data/Piranha.Data.EF.MySql` | `Piranha`, `Piranha.Data.EF` | 1 |
| `data/Piranha.Data.EF.PostgreSql` | `Piranha`, `Piranha.Data.EF` | 1 |
| `data/Piranha.Data.EF.SQLServer` | `Piranha`, `Piranha.Data.EF` | 1 |
| `data/Piranha.Data.EF.SQLite` | `Piranha`, `Piranha.Data.EF` | 3 |
| `examples/MvcWeb` | `Piranha`, `Piranha.AspNetCore`, `Piranha.AttributeBuilder`, `Piranha.ImageSharp`, `Piranha.Local.FileStorage`, `Piranha.Manager`, `Piranha.Manager.LocalAuth`, `Piranha.Manager.TinyMCE`, `Piranha.Data.EF.SQLite`, `Piranha.AspNetCore.Identity.SQLite` | 0 |
| `examples/RazorWeb` | `Piranha`, `Piranha.AspNetCore`, `Piranha.AttributeBuilder`, `Piranha.ImageSharp`, `Piranha.Local.FileStorage`, `Piranha.Manager`, `Piranha.Manager.LocalAuth`, `Piranha.Manager.TinyMCE`, `Piranha.Data.EF.MySql`, `Piranha.Data.EF.PostgreSql`, `Piranha.Data.EF.SQLServer`, `Piranha.Data.EF.SQLite`, `Piranha.AspNetCore.Identity.SQLite` | 0 |
| `identity/Piranha.AspNetCore.Identity` | `Piranha`, `Piranha.Manager`, `Piranha.Manager.LocalAuth`, `Piranha.Manager.Localization` | 5 |
| `identity/Piranha.AspNetCore.Identity.MySQL` | `Piranha.AspNetCore.Identity` | 0 |
| `identity/Piranha.AspNetCore.Identity.PostgreSQL` | `Piranha.AspNetCore.Identity` | 0 |
| `identity/Piranha.AspNetCore.Identity.SQLServer` | `Piranha.AspNetCore.Identity` | 0 |
| `identity/Piranha.AspNetCore.Identity.SQLite` | `Piranha.AspNetCore.Identity` | 3 |
| `test/Piranha.AspNetCore.Identity.Tests` | `Piranha.AspNetCore.Identity`, `Piranha.AspNetCore.Identity.SQLite` | 0 |
| `test/Piranha.Manager.Tests` | `Piranha.Manager` | 0 |
| `test/Piranha.Tests` | `Piranha`, `Piranha.AttributeBuilder`, `Piranha.ImageSharp`, `Piranha.Local.FileStorage`, `Piranha.Data.EF`, `Piranha.Data.EF.SQLite` | 0 |

### Top inbound projects (most depended on)

| Project | Direct inbound | Transitive inbound |
| --- | ---: | ---: |
| `core/Piranha` | 18 | 25 |
| `core/Piranha.Manager` | 6 | 11 |
| `data/Piranha.Data.EF` | 5 | 7 |
| `identity/Piranha.AspNetCore.Identity` | 5 | 7 |
| `core/Piranha.Manager.LocalAuth` | 3 | 8 |
| `core/Piranha.AttributeBuilder` | 3 | 3 |
| `core/Piranha.ImageSharp` | 3 | 3 |
| `core/Piranha.Local.FileStorage` | 3 | 3 |

### Top outbound projects (depend on the most)

| Project | Direct outbound | Transitive outbound |
| --- | ---: | ---: |
| `examples/RazorWeb` | 13 | 17 |
| `examples/MvcWeb` | 10 | 14 |
| `test/Piranha.Tests` | 6 | 6 |
| `identity/Piranha.AspNetCore.Identity` | 4 | 5 |
| `core/Piranha.Manager` | 3 | 3 |
| `test/Piranha.AspNetCore.Identity.Tests` | 2 | 7 |
| `core/Piranha.Manager.LocalAuth` | 2 | 4 |
| `core/Piranha.AspNetCore` | 2 | 2 |

## Cross-project code edges (from the graph)

`IMPORTS_FROM` counts `using` directives whose namespace is declared in another project; `INHERITS` counts base types uniquely named in another project; `CALLS` counts resolved calls only.

| Source project | Target project | IMPORTS_FROM | INHERITS | CALLS |
| --- | --- | ---: | ---: | ---: |
| `test/Piranha.Tests` | `core/Piranha` | 46 | 11 | 0 |
| `core/Piranha.Manager` | `core/Piranha` | 43 | 1 | 0 |
| `data/Piranha.Data.EF` | `core/Piranha` | 19 | 16 | 0 |
| `core/Piranha.AspNetCore` | `core/Piranha` | 28 | 0 | 0 |
| `data/Piranha.Data.EF.MySql` | `core/Piranha` | 25 | 0 | 0 |
| `data/Piranha.Data.EF.PostgreSql` | `core/Piranha` | 25 | 0 | 0 |
| `data/Piranha.Data.EF.SQLServer` | `core/Piranha` | 25 | 0 | 0 |
| `data/Piranha.Data.EF.SQLite` | `core/Piranha` | 25 | 0 | 0 |
| `examples/RazorWeb` | `core/Piranha` | 14 | 0 | 0 |
| `examples/MvcWeb` | `core/Piranha` | 11 | 0 | 0 |
| `core/Piranha.Local.FileStorage` | `core/Piranha` | 5 | 3 | 0 |
| `identity/Piranha.AspNetCore.Identity` | `core/Piranha.Manager` | 6 | 2 | 0 |
| `core/Piranha.Azure.BlobStorage` | `core/Piranha` | 3 | 3 | 0 |
| `test/Piranha.Tests` | `core/Piranha.AttributeBuilder` | 6 | 0 | 0 |
| `core/Piranha.WebApi` | `core/Piranha` | 4 | 1 | 0 |
| `identity/Piranha.AspNetCore.Identity` | `core/Piranha` | 4 | 1 | 0 |
| `examples/MvcWeb` | `core/Piranha.AttributeBuilder` | 4 | 0 | 0 |
| `examples/RazorWeb` | `core/Piranha.AttributeBuilder` | 4 | 0 | 0 |
| `core/Piranha.Manager.TinyMCE` | `core/Piranha` | 2 | 1 | 0 |
| `identity/Piranha.AspNetCore.Identity` | `core/Piranha.Manager.LocalAuth` | 2 | 1 | 0 |
| `test/Piranha.Tests` | `data/Piranha.Data.EF` | 3 | 0 | 0 |
| `core/Piranha.AttributeBuilder` | `core/Piranha` | 2 | 0 | 0 |
| `core/Piranha.ImageSharp` | `core/Piranha` | 1 | 1 | 0 |
| `test/Piranha.AspNetCore.Identity.Tests` | `identity/Piranha.AspNetCore.Identity` | 2 | 0 | 0 |
| `test/Piranha.Tests` | `data/Piranha.Data.EF.SQLite` | 2 | 0 | 0 |
| `test/Piranha.Tests` | `core/Piranha.ImageSharp` | 2 | 0 | 0 |
| `core/Piranha.AspNetCore.Hosting` | `core/Piranha` | 1 | 0 | 0 |
| `core/Piranha.AspNetCore` | `core/Piranha.AspNetCore.Hosting` | 1 | 0 | 0 |
| `core/Piranha.Manager.TinyMCE` | `core/Piranha.Manager` | 1 | 0 | 0 |
| `core/Piranha.Manager.TinyMCE` | `core/Piranha.AspNetCore.Hosting` | 1 | 0 | 0 |
| `core/Piranha.Manager` | `core/Piranha.AspNetCore.Hosting` | 1 | 0 | 0 |
| `examples/MvcWeb` | `core/Piranha.AspNetCore` | 1 | 0 | 0 |
| `examples/MvcWeb` | `identity/Piranha.AspNetCore.Identity.SQLite` | 1 | 0 | 0 |
| `examples/MvcWeb` | `data/Piranha.Data.EF.SQLite` | 1 | 0 | 0 |
| `examples/MvcWeb` | `core/Piranha.Manager` | 1 | 0 | 0 |
| `examples/RazorWeb` | `identity/Piranha.AspNetCore.Identity.SQLite` | 1 | 0 | 0 |
| `examples/RazorWeb` | `data/Piranha.Data.EF.SQLite` | 1 | 0 | 0 |
| `examples/RazorWeb` | `core/Piranha.Manager` | 1 | 0 | 0 |
| `identity/Piranha.AspNetCore.Identity` | `core/Piranha.AspNetCore.Hosting` | 1 | 0 | 0 |
| `test/Piranha.AspNetCore.Identity.Tests` | `identity/Piranha.AspNetCore.Identity.SQLite` | 1 | 0 | 0 |

## Most imported first-party namespaces

| Namespace | Importing files | Declared in |
| --- | ---: | --- |
| `Piranha.Models` | 176 | `core/Piranha` |
| `Piranha` | 86 | `core/Piranha`, `data/Piranha.Data.EF` |
| `Piranha.Extend.Fields` | 51 | `core/Piranha` |
| `Piranha.Extend` | 34 | `core/Piranha` |
| `Piranha.Manager.Models` | 24 | `core/Piranha.Manager` |
| `Piranha.Repositories` | 20 | `core/Piranha`, `data/Piranha.Data.EF` |
| `Piranha.Services` | 19 | `core/Piranha`, `data/Piranha.Data.EF` |
| `Piranha.Cache` | 16 | `core/Piranha` |
| `Piranha.AttributeBuilder` | 14 | `core/Piranha.AttributeBuilder` |
| `Piranha.Data.EF.SQLite` | 13 | `data/Piranha.Data.EF.SQLite` |
| `Piranha.AspNetCore.Services` | 12 | `core/Piranha.AspNetCore` |
| `Piranha.Manager.Services` | 11 | `core/Piranha.Manager` |
| `Piranha.Data.EF.MySql` | 9 | `data/Piranha.Data.EF.MySql` |
| `Piranha.Data.EF.PostgreSql` | 9 | `data/Piranha.Data.EF.PostgreSql` |
| `Piranha.Data.EF.SQLServer` | 9 | `data/Piranha.Data.EF.SQLServer` |
| `Piranha.AspNetCore.Identity.Data` | 9 | `identity/Piranha.AspNetCore.Identity` |
| `Piranha.Extend.Blocks` | 8 | `core/Piranha` |
| `Piranha.Manager.Models.Content` | 8 | `core/Piranha.Manager` |
| `Piranha.Data` | 8 | `data/Piranha.Data.EF` |
| `Piranha.Runtime` | 6 | `core/Piranha` |

## Most imported external namespaces

| Namespace root | `using` directives |
| --- | ---: |
| `Microsoft.EntityFrameworkCore` | 678 |
| `System` | 202 |
| `Microsoft.AspNetCore` | 130 |
| `System.Diagnostics` | 112 |
| `Microsoft.Extensions` | 64 |
| `System.Collections` | 48 |
| `System.ComponentModel` | 46 |
| `Xunit` | 39 |
| `Newtonsoft.Json` | 29 |
| `System.Text` | 15 |
| `Npgsql.EntityFrameworkCore` | 12 |
| `System.Reflection` | 11 |
| `System.Dynamic` | 10 |
| `System.Security` | 7 |
| `System.Threading` | 5 |

## Cycles

- **Project references:** none (the project graph is acyclic).
- **Namespaces (production code, tests / examples / migrations left out):** 3 strongly connected group(s) and 2 direct two-way pair(s). A namespace cycle inside one assembly compiles, but it marks code that cannot be split into separate packages without first breaking the cycle.

  - Group of 2: `Piranha.Extend.Fields`, `Piranha.Models`
  - Group of 3: `Piranha.AspNetCore.Helpers`, `Piranha.AspNetCore.Models`, `Piranha.AspNetCore.Services`
  - Group of 2: `Piranha.Repositories`, `Piranha.Services`

  Direct two-way pairs (`A` imports `B` and `B` imports `A`):

  | A | B | A→B | B→A |
  | --- | --- | ---: | ---: |
  | `Piranha.Extend.Fields` | `Piranha.Models` | 5 | 4 |
  | `Piranha.Repositories` | `Piranha.Services` | 4 | 14 |

## Inheritance fan-in (base types with the most inheritors)

| Base type | Inheritors | First-party declaration |
| --- | ---: | --- |
| `Migration` | 100 | external (framework / package) |
| `Controller` | 19 | external (framework / package) |
| `BaseTestsAsync` | 19 | `test/Piranha.Tests/BaseTestsAsync.cs` |
| `PageModel` | 18 | external (framework / package) |
| `Page` | 17 | `core/Piranha.Manager.Localization/Page.cs`, `core/Piranha/Models/Page.cs` |
| `Exception` | 15 | external (framework / package) |
| `SimpleField` | 14 | `core/Piranha/Extend/Fields/SimpleField.cs` |
| `ISerializer` | 14 | `core/Piranha/Extend/ISerializer.cs` |
| `Block` | 12 | `core/Piranha/Extend/Block.cs`, `data/Piranha.Data.EF/Data/Block.cs` |
| `Post` | 12 | `core/Piranha.Manager.Localization/Post.cs`, `core/Piranha/Models/Post.cs` |
| `Attribute` | 11 | external (framework / package) |
| `ITranslatable` | 11 | `core/Piranha/Extend/ITranslatable.cs`, `data/Piranha.Data.EF/Data/ITranslatable.cs` |
| `ISearchable` | 9 | `core/Piranha/Extend/ISearchable.cs` |
| `ContentTypeBase` | 8 | `core/Piranha/Models/ContentTypeBase.cs`, `data/Piranha.Data.EF/Data/ContentTypeBase.cs` |
| `IDesignTimeDbContextFactory` | 8 | external (framework / package) |
| `ModelSnapshot` | 8 | external (framework / package) |
| `Db` | 8 | `data/Piranha.Data.EF/Db.cs`, `identity/Piranha.AspNetCore.Identity/Db.cs` |
| `IModule` | 7 | `core/Piranha/Extend/IModule.cs` |
| `IEquatable` | 7 | external (framework / package) |
| `IField` | 7 | `core/Piranha/Extend/IField.cs` |
| `List` | 6 | external (framework / package) |
| `IDisposable` | 6 | external (framework / package) |
| `ContentBase` | 6 | `core/Piranha/Models/ContentBase.cs`, `data/Piranha.Data.EF/Data/ContentBase.cs` |
| `MediaFieldBase` | 5 | `core/Piranha/Extend/Fields/MediaFieldBase.cs` |
| `SiteContent` | 5 | `core/Piranha/Models/SiteContent.cs` |
