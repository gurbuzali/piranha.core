# Codebase Intelligence Verification

mode: crg-only
have_graph: yes
have_sense: no (operator opted out: `.aura/settings.json` `codebase_intelligence.aura_sense.enabled = false`)
web_surface: absent (no JSP/JSF/Facelets pages; `aura web-surface-scan` found nothing to do)
_last_commit:9df96ffd33bf6b61a3f201f22a2528ff06486898
generated_at: 2026-12-09T19:15:12Z

## Engines

| Engine | Ran | Result |
| --- | --- | --- |
| code-review-graph | yes | 855 files, 903 types, 1746 functions; edges {'CALLS': 72426, 'CONTAINS': 3284, 'IMPORTS_FROM': 2064, 'INHERITS': 557} |
| aura-sense (semantic index) | no | opted out by the operator for this repository; no `aura-sense` command was run |
| C# INHERITS backfill (`aura crg-inherits-backfill`) | attempted | skipped itself with `maximum recursion depth exceeded` (non-fatal). CRG emitted the C# `INHERITS` edges natively (557), so nothing is missing |
| SCIP-Java (`aura scip-scan`, `auto`) | no | `state: skipped`, `reason: no-java-sources` |
| GitNexus | no | not enabled |
| web-surface producer | no | no server-rendered Java views in the repository |

Structural artifacts (`component-inventory.md`, `dependency-graph.json` + `.md`, `risk-areas.md`) are **graph-backed**. No artifact is semantic-only. `tech-debt-map.md` was produced (`mvp-only=false`).

Graph scope: `.code-review-graphignore` additionally excludes `core/Piranha.Manager/assets/dist/**` (committed gulp output) and `core/Piranha.Manager.TinyMCE/assets/tinymce/**` (vendored TinyMCE). `.cshtml` and `.resx` files have no CRG parser and are not in the graph.

## Completeness probes

| Probe | Result | Threshold | Verdict |
| --- | --- | --- | --- |
| Component inventory: 10 type declarations sampled from `.cs` source, namespace-qualified name present in `component-inventory.md` | 10 / 10 | >= 9 | PASS |
| Dependency graph: 10 `using` directives sampled from `.cs` source, matching `IMPORTS_FROM` edge present in `dependency-graph.json` | 10 / 10 | >= 9 | PASS |
| Risk areas: top 5 methods by resolved `CALLS` in-degree present in `risk-areas.md` | 5 / 5 | >= 4 | PASS |
| Tech debt map: fenced json parses, 25 items complete, every `source_artifacts.path` exists | see below | all | PASS |

The skill's probe recipes are written for Java (`package` / `import`); they were adapted to C# (`namespace` / `using`). Samples are drawn with a seed derived from the commit, so they are reproducible.

Whole-population check behind the dependency probe: 2039 of 2039 `using` directives in tracked `.cs` files have an `IMPORTS_FROM` edge.

### Sampled inventory entities

- `Piranha.Manager.Models.Content.BlockItemModel` (`core/Piranha.Manager/Models/Content/BlockItemModel.cs`): present
- `Piranha.Data.EF.PostgreSql.Migrations.MoveBlockParentId` (`data/Piranha.Data.EF.PostgreSql/Migrations/20190516105914_MoveBlockParentId.cs`): present
- `Piranha.Data.ContentBase` (`data/Piranha.Data.EF/Data/ContentBase.cs`): present
- `Piranha.Cache.ICache` (`core/Piranha/Cache/ICache.cs`): present
- `Piranha.Extend.Serializers.DateFieldSerializer` (`core/Piranha/Extend/Serializers/DateFieldSerializer.cs`): present
- `Piranha.Tests.ImageSharp.ProcessorTests` (`test/Piranha.Tests/ImageSharp/ProcessorTests.cs`): present
- `Piranha.Extend.Serializers.StringFieldSerializer` (`core/Piranha/Extend/Serializers/StringFieldSerializer.cs`): present
- `Piranha.Models.Language` (`core/Piranha/Models/Language.cs`): present
- `Piranha.Data.EF.MySql.Migrations.AddPostBlocks` (`data/Piranha.Data.EF.MySql/Migrations/20180514215842_AddPostBlocks.cs`): present
- `Piranha.Manager.Controllers.ConfigApiController` (`core/Piranha.Manager/Controllers/ConfigApiController.cs`): present

### Sampled import edges

