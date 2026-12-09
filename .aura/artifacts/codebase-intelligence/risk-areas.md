# Risk Areas

Source: `code-review-graph` at commit `9df96ffd33bf6b61a3f201f22a2528ff06486898`, scan mode **crg-only** (GitNexus not enabled, so labels are heuristic, not GitNexus LOW→CRITICAL scores).

> Method-level call edges only. Class-level Spring DI wiring is not surfaced by either CRG or GitNexus's static analysis. In this .NET codebase the same holds for `Microsoft.Extensions.DependencyInjection` registrations.

## How to read the scores

- **In-degree**: resolved `CALLS` edges into the type's own methods (CRG). Only 467 of 72426 C# call edges resolve to a node, so this is a **lower bound**, not a blast radius.
- **Referencing files**: number of other production `.cs` files (tests and generated migrations left out) that mention the type name as an identifier. A text signal added because the call graph is sparse. A name declared in several namespaces (`Page`, `Content`, `Block`, ...) is attributed to the declaration whose namespace the referencing file imports or sits in; when more than one declaration is in scope every one is counted and the row is marked `name-ambiguous`. A type whose name is also a common property or word (`Category`, `Security`, `User`, `Field`) is over-counted, because the match is on the identifier, not on the symbol.
- **Inheritors**: `INHERITS` edges whose target is this type name (CRG stores the bare base-type name; the same namespace-scope rule attributes it).
- **Thresholds** over 558 production C# types: HIGH when in-degree ≥ P95 of non-zero (19), or referencing files ≥ P99 (26), or inheritors ≥ 10. MEDIUM when in-degree ≥ P80 (9), or referencing files ≥ P95 (14), or inheritors ≥ 4, or `line_count` > 500, or `method_count` > 30.
- Test projects, `examples/` and the generated `Migrations/` classes are not ranked.

## Hub types