- `test/Piranha.Tests/Fields.cs:13` `using Piranha.Extend`: present
- `core/Piranha.Manager/Controllers/PostApiController.cs:15` `using Piranha.Manager.Models`: present
- `data/Piranha.Data.EF/Services/Internal/ContentService.cs:13` `using Piranha.Data`: present
- `data/Piranha.Data.EF.MySql/Migrations/20171215130248_AddBlogging.cs:2` `using System`: present
- `data/Piranha.Data.EF.SQLServer/Migrations/20180531092411_AddMediaVersionExtension.cs:1` `using System.Diagnostics.CodeAnalysis`: present
- `data/Piranha.Data.EF.MySql/Migrations/20200306083932_AddPostInformation.Designer.cs:2` `using System`: present
- `data/Piranha.Data.EF/Data/PostField.cs:11` `using Newtonsoft.Json`: present
- `test/Piranha.Tests/Blocks.cs:14` `using Piranha.Services`: present
- `test/Piranha.Tests/MediaMgr.cs:11` `using Piranha.Runtime`: present
- `core/Piranha.Manager/Areas/Manager/Pages/PostPreview.cshtml.cs:13` `using Microsoft.AspNetCore.Authorization`: present

### Top-5 coupled methods

- `core/Piranha/Config.cs::Config.SetParam` (in-degree 19): present
- `core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs::PiranhaUrlExtensions.Url` (in-degree 17): present
- `core/Piranha/Services/Internal/ContentFactory.cs::ContentFactory.InitFieldAsync` (in-degree 11): present
- `core/Piranha/Runtime/MediaManager.cs::MediaTypeList.ContainsExtension` (in-degree 10): present
- `core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs::PiranhaUrlExtensions.AbsoluteUrlStart` (in-degree 9): present

## Grounding spot-checks

Five claims per structural artifact, re-read from the source file or re-queried from `graph.db`.

| Artifact | Claim | Check | Verdict |
| --- | --- | --- | --- |
| component-inventory.md | type `General` declared at `core/Piranha.Manager.Localization/General.cs:13` | source line names the type | PASS |
| component-inventory.md | type `ContentTypeRepository` declared at `data/Piranha.Data.EF/Repositories/ContentTypeRepository.cs:17` | source line names the type | PASS |
| component-inventory.md | type `MediaField` declared at `core/Piranha/Extend/Fields/MediaField.cs:18` | source line names the type | PASS |
| component-inventory.md | type `ImageSharpProcessor` declared at `core/Piranha.ImageSharp/ImageSharpProcessor.cs:17` | source line names the type | PASS |
| component-inventory.md | type `InitialCreate` declared at `data/Piranha.Data.EF.SQLServer/Migrations/20171129204436_InitialCreate.Designer.cs:14` | source line names the type | PASS |
| dependency-graph.json | `CommentTests` INHERITS `BaseTestsAsync` at `test/Piranha.Tests/Services/CommentTests.cs:40` | source line names the base type | PASS |
| dependency-graph.json | `ParamTestsMemoryCache` INHERITS `ParamTests` at `test/Piranha.Tests/Services/ParamTests.cs:19` | source line names the base type | PASS |
| dependency-graph.json | `SiteContent` INHERITS `SiteContentBase` at `core/Piranha/Models/SiteContent.cs:17` | source line names the base type | PASS |
| dependency-graph.json | `ContentBlock` INHERITS `BlockBase<ContentBlockField>` at `data/Piranha.Data.EF/Data/ContentBlock.cs:18` | source line names the base type | PASS |
| dependency-graph.json | `AudioBlock` INHERITS `Block` at `core/Piranha/Extend/Blocks/AudioBlock.cs:18` | source line names the base type | PASS |
| risk-areas.md | `Config.SetParam` in-degree 19 | `graph.db` re-query returns 19 | PASS |
| risk-areas.md | `PiranhaUrlExtensions.Url` in-degree 17 | `graph.db` re-query returns 17 | PASS |
| risk-areas.md | `ContentFactory.InitFieldAsync` in-degree 11 | `graph.db` re-query returns 11 | PASS |
| risk-areas.md | `MediaTypeList.ContainsExtension` in-degree 10 | `graph.db` re-query returns 10 | PASS |
| risk-areas.md | `PiranhaUrlExtensions.AbsoluteUrlStart` in-degree 9 | `graph.db` re-query returns 9 | PASS |

Ungrounded claims found: 0.

## Items needing human review

- **Call-graph coverage is low for C#.** 467 of 72426 `CALLS` edges resolve to a graph node; the rest are bare method names, mostly EF Core fluent calls in generated migrations. `risk-areas.md` adds referencing-file and inheritor counts for that reason and labels every row with its `_pedigree`.
- **Type-name collisions.** `Piranha.Models.*` and `Piranha.Data.*` share type names; rows marked `name-ambiguous` in `risk-areas.md` could not be attributed to a single declaration.
- **CRG C# naming quirk.** Some methods are named after their return type in the graph (for example `Task`, `WebApplicationBuilder`); file and line are correct.
- **No semantic index.** Conceptual "where is X" questions fall back to `rg` plus these artifacts until the operator enables aura-sense.
- **Advisory test-readiness** is in `test-infrastructure.md` / `.json`; the suite was not run during this scan.