| Class | File | In-degree | Referencing files | Inheritors | line_count | method_count | Risk | Why | _pedigree |
| --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| `Piranha.IApi` | `core/Piranha/IApi.cs` | 0 | 56 | 1 | 72 | 0 | HIGH | refs>=P99 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.App` | `core/Piranha/App.cs` | 9 | 53 | 0 | 350 | 5 | HIGH | refs>=P99 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Data.Category` | `data/Piranha.Data.EF/Data/Category.cs` | 0 | 43 | 0 | 15 | 0 | HIGH | refs>=P99 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Manager.Permission` | `core/Piranha.Manager/Permissions.cs` | 0 | 29 | 0 | 108 | 1 | HIGH | refs>=P99 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference (name-ambiguous) |
| `Piranha.Models.PostBase` | `core/Piranha/Models/PostBase.cs` | 0 | 26 | 2 | 20 | 0 | HIGH | refs>=P99 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.IDb` | `data/Piranha.Data.EF/IDb.cs` | 0 | 26 | 2 | 212 | 3 | HIGH | refs>=P99 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference (name-ambiguous) |
| `Piranha.Extend.Field` | `core/Piranha/Extend/Field.cs` | 0 | 26 | 1 | 5 | 1 | HIGH | refs>=P99 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Manager.Localization.Security` | `core/Piranha.Manager.Localization/Security.cs` | 0 | 26 | 0 | 1 | 0 | HIGH | refs>=P99 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Extend.Block` | `core/Piranha/Extend/Block.cs` | 1 | 21 | 12 | 35 | 1 | HIGH | inheritors>=10 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Config` | `core/Piranha/Config.cs` | 19 | 18 | 0 | 256 | 4 | HIGH | in_degree>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Models.Page` | `core/Piranha/Models/Page.cs` | 0 | 18 | 16 | 2 | 0 | HIGH | inheritors>=10 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Extend.ISerializer` | `core/Piranha/Extend/ISerializer.cs` | 0 | 15 | 14 | 16 | 2 | HIGH | inheritors>=10 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Extend.Fields.SimpleField` | `core/Piranha/Extend/Fields/SimpleField.cs` | 5 | 12 | 14 | 81 | 3 | HIGH | inheritors>=10 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Models.Post` | `core/Piranha/Models/Post.cs` | 0 | 12 | 11 | 14 | 1 | HIGH | inheritors>=10 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Data.EF.Mapping.DataModelMapper` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 26 | 4 | 0 | 377 | 13 | HIGH | in_degree>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Services.ContentService` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 19 | 4 | 0 | 841 | 15 | HIGH | in_degree>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference (name-ambiguous) |
| `Piranha.Services.MediaService` | `core/Piranha/Services/Internal/MediaService.cs` | 24 | 1 | 0 | 674 | 13 | HIGH | in_degree>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Services.ContentFactory` | `core/Piranha/Services/Internal/ContentFactory.cs` | 19 | 1 | 0 | 584 | 14 | HIGH | in_degree>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `PiranhaUrlExtensions` | `core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs` | 29 | 0 | 0 | 315 | 6 | HIGH | in_degree>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Models.PageBase` | `core/Piranha/Models/PageBase.cs` | 0 | 24 | 2 | 39 | 0 | MEDIUM | refs>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Models.Media` | `core/Piranha/Models/Media.cs` | 0 | 24 | 0 | 13 | 0 | MEDIUM | refs>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Utils` | `core/Piranha/Utils.cs` | 2 | 23 | 0 | 977 | 15 | MEDIUM | refs>=P95, line_count>500 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference (name-ambiguous) |
| `Piranha.Models.Content` | `core/Piranha/Models/Content.cs` | 0 | 23 | 3 | 13 | 1 | MEDIUM | refs>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference (name-ambiguous) |
| `Piranha.AspNetCore.Identity.Data.User` | `identity/Piranha.AspNetCore.Identity/Data/User.cs` | 0 | 23 | 0 | 1 | 0 | MEDIUM | refs>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Extend.IField` | `core/Piranha/Extend/IField.cs` | 0 | 20 | 7 | 8 | 1 | MEDIUM | refs>=P95, inheritors>=4 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Api` | `core/Piranha/Api.cs` | 0 | 19 | 0 | 137 | 2 | MEDIUM | refs>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Extend.Fields.ImageField` | `core/Piranha/Extend/Fields/ImageField.cs` | 0 | 19 | 0 | 50 | 1 | MEDIUM | refs>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Cache.ICache` | `core/Piranha/Cache/ICache.cs` | 0 | 18 | 2 | 27 | 2 | MEDIUM | refs>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Manager.Models.StatusMessage` | `core/Piranha.Manager/Models/StatusMessage.cs` | 0 | 18 | 0 | 24 | 0 | MEDIUM | refs>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Models.Sitemap` | `core/Piranha/Models/Sitemap.cs` | 0 | 18 | 0 | 2 | 0 | MEDIUM | refs>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Models.Taxonomy` | `core/Piranha/Models/Taxonomy.cs` | 0 | 15 | 0 | 37 | 0 | MEDIUM | refs>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.PiranhaServiceBuilder` | `core/Piranha/PiranhaServiceBuilder.cs` | 0 | 15 | 0 | 21 | 1 | MEDIUM | refs>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Models.GenericContent` | `core/Piranha/Models/GenericContent.cs` | 0 | 14 | 2 | 12 | 0 | MEDIUM | refs>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Services.IContentFactory` | `core/Piranha/Services/IContentFactory.cs` | 0 | 14 | 1 | 71 | 8 | MEDIUM | refs>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Models.RedirectType` | `core/Piranha/Models/RedirectType.cs` | 0 | 14 | 0 | 5 | 0 | MEDIUM | refs>=P95 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Models.IDynamicContent` | `core/Piranha/Models/IDynamicContent.cs` | 0 | 13 | 4 | 7 | 0 | MEDIUM | inheritors>=4 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Data.ContentFieldBase` | `data/Piranha.Data.EF/Data/ContentFieldBase.cs` | 0 | 11 | 4 | 33 | 0 | MEDIUM | inheritors>=4 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Extend.ITranslatable` | `core/Piranha/Extend/ITranslatable.cs` | 0 | 10 | 8 | 1 | 0 | MEDIUM | inheritors>=4 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Extend.ISearchable` | `core/Piranha/Extend/ISearchable.cs` | 0 | 9 | 9 | 7 | 1 | MEDIUM | inheritors>=4 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Extend.IModule` | `core/Piranha/Extend/IModule.cs` | 0 | 9 | 7 | 37 | 1 | MEDIUM | inheritors>=4 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Models.ContentTypeBase` | `core/Piranha/Models/ContentTypeBase.cs` | 0 | 9 | 4 | 41 | 0 | MEDIUM | inheritors>=4 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference (name-ambiguous) |
| `Piranha.Models.SiteContent` | `core/Piranha/Models/SiteContent.cs` | 0 | 8 | 5 | 14 | 1 | MEDIUM | inheritors>=4 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Manager.Models.ContentEditModel` | `core/Piranha.Manager/Models/ContentEditModel.cs` | 0 | 7 | 4 | 131 | 0 | MEDIUM | inheritors>=4 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference (name-ambiguous) |
| `Piranha.Extend.Fields.MediaFieldBase` | `core/Piranha/Extend/Fields/MediaFieldBase.cs` | 3 | 5 | 5 | 107 | 4 | MEDIUM | inheritors>=4 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Extend.FieldSettingsAttribute` | `core/Piranha/Extend/FieldSettingsAttribute.cs` | 0 | 5 | 4 | 2 | 0 | MEDIUM | inheritors>=4 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Data.ContentTypeBase` | `data/Piranha.Data.EF/Data/ContentTypeBase.cs` | 0 | 5 | 4 | 28 | 0 | MEDIUM | inheritors>=4 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference (name-ambiguous) |
| `Piranha.AttributeBuilder.ContentTypeBaseAttribute` | `core/Piranha.AttributeBuilder/ContentTypeBaseAttribute.cs` | 0 | 4 | 4 | 17 | 0 | MEDIUM | inheritors>=4 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Services.PageService` | `core/Piranha/Services/Internal/PageService.cs` | 17 | 2 | 0 | 1072 | 20 | MEDIUM | in_degree>=P80, line_count>500 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Manager.Services.PageService` | `core/Piranha.Manager/Services/PageService.cs` | 16 | 2 | 0 | 863 | 19 | MEDIUM | in_degree>=P80, line_count>500 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.AttributeBuilder.ContentTypeBuilder` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 15 | 2 | 0 | 706 | 15 | MEDIUM | in_degree>=P80, line_count>500 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Services.PostService` | `core/Piranha/Services/Internal/PostService.cs` | 9 | 2 | 0 | 1014 | 22 | MEDIUM | in_degree>=P80, line_count>500 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Services.SiteService` | `core/Piranha/Services/Internal/SiteService.cs` | 9 | 2 | 0 | 543 | 10 | MEDIUM | in_degree>=P80, line_count>500 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Manager.Services.PostService` | `core/Piranha.Manager/Services/PostService.cs` | 5 | 2 | 0 | 680 | 7 | MEDIUM | line_count>500 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Manager.Services.ContentService` | `core/Piranha.Manager/Services/ContentService.cs` | 3 | 2 | 0 | 549 | 6 | MEDIUM | line_count>500 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Repositories.PageRepository` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 17 | 1 | 0 | 963 | 18 | MEDIUM | in_degree>=P80, line_count>500 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Repositories.ContentRepository` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 7 | 1 | 0 | 601 | 11 | MEDIUM | line_count>500 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Repositories.PostRepository` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 6 | 1 | 0 | 1076 | 19 | MEDIUM | line_count>500 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.AspNetCore.Http.RoutingMiddleware` | `core/Piranha.AspNetCore/Http/RoutingMiddleware.cs` | 3 | 1 | 0 | 528 | 4 | MEDIUM | line_count>500 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Manager.Controllers.PageApiController` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 11 | 0 | 0 | 358 | 16 | MEDIUM | in_degree>=P80 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.Runtime.MediaManager.MediaTypeList` | `core/Piranha/Runtime/MediaManager.cs` | 11 | 0 | 0 | 39 | 3 | MEDIUM | in_degree>=P80 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference |
| `Piranha.AspNetCore.Identity.Db` | `identity/Piranha.AspNetCore.Identity/Db.cs` | 2 | 0 | 4 | 105 | 3 | MEDIUM | inheritors>=4 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference (name-ambiguous) |
| `Piranha.Db` | `data/Piranha.Data.EF/Db.cs` | 1 | 0 | 8 | 535 | 3 | MEDIUM | inheritors>=4, line_count>500 | crg:CALLS-resolved + crg:INHERITS + text:identifier-reference (name-ambiguous) |

19 HIGH and 43 MEDIUM types in total; the table shows the first 62.

## Most-called methods (resolved CALLS in-degree)

| Method | File | In-degree | _pedigree |
| --- | --- | ---: | --- |
| `Config.SetParam` | `core/Piranha/Config.cs` | 19 | crg:CALLS-resolved |
| `PiranhaUrlExtensions.Url` | `core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs` | 17 | crg:CALLS-resolved |
| `ContentFactory.InitFieldAsync` | `core/Piranha/Services/Internal/ContentFactory.cs` | 11 | crg:CALLS-resolved |
| `MediaTypeList.ContainsExtension` | `core/Piranha/Runtime/MediaManager.cs` | 10 | crg:CALLS-resolved |
| `PiranhaUrlExtensions.AbsoluteUrlStart` | `core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs` | 9 | crg:CALLS-resolved |
| `MediaService.GetPublicUrl` | `core/Piranha/Services/Internal/MediaService.cs` | 9 | crg:CALLS-resolved |
| `PageRepository.MovePages` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 9 | crg:CALLS-resolved |
| `ContentService.DeserializeValue` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 9 | crg:CALLS-resolved |
| `PageService.GetById` | `core/Piranha.Manager/Services/PageService.cs` | 8 | crg:CALLS-resolved |
| `DataModelMapper.Map` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 8 | crg:CALLS-resolved |
| `DataModelMapper.MapContentBase` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 7 | crg:CALLS-resolved |
| `App.Init` | `core/Piranha/App.cs` | 6 | crg:CALLS-resolved |
| `MediaService.GetResourceName` | `core/Piranha/Services/Internal/MediaService.cs` | 6 | crg:CALLS-resolved |
| `PageService.EnsureSiteIdAsync` | `core/Piranha/Services/Internal/PageService.cs` | 6 | crg:CALLS-resolved |
| `PageRepository.GetById` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 6 | crg:CALLS-resolved |
| `Fields.Init` | `test/Piranha.Tests/Fields.cs` | 6 | crg:CALLS-resolved |
| `BlobStorage.GetResourceName` | `core/Piranha.Azure.BlobStorage/BlobStorage.cs` | 5 | crg:CALLS-resolved |
| `PageApiController.Save` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 5 | crg:CALLS-resolved |
| `PostApiController.Save` | `core/Piranha.Manager/Controllers/PostApiController.cs` | 5 | crg:CALLS-resolved |
| `PostService.GetById` | `core/Piranha.Manager/Services/PostService.cs` | 5 | crg:CALLS-resolved |
| `SiteService.GetByIdAsync` | `core/Piranha/Services/Internal/SiteService.cs` | 5 | crg:CALLS-resolved |
| `ContentTypeBuilder.GetRegions` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 4 | crg:CALLS-resolved |
| `ContentTypeService.CreateRegionAsync` | `core/Piranha.Manager/Services/ContentTypeService.cs` | 4 | crg:CALLS-resolved |
| `SimpleField.Equals` | `core/Piranha/Extend/Fields/SimpleField.cs` | 4 | crg:CALLS-resolved |
| `ContentFactory.CreateField` | `core/Piranha/Services/Internal/ContentFactory.cs` | 4 | crg:CALLS-resolved |

## Largest types

| Class | File | line_count | method_count | _pedigree |
| --- | --- | ---: | ---: | --- |
| `Piranha.Repositories.PostRepository` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 1076 | 19 | crg:node-span |
| `Piranha.Services.PageService` | `core/Piranha/Services/Internal/PageService.cs` | 1072 | 20 | crg:node-span |
| `Piranha.Services.PostService` | `core/Piranha/Services/Internal/PostService.cs` | 1014 | 22 | crg:node-span |
| `Piranha.Utils` | `core/Piranha/Utils.cs` | 977 | 15 | crg:node-span |
| `Piranha.Repositories.PageRepository` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 963 | 18 | crg:node-span |
| `Piranha.Manager.Services.PageService` | `core/Piranha.Manager/Services/PageService.cs` | 863 | 19 | crg:node-span |
| `Piranha.Services.ContentService` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 841 | 15 | crg:node-span |
| `Piranha.AttributeBuilder.ContentTypeBuilder` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 706 | 15 | crg:node-span |
| `Piranha.Manager.Services.PostService` | `core/Piranha.Manager/Services/PostService.cs` | 680 | 7 | crg:node-span |
| `Piranha.Services.MediaService` | `core/Piranha/Services/Internal/MediaService.cs` | 674 | 13 | crg:node-span |
| `Piranha.Repositories.ContentRepository` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 601 | 11 | crg:node-span |
| `Piranha.Services.ContentFactory` | `core/Piranha/Services/Internal/ContentFactory.cs` | 584 | 14 | crg:node-span |
| `Piranha.Manager.Services.ContentService` | `core/Piranha.Manager/Services/ContentService.cs` | 549 | 6 | crg:node-span |
| `Piranha.Services.SiteService` | `core/Piranha/Services/Internal/SiteService.cs` | 543 | 10 | crg:node-span |
| `Piranha.Db` | `data/Piranha.Data.EF/Db.cs` | 535 | 3 | crg:node-span |
| `Piranha.AspNetCore.Http.RoutingMiddleware` | `core/Piranha.AspNetCore/Http/RoutingMiddleware.cs` | 528 | 4 | crg:node-span |
| `Piranha.Runtime.HookManager` | `core/Piranha/Runtime/HookManager.cs` | 419 | 13 | crg:node-span |
| `Piranha.Data.EF.Mapping.DataModelMapper` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 377 | 13 | crg:node-span |
| `Piranha.Repositories.SiteRepository` | `data/Piranha.Data.EF/Repositories/SiteRepository.cs` | 373 | 9 | crg:node-span |
| `Piranha.Manager.Services.ContentTypeService` | `core/Piranha.Manager/Services/ContentTypeService.cs` | 370 | 9 | crg:node-span |

## Structural caveats the graph does not score

Each line is read from the artifact named in brackets; none of them is a graph metric.

- **One schema change means eight migrations.** `data/` holds four provider packages (`Piranha.Data.EF.MySql`, `.PostgreSql`, `.SQLServer`, `.SQLite`, 51 files each) and `identity/` four more (5 files each); every one carries its own `Migrations/` classes and model snapshot. A change to an entity in `data/Piranha.Data.EF/Data` or `identity/Piranha.AspNetCore.Identity/Data` needs a migration in each matching provider package. [`component-inventory.md` § Summary by project] `_pedigree: crg:node-census`
- **`core/Piranha` is the root of everything.** 18 of the other 26 projects reference it directly and 25 transitively, so a breaking change to a public type there reaches every package. [`dependency-graph.md` § Top inbound projects] `_pedigree: csproj:ProjectReference`
- **Two parallel model hierarchies with the same type names.** `Piranha.Models.*` (public API) and `Piranha.Data.*` (EF entities) both declare `Page`, `Post`, `Content`, `Block`, `Site`, `Media`, `Comment`, `ContentBase`, `ContentTypeBase` and more; `Piranha.Data.EF.Mapping.DataModelMapper` maps between them. A field added on one side and not the other compiles and silently drops data. [Hub types table: rows marked `name-ambiguous`; `DataModelMapper` row] `_pedigree: crg:node-census + crg:CALLS-resolved`
- **Static application state.** `Piranha.App` is a static singleton holding blocks, fields, modules, hooks, serializers and permissions; it is the second most referenced type. Code and tests that mutate it affect every later caller in the process. [Hub types table: `Piranha.App`] `_pedigree: text:identifier-reference`
- **The call graph under-reports.** Only resolved calls are counted and calls made through `IApi` service interfaces or dependency injection are not edges, so a LOW or absent row is not evidence of low impact. Confirm blast radius with a text search for the member name before changing a public member. [`dependency-graph.md` § Edge census] `_pedigree: crg:edge-census`
- **Views and resources are invisible here.** The 108 `.cshtml` views, 44 `.vue` components' templates and 468 `.resx` files are not parsed into call edges; a rename of a model property used only from a view is not caught by this graph. [`classification.json` `file_counts_by_extension`] `_pedigree: extension-census`
- **The Manager bundle is committed build output.** `core/Piranha.Manager/assets/dist` is produced by gulp from `assets/src` and embedded into the assembly; it is excluded from this graph, and a change under `assets/src` has no effect until the bundle is rebuilt. [`component-inventory.md` header; § Front-end modules] `_pedigree: repo-evidence`
