# Component Inventory

Source: `code-review-graph` structural graph (`.code-review-graph/graph.db`) at commit `9df96ffd33bf6b61a3f201f22a2528ff06486898`; scan mode **crg-only** (no semantic index).
Namespaces and the `class` / `interface` / `enum` / `struct` / `record` kind are read from the source line of each declaration, because CRG stores every type as `Class` and does not store C# namespaces.

- Files in graph: **855** · types: **903** · functions/methods: **1746**
- Excluded from the graph: `core/Piranha.Manager/assets/dist/**` (committed gulp build output) and `core/Piranha.Manager.TinyMCE/assets/tinymce/**` (vendored TinyMCE), see `.code-review-graphignore`.
- Not in the graph: `.cshtml` Razor views (108 files) and `.resx` resources (468 files); CRG has no parser for them.
- `line_count` is the declaration's line span; `method_count` is the number of methods CRG attached to the type. Property accessors and fields are not counted.
- Known CRG C# quirk: a method whose return type is the last identifier before its name on a wrapped signature can be named after its return type (for example `Task`, `WebApplicationBuilder`). Line numbers stay correct.

## Summary by project

| Project | SDK | Files | Classes | Interfaces | Enums | Structs/Records | Methods | Description |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| `(root)` |  | 2 | 0 | 0 | 0 | 0 | 0 |  |
| `core/Piranha` | Sdk | 220 | 173 | 50 | 9 | 0 | 533 | Core package for Piranha CMS for .NET Core |
| `core/Piranha.AspNetCore` | Sdk | 28 | 23 | 5 | 0 | 0 | 62 | Piranha CMS middleware components for AspNetCore |
| `core/Piranha.AspNetCore.Hosting` | Sdk | 5 | 5 | 0 | 0 | 0 | 8 | Basic tools for hosting Piranha CMS in an AspNetCore application |
| `core/Piranha.AttributeBuilder` | Sdk | 9 | 10 | 0 | 0 | 0 | 20 | Library for defining content types with Attributes |
| `core/Piranha.Azure.BlobStorage` | Sdk | 5 | 4 | 0 | 1 | 0 | 12 | Package for storing uploaded media assets on Azure Blob Storage |
| `core/Piranha.ImageSharp` | Sdk | 2 | 2 | 0 | 0 | 0 | 7 | Package for processing uploaded images using ImageSharp |
| `core/Piranha.Local.FileStorage` | Sdk | 6 | 5 | 0 | 1 | 0 | 13 | Package for storing uploaded media assets on disc |
| `core/Piranha.Manager` | Sdk.Razor | 173 | 124 | 1 | 2 | 1 | 203 | Manager panel for Piranha CMS for AspNetCore |
| `core/Piranha.Manager.LocalAuth` | Sdk.Razor | 4 | 3 | 1 | 1 | 0 | 7 |  |
| `core/Piranha.Manager.Localization` | Sdk | 14 | 14 | 0 | 0 | 0 | 1 | Localization for the Piranha CMS manager panel |
| `core/Piranha.Manager.TinyMCE` | Sdk.Razor | 4 | 3 | 0 | 0 | 0 | 6 | TinyMCE WYSIWYG Editor for Piranha CMS |
| `core/Piranha.WebApi` | Sdk | 8 | 8 | 0 | 0 | 0 | 22 | Web Api module for Piranha CMS |
| `data/Piranha.Data.EF` | Sdk | 75 | 69 | 6 | 1 | 0 | 170 | Data components for Entity Framework Core |
| `data/Piranha.Data.EF.MySql` | Sdk | 51 | 51 | 0 | 0 | 0 | 75 | Entity Framework Core migration package for MySql |
| `data/Piranha.Data.EF.PostgreSql` | Sdk | 51 | 51 | 0 | 0 | 0 | 75 | Entity Framework Core migration package for PostgreSQL |
| `data/Piranha.Data.EF.SQLServer` | Sdk | 51 | 51 | 0 | 0 | 0 | 75 | Data components for Entity Framework Core |
| `data/Piranha.Data.EF.SQLite` | Sdk | 51 | 51 | 0 | 0 | 0 | 75 | Entity Framework Core migration package for SQLite |
| `examples/MvcWeb` | Sdk.Web | 8 | 6 | 0 | 0 | 0 | 6 |  |
| `examples/RazorWeb` | Sdk.Web | 7 | 5 | 0 | 0 | 0 | 4 |  |
| `identity/Piranha.AspNetCore.Identity` | Sdk.Razor | 20 | 18 | 2 | 0 | 0 | 35 | Piranha CMS security provider for AspNetCore Identity |
| `identity/Piranha.AspNetCore.Identity.MySQL` | Sdk | 5 | 5 | 0 | 0 | 0 | 6 | Piranha CMS AspNetCore Identity provider for MySQL |
| `identity/Piranha.AspNetCore.Identity.PostgreSQL` | Sdk | 5 | 5 | 0 | 0 | 0 | 6 | Piranha CMS AspNetCore Identity provider for PostgreSQL |
| `identity/Piranha.AspNetCore.Identity.SQLServer` | Sdk | 5 | 5 | 0 | 0 | 0 | 6 | Piranha CMS AspNetCore Identity provider for SQLServer |
| `identity/Piranha.AspNetCore.Identity.SQLite` | Sdk | 5 | 5 | 0 | 0 | 0 | 6 | Piranha CMS AspNetCore Identity provider for SQLite |
| `test/Piranha.AspNetCore.Identity.Tests` | Sdk | 1 | 1 | 0 | 0 | 0 | 1 |  |
| `test/Piranha.Manager.Tests` | Sdk | 1 | 1 | 0 | 0 | 0 | 2 |  |
| `test/Piranha.Tests` | Sdk | 39 | 120 | 2 | 2 | 0 | 310 |  |

## core/Piranha

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.Api` | `core/Piranha/Api.cs` | 20-156 | 137 | 2 |
| class | `Piranha.App` | `core/Piranha/App.cs` | 23-372 | 350 | 5 |
| enum | `Piranha.Cache.CacheLevel` | `core/Piranha/Cache/CacheLevel.cs` | 16-34 | 19 | 0 |
| interface | `Piranha.Cache.ICache` | `core/Piranha/Cache/ICache.cs` | 16-42 | 27 | 2 |
| class | `Piranha.Cache.DistributedCache` | `core/Piranha/Cache/Internal/DistributedCache.cs` | 17-58 | 42 | 3 |
| class | `Piranha.Cache.MemoryCache` | `core/Piranha/Cache/Internal/MemoryCache.cs` | 16-52 | 37 | 3 |
| class | `Piranha.Config` | `core/Piranha/Config.cs` | 19-274 | 256 | 4 |
| class | `Piranha.Extend.Block` | `core/Piranha/Extend/Block.cs` | 16-50 | 35 | 1 |
| class | `Piranha.Extend.BlockGroup` | `core/Piranha/Extend/BlockGroup.cs` | 16-22 | 7 | 0 |
| class | `Piranha.Extend.BlockGroupTypeAttribute` | `core/Piranha/Extend/BlockGroupTypeAttribute.cs` | 18-34 | 17 | 1 |
| class | `Piranha.Extend.BlockItemTypeAttribute` | `core/Piranha/Extend/BlockItemTypeAttribute.cs` | 16-37 | 22 | 1 |
| class | `Piranha.Extend.BlockTypeAttribute` | `core/Piranha/Extend/BlockTypeAttribute.cs` | 18-94 | 77 | 0 |
| class | `Piranha.Extend.Blocks.AudioBlock` | `core/Piranha/Extend/Blocks/AudioBlock.cs` | 18-36 | 19 | 1 |
| class | `Piranha.Extend.Blocks.ColumnBlock` | `core/Piranha/Extend/Blocks/ColumnBlock.cs` | 19-43 | 25 | 1 |
| class | `Piranha.Extend.Blocks.ContentBlock` | `core/Piranha/Extend/Blocks/ContentBlock.cs` | 18-35 | 18 | 1 |
| class | `Piranha.Extend.Blocks.HtmlBlock` | `core/Piranha/Extend/Blocks/HtmlBlock.cs` | 19-57 | 39 | 2 |
| enum | `Piranha.Extend.Blocks.ImageAspect` | `core/Piranha/Extend/Blocks/ImageAspect.cs` | 16-38 | 23 | 0 |
| class | `Piranha.Extend.Blocks.ImageBlock` | `core/Piranha/Extend/Blocks/ImageBlock.cs` | 18-40 | 23 | 1 |
| class | `Piranha.Extend.Blocks.ImageGalleryBlock` | `core/Piranha/Extend/Blocks/ImageGalleryBlock.cs` | 16-18 | 3 | 0 |
| class | `Piranha.Extend.Blocks.MarkdownBlock` | `core/Piranha/Extend/Blocks/MarkdownBlock.cs` | 19-59 | 41 | 2 |
| class | `Piranha.Extend.Blocks.PageBlock` | `core/Piranha/Extend/Blocks/PageBlock.cs` | 18-35 | 18 | 1 |
| class | `Piranha.Extend.Blocks.PostBlock` | `core/Piranha/Extend/Blocks/PostBlock.cs` | 18-35 | 18 | 1 |
| class | `Piranha.Extend.Blocks.QuoteBlock` | `core/Piranha/Extend/Blocks/QuoteBlock.cs` | 18-46 | 29 | 2 |
| class | `Piranha.Extend.Blocks.SeparatorBlock` | `core/Piranha/Extend/Blocks/SeparatorBlock.cs` | 16-24 | 9 | 1 |
| class | `Piranha.Extend.Blocks.TextBlock` | `core/Piranha/Extend/Blocks/TextBlock.cs` | 18-50 | 33 | 2 |
| class | `Piranha.Extend.Blocks.VideoBlock` | `core/Piranha/Extend/Blocks/VideoBlock.cs` | 18-36 | 19 | 1 |
| class | `Piranha.Extend.ContentGroupAttribute` | `core/Piranha/Extend/ContentGroupAttribute.cs` | 16-53 | 38 | 0 |
| class | `Piranha.Extend.DefaultMarkdown` | `core/Piranha/Extend/DefaultMarkdown.cs` | 16-32 | 17 | 1 |
| class | `Piranha.Extend.Field` | `core/Piranha/Extend/Field.cs` | 16-20 | 5 | 1 |
| class | `Piranha.Extend.FieldAttribute` | `core/Piranha/Extend/FieldAttribute.cs` | 18-46 | 29 | 0 |
| class | `Piranha.Extend.FieldSettingsAttribute` | `core/Piranha/Extend/FieldSettingsAttribute.cs` | 16-17 | 2 | 0 |
| class | `Piranha.Extend.FieldTypeAttribute` | `core/Piranha/Extend/FieldTypeAttribute.cs` | 16-34 | 19 | 0 |
| class | `Piranha.Extend.Fields.ArchivePageField` | `core/Piranha/Extend/Fields/ArchivePageField.cs` | 16-17 | 2 | 0 |
| class | `Piranha.Extend.Fields.AudioField` | `core/Piranha/Extend/Fields/AudioField.cs` | 18-51 | 34 | 0 |
| class | `Piranha.Extend.Fields.CheckBoxField` | `core/Piranha/Extend/Fields/CheckBoxField.cs` | 16-36 | 21 | 0 |
| class | `Piranha.Extend.Fields.ColorField` | `core/Piranha/Extend/Fields/ColorField.cs` | 16-36 | 21 | 0 |
| class | `Piranha.Extend.Fields.ContentField` | `core/Piranha/Extend/Fields/ContentField.cs` | 16-140 | 125 | 4 |
| class | `Piranha.Extend.Fields.DataSelectField` | `core/Piranha/Extend/Fields/DataSelectField.cs` | 19-113 | 95 | 2 |
| class | `Piranha.Extend.Fields.DataSelectFieldItem` | `core/Piranha/Extend/Fields/DataSelectField.cs` | 118-129 | 12 | 0 |
| class | `Piranha.Extend.Fields.DataSelectFieldBase` | `core/Piranha/Extend/Fields/DataSelectField.cs` | 134-152 | 19 | 1 |
| class | `Piranha.Extend.Fields.DateField` | `core/Piranha/Extend/Fields/DateField.cs` | 16-27 | 12 | 0 |
| class | `Piranha.Extend.Fields.DocumentField` | `core/Piranha/Extend/Fields/DocumentField.cs` | 18-51 | 34 | 0 |
| class | `Piranha.Extend.Fields.HtmlField` | `core/Piranha/Extend/Fields/HtmlField.cs` | 18-60 | 43 | 2 |
| class | `Piranha.Extend.Fields.ImageField` | `core/Piranha/Extend/Fields/ImageField.cs` | 18-67 | 50 | 1 |
| class | `Piranha.Extend.Fields.MarkdownField` | `core/Piranha/Extend/Fields/MarkdownField.cs` | 16-51 | 36 | 2 |
| class | `Piranha.Extend.Fields.MediaField` | `core/Piranha/Extend/Fields/MediaField.cs` | 18-51 | 34 | 0 |
| class | `Piranha.Extend.Fields.MediaFieldBase` | `core/Piranha/Extend/Fields/MediaFieldBase.cs` | 17-123 | 107 | 4 |
| class | `Piranha.Extend.Fields.NumberField` | `core/Piranha/Extend/Fields/NumberField.cs` | 16-36 | 21 | 0 |
| class | `Piranha.Extend.Fields.PageField` | `core/Piranha/Extend/Fields/PageField.cs` | 16-154 | 139 | 5 |
| class | `Piranha.Extend.Fields.PostField` | `core/Piranha/Extend/Fields/PostField.cs` | 16-159 | 144 | 5 |
| class | `Piranha.Extend.Fields.ReadonlyField` | `core/Piranha/Extend/Fields/ReadonlyField.cs` | 16-36 | 21 | 0 |
| class | `Piranha.Extend.Fields.SelectField` | `core/Piranha/Extend/Fields/SelectField.cs` | 18-197 | 180 | 6 |
| class | `Piranha.Extend.Fields.SelectFieldBase` | `core/Piranha/Extend/Fields/SelectFieldBase.cs` | 18-47 | 30 | 2 |
| class | `Piranha.Extend.Fields.SelectFieldItem` | `core/Piranha/Extend/Fields/SelectFieldItem.cs` | 16-27 | 12 | 0 |
| class | `Piranha.Extend.Fields.Settings.ColorFieldSettingsAttribute` | `core/Piranha/Extend/Fields/Settings/ColorFieldSettingsAttribute.cs` | 16-28 | 13 | 0 |
| class | `Piranha.Extend.Fields.Settings.ContentFieldSettingsAttribute` | `core/Piranha/Extend/Fields/Settings/ContentFieldSettingsAttribute.cs` | 16-23 | 8 | 0 |
| class | `Piranha.Extend.Fields.Settings.StringFieldSettingsAttribute` | `core/Piranha/Extend/Fields/Settings/StringFieldSettingsAttribute.cs` | 16-29 | 14 | 0 |
| class | `Piranha.Extend.Fields.Settings.TextFieldSettingsAttribute` | `core/Piranha/Extend/Fields/Settings/TextFieldSettingsAttribute.cs` | 16-29 | 14 | 0 |
| class | `Piranha.Extend.Fields.SimpleField` | `core/Piranha/Extend/Fields/SimpleField.cs` | 17-97 | 81 | 3 |
| class | `Piranha.Extend.Fields.StringField` | `core/Piranha/Extend/Fields/StringField.cs` | 16-42 | 27 | 1 |
| class | `Piranha.Extend.Fields.TextField` | `core/Piranha/Extend/Fields/TextField.cs` | 16-42 | 27 | 1 |
| class | `Piranha.Extend.Fields.VideoField` | `core/Piranha/Extend/Fields/VideoField.cs` | 18-51 | 34 | 0 |
| interface | `Piranha.Extend.IField` | `core/Piranha/Extend/IField.cs` | 16-23 | 8 | 1 |
| interface | `Piranha.Extend.IMarkdown` | `core/Piranha/Extend/IMarkdown.cs` | 16-24 | 9 | 1 |
| interface | `Piranha.Extend.IModule` | `core/Piranha/Extend/IModule.cs` | 16-52 | 37 | 1 |
| interface | `Piranha.Extend.ISearchable` | `core/Piranha/Extend/ISearchable.cs` | 16-22 | 7 | 1 |
| interface | `Piranha.Extend.ISerializer` | `core/Piranha/Extend/ISerializer.cs` | 16-31 | 16 | 2 |
| interface | `Piranha.Extend.ITranslatable` | `core/Piranha/Extend/ITranslatable.cs` | 16-16 | 1 | 0 |
| class | `Piranha.Extend.RegionAttribute` | `core/Piranha/Extend/RegionAttribute.cs` | 18-69 | 52 | 0 |
| class | `Piranha.Extend.Serializers.AudioFieldSerializer` | `core/Piranha/Extend/Serializers/AudioFieldSerializer.cs` | 18-38 | 21 | 2 |
| class | `Piranha.Extend.Serializers.CheckBoxFieldSerializer` | `core/Piranha/Extend/Serializers/CheckBoxFieldSerializer.cs` | 17-37 | 21 | 2 |
| class | `Piranha.Extend.Serializers.ContentFieldSerializer` | `core/Piranha/Extend/Serializers/ContentFieldSerializer.cs` | 18-38 | 21 | 2 |
| class | `Piranha.Extend.Serializers.DataSelectFieldSerializer` | `core/Piranha/Extend/Serializers/DataSelectFieldSerializer.cs` | 19-51 | 33 | 2 |
| class | `Piranha.Extend.Serializers.DateFieldSerializer` | `core/Piranha/Extend/Serializers/DateFieldSerializer.cs` | 18-54 | 37 | 2 |
| class | `Piranha.Extend.Serializers.DocumentFieldSerializer` | `core/Piranha/Extend/Serializers/DocumentFieldSerializer.cs` | 18-38 | 21 | 2 |
| class | `Piranha.Extend.Serializers.ImageFieldSerializer` | `core/Piranha/Extend/Serializers/ImageFieldSerializer.cs` | 18-38 | 21 | 2 |
| class | `Piranha.Extend.Serializers.IntegerFieldSerializer` | `core/Piranha/Extend/Serializers/IntegerFieldSerializer.cs` | 17-53 | 37 | 2 |
| class | `Piranha.Extend.Serializers.MediaFieldSerializer` | `core/Piranha/Extend/Serializers/MediaFieldSerializer.cs` | 18-38 | 21 | 2 |
| class | `Piranha.Extend.Serializers.PageFieldSerializer` | `core/Piranha/Extend/Serializers/PageFieldSerializer.cs` | 18-38 | 21 | 2 |
| class | `Piranha.Extend.Serializers.PostFieldSerializer` | `core/Piranha/Extend/Serializers/PostFieldSerializer.cs` | 18-38 | 21 | 2 |
| class | `Piranha.Extend.Serializers.SelectFieldSerializer` | `core/Piranha/Extend/Serializers/SelectFieldSerializer.cs` | 19-51 | 33 | 2 |
| class | `Piranha.Extend.Serializers.StringFieldSerializer` | `core/Piranha/Extend/Serializers/StringFieldSerializer.cs` | 17-37 | 21 | 2 |
| class | `Piranha.Extend.Serializers.VideoFieldSerializer` | `core/Piranha/Extend/Serializers/VideoFieldSerializer.cs` | 18-38 | 21 | 2 |
| class | `PiranhaDistributedCacheExtensions` | `core/Piranha/Extensions/PiranhaDistributedCacheExtensions.cs` | 19-48 | 30 | 2 |
| class | `PiranhaExtensions` | `core/Piranha/Extensions/PiranhaExtensions.cs` | 14-41 | 28 | 2 |
| class | `PiranhaMemoryCacheExtensions` | `core/Piranha/Extensions/PiranhaMemoryCacheExtensions.cs` | 19-47 | 29 | 2 |
| class | `PiranhaStartupExtensions` | `core/Piranha/Extensions/PiranhaStartupExtensions.cs` | 16-32 | 17 | 1 |
| interface | `Piranha.IApi` | `core/Piranha/IApi.cs` | 18-89 | 72 | 0 |
| interface | `Piranha.IImageProcessor` | `core/Piranha/IImageProcessor.cs` | 16-72 | 57 | 5 |
| interface | `Piranha.ISearch` | `core/Piranha/ISearch.cs` | 18-45 | 28 | 1 |
| interface | `Piranha.IStorage` | `core/Piranha/IStorage.cs` | 18-41 | 24 | 3 |
| interface | `Piranha.IStorageSession` | `core/Piranha/IStorageSession.cs` | 18-55 | 38 | 3 |
| class | `Piranha.Models.Alias` | `core/Piranha/Models/Alias.cs` | 15-57 | 43 | 0 |
| enum | `Piranha.Models.BlockDisplayMode` | `core/Piranha/Models/BlockDisplayMode.cs` | 13-18 | 6 | 0 |
| class | `Piranha.Models.Comment` | `core/Piranha/Models/Comment.cs` | 18-87 | 70 | 0 |
| class | `Piranha.Models.Content` | `core/Piranha/Models/Content.cs` | 17-29 | 13 | 1 |
| class | `Piranha.Models.ContentBase` | `core/Piranha/Models/ContentBase.cs` | 18-54 | 37 | 0 |
| class | `Piranha.Models.ContentGroup` | `core/Piranha/Models/ContentGroup.cs` | 18-52 | 35 | 0 |
| class | `Piranha.Models.ContentInfo` | `core/Piranha/Models/ContentInfo.cs` | 17-18 | 2 | 0 |
| class | `Piranha.Models.ContentType` | `core/Piranha/Models/ContentType.cs` | 15-85 | 71 | 1 |
| class | `Piranha.Models.ContentTypeBase` | `core/Piranha/Models/ContentTypeBase.cs` | 18-58 | 41 | 0 |
| class | `Piranha.Models.ContentTypeEditor` | `core/Piranha/Models/ContentTypeEditor.cs` | 16-33 | 18 | 0 |
| class | `Piranha.Models.ContentTypeField` | `core/Piranha/Models/ContentTypeField.cs` | 13-52 | 40 | 0 |
| class | `Piranha.Models.ContentTypeRegion` | `core/Piranha/Models/ContentTypeRegion.cs` | 13-73 | 61 | 0 |
| class | `Piranha.Models.ContentTypeRoute` | `core/Piranha/Models/ContentTypeRoute.cs` | 13-33 | 21 | 0 |
| class | `Piranha.Models.DynamicContent` | `core/Piranha/Models/DynamicContent.cs` | 18-40 | 23 | 0 |
| class | `Piranha.Models.DynamicPage` | `core/Piranha/Models/DynamicPage.cs` | 18-25 | 8 | 0 |
| class | `Piranha.Models.DynamicPost` | `core/Piranha/Models/DynamicPost.cs` | 18-25 | 8 | 0 |
| class | `Piranha.Models.DynamicSiteContent` | `core/Piranha/Models/DynamicSiteContent.cs` | 18-25 | 8 | 0 |
| enum | `Piranha.Models.EditorWidth` | `core/Piranha/Models/EditorWidth.cs` | 13-17 | 5 | 0 |
| enum | `Piranha.Models.FieldOption` | `core/Piranha/Models/FieldOption.cs` | 17-21 | 5 | 0 |
| class | `Piranha.Models.GenericContent` | `core/Piranha/Models/GenericContent.cs` | 18-29 | 12 | 0 |
| class | `Piranha.Models.GenericPage` | `core/Piranha/Models/GenericPage.cs` | 17-30 | 14 | 1 |
| interface | `Piranha.Models.IBlockContent` | `core/Piranha/Models/IBlockContent.cs` | 13-19 | 7 | 0 |
| interface | `Piranha.Models.ICategorizedContent` | `core/Piranha/Models/ICategorizedContent.cs` | 16-22 | 7 | 0 |
| interface | `Piranha.Models.ICommentModel` | `core/Piranha/Models/ICommentModel.cs` | 16-23 | 8 | 0 |
| interface | `Piranha.Models.IContentInfo` | `core/Piranha/Models/IContentInfo.cs` | 17-17 | 1 | 0 |
| interface | `Piranha.Models.IDynamicContent` | `core/Piranha/Models/IDynamicContent.cs` | 13-19 | 7 | 0 |
| interface | `Piranha.Models.IMeta` | `core/Piranha/Models/IMeta.cs` | 15-66 | 52 | 0 |
| interface | `Piranha.Models.ITypeModel` | `core/Piranha/Models/IModel.cs` | 13-19 | 7 | 0 |
| interface | `Piranha.Models.IRegionList` | `core/Piranha/Models/IRegionList.cs` | 16-43 | 28 | 2 |
| interface | `Piranha.Models.ITaggedContent` | `core/Piranha/Models/ITaggedContent.cs` | 16-22 | 7 | 0 |
| class | `Piranha.Models.Language` | `core/Piranha/Models/Language.cs` | 15-38 | 24 | 0 |
| class | `Piranha.Models.Media` | `core/Piranha/Models/Media.cs` | 15-27 | 13 | 0 |
| class | `Piranha.Models.MediaBase` | `core/Piranha/Models/MediaBase.cs` | 15-96 | 82 | 0 |
| class | `Piranha.Models.MediaContent` | `core/Piranha/Models/MediaContent.cs` | 16-34 | 19 | 0 |
| class | `Piranha.Models.BinaryMediaContent` | `core/Piranha/Models/MediaContent.cs` | 39-45 | 7 | 0 |
| class | `Piranha.Models.StreamMediaContent` | `core/Piranha/Models/MediaContent.cs` | 50-56 | 7 | 0 |
| class | `Piranha.Models.MediaFolder` | `core/Piranha/Models/MediaFolder.cs` | 15-45 | 31 | 0 |
| class | `Piranha.Models.MediaFolderSimple` | `core/Piranha/Models/MediaFolder.cs` | 47-61 | 15 | 0 |
| class | `Piranha.Models.MediaStructure` | `core/Piranha/Models/MediaStructure.cs` | 13-25 | 13 | 0 |
| class | `Piranha.Models.MediaStructureItem` | `core/Piranha/Models/MediaStructureItem.cs` | 13-43 | 31 | 1 |
| enum | `Piranha.Models.MediaType` | `core/Piranha/Models/MediaType.cs` | 13-21 | 9 | 0 |
| class | `Piranha.Models.MediaVersion` | `core/Piranha/Models/MediaVersion.cs` | 13-40 | 28 | 0 |
| class | `Piranha.Models.Page` | `core/Piranha/Models/Page.cs` | 16-17 | 2 | 0 |
| class | `Piranha.Models.PageBase` | `core/Piranha/Models/PageBase.cs` | 18-56 | 39 | 0 |
| class | `Piranha.Models.PageComment` | `core/Piranha/Models/PageComment.cs` | 16-17 | 2 | 0 |
| class | `Piranha.Models.PageInfo` | `core/Piranha/Models/PageInfo.cs` | 17-18 | 2 | 0 |
| class | `Piranha.Models.PageType` | `core/Piranha/Models/PageType.cs` | 13-77 | 65 | 1 |
| class | `Piranha.Models.Param` | `core/Piranha/Models/Param.cs` | 18-53 | 36 | 0 |
| class | `Piranha.Models.Post` | `core/Piranha/Models/Post.cs` | 17-30 | 14 | 1 |
| class | `Piranha.Models.PostArchive` | `core/Piranha/Models/PostArchive.cs` | 16-58 | 43 | 0 |
| class | `Piranha.Models.PostBase` | `core/Piranha/Models/PostBase.cs` | 18-37 | 20 | 0 |
| class | `Piranha.Models.PostComment` | `core/Piranha/Models/PostComment.cs` | 16-17 | 2 | 0 |
| class | `Piranha.Models.PostInfo` | `core/Piranha/Models/PostInfo.cs` | 17-18 | 2 | 0 |
| class | `Piranha.Models.PostType` | `core/Piranha/Models/PostType.cs` | 13-66 | 54 | 1 |
| enum | `Piranha.Models.RedirectType` | `core/Piranha/Models/RedirectType.cs` | 13-17 | 5 | 0 |
| enum | `Piranha.Models.RegionDisplayMode` | `core/Piranha/Models/RegionDisplayMode.cs` | 13-18 | 6 | 0 |
| class | `Piranha.Models.RegionList` | `core/Piranha/Models/RegionList.cs` | 17-50 | 34 | 1 |
| class | `Piranha.Models.RoutedContentBase` | `core/Piranha/Models/RoutedContentBase.cs` | 19-146 | 128 | 0 |
| class | `Piranha.Models.Site` | `core/Piranha/Models/Site.cs` | 16-85 | 70 | 0 |
| class | `Piranha.Models.SiteContent` | `core/Piranha/Models/SiteContent.cs` | 17-30 | 14 | 1 |
| class | `Piranha.Models.SiteContentBase` | `core/Piranha/Models/SiteContentBase.cs` | 16-17 | 2 | 0 |
| class | `Piranha.Models.SiteType` | `core/Piranha/Models/SiteType.cs` | 13-42 | 30 | 1 |
| class | `Piranha.Models.Sitemap` | `core/Piranha/Models/Sitemap.cs` | 13-14 | 2 | 0 |
| class | `Piranha.Models.SitemapItem` | `core/Piranha/Models/SitemapItem.cs` | 13-128 | 116 | 2 |
| class | `Piranha.Models.Structure` | `core/Piranha/Models/Structure.cs` | 16-115 | 100 | 3 |
| class | `Piranha.Models.StructureItem` | `core/Piranha/Models/StructureItem.cs` | 16-35 | 20 | 0 |
| class | `Piranha.Models.Taxonomy` | `core/Piranha/Models/Taxonomy.cs` | 15-51 | 37 | 0 |
| enum | `Piranha.Models.TaxonomyType` | `core/Piranha/Models/TaxonomyType.cs` | 16-31 | 16 | 0 |
| class | `Piranha.Models.TranslationStatus` | `core/Piranha/Models/TranslationStatus.cs` | 16-66 | 51 | 0 |
| class | `Piranha.Models.TranslationStatus.TranslationStatusItem` | `core/Piranha/Models/TranslationStatus.cs` | 22-40 | 19 | 0 |
| class | `Piranha.Models.TranslationSummary` | `core/Piranha/Models/TranslationSummary.cs` | 16-43 | 28 | 0 |
| class | `Piranha.PiranhaServiceBuilder` | `core/Piranha/PiranhaServiceBuilder.cs` | 18-38 | 21 | 1 |
| interface | `Piranha.Repositories.IAliasRepository` | `core/Piranha/Repositories/IAliasRepository.cs` | 15-59 | 45 | 5 |
| interface | `Piranha.Repositories.IArchiveRepository` | `core/Piranha/Repositories/IArchiveRepository.cs` | 13-40 | 28 | 2 |
| interface | `Piranha.Repositories.IContentGroupRepository` | `core/Piranha/Repositories/IContentGroupRepository.cs` | 15-42 | 28 | 3 |
| interface | `Piranha.Repositories.IContentRepository` | `core/Piranha/Repositories/IContentRepository.cs` | 15-76 | 62 | 7 |
| interface | `Piranha.Repositories.IContentTypeRepository` | `core/Piranha/Repositories/IContentTypeRepository.cs` | 15-49 | 35 | 4 |
| interface | `Piranha.Repositories.ILanguageRepository` | `core/Piranha/Repositories/ILanguageRespository.cs` | 15-48 | 34 | 4 |
| interface | `Piranha.Repositories.IMediaRepository` | `core/Piranha/Repositories/IMediaRepository.cs` | 15-98 | 84 | 7 |
| interface | `Piranha.Repositories.IPageRepository` | `core/Piranha/Repositories/IPageRepository.cs` | 15-166 | 152 | 15 |
| interface | `Piranha.Repositories.IPageTypeRepository` | `core/Piranha/Repositories/IPageTypeRepository.cs` | 15-42 | 28 | 3 |
| interface | `Piranha.Repositories.IParamRepository` | `core/Piranha/Repositories/IParamRepository.cs` | 15-49 | 35 | 4 |
| interface | `Piranha.Repositories.IPostRepository` | `core/Piranha/Repositories/IPostRepository.cs` | 15-190 | 176 | 17 |
| interface | `Piranha.Repositories.IPostTypeRepository` | `core/Piranha/Repositories/IPostTypeRepository.cs` | 15-42 | 28 | 3 |
| interface | `Piranha.Repositories.ISiteRepository` | `core/Piranha/Repositories/ISiteRepository.cs` | 15-87 | 73 | 7 |
| interface | `Piranha.Repositories.ISiteTypeRepository` | `core/Piranha/Repositories/ISiteTypeRepository.cs` | 15-42 | 28 | 3 |
| class | `Piranha.Runtime.AppBlock` | `core/Piranha/Runtime/AppBlock.cs` | 15-69 | 55 | 0 |
| class | `Piranha.Runtime.AppBlockList` | `core/Piranha/Runtime/AppBlockList.cs` | 17-126 | 110 | 3 |
| class | `Piranha.Runtime.AppDataItem` | `core/Piranha/Runtime/AppDataItem.cs` | 16-27 | 12 | 0 |
| class | `Piranha.Runtime.AppDataList` | `core/Piranha/Runtime/AppDataList.cs` | 15-118 | 104 | 5 |
| class | `Piranha.Runtime.AppField` | `core/Piranha/Runtime/AppField.cs` | 13-35 | 23 | 0 |
| class | `Piranha.Runtime.AppFieldList` | `core/Piranha/Runtime/AppFieldList.cs` | 16-71 | 56 | 3 |
| class | `Piranha.Runtime.AppInitMethod` | `core/Piranha/Runtime/AppInitMethod.cs` | 15-50 | 36 | 1 |
| class | `Piranha.Runtime.AppMethod` | `core/Piranha/Runtime/AppMethod.cs` | 16-57 | 42 | 1 |
| class | `Piranha.Runtime.AppModule` | `core/Piranha/Runtime/AppModule.cs` | 15-21 | 7 | 0 |
| class | `Piranha.Runtime.AppModuleList` | `core/Piranha/Runtime/AppModuleList.cs` | 15-42 | 28 | 2 |
| class | `Piranha.Runtime.CachedList` | `core/Piranha/Runtime/CachedList.cs` | 15-51 | 37 | 2 |
| class | `Piranha.Runtime.HookManager` | `core/Piranha/Runtime/HookManager.cs` | 15-433 | 419 | 13 |
| class | `Piranha.Runtime.HookManager.ServiceHooks` | `core/Piranha/Runtime/HookManager.cs` | 20-80 | 61 | 6 |
| class | `Piranha.Runtime.HookManager.ValidationServiceHooks` | `core/Piranha/Runtime/HookManager.cs` | 82-95 | 14 | 1 |
| class | `Piranha.Runtime.HookManager.SitemapServiceHooks` | `core/Piranha/Runtime/HookManager.cs` | 97-119 | 23 | 2 |
| class | `Piranha.Runtime.MediaManager` | `core/Piranha/Runtime/MediaManager.cs` | 15-232 | 218 | 4 |
| class | `Piranha.Runtime.MediaManager.MediaTypeList` | `core/Piranha/Runtime/MediaManager.cs` | 41-79 | 39 | 3 |
| class | `Piranha.Runtime.SerializerManager` | `core/Piranha/Runtime/SerializerManager.cs` | 15-63 | 49 | 3 |
| class | `Piranha.Security.PermissionItem` | `core/Piranha/Security/PermissionItem.cs` | 16-38 | 23 | 0 |
| class | `Piranha.Security.PermissionManager` | `core/Piranha/Security/PermissionManager.cs` | 16-89 | 74 | 3 |
| class | `Piranha.Security.Permission` | `core/Piranha/Security/Permissions.cs` | 16-29 | 14 | 1 |
| interface | `Piranha.Services.IAliasService` | `core/Piranha/Services/IAliasService.cs` | 15-65 | 51 | 5 |
| interface | `Piranha.Services.IArchiveService` | `core/Piranha/Services/IArchiveService.cs` | 15-48 | 34 | 1 |
| interface | `Piranha.Services.IContentFactory` | `core/Piranha/Services/IContentFactory.cs` | 15-85 | 71 | 8 |
| interface | `Piranha.Services.IContentGroupService` | `core/Piranha/Services/IContentGroupService.cs` | 15-48 | 34 | 3 |
| interface | `Piranha.Services.IContentService` | `core/Piranha/Services/IContentService.cs` | 15-108 | 94 | 8 |
| interface | `Piranha.Services.IContentTypeService` | `core/Piranha/Services/IContentTypeService.cs` | 15-61 | 47 | 4 |
| interface | `Piranha.Services.ILanguageService` | `core/Piranha/Services/ILanguageService.cs` | 15-54 | 40 | 4 |
| interface | `Piranha.Services.IMediaService` | `core/Piranha/Services/IMediaService.cs` | 15-138 | 124 | 9 |
| interface | `Piranha.Services.IPageService` | `core/Piranha/Services/IPageService.cs` | 15-234 | 220 | 15 |
| interface | `Piranha.Services.IPageTypeService` | `core/Piranha/Services/IPageTypeService.cs` | 15-54 | 40 | 3 |
| interface | `Piranha.Services.IParamService` | `core/Piranha/Services/IParamService.cs` | 15-55 | 41 | 4 |
| interface | `Piranha.Services.IPostService` | `core/Piranha/Services/IPostService.cs` | 15-275 | 261 | 18 |
| interface | `Piranha.Services.IPostTypeService` | `core/Piranha/Services/IPostTypeService.cs` | 15-54 | 40 | 3 |
| interface | `Piranha.Services.ISiteService` | `core/Piranha/Services/ISiteService.cs` | 15-120 | 106 | 9 |
| interface | `Piranha.Services.ISiteTypeService` | `core/Piranha/Services/ISiteTypeService.cs` | 15-54 | 40 | 3 |
| class | `Piranha.Services.AliasService` | `core/Piranha/Services/Internal/AliasService.cs` | 18-274 | 257 | 7 |
| class | `Piranha.Services.AliasService.AliasUrlCacheEntry` | `core/Piranha/Services/Internal/AliasService.cs` | 20-24 | 5 | 0 |
| class | `Piranha.Services.ArchiveService` | `core/Piranha/Services/Internal/ArchiveService.cs` | 16-123 | 108 | 2 |
| class | `Piranha.Services.ContentFactory` | `core/Piranha/Services/Internal/ContentFactory.cs` | 23-606 | 584 | 14 |
| class | `Piranha.Services.ContentGroupService` | `core/Piranha/Services/Internal/ContentGroupService.cs` | 18-139 | 122 | 5 |
| class | `Piranha.Services.ContentService` | `core/Piranha/Services/Internal/ContentService.cs` | 18-377 | 360 | 9 |
| class | `Piranha.Services.ContentTypeService` | `core/Piranha/Services/Internal/ContentTypeService.cs` | 18-192 | 175 | 6 |
| class | `Piranha.Services.LanguageService` | `core/Piranha/Services/Internal/LanguageService.cs` | 18-180 | 163 | 6 |
| class | `Piranha.Services.MediaService` | `core/Piranha/Services/Internal/MediaService.cs` | 19-692 | 674 | 13 |
| class | `Piranha.Services.PageService` | `core/Piranha/Services/Internal/PageService.cs` | 18-1089 | 1072 | 20 |
| class | `Piranha.Services.PageTypeService` | `core/Piranha/Services/Internal/PageTypeService.cs` | 18-161 | 144 | 5 |
| class | `Piranha.Services.ParamService` | `core/Piranha/Services/Internal/ParamService.cs` | 18-180 | 163 | 5 |
| class | `Piranha.Services.PostService` | `core/Piranha/Services/Internal/PostService.cs` | 18-1031 | 1014 | 22 |
| class | `Piranha.Services.PostTypeService` | `core/Piranha/Services/Internal/PostTypeService.cs` | 18-161 | 144 | 5 |
| class | `Piranha.Services.SiteService` | `core/Piranha/Services/Internal/SiteService.cs` | 18-560 | 543 | 10 |
| class | `Piranha.Services.SiteService.SiteMapping` | `core/Piranha/Services/Internal/SiteService.cs` | 20-25 | 6 | 0 |
| class | `Piranha.Services.SiteTypeService` | `core/Piranha/Services/Internal/SiteTypeService.cs` | 18-161 | 144 | 5 |
| class | `Piranha.Utils` | `core/Piranha/Utils.cs` | 26-1002 | 977 | 15 |

### Methods (core/Piranha)

- `Piranha.Api`: Api:107, Dispose:153
- `Piranha.App`: App:288, Init:307, SerializeObject:318, DeserializeObject:333, InitApp:346
- `Piranha.Cache.ICache`: GetAsync:25, Task:41
- `Piranha.Cache.DistributedCache`: DistributedCache:26, GetAsync:36, Task:54
- `Piranha.Cache.MemoryCache`: MemoryCache:24, GetAsync:30, Task:47
- `Piranha.Config`: Config:241, T:246, SetParam:254, Dispose:271
- `Piranha.Extend.Block`: GetTitle:32
- `Piranha.Extend.BlockGroupTypeAttribute`: BlockGroupTypeAttribute:24
- `Piranha.Extend.BlockItemTypeAttribute`: BlockItemTypeAttribute:33
- `Piranha.Extend.Blocks.AudioBlock`: GetTitle:27
- `Piranha.Extend.Blocks.ColumnBlock`: GetIndexedContent:25
- `Piranha.Extend.Blocks.ContentBlock`: GetTitle:27
- `Piranha.Extend.Blocks.HtmlBlock`: GetTitle:28, GetIndexedContent:44
- `Piranha.Extend.Blocks.ImageBlock`: GetTitle:32
- `Piranha.Extend.Blocks.MarkdownBlock`: GetTitle:28, GetIndexedContent:46
- `Piranha.Extend.Blocks.PageBlock`: GetTitle:27
- `Piranha.Extend.Blocks.PostBlock`: GetTitle:27
- `Piranha.Extend.Blocks.QuoteBlock`: GetTitle:32, GetIndexedContent:42
- `Piranha.Extend.Blocks.SeparatorBlock`: GetTitle:20
- `Piranha.Extend.Blocks.TextBlock`: GetTitle:27, GetIndexedContent:37
- `Piranha.Extend.Blocks.VideoBlock`: GetTitle:27
- `Piranha.Extend.DefaultMarkdown`: Transform:24
- `Piranha.Extend.Field`: GetTitle:19
- `Piranha.Extend.Fields.ContentField`: GetTitle:36, Task:45, GetHashCode:81, Equals:101
- `Piranha.Extend.Fields.DataSelectField`: Task:73, GetTitle:105
- `Piranha.Extend.Fields.DataSelectFieldBase`: GetTitle:151
- `Piranha.Extend.Fields.HtmlField`: GetTitle:40, GetIndexedContent:56
- `Piranha.Extend.Fields.ImageField`: Resize:59
- `Piranha.Extend.Fields.MarkdownField`: ToHtml:41, GetIndexedContent:47
- `Piranha.Extend.Fields.MediaFieldBase`: GetTitle:20, Task:46, GetHashCode:64, Equals:84
- `Piranha.Extend.Fields.PageField`: GetTitle:36, Task:45, GetPageAsync:67, GetHashCode:95, Equals:115
- `Piranha.Extend.Fields.PostField`: GetTitle:35, Task:44, GetPostAsync:66, GetHashCode:100, Equals:120
- `Piranha.Extend.Fields.SelectField`: GetTitle:73, Init:79, GetHashCode:85, Equals:105, GetEnumTitle:152, InitMetaData:174
- `Piranha.Extend.Fields.SelectFieldBase`: GetTitle:40, Init:46
- `Piranha.Extend.Fields.SimpleField`: GetTitle:25, GetHashCode:42, Equals:62
- `Piranha.Extend.Fields.StringField`: GetIndexedContent:38
- `Piranha.Extend.Fields.TextField`: GetIndexedContent:38
- `Piranha.Extend.IField`: GetTitle:22
- `Piranha.Extend.IMarkdown`: Transform:23
- `Piranha.Extend.IModule`: Init:51
- `Piranha.Extend.ISearchable`: GetIndexedContent:21
- `Piranha.Extend.ISerializer`: Serialize:23, Deserialize:30
- `Piranha.Extend.Serializers.AudioFieldSerializer`: Serialize:21, Deserialize:31
- `Piranha.Extend.Serializers.CheckBoxFieldSerializer`: Serialize:20, Deserialize:30
- `Piranha.Extend.Serializers.ContentFieldSerializer`: Serialize:21, Deserialize:31
- `Piranha.Extend.Serializers.DataSelectFieldSerializer`: Serialize:22, Deserialize:32
- `Piranha.Extend.Serializers.DateFieldSerializer`: Serialize:21, Deserialize:35
- `Piranha.Extend.Serializers.DocumentFieldSerializer`: Serialize:21, Deserialize:31
- `Piranha.Extend.Serializers.ImageFieldSerializer`: Serialize:21, Deserialize:31
- `Piranha.Extend.Serializers.IntegerFieldSerializer`: Serialize:20, Deserialize:34
- `Piranha.Extend.Serializers.MediaFieldSerializer`: Serialize:21, Deserialize:31
- `Piranha.Extend.Serializers.PageFieldSerializer`: Serialize:21, Deserialize:31
- `Piranha.Extend.Serializers.PostFieldSerializer`: Serialize:21, Deserialize:31
- `Piranha.Extend.Serializers.SelectFieldSerializer`: Serialize:22, Deserialize:32
- `Piranha.Extend.Serializers.StringFieldSerializer`: Serialize:20, Deserialize:30
- `Piranha.Extend.Serializers.VideoFieldSerializer`: Serialize:21, Deserialize:31
- `PiranhaDistributedCacheExtensions`: IServiceCollection:26, PiranhaServiceBuilder:42
- `PiranhaExtensions`: Add:21, GetByGroupId:37
- `PiranhaMemoryCacheExtensions`: IServiceCollection:26, PiranhaServiceBuilder:41
- `PiranhaStartupExtensions`: IServiceCollection:18
- `Piranha.IImageProcessor`: GetSize:32, Crop:43, Scale:53, CropScale:64, AutoOrient:71
- `Piranha.ISearch`: Task:44
- `Piranha.IStorage`: OpenAsync:24, GetPublicUrl:32, GetResourceName:40
- `Piranha.IStorageSession`: GetAsync:27, PutAsync:47, DeleteAsync:54
- `Piranha.Models.Content`: CreateAsync:25
- `Piranha.Models.ContentType`: Ensure:57
- `Piranha.Models.GenericPage`: CreateAsync:26
- `Piranha.Models.IRegionList`: Clear:36, Add:42
- `Piranha.Models.MediaStructureItem`: MediaStructureItem:39
- `Piranha.Models.PageType`: Ensure:55
- `Piranha.Models.Post`: CreateAsync:26
- `Piranha.Models.PostType`: Ensure:43
- `Piranha.Models.RegionList`: Add:39
- `Piranha.Models.SiteContent`: CreateAsync:26
- `Piranha.Models.SiteType`: Ensure:19
- `Piranha.Models.SitemapItem`: SitemapItem:106, HasChild:117
- `Piranha.Models.Structure`: GetBreadcrumb:40, TThis:57, GetBreadcrumbRecursive:93
- `Piranha.PiranhaServiceBuilder`: PiranhaServiceBuilder:34
- `Piranha.Repositories.IAliasRepository`: GetAll:22, GetById:29, GetByAliasUrl:37, GetByRedirectUrl:45, Task:58
- `Piranha.Repositories.IArchiveRepository`: GetPostCount:25, GetPosts:39
- `Piranha.Repositories.IContentGroupRepository`: GetAllAsync:21, GetByIdAsync:28, Task:41
- `Piranha.Repositories.IContentRepository`: GetAll:23, GetById:32, GetAllCategories:39, GetAllTags:46, GetTranslationStatusById:54, GetTranslationStatusByGroup:62, Task:75
- `Piranha.Repositories.IContentTypeRepository`: GetAll:21, GetByGroup:28, GetById:35, Task:48
- `Piranha.Repositories.ILanguageRepository`: GetAll:21, GetById:28, GetDefault:34, Task:47
- `Piranha.Repositories.IMediaRepository`: GetAll:22, CountAll:29, GetAllFolders:37, GetById:51, GetFolderById:58, GetStructure:64, Task:97
- `Piranha.Repositories.IPageRepository`: GetAll:22, GetAllBlogs:29, GetAllDrafts:37, GetAllComments:48, GetAllPendingComments:58, GetStartpage:67, GetById:75, GetByIds:83, GetBySlug:92, GetDraftById:100, Move:110, GetCommentById:117, Save:124, Delete:152, Task:165
- `Piranha.Repositories.IPageTypeRepository`: GetAll:21, GetById:28, Task:41
- `Piranha.Repositories.IParamRepository`: GetAll:21, GetById:28, GetByKey:35, Task:48
- `Piranha.Repositories.IPostRepository`: GetAll:24, GetAllBySiteId:31, GetAllCategories:38, GetAllTags:45, GetAllDrafts:53, GetAllComments:63, GetAllPendingComments:73, GetById:82, GetBySlug:91, GetDraftById:99, GetCount:106, GetCategoryById:113, GetCategoryBySlug:121, GetTagById:128, GetTagBySlug:136, GetCommentById:143, Task:189
- `Piranha.Repositories.IPostTypeRepository`: GetAll:21, GetById:28, Task:41
- `Piranha.Repositories.ISiteRepository`: GetAll:21, GetById:28, GetByInternalId:35, GetDefault:41, GetContentById:56, GetSitemap:64, Task:86
- `Piranha.Repositories.ISiteTypeRepository`: GetAll:21, GetById:28, Task:41
- `Piranha.Runtime.AppBlockList`: GetCategories:23, GetByCategory:37, AppBlock:57
- `Piranha.Runtime.AppDataList`: Register:26, UnRegister:48, GetEnumerator:93, IEnumerator:102, TItem:114
- `Piranha.Runtime.AppFieldList`: AppField:35, RegisterSelect:52, RegisterDataSelect:64
- `Piranha.Runtime.AppInitMethod`: Task:33
- `Piranha.Runtime.AppMethod`: Task:39
- `Piranha.Runtime.AppModuleList`: T:22, AppModule:36
- `Piranha.Runtime.CachedList`: Init:21, T:47
- `Piranha.Runtime.HookManager`: Clear:218, RegisterOnLoad:252, RegisterOnBeforeSave:266, RegisterOnValidate:280, RegisterOnAfterSave:294, RegisterOnBeforeDelete:308, RegisterOnAfterDelete:322, OnLoad:335, OnBeforeSave:352, OnValidate:369, OnAfterSave:386, OnBeforeDelete:403, OnAfterDelete:420
- `Piranha.Runtime.HookManager.ServiceHooks`: RegisterOnLoad:28, RegisterOnBeforeSave:38, RegisterOnAfterSave:48, RegisterOnBeforeDelete:58, RegisterOnAfterDelete:68, Clear:76
- `Piranha.Runtime.HookManager.ValidationServiceHooks`: RegisterOnValidate:91
- `Piranha.Runtime.HookManager.SitemapServiceHooks`: RegisterOnLoad:105, RegisterOnInvalidate:115
- `Piranha.Runtime.MediaManager`: IsSupported:116, MediaType:133, GetContentType:168, MediaTypeItem:203
- `Piranha.Runtime.MediaManager.MediaTypeList`: MediaTypeList:49, Add:60, ContainsExtension:75
- `Piranha.Runtime.SerializerManager`: SerializerManager:42, Register:51, UnRegister:59
- `Piranha.Security.PermissionManager`: GetModules:39, GetPermissions:58, GetPublicPermissions:76
- `Piranha.Security.Permission`: All:21
- `Piranha.Services.IAliasService`: GetAllAsync:22, GetByIdAsync:29, GetByAliasUrlAsync:37, GetByRedirectUrlAsync:45, Task:64
- `Piranha.Services.IArchiveService`: GetByIdAsync:45
- `Piranha.Services.IContentFactory`: CreateAsync:23, CreateDynamicRegionAsync:32, CreateBlockAsync:40, InitAsync:49, InitManagerAsync:58, InitDynamicAsync:67, InitDynamicManagerAsync:76, InitFieldAsync:84
- `Piranha.Services.IContentGroupService`: GetAllAsync:21, GetByIdAsync:28, Task:47
- `Piranha.Services.IContentService`: CreateAsync:22, GetAllAsync:41, GetByIdAsync:58, GetAllCategoriesAsync:65, GetAllTagsAsync:72, GetTranslationStatusByIdAsync:80, GetTranslationStatusByGroupAsync:88, Task:107
- `Piranha.Services.IContentTypeService`: GetAllAsync:21, GetByIdAsync:28, GetByGroupAsync:35, Task:60
- `Piranha.Services.ILanguageService`: GetAllAsync:21, GetByIdAsync:28, GetDefaultAsync:34, Task:53
- `Piranha.Services.IMediaService`: GetAllByFolderIdAsync:22, CountFolderItemsAsync:29, GetAllFoldersAsync:37, GetByIdAsync:51, GetFolderByIdAsync:58, GetStructureAsync:64, EnsureVersion:101, EnsureVersionAsync:113, Task:137
- `Piranha.Services.IPageService`: CreateAsync:21, CopyAsync:28, GetAllAsync:46, GetAllBlogsAsync:60, GetAllDraftsAsync:68, GetAllCommentsAsync:79, GetAllPendingCommentsAsync:90, GetStartpageAsync:106, GetByIdsAsync:120, GetByIdAsync:127, GetBySlugAsync:144, GetIdBySlugAsync:152, GetDraftByIdAsync:167, GetCommentByIdAsync:183, Task:233
- `Piranha.Services.IPageTypeService`: GetAllAsync:21, GetByIdAsync:28, Task:53
- `Piranha.Services.IParamService`: GetAllAsync:21, GetByIdAsync:28, GetByKeyAsync:35, Task:54
- `Piranha.Services.IPostService`: CreateAsync:21, GetAllBySiteIdAsync:53, GetAllAsync:69, GetAllCategoriesAsync:76, GetAllTagsAsync:83, GetAllDraftsAsync:91, GetAllCommentsAsync:102, GetAllPendingCommentsAsync:113, GetCountAsync:121, GetByIdAsync:136, GetDraftByIdAsync:151, GetBySlugAsync:187, GetCategoryByIdAsync:194, GetCategoryBySlugAsync:202, GetTagByIdAsync:209, GetTagBySlugAsync:217, GetCommentByIdAsync:224, Task:274
- `Piranha.Services.IPostTypeService`: GetAllAsync:21, GetByIdAsync:28, Task:53
- `Piranha.Services.ISiteService`: GetAllAsync:21, GetByIdAsync:28, GetByInternalIdAsync:35, GetByHostnameAsync:42, GetDefaultAsync:48, GetContentByIdAsync:63, GetSitemapAsync:71, CreateContentAsync:93, Task:119
- `Piranha.Services.ISiteTypeService`: GetAllAsync:21, GetByIdAsync:28, Task:53
- `Piranha.Services.AliasService`: AliasService:36, GetAllAsync:52, GetByIdAsync:75, GetByAliasUrlAsync:94, GetByRedirectUrlAsync:132, Task:240, GetAliasUrls:252
- `Piranha.Services.ArchiveService`: ArchiveService:28, GetByIdAsync:67
- `Piranha.Services.ContentFactory`: ContentFactory:31, CreateAsync:42, CreateBlockAsync:78, CreateDynamicModelAsync:110, CreateModelAsync:158, InitDynamicManagerAsync:226, InitDynamicAsync:239, InitManagerAsync:302, InitAsync:329, Task:452, CreateDynamicRegionAsync:489, CreateRegionAsync:533, CreateField:578, InitFieldAsync:596
- `Piranha.Services.ContentGroupService`: ContentGroupService:29, GetAllAsync:43, GetByIdAsync:54, Task:106, GetGroups:123
- `Piranha.Services.ContentService`: ContentService:34, CreateAsync:52, GetAllAsync:90, GetByIdAsync:125, GetAllCategoriesAsync:186, GetAllTagsAsync:196, GetTranslationStatusByIdAsync:207, GetTranslationStatusByGroupAsync:218, Task:369
- `Piranha.Services.ContentTypeService`: ContentTypeService:29, GetAllAsync:43, GetByGroupAsync:54, GetByIdAsync:70, Task:154, GetTypes:176
- `Piranha.Services.LanguageService`: LanguageService:29, GetAllAsync:43, GetByIdAsync:54, GetDefaultAsync:69, Task:147, GetLanguages:164
- `Piranha.Services.MediaService`: MediaService:37, _getFast:47, GetAllByFolderIdAsync:73, CountFolderItemsAsync:79, GetAllFoldersAsync:87, GetByIdAsync:126, GetFolderByIdAsync:136, GetStructureAsync:152, EnsureVersion:340, EnsureVersionAsync:360, Task:614, GetResourceName:630, GetPublicUrl:677
- `Piranha.Services.PageService`: PageService:38, CreateAsync:58, CopyAsync:86, GetAllAsync:146, GetAllBlogsAsync:179, GetAllDraftsAsync:203, GetAllPendingCommentsAsync:231, GetStartpageAsync:253, GetByIdAsync:307, GetByIdsAsync:317, GetBySlugAsync:403, GetIdBySlugAsync:454, GetDraftByIdAsync:489, GetCommentByIdAsync:535, GetAllCommentsAsync:567, MapOriginalAsync:908, EnsureSiteIdAsync:963, Task:1051, IsPublished:1075, IsScheduled:1085
- `Piranha.Services.PageTypeService`: PageTypeService:28, GetAllAsync:42, GetByIdAsync:53, Task:123, GetTypes:145
- `Piranha.Services.ParamService`: ParamService:28, GetAllAsync:42, GetByIdAsync:52, GetByKeyAsync:70, Task:172
- `Piranha.Services.PostService`: PostService:40, CreateAsync:61, GetAllBySiteIdAsync:145, GetAllAsync:181, GetAllCategoriesAsync:198, GetAllTagsAsync:208, GetAllDraftsAsync:219, GetAllPendingCommentsAsync:246, GetCountAsync:257, GetBySlugAsync:334, GetDraftByIdAsync:394, GetCategoryBySlugAsync:413, GetCategoryByIdAsync:441, GetTagBySlugAsync:463, GetTagByIdAsync:491, GetCommentByIdAsync:512, GetAllCommentsAsync:564, GetByIdAsync:871, EnsureSiteIdAsync:920, Task:1001, IsPublished:1016, IsScheduled:1026
- `Piranha.Services.PostTypeService`: PostTypeService:28, GetAllAsync:42, GetByIdAsync:53, Task:123, GetTypes:145
- `Piranha.Services.SiteService`: SiteService:40, GetAllAsync:56, GetByIdAsync:78, GetByInternalIdAsync:101, GetByHostnameAsync:129, GetDefaultAsync:181, GetContentByIdAsync:215, GetSitemapAsync:249, CreateContentAsync:389, Task:553
- `Piranha.Services.SiteTypeService`: SiteTypeService:28, GetAllAsync:42, GetByIdAsync:53, Task:123, GetTypes:145
- `Piranha.Utils`: Subset:36, GenerateSlug:58, GenerateInternalId:732, GenerateETag:744, GenerateGravatarUrl:762, FormatByteSize:783, FirstParagraph:831, GetAssemblyVersion:844, GetAssemblyVersionHash:856, IsPreRelease:866, T:879, GetPropertyValue:910, SetPropertyValue:929, AppMethod:945, GetFieldSettings:971

## core/Piranha.AspNetCore

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `PiranhaHtmlExtensions` | `core/Piranha.AspNetCore/Extensions/PiranhaHtmlExtensions.cs` | 21-129 | 109 | 7 |
| class | `PiranhaSecurityExtensions` | `core/Piranha.AspNetCore/Extensions/PiranhaSecurityExtensions.cs` | 24-99 | 76 | 3 |
| class | `PiranhaStartupExtensions` | `core/Piranha.AspNetCore/Extensions/PiranhaStartupExtensions.cs` | 22-59 | 38 | 1 |
| class | `PiranhaUrlExtensions` | `core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs` | 21-335 | 315 | 6 |
| interface | `Piranha.AspNetCore.Helpers.IMediaHelper` | `core/Piranha.AspNetCore/Helpers/IMediaHelper.cs` | 20-48 | 29 | 1 |
| interface | `Piranha.AspNetCore.Helpers.IRequestHelper` | `core/Piranha.AspNetCore/Helpers/IRequestHelper.cs` | 17-38 | 22 | 0 |
| interface | `Piranha.AspNetCore.Helpers.ISiteHelper` | `core/Piranha.AspNetCore/Helpers/ISiteHelper.cs` | 20-64 | 45 | 1 |
| class | `Piranha.AspNetCore.Helpers.MediaHelper` | `core/Piranha.AspNetCore/Helpers/MediaHelper.cs` | 20-92 | 73 | 2 |
| class | `Piranha.AspNetCore.Helpers.RequestHelper` | `core/Piranha.AspNetCore/Helpers/RequestHelper.cs` | 17-38 | 22 | 0 |
| class | `Piranha.AspNetCore.Helpers.SiteHelper` | `core/Piranha.AspNetCore/Helpers/SiteHelper.cs` | 20-81 | 62 | 2 |
| class | `Piranha.AspNetCore.Hosting.PiranhaStartupFilter` | `core/Piranha.AspNetCore/Hosting/PiranhaStartupFilter.cs` | 21-40 | 20 | 1 |
| class | `Piranha.AspNetCore.Http.MiddlewareBase` | `core/Piranha.AspNetCore/Http/MiddlewareBase.cs` | 20-112 | 93 | 5 |
| class | `Piranha.AspNetCore.Http.RoutingMiddleware` | `core/Piranha.AspNetCore/Http/RoutingMiddleware.cs` | 25-552 | 528 | 4 |
| class | `Piranha.AspNetCore.Http.SecurityMiddleware` | `core/Piranha.AspNetCore/Http/SecurityMiddleware.cs` | 22-57 | 36 | 2 |
| class | `Piranha.AspNetCore.Http.SitemapMiddleware` | `core/Piranha.AspNetCore/Http/SitemapMiddleware.cs` | 24-142 | 119 | 3 |
| class | `Piranha.AspNetCore.Models.ArchivePage` | `core/Piranha.AspNetCore/Models/ArchivePage.cs` | 37-103 | 67 | 2 |
| class | `Piranha.AspNetCore.Models.SinglePage` | `core/Piranha.AspNetCore/Models/SinglePage.cs` | 21-71 | 51 | 2 |
| class | `Piranha.AspNetCore.Models.SinglePageWithComments` | `core/Piranha.AspNetCore/Models/SinglePageWithComments.cs` | 22-104 | 83 | 3 |
| class | `Piranha.AspNetCore.Models.SinglePost` | `core/Piranha.AspNetCore/Models/SinglePost.cs` | 21-71 | 51 | 2 |
| class | `Piranha.AspNetCore.Models.SinglePostWithComments` | `core/Piranha.AspNetCore/Models/SinglePostWithComments.cs` | 22-104 | 83 | 3 |
| class | `Piranha.AspNetCore.Models.SiteDescription` | `core/Piranha.AspNetCore/Models/SiteDescription.cs` | 18-34 | 17 | 0 |
| class | `Piranha.AspNetCore.RoutingOptions` | `core/Piranha.AspNetCore/RoutingOptions.cs` | 16-54 | 39 | 0 |
| class | `Piranha.AspNetCore.Security.SecurityBuilder` | `core/Piranha.AspNetCore/Security/SecurityBuilder.cs` | 20-63 | 44 | 1 |
| class | `Piranha.AspNetCore.Security.SecurityOptions` | `core/Piranha.AspNetCore/Security/SecurityOptions.cs` | 16-22 | 7 | 0 |
| class | `Piranha.AspNetCore.Services.ApplicationService` | `core/Piranha.AspNetCore/Services/ApplicationService.cs` | 24-183 | 160 | 4 |
| interface | `Piranha.AspNetCore.Services.IApplicationService` | `core/Piranha.AspNetCore/Services/IApplicationService.cs` | 22-71 | 50 | 2 |
| interface | `Piranha.AspNetCore.Services.IModelLoader` | `core/Piranha.AspNetCore/Services/IModelLoader.cs` | 20-45 | 26 | 2 |
| class | `Piranha.AspNetCore.Services.ModelLoader` | `core/Piranha.AspNetCore/Services/ModelLoader.cs` | 21-203 | 183 | 3 |

### Methods (core/Piranha.AspNetCore)

- `PiranhaHtmlExtensions`: CssName:29, HtmlString:43, MetaTitle:98, MetaRobots:103, OgTitle:108, OgDescription:113, ClassNameToWebName:125
- `PiranhaSecurityExtensions`: PiranhaServiceBuilder:33, IApplicationBuilder:54, ForUserAsync:68
- `PiranhaStartupExtensions`: PiranhaServiceBuilder:30
- `PiranhaUrlExtensions`: Url:232, ContentUrl:243, AbsoluteUrl:254, AbsoluteContentUrl:265, AbsoluteUrlStart:282, GenerateUrl:304
- `Piranha.AspNetCore.Helpers.IMediaHelper`: ResizeImage:47
- `Piranha.AspNetCore.Helpers.ISiteHelper`: GetContentAsync:63
- `Piranha.AspNetCore.Helpers.MediaHelper`: MediaHelper:27, ResizeImage:67
- `Piranha.AspNetCore.Helpers.SiteHelper`: SiteHelper:63, GetContentAsync:73
- `Piranha.AspNetCore.Hosting.PiranhaStartupFilter`: Configure:28
- `Piranha.AspNetCore.Http.MiddlewareBase`: MiddlewareBase:46, Task:61, IsHandled:69, IsDraft:84, IsManagerRequest:99
- `Piranha.AspNetCore.Http.RoutingMiddleware`: RoutingMiddleware:35, Task:47, HandleCache:485, GetMatchingHost:531
- `Piranha.AspNetCore.Http.SecurityMiddleware`: SecurityMiddleware:32, Task:44
- `Piranha.AspNetCore.Http.SitemapMiddleware`: SitemapMiddleware:34, Task:46, GetPageUrlsAsync:98
- `Piranha.AspNetCore.Models.ArchivePage`: ArchivePage:66, OnGet:82
- `Piranha.AspNetCore.Models.SinglePage`: SinglePage:43, OnGet:54
- `Piranha.AspNetCore.Models.SinglePageWithComments`: SinglePageWithComments:62, OnGet:69, OnPostSaveComment:85
- `Piranha.AspNetCore.Models.SinglePost`: SinglePost:43, OnGet:54
- `Piranha.AspNetCore.Models.SinglePostWithComments`: SinglePostWithComments:62, OnGet:69, OnPostSaveComment:85
- `Piranha.AspNetCore.Security.SecurityBuilder`: SecurityBuilder:45
- `Piranha.AspNetCore.Services.ApplicationService`: ApplicationService:75, Task:86, GetGravatarUrl:146, GetFirstHost:167
- `Piranha.AspNetCore.Services.IApplicationService`: Task:62, GetGravatarUrl:70
- `Piranha.AspNetCore.Services.IModelLoader`: GetPageAsync:32, GetPostAsync:44
- `Piranha.AspNetCore.Services.ModelLoader`: ModelLoader:44, GetPageAsync:61, GetPostAsync:143

## core/Piranha.AspNetCore.Hosting

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `PiranhaHostingExtensions` | `core/Piranha.AspNetCore.Hosting/Extensions/PiranhaHostingExtensions.cs` | 20-94 | 75 | 3 |
| class | `Piranha.AspNetCore.Http.HttpCacheInfo` | `core/Piranha.AspNetCore.Hosting/Http/HttpCacheInfo.cs` | 16-27 | 12 | 0 |
| class | `Piranha.AspNetCore.Http.HttpCaching` | `core/Piranha.AspNetCore.Hosting/Http/HttpCaching.cs` | 18-69 | 52 | 2 |
| class | `Piranha.AspNetCore.PiranhaApplication` | `core/Piranha.AspNetCore.Hosting/PiranhaApplication.cs` | 18-34 | 17 | 1 |
| class | `Piranha.AspNetCore.PiranhaApplicationBuilder` | `core/Piranha.AspNetCore.Hosting/PiranhaApplicationBuilder.cs` | 19-50 | 32 | 2 |

### Methods (core/Piranha.AspNetCore.Hosting)

- `PiranhaHostingExtensions`: WebApplicationBuilder:28, IApplicationBuilder:41, WebApplication:70
- `Piranha.AspNetCore.Http.HttpCaching`: IsCached:27, HttpCacheInfo:48
- `Piranha.AspNetCore.PiranhaApplication`: PiranhaApplication:30
- `Piranha.AspNetCore.PiranhaApplicationBuilder`: PiranhaApplicationBuilder:35, UseEndpoints:46

## core/Piranha.AttributeBuilder

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.AttributeBuilder.ContentTypeAttribute` | `core/Piranha.AttributeBuilder/ContentTypeAttribute.cs` | 16-35 | 20 | 1 |
| class | `Piranha.AttributeBuilder.ContentTypeBaseAttribute` | `core/Piranha.AttributeBuilder/ContentTypeBaseAttribute.cs` | 16-32 | 17 | 0 |
| class | `Piranha.AttributeBuilder.ContentTypeBuilder` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 22-727 | 706 | 15 |
| class | `Piranha.AttributeBuilder.ContentTypeBuilder.BuilderItem` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 24-28 | 5 | 0 |
| class | `Piranha.AttributeBuilder.ContentTypeEditorAttribute` | `core/Piranha.AttributeBuilder/ContentTypeEditorAttribute.cs` | 16-33 | 18 | 0 |
| class | `Piranha.AttributeBuilder.ContentTypeRouteAttribute` | `core/Piranha.AttributeBuilder/ContentTypeRouteAttribute.cs` | 16-28 | 13 | 0 |
| class | `Piranha.AttributeBuilder.PageTypeArchiveItemAttribute` | `core/Piranha.AttributeBuilder/PageTypeArchiveItemAttribute.cs` | 16-32 | 17 | 1 |
| class | `Piranha.AttributeBuilder.PageTypeAttribute` | `core/Piranha.AttributeBuilder/PageTypeAttribute.cs` | 16-50 | 35 | 1 |
| class | `Piranha.AttributeBuilder.PostTypeAttribute` | `core/Piranha.AttributeBuilder/PostTypeAttribute.cs` | 16-44 | 29 | 1 |
| class | `Piranha.AttributeBuilder.SiteTypeAttribute` | `core/Piranha.AttributeBuilder/SiteTypeAttribute.cs` | 16-23 | 8 | 1 |

### Methods (core/Piranha.AttributeBuilder)

- `Piranha.AttributeBuilder.ContentTypeAttribute`: ContentTypeAttribute:34
- `Piranha.AttributeBuilder.ContentTypeBuilder`: BuildAsync:145, ContentTypeBuilder:213, DeleteOrphansAsync:223, Type:258, ContentGroup:272, ContentType:291, PageType:333, PostType:409, SiteType:453, GetRoutes:483, GetEditors:509, GetRegions:543, GetRegionType:570, GetFieldType:657, RegisterField:694
- `Piranha.AttributeBuilder.PageTypeArchiveItemAttribute`: PageTypeArchiveItemAttribute:28
- `Piranha.AttributeBuilder.PageTypeAttribute`: PageTypeAttribute:46
- `Piranha.AttributeBuilder.PostTypeAttribute`: PostTypeAttribute:40
- `Piranha.AttributeBuilder.SiteTypeAttribute`: SiteTypeAttribute:22

## core/Piranha.Azure.BlobStorage

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.Azure.BlobStorage` | `core/Piranha.Azure.BlobStorage/BlobStorage.cs` | 18-174 | 157 | 8 |
| class | `Piranha.Azure.BlobStorageModule` | `core/Piranha.Azure.BlobStorage/BlobStorageModule.cs` | 18-54 | 37 | 1 |
| enum | `Piranha.Azure.BlobStorageNaming` | `core/Piranha.Azure.BlobStorage/BlobStorageNaming.cs` | 17-21 | 5 | 0 |
| class | `BlobStorageExtensions` | `core/Piranha.Azure.BlobStorage/Extensions/BlobStorageExtensions.cs` | 16-113 | 98 | 2 |
| class | `System.BlobStorageSystemExtensions` | `core/Piranha.Azure.BlobStorage/Extensions/SystemExtensions.cs` | 13-19 | 7 | 1 |

### Methods (core/Piranha.Azure.BlobStorage)

- `Piranha.Azure.BlobStorage`: BlobStorage:58, OpenAsync:67, GetPublicUrl:78, GetResourceName:102, GetAsync:116, PutAsync:150, DeleteAsync:160, Dispose:170
- `Piranha.Azure.BlobStorageModule`: Init:53
- `BlobStorageExtensions`: PiranhaServiceBuilder:51, IServiceCollection:99
- `System.BlobStorageSystemExtensions`: IsSuccessStatusCode:15

## core/Piranha.ImageSharp

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `ImageSharpExtensions` | `core/Piranha.ImageSharp/Extensions/ImageSharpExtensions.cs` | 15-38 | 24 | 2 |
| class | `Piranha.ImageSharp.ImageSharpProcessor` | `core/Piranha.ImageSharp/ImageSharpProcessor.cs` | 17-157 | 141 | 5 |

### Methods (core/Piranha.ImageSharp)

- `ImageSharpExtensions`: PiranhaServiceBuilder:17, IServiceCollection:31
- `Piranha.ImageSharp.ImageSharpProcessor`: GetSize:40, Crop:56, Scale:80, CropScale:105, AutoOrient:147

## core/Piranha.Local.FileStorage

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `FileStorageExtensions` | `core/Piranha.Local.FileStorage/Extensions/FileStorageExtensions.cs` | 15-41 | 27 | 1 |
| class | `FileStorageStartupExtensions` | `core/Piranha.Local.FileStorage/Extensions/FileStorageStartupExtensions.cs` | 15-39 | 25 | 1 |
| class | `Piranha.Local.FileStorage` | `core/Piranha.Local.FileStorage/FileStorage.cs` | 15-130 | 116 | 4 |
| class | `Piranha.Local.FileStorageModule` | `core/Piranha.Local.FileStorage/FileStorageModule.cs` | 18-54 | 37 | 1 |
| enum | `Piranha.Local.FileStorageNaming` | `core/Piranha.Local.FileStorage/FileStorageNaming.cs` | 17-21 | 5 | 0 |
| class | `Piranha.Local.FileStorageSession` | `core/Piranha.Local.FileStorage/FileStorageSession.cs` | 15-156 | 142 | 6 |

### Methods (core/Piranha.Local.FileStorage)

- `FileStorageExtensions`: IServiceCollection:27
- `FileStorageStartupExtensions`: PiranhaServiceBuilder:27
- `Piranha.Local.FileStorage`: FileStorage:29, OpenAsync:57, GetPublicUrl:71, GetResourceName:112
- `Piranha.Local.FileStorageModule`: Init:53
- `Piranha.Local.FileStorageSession`: FileStorageSession:29, GetAsync:44, PutAsync:88, DeleteAsync:106, Dispose:136, EnsureFolder:146

## core/Piranha.Manager

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.Manager.Actions` | `core/Piranha.Manager/Actions.cs` | 18-198 | 181 | 0 |
| class | `Piranha.Manager.Actions.ModalActions` | `core/Piranha.Manager/Actions.cs` | 20-31 | 12 | 1 |
| class | `Piranha.Manager.Actions.ToolbarActions` | `core/Piranha.Manager/Actions.cs` | 33-187 | 155 | 1 |
| class | `Piranha.Manager.Models.AliasEditViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/AliasEdit.cshtml.cs` | 16-19 | 4 | 0 |
| class | `Piranha.Manager.Models.CommentListViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/CommentList.cshtml.cs` | 16-19 | 4 | 0 |
| class | `Piranha.Manager.Models.ConfigEditViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/ConfigEdit.cshtml.cs` | 16-19 | 4 | 0 |
| class | `Piranha.Manager.Models.ContentEditViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/ContentEdit.cshtml.cs` | 16-19 | 4 | 0 |
| class | `Piranha.Manager.Models.ContentListViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/ContentList.cshtml.cs` | 16-19 | 4 | 0 |
| class | `Piranha.Manager.Models.IndexModel` | `core/Piranha.Manager/Areas/Manager/Pages/Index.cshtml.cs` | 18-37 | 20 | 2 |
| class | `Piranha.Manager.Models.MediaListViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/MediaList.cshtml.cs` | 16-19 | 4 | 0 |
| class | `Piranha.Manager.Models.ModuleListViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/ModuleList.cshtml.cs` | 16-19 | 4 | 0 |
| class | `Piranha.Manager.Models.PageEditViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/PageEdit.cshtml.cs` | 16-19 | 4 | 0 |
| class | `Piranha.Manager.Models.PageListViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/PageList.cshtml.cs` | 16-19 | 4 | 0 |
| class | `Piranha.Manager.Models.PagePreviewModel` | `core/Piranha.Manager/Areas/Manager/Pages/PagePreview.cshtml.cs` | 19-45 | 27 | 2 |
| class | `Piranha.Manager.Models.PostEditViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/PostEdit.cshtml.cs` | 16-19 | 4 | 0 |
| class | `Piranha.Manager.Models.PostPreviewModel` | `core/Piranha.Manager/Areas/Manager/Pages/PostPreview.cshtml.cs` | 19-45 | 27 | 2 |
| class | `Piranha.Manager.Controllers.AliasApiController` | `core/Piranha.Manager/Controllers/AliasApiController.cs` | 22-118 | 97 | 4 |
| class | `Piranha.Manager.Controllers.AuthController` | `core/Piranha.Manager/Controllers/AuthController.cs` | 19-55 | 37 | 2 |
| class | `Piranha.Manager.Controllers.CommentApiController` | `core/Piranha.Manager/Controllers/CommentApiController.cs` | 21-106 | 86 | 5 |
| class | `Piranha.Manager.Controllers.CommentApiController.ApprovalModel` | `core/Piranha.Manager/Controllers/CommentApiController.cs` | 28-32 | 5 | 0 |
| class | `Piranha.Manager.Controllers.ConfigApiController` | `core/Piranha.Manager/Controllers/ConfigApiController.cs` | 21-83 | 63 | 3 |
| class | `Piranha.Manager.Controllers.ContentApiController` | `core/Piranha.Manager/Controllers/ContentApiController.cs` | 22-263 | 242 | 10 |
| class | `Piranha.Manager.Controllers.LanguageApiController` | `core/Piranha.Manager/Controllers/LanguageApiController.cs` | 21-114 | 94 | 4 |
| class | `Piranha.Manager.Controllers.ManagerController` | `core/Piranha.Manager/Controllers/ManagerController.cs` | 19-89 | 71 | 4 |
| class | `Piranha.Manager.Controllers.MediaApiController` | `core/Piranha.Manager/Controllers/MediaApiController.cs` | 23-326 | 304 | 10 |
| class | `Piranha.Manager.Controllers.ModuleApiController` | `core/Piranha.Manager/Controllers/ModuleApiController.cs` | 21-49 | 29 | 2 |
| class | `Piranha.Manager.Controllers.PageApiController` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 23-380 | 358 | 16 |
| class | `Piranha.Manager.Controllers.PermissionApiController` | `core/Piranha.Manager/Controllers/PermissionApiController.cs` | 20-82 | 63 | 2 |
| class | `Piranha.Manager.Controllers.PostApiController` | `core/Piranha.Manager/Controllers/PostApiController.cs` | 23-272 | 250 | 11 |
| class | `Piranha.Manager.Controllers.SiteApiController` | `core/Piranha.Manager/Controllers/SiteApiController.cs` | 22-201 | 180 | 7 |
| class | `Piranha.Manager.Editor.EditorConfig` | `core/Piranha.Manager/Editor/EditorConfig.cs` | 18-71 | 54 | 1 |
| class | `Piranha.Manager.Editor.EditorScripts` | `core/Piranha.Manager/Editor/EditorScripts.cs` | 16-20 | 5 | 0 |
| class | `Piranha.Manager.Editor.EditorStyle` | `core/Piranha.Manager/Editor/EditorStyle.cs` | 16-39 | 24 | 0 |
| enum | `Piranha.Manager.Editor.EditorStyleType` | `core/Piranha.Manager/Editor/EditorStyleType.cs` | 16-21 | 6 | 0 |
| class | `Piranha.Manager.Extend.ActionList` | `core/Piranha.Manager/Extend/ActionList.cs` | 13-28 | 16 | 1 |
| interface | `Piranha.Manager.Extend.IAction` | `core/Piranha.Manager/Extend/IAction.cs` | 13-19 | 7 | 0 |
| class | `Piranha.Manager.Extend.ModalAction` | `core/Piranha.Manager/Extend/ModalAction.cs` | 13-74 | 62 | 0 |
| class | `Piranha.Manager.Extend.ToolbarAction` | `core/Piranha.Manager/Extend/ToolbarAction.cs` | 13-31 | 19 | 0 |
| class | `ManagerModuleExtensions` | `core/Piranha.Manager/Extensions/ManagerExtensions.cs` | 22-180 | 159 | 5 |
| class | `ManagerStartupExtensions` | `core/Piranha.Manager/Extensions/ManagerStartupExtensions.cs` | 18-79 | 62 | 2 |
| class | `Piranha.Manager.Extensions.RoutedContentExtensions` | `core/Piranha.Manager/Extensions/RoutedContentExtensions.cs` | 16-32 | 17 | 1 |
| class | `Piranha.Manager.Hubs.PreviewHub` | `core/Piranha.Manager/Hubs/PreviewHub.cs` | 18-21 | 4 | 0 |
| class | `Piranha.Manager.ManagerOptions` | `core/Piranha.Manager/ManagerOptions.cs` | 15-34 | 20 | 0 |
| enum | `Piranha.Manager.ECrossOriginPolicy` | `core/Piranha.Manager/ManagerScriptDefinition.cs` | 13-18 | 6 | 0 |
| class | `Piranha.Manager.ManagerScriptDefinition` | `core/Piranha.Manager/ManagerScriptDefinition.cs` | 23-140 | 118 | 5 |
| class | `Piranha.Manager.Menu` | `core/Piranha.Manager/Menu.cs` | 16-96 | 81 | 0 |
| class | `Piranha.Manager.MenuExtensions` | `core/Piranha.Manager/MenuExtensions.cs` | 16-65 | 50 | 1 |
| class | `Piranha.Manager.MenuItem` | `core/Piranha.Manager/MenuItem.cs` | 16-52 | 37 | 0 |
| class | `Piranha.Manager.MenuItemList` | `core/Piranha.Manager/MenuItemList.cs` | 13-24 | 12 | 0 |
| class | `Piranha.Manager.Models.AliasListModel` | `core/Piranha.Manager/Models/AliasListModel.cs` | 16-79 | 64 | 0 |
| class | `Piranha.Manager.Models.AliasListModel.AliasItem` | `core/Piranha.Manager/Models/AliasListModel.cs` | 21-47 | 27 | 0 |
| class | `Piranha.Manager.Models.AliasListModel.AliasSite` | `core/Piranha.Manager/Models/AliasListModel.cs` | 49-53 | 5 | 0 |
| class | `Piranha.Manager.Models.AsyncResult` | `core/Piranha.Manager/Models/AsyncResult.cs` | 24-30 | 7 | 0 |
| class | `Piranha.Manager.Models.BlockListModel` | `core/Piranha.Manager/Models/BlockListModel.cs` | 16-64 | 49 | 0 |
| class | `Piranha.Manager.Models.BlockListModel.ListCategory` | `core/Piranha.Manager/Models/BlockListModel.cs` | 21-32 | 12 | 0 |
| class | `Piranha.Manager.Models.BlockListModel.BlockItem` | `core/Piranha.Manager/Models/BlockListModel.cs` | 37-53 | 17 | 0 |
| class | `Piranha.Manager.Models.CommentListModel` | `core/Piranha.Manager/Models/CommentListModel.cs` | 13-43 | 31 | 0 |
| class | `Piranha.Manager.Models.CommentListModel.CommentItem` | `core/Piranha.Manager/Models/CommentListModel.cs` | 15-27 | 13 | 0 |
| class | `Piranha.Manager.Models.ConfigModel` | `core/Piranha.Manager/Models/ConfigModel.cs` | 16-34 | 19 | 0 |
| class | `Piranha.Manager.Models.Content.BlockGenericModel` | `core/Piranha.Manager/Models/Content/BlockGenericModel.cs` | 16-38 | 23 | 0 |
| class | `Piranha.Manager.Models.Content.BlockGroupModel` | `core/Piranha.Manager/Models/Content/BlockGroupModel.cs` | 16-37 | 22 | 0 |
| class | `Piranha.Manager.Models.Content.BlockItemModel` | `core/Piranha.Manager/Models/Content/BlockItemModel.cs` | 18-31 | 14 | 0 |
| class | `Piranha.Manager.Models.Content.BlockMeta` | `core/Piranha.Manager/Models/Content/BlockMeta.cs` | 16-42 | 27 | 0 |
| class | `Piranha.Manager.Models.Content.BlockModel` | `core/Piranha.Manager/Models/Content/BlockModel.cs` | 16-22 | 7 | 0 |
| class | `Piranha.Manager.Models.Content.ContentEditModel` | `core/Piranha.Manager/Models/Content/ContentEditModel.cs` | 16-57 | 42 | 0 |
| class | `Piranha.Manager.Models.Content.ContentMeta` | `core/Piranha.Manager/Models/Content/ContentMeta.cs` | 16-52 | 37 | 0 |
| class | `Piranha.Manager.Models.Content.ContentTypeModel` | `core/Piranha.Manager/Models/Content/ContentTypeModel.cs` | 13-34 | 22 | 0 |
| class | `Piranha.Manager.Models.Content.EditorModel` | `core/Piranha.Manager/Models/Content/EditorModel.cs` | 16-37 | 22 | 0 |
| class | `Piranha.Manager.Models.Content.FieldMeta` | `core/Piranha.Manager/Models/Content/FieldMeta.cs` | 16-47 | 32 | 0 |
| class | `Piranha.Manager.Models.Content.FieldModel` | `core/Piranha.Manager/Models/Content/FieldModel.cs` | 18-29 | 12 | 0 |
| class | `Piranha.Manager.Models.Content.RegionItemModel` | `core/Piranha.Manager/Models/Content/RegionItemModel.cs` | 16-37 | 22 | 0 |
| class | `Piranha.Manager.Models.Content.RegionMeta` | `core/Piranha.Manager/Models/Content/RegionMeta.cs` | 16-42 | 27 | 0 |
| class | `Piranha.Manager.Models.Content.RegionModel` | `core/Piranha.Manager/Models/Content/RegionModel.cs` | 16-28 | 13 | 0 |
| class | `Piranha.Manager.Models.ContentEditModel` | `core/Piranha.Manager/Models/ContentEditModel.cs` | 16-146 | 131 | 0 |
| class | `Piranha.Manager.Models.ContentListModel` | `core/Piranha.Manager/Models/ContentListModel.cs` | 19-36 | 18 | 0 |
| class | `Piranha.Manager.Models.ContentListModel.ContentItem` | `core/Piranha.Manager/Models/ContentListModel.cs` | 21-29 | 9 | 0 |
| class | `Piranha.Manager.Models.ContentState` | `core/Piranha.Manager/Models/ContentState.cs` | 16-22 | 7 | 0 |
| class | `Piranha.Manager.Models.LanguageEditModel` | `core/Piranha.Manager/Models/LanguageEditModel.cs` | 18-29 | 12 | 0 |
| class | `Piranha.Manager.Models.MediaFolderModel` | `core/Piranha.Manager/Models/MediaFolderModel.cs` | 13-18 | 6 | 0 |
| class | `Piranha.Manager.Models.MediaListModel` | `core/Piranha.Manager/Models/MediaListModel.cs` | 18-184 | 167 | 0 |
| class | `Piranha.Manager.Models.MediaListModel.FolderItem` | `core/Piranha.Manager/Models/MediaListModel.cs` | 26-42 | 17 | 0 |
| class | `Piranha.Manager.Models.MediaListModel.MediaItem` | `core/Piranha.Manager/Models/MediaListModel.cs` | 47-123 | 77 | 0 |
| class | `Piranha.Manager.Models.MediaUploadModel` | `core/Piranha.Manager/Models/MediaUploadModel.cs` | 18-35 | 18 | 0 |
| class | `Piranha.Manager.Models.ModuleListModel` | `core/Piranha.Manager/Models/ModuleListModel.cs` | 16-35 | 20 | 0 |
| class | `Piranha.Manager.Models.ModuleListModel.ModuleItem` | `core/Piranha.Manager/Models/ModuleListModel.cs` | 21-29 | 9 | 0 |
| class | `Piranha.Manager.Models.PageEditModel` | `core/Piranha.Manager/Models/PageEditModel.cs` | 18-201 | 184 | 0 |
| class | `Piranha.Manager.Models.PageListModel` | `core/Piranha.Manager/Models/PageListModel.cs` | 18-54 | 37 | 0 |
| class | `Piranha.Manager.Models.PageListModel.PageSite` | `core/Piranha.Manager/Models/PageListModel.cs` | 20-27 | 8 | 0 |
| class | `Piranha.Manager.Models.PageListModel.PageItem` | `core/Piranha.Manager/Models/PageListModel.cs` | 29-49 | 21 | 0 |
| class | `Piranha.Manager.Models.PermissionModel` | `core/Piranha.Manager/Models/PermissionModel.cs` | 13-70 | 58 | 0 |
| class | `Piranha.Manager.Models.PermissionModel.AliasPermissions` | `core/Piranha.Manager/Models/PermissionModel.cs` | 15-19 | 5 | 0 |
| class | `Piranha.Manager.Models.PermissionModel.CommentPermissions` | `core/Piranha.Manager/Models/PermissionModel.cs` | 21-25 | 5 | 0 |
| class | `Piranha.Manager.Models.PermissionModel.MediaPermissions` | `core/Piranha.Manager/Models/PermissionModel.cs` | 27-34 | 8 | 0 |
| class | `Piranha.Manager.Models.PermissionModel.PagePermissions` | `core/Piranha.Manager/Models/PermissionModel.cs` | 36-44 | 9 | 0 |
| class | `Piranha.Manager.Models.PermissionModel.PostPermissions` | `core/Piranha.Manager/Models/PermissionModel.cs` | 46-54 | 9 | 0 |
| class | `Piranha.Manager.Models.PermissionModel.SitePermissions` | `core/Piranha.Manager/Models/PermissionModel.cs` | 56-62 | 7 | 0 |
| class | `Piranha.Manager.Models.PostEditModel` | `core/Piranha.Manager/Models/PostEditModel.cs` | 18-184 | 167 | 0 |
| class | `Piranha.Manager.Models.PostListModel` | `core/Piranha.Manager/Models/PostListModel.cs` | 13-49 | 37 | 0 |
| class | `Piranha.Manager.Models.PostListModel.PostItem` | `core/Piranha.Manager/Models/PostListModel.cs` | 15-28 | 14 | 0 |
| class | `Piranha.Manager.Models.PostListModel.PostTypeItem` | `core/Piranha.Manager/Models/PostListModel.cs` | 30-35 | 6 | 0 |
| class | `Piranha.Manager.Models.PostListModel.CategoryItem` | `core/Piranha.Manager/Models/PostListModel.cs` | 37-41 | 5 | 0 |
| class | `Piranha.Manager.Models.PostModalModel` | `core/Piranha.Manager/Models/PostModalModel.cs` | 13-46 | 34 | 0 |
| class | `Piranha.Manager.Models.PostModalModel.PostModalItem` | `core/Piranha.Manager/Models/PostModalModel.cs` | 15-21 | 7 | 0 |
| class | `Piranha.Manager.Models.PostModalModel.SiteItem` | `core/Piranha.Manager/Models/PostModalModel.cs` | 23-27 | 5 | 0 |
| class | `Piranha.Manager.Models.PostModalModel.ArchiveItem` | `core/Piranha.Manager/Models/PostModalModel.cs` | 29-34 | 6 | 0 |
| class | `Piranha.Manager.Models.RouteModel` | `core/Piranha.Manager/Models/RouteModel.cs` | 13-17 | 5 | 0 |
| class | `Piranha.Manager.Models.SiteContentEditModel` | `core/Piranha.Manager/Models/SiteContentEditModel.cs` | 16-16 | 1 | 0 |
| class | `Piranha.Manager.Models.SiteEditModel` | `core/Piranha.Manager/Models/SiteEditModel.cs` | 20-74 | 55 | 1 |
| class | `Piranha.Manager.Models.SiteListModel` | `core/Piranha.Manager/Models/SiteListModel.cs` | 16-37 | 22 | 0 |
| class | `Piranha.Manager.Models.StatusMessage` | `core/Piranha.Manager/Models/StatusMessage.cs` | 16-39 | 24 | 0 |
| class | `Piranha.Manager.Models.StructureModel` | `core/Piranha.Manager/Models/StructureModel.cs` | 13-45 | 33 | 0 |
| class | `Piranha.Manager.Models.StructureModel.StructureItem` | `core/Piranha.Manager/Models/StructureModel.cs` | 15-34 | 20 | 1 |
| class | `Piranha.Manager.Module` | `core/Piranha.Manager/Module.cs` | 17-176 | 160 | 2 |
| record | `Piranha.Manager.PermissionsStructure` | `core/Piranha.Manager/PermissionStructure.cs` | 13-28 | 16 | 1 |
| class | `Piranha.Manager.Permission` | `core/Piranha.Manager/Permissions.cs` | 16-123 | 108 | 1 |
| class | `Piranha.Manager.PreviewSize` | `core/Piranha.Manager/PreviewSize.cs` | 13-29 | 17 | 0 |
| class | `Piranha.Manager.Services.AliasService` | `core/Piranha.Manager/Services/AliasService.cs` | 16-119 | 104 | 4 |
| class | `Piranha.Manager.Services.CommentService` | `core/Piranha.Manager/Services/CommentService.cs` | 16-153 | 138 | 3 |
| class | `Piranha.Manager.Services.ConfigService` | `core/Piranha.Manager/Services/ConfigService.cs` | 15-84 | 70 | 3 |
| class | `Piranha.Manager.Services.ContentService` | `core/Piranha.Manager/Services/ContentService.cs` | 22-570 | 549 | 6 |
| class | `Piranha.Manager.Services.ContentTypeService` | `core/Piranha.Manager/Services/ContentTypeService.cs` | 20-389 | 370 | 9 |
| class | `Piranha.Manager.Services.ContentUtils` | `core/Piranha.Manager/Services/ContentUtils.cs` | 19-90 | 72 | 2 |
| class | `Piranha.Manager.Services.LanguageService` | `core/Piranha.Manager/Services/LanguageService.cs` | 16-113 | 98 | 4 |
| class | `Piranha.Manager.Services.MediaService` | `core/Piranha.Manager/Services/MediaService.cs` | 17-301 | 285 | 10 |
| class | `Piranha.Manager.Services.ModuleService` | `core/Piranha.Manager/Services/ModuleService.cs` | 15-39 | 25 | 1 |
| class | `Piranha.Manager.Services.PageService` | `core/Piranha.Manager/Services/PageService.cs` | 24-886 | 863 | 19 |
| class | `Piranha.Manager.Services.PostService` | `core/Piranha.Manager/Services/PostService.cs` | 24-703 | 680 | 7 |
| class | `Piranha.Manager.Services.SiteService` | `core/Piranha.Manager/Services/SiteService.cs` | 23-332 | 310 | 7 |

### Methods (core/Piranha.Manager)

- `Piranha.Manager.Actions.ModalActions`: ModalActions:30
- `Piranha.Manager.Actions.ToolbarActions`: ToolbarActions:186
- `Piranha.Manager.Models.IndexModel`: IndexModel:23, OnGet:27
- `Piranha.Manager.Models.PagePreviewModel`: PagePreviewModel:26, OnGet:31
- `Piranha.Manager.Models.PostPreviewModel`: PostPreviewModel:26, OnGet:31
- `Piranha.Manager.Controllers.AliasApiController`: AliasApiController:36, List:47, Save:60, Delete:97
- `Piranha.Manager.Controllers.AuthController`: AuthController:33, IActionResult:39
- `Piranha.Manager.Controllers.CommentApiController`: CommentApiController:40, List:50, Approve:58, UnApprove:75, Delete:92
- `Piranha.Manager.Controllers.ConfigApiController`: ConfigApiController:33, ConfigModel:42, AsyncResult:54
- `Piranha.Manager.Controllers.ContentApiController`: ContentApiController:36, BlockListModel:76, CreateBlockAsync:88, CreateRegionAsync:108, List:139, Get:155, GetInfo:169, Create:182, Save:195, Delete:230
- `Piranha.Manager.Controllers.LanguageApiController`: LanguageApiController:34, Get:44, Save:55, Delete:87
- `Piranha.Manager.Controllers.ManagerController`: OnActionExecuting:22, SuccessMessage:41, ErrorMessage:59, InformationMessage:77
- `Piranha.Manager.Controllers.MediaApiController`: MediaApiController:34, Get:45, GetUrl:65, List:89, SaveMeta:100, SaveFolder:122, DeleteFolder:153, Upload:188, Move:239, Delete:298
- `Piranha.Manager.Controllers.ModuleApiController`: ModuleApiController:33, ModuleListModel:42
- `Piranha.Manager.Controllers.PageApiController`: PageApiController:39, List:52, Sitemap:66, Archives:81, Get:97, GetInfo:111, Create:125, CreateRelative:140, CopyRelative:169, Detach:182, SaveDraft:228, SaveUnpublish:244, Revert:258, Delete:288, Move:322, Save:353
- `Piranha.Manager.Controllers.PermissionApiController`: PermissionApiController:32, Get:37
- `Piranha.Manager.Controllers.PostApiController`: PostApiController:38, List:50, Get:63, GetInfo:77, Create:91, Modal:99, SaveDraft:134, SaveUnpublish:150, Revert:164, Delete:195, Save:235
- `Piranha.Manager.Controllers.SiteApiController`: SiteApiController:35, Get:46, GetContent:59, Create:77, Save:90, SaveContent:129, Delete:168
- `Piranha.Manager.Editor.EditorConfig`: FromFile:59
- `Piranha.Manager.Extend.ActionList`: Remove:19
- `ManagerModuleExtensions`: IServiceCollection:40, IApplicationBuilder:129, MapPiranhaManager:144, IMvcBuilder:150, Manager:176
- `ManagerStartupExtensions`: PiranhaServiceBuilder:27, PiranhaApplicationBuilder:65
- `Piranha.Manager.Extensions.RoutedContentExtensions`: GetState:18
- `Piranha.Manager.ManagerScriptDefinition`: GetCrossOriginValueStrValue:42, GetHashCode:67, ManagerScriptDefinition:75, ToString:98, Equals:126
- `Piranha.Manager.MenuExtensions`: GetForUser:25
- `Piranha.Manager.Models.SiteEditModel`: SiteEditModel:70
- `Piranha.Manager.Models.StructureModel.StructureItem`: StructureItem:30
- `Piranha.Manager.Module`: Module:154, Init:164
- `Piranha.Manager.PermissionsStructure`: PermissionsStructure:21
- `Piranha.Manager.Permission`: All:77
- `Piranha.Manager.Services.AliasService`: AliasService:24, GetList:35, Task:83, Delete:100
- `Piranha.Manager.Services.CommentService`: CommentService:24, Get:34, Task:135
- `Piranha.Manager.Services.ConfigService`: ConfigService:23, ConfigModel:32, Save:62
- `Piranha.Manager.Services.ContentService`: ContentService:32, GetListAsync:43, GetByIdAsync:85, CreateAsync:121, Task:319, Transform:329
- `Piranha.Manager.Services.ContentTypeService`: ContentTypeService:30, BlockListModel:93, CreateContentRegionAsync:163, CreatePageRegionAsync:180, CreatePostRegionAsync:197, CreateSiteRegionAsync:214, CreateRegionAsync:231, CreateBlockAsync:281, PopulateFieldOptions:378
- `Piranha.Manager.Services.ContentUtils`: GetBlockFields:26, Block:72
- `Piranha.Manager.Services.LanguageService`: LanguageService:24, Get:33, Delete:58, Save:84
- `Piranha.Manager.Services.MediaService`: MediaService:25, GetById:35, GetFolderBreadCrumb:66, GetFolderBreadCrumbReversed:79, GetList:116, Task:201, DeleteFolder:220, SaveMedia:237, SaveMeta:267, DeleteMedia:290
- `Piranha.Manager.Services.ModuleService`: ModuleListModel:21
- `Piranha.Manager.Services.PageService`: PageService:36, GetList:47, GetPageStructure:81, GetArchivePages:102, GetSiteList:131, GetArchiveList:159, GetSitemap:185, Create:190, CreateRelative:209, Copy:234, CopyRelative:258, GetById:284, Detach:311, Task:523, MovePages:533, GetPosition:551, MapRecursive:572, PageEditModel:599, ParsePublishedDate:872
- `Piranha.Manager.Services.PostService`: PostService:29, GetArchiveMap:35, GetList:114, GetById:181, Create:215, Task:435, PostEditModel:440
- `Piranha.Manager.Services.SiteService`: SiteService:33, GetById:44, GetContentById:63, Create:83, Task:208, SiteEditModel:213, SiteContentEditModel:234

## core/Piranha.Manager.LocalAuth

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.Manager.LocalAuth.Areas.Manager.Pages.LoginModel` | `core/Piranha.Manager.LocalAuth/Areas/Manager/Pages/Login.cshtml.cs` | 21-111 | 91 | 3 |
| class | `Piranha.Manager.LocalAuth.Areas.Manager.Pages.LoginModel.InputModel` | `core/Piranha.Manager.LocalAuth/Areas/Manager/Pages/Login.cshtml.cs` | 60-74 | 15 | 0 |
| class | `Piranha.Manager.LocalAuth.Areas.Manager.Pages.LogoutModel` | `core/Piranha.Manager.LocalAuth/Areas/Manager/Pages/Logout.cshtml.cs` | 20-42 | 23 | 2 |
| interface | `Piranha.Manager.LocalAuth.ISecurity` | `core/Piranha.Manager.LocalAuth/ISecurity.cs` | 16-33 | 18 | 2 |
| enum | `Piranha.Manager.LocalAuth.LoginResult` | `core/Piranha.Manager.LocalAuth/LoginResult.cs` | 16-30 | 15 | 0 |

### Methods (core/Piranha.Manager.LocalAuth)

- `Piranha.Manager.LocalAuth.Areas.Manager.Pages.LoginModel`: LoginModel:31, OnGet:80, OnPostAsync:94
- `Piranha.Manager.LocalAuth.Areas.Manager.Pages.LogoutModel`: LogoutModel:28, OnGet:36
- `Piranha.Manager.LocalAuth.ISecurity`: SignIn:26, Task:32

## core/Piranha.Manager.Localization

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.Manager.Localization.Alias` | `core/Piranha.Manager.Localization/Alias.cs` | 13-13 | 1 | 0 |
| class | `Piranha.Manager.Localization.Comment` | `core/Piranha.Manager.Localization/Comment.cs` | 13-13 | 1 | 0 |
| class | `Piranha.Manager.Localization.Config` | `core/Piranha.Manager.Localization/Config.cs` | 13-13 | 1 | 0 |
| class | `Piranha.Manager.Localization.Content` | `core/Piranha.Manager.Localization/Content.cs` | 13-13 | 1 | 0 |
| class | `Piranha.Manager.Localization.General` | `core/Piranha.Manager.Localization/General.cs` | 13-13 | 1 | 0 |
| class | `Piranha.Manager.Localization.Language` | `core/Piranha.Manager.Localization/Language.cs` | 13-13 | 1 | 0 |
| class | `Piranha.Manager.ManagerLocalizer` | `core/Piranha.Manager.Localization/ManagerLocalizer.cs` | 15-117 | 103 | 1 |
| class | `Piranha.Manager.Localization.Media` | `core/Piranha.Manager.Localization/Media.cs` | 13-13 | 1 | 0 |
| class | `Piranha.Manager.Localization.Menu` | `core/Piranha.Manager.Localization/Menu.cs` | 13-13 | 1 | 0 |
| class | `Piranha.Manager.Localization.Module` | `core/Piranha.Manager.Localization/Module.cs` | 13-13 | 1 | 0 |
| class | `Piranha.Manager.Localization.Page` | `core/Piranha.Manager.Localization/Page.cs` | 13-13 | 1 | 0 |
| class | `Piranha.Manager.Localization.Post` | `core/Piranha.Manager.Localization/Post.cs` | 13-13 | 1 | 0 |
| class | `Piranha.Manager.Localization.Security` | `core/Piranha.Manager.Localization/Security.cs` | 13-13 | 1 | 0 |
| class | `Piranha.Manager.Localization.Site` | `core/Piranha.Manager.Localization/Site.cs` | 13-13 | 1 | 0 |

### Methods (core/Piranha.Manager.Localization)

- `Piranha.Manager.ManagerLocalizer`: ManagerLocalizer:88

## core/Piranha.Manager.TinyMCE

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `TinyMCEExtensions` | `core/Piranha.Manager.TinyMCE/Extensions/TinyMCEExtensions.cs` | 19-55 | 37 | 2 |
| class | `TinyMCEStartupExtensions` | `core/Piranha.Manager.TinyMCE/Extensions/TinyMCEStartupExtensions.cs` | 17-42 | 26 | 2 |
| class | `Piranha.Manager.TinyMCE.Module` | `core/Piranha.Manager.TinyMCE/Module.cs` | 19-69 | 51 | 2 |

### Methods (core/Piranha.Manager.TinyMCE)

- `TinyMCEExtensions`: IServiceCollection:26, IApplicationBuilder:39
- `TinyMCEStartupExtensions`: PiranhaServiceBuilder:24, PiranhaApplicationBuilder:36
- `Piranha.Manager.TinyMCE.Module`: Module:59, Init:68

## core/Piranha.WebApi

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `WebApiModuleExtensions` | `core/Piranha.WebApi/Extensions/WebApiModuleExtensions.cs` | 15-74 | 60 | 2 |
| class | `Piranha.WebApi.MediaApiController` | `core/Piranha.WebApi/MediaApiController.cs` | 16-91 | 76 | 4 |
| class | `Piranha.WebApi.Module` | `core/Piranha.WebApi/Module.cs` | 16-93 | 78 | 2 |
| class | `Piranha.WebApi.PageApiController` | `core/Piranha.WebApi/PageApiController.cs` | 17-156 | 140 | 7 |
| class | `Piranha.WebApi.Permissions` | `core/Piranha.WebApi/Permissions.cs` | 16-22 | 7 | 0 |
| class | `Piranha.WebApi.PostApiController` | `core/Piranha.WebApi/PostApiController.cs` | 17-116 | 100 | 5 |
| class | `Piranha.WebApi.SitemapApiController` | `core/Piranha.WebApi/SitemapApiController.cs` | 16-52 | 37 | 2 |
| class | `Piranha.WebApi.WebApiOptions` | `core/Piranha.WebApi/WebApiOptions.cs` | 13-20 | 8 | 0 |

### Methods (core/Piranha.WebApi)

- `WebApiModuleExtensions`: PiranhaServiceBuilder:23, IServiceCollection:37
- `Piranha.WebApi.MediaApiController`: MediaApiController:28, GetById:39, GetByFolderId:60, GetStructure:78
- `Piranha.WebApi.Module`: Module:75, Init:85
- `Piranha.WebApi.PageApiController`: PageApiController:29, GetById:41, GetBySlug:61, GetBySlugAndSite:82, GetInfoById:102, GetInfoBySlug:122, GetInfoBySlugAndSite:143
- `Piranha.WebApi.PostApiController`: PostApiController:29, GetById:41, GetBySlugAndArchive:62, GetInfoById:82, GetInfoBySlugAndSite:103
- `Piranha.WebApi.SitemapApiController`: SitemapApiController:28, GetById:39

## data/Piranha.Data.EF

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.Data.Alias` | `data/Piranha.Data.EF/Data/Alias.cs` | 13-21 | 9 | 0 |
| class | `Piranha.Data.Block` | `data/Piranha.Data.EF/Data/Block.cs` | 16-40 | 25 | 0 |
| class | `Piranha.Data.BlockBase` | `data/Piranha.Data.EF/Data/BlockBase.cs` | 16-39 | 24 | 0 |
| class | `Piranha.Data.BlockField` | `data/Piranha.Data.EF/Data/BlockField.cs` | 18-26 | 9 | 0 |
| class | `Piranha.Data.BlockFieldBase` | `data/Piranha.Data.EF/Data/BlockFieldBase.cs` | 16-51 | 36 | 0 |
| class | `Piranha.Data.Category` | `data/Piranha.Data.EF/Data/Category.cs` | 15-29 | 15 | 0 |
| class | `Piranha.Data.Comment` | `data/Piranha.Data.EF/Data/Comment.cs` | 13-57 | 45 | 0 |
| class | `Piranha.Data.Content` | `data/Piranha.Data.EF/Data/Content.cs` | 13-103 | 91 | 2 |
| class | `Piranha.Data.ContentBase` | `data/Piranha.Data.EF/Data/ContentBase.cs` | 13-40 | 28 | 0 |
| class | `Piranha.Data.ContentBlock` | `data/Piranha.Data.EF/Data/ContentBlock.cs` | 18-36 | 19 | 0 |
| class | `Piranha.Data.ContentBlockField` | `data/Piranha.Data.EF/Data/ContentBlockField.cs` | 18-63 | 46 | 2 |
| class | `Piranha.Data.ContentBlockFieldTranslation` | `data/Piranha.Data.EF/Data/ContentBlockFieldTranslation.cs` | 13-40 | 28 | 0 |
| class | `Piranha.Data.ContentField` | `data/Piranha.Data.EF/Data/ContentField.cs` | 15-65 | 51 | 2 |
| class | `Piranha.Data.ContentFieldBase` | `data/Piranha.Data.EF/Data/ContentFieldBase.cs` | 13-45 | 33 | 0 |
| class | `Piranha.Data.ContentFieldTranslation` | `data/Piranha.Data.EF/Data/ContentFieldTranslation.cs` | 13-40 | 28 | 0 |
| class | `Piranha.Data.ContentGroup` | `data/Piranha.Data.EF/Data/ContentGroup.cs` | 13-25 | 13 | 0 |
| class | `Piranha.Data.ContentRevisionBase` | `data/Piranha.Data.EF/Data/ContentRevisionBase.cs` | 15-45 | 31 | 1 |
| class | `Piranha.Data.ContentTaxonomy` | `data/Piranha.Data.EF/Data/ContentTaxonomy.cs` | 15-38 | 24 | 0 |
| class | `Piranha.Data.ContentTranslation` | `data/Piranha.Data.EF/Data/ContentTranslation.cs` | 13-50 | 38 | 0 |
| class | `Piranha.Data.ContentType` | `data/Piranha.Data.EF/Data/ContentType.cs` | 13-20 | 8 | 0 |
| class | `Piranha.Data.ContentTypeBase` | `data/Piranha.Data.EF/Data/ContentTypeBase.cs` | 13-40 | 28 | 0 |
| interface | `Piranha.Data.ICategorized` | `data/Piranha.Data.EF/Data/ICategorized.cs` | 16-22 | 7 | 0 |
| interface | `Piranha.Data.IContentBlock` | `data/Piranha.Data.EF/Data/IContentBlock.cs` | 16-37 | 22 | 0 |
| interface | `Piranha.Data.ITranslatable` | `data/Piranha.Data.EF/Data/ITranslatable.cs` | 16-27 | 12 | 2 |
| class | `Piranha.Data.Language` | `data/Piranha.Data.EF/Data/Language.cs` | 13-35 | 23 | 0 |
| class | `Piranha.Data.Media` | `data/Piranha.Data.EF/Data/Media.cs` | 15-118 | 104 | 2 |
| class | `Piranha.Data.MediaFolder` | `data/Piranha.Data.EF/Data/MediaFolder.cs` | 13-20 | 8 | 0 |
| class | `Piranha.Data.MediaVersion` | `data/Piranha.Data.EF/Data/MediaVersion.cs` | 15-29 | 15 | 0 |
| class | `Piranha.Data.Page` | `data/Piranha.Data.EF/Data/Page.cs` | 13-118 | 106 | 0 |
| class | `Piranha.Data.PageBlock` | `data/Piranha.Data.EF/Data/PageBlock.cs` | 18-57 | 40 | 0 |
| class | `Piranha.Data.PageComment` | `data/Piranha.Data.EF/Data/PageComment.cs` | 13-25 | 13 | 0 |
| class | `Piranha.Data.PageField` | `data/Piranha.Data.EF/Data/PageField.cs` | 15-28 | 14 | 0 |
| class | `Piranha.Data.PagePermission` | `data/Piranha.Data.EF/Data/PagePermission.cs` | 15-23 | 9 | 0 |
| class | `Piranha.Data.PageRevision` | `data/Piranha.Data.EF/Data/PageRevision.cs` | 13-25 | 13 | 0 |
| class | `Piranha.Data.PageType` | `data/Piranha.Data.EF/Data/PageType.cs` | 13-14 | 2 | 0 |
| class | `Piranha.Data.Param` | `data/Piranha.Data.EF/Data/Param.cs` | 16-17 | 2 | 0 |
| class | `Piranha.Data.Post` | `data/Piranha.Data.EF/Data/Post.cs` | 13-95 | 83 | 0 |
| class | `Piranha.Data.PostBlock` | `data/Piranha.Data.EF/Data/PostBlock.cs` | 18-57 | 40 | 0 |
| class | `Piranha.Data.PostComment` | `data/Piranha.Data.EF/Data/PostComment.cs` | 13-25 | 13 | 0 |
| class | `Piranha.Data.PostField` | `data/Piranha.Data.EF/Data/PostField.cs` | 15-28 | 14 | 0 |
| class | `Piranha.Data.PostPermission` | `data/Piranha.Data.EF/Data/PostPermissions.cs` | 15-23 | 9 | 0 |
| class | `Piranha.Data.PostRevision` | `data/Piranha.Data.EF/Data/PostRevision.cs` | 13-25 | 13 | 0 |
| class | `Piranha.Data.PostTag` | `data/Piranha.Data.EF/Data/PostTag.cs` | 15-38 | 24 | 0 |
| class | `Piranha.Data.PostType` | `data/Piranha.Data.EF/Data/PostType.cs` | 13-14 | 2 | 0 |
| class | `Piranha.Data.RoutedContentBase` | `data/Piranha.Data.EF/Data/RoutedContentBase.cs` | 13-76 | 64 | 0 |
| class | `Piranha.Data.Site` | `data/Piranha.Data.EF/Data/Site.cs` | 13-66 | 54 | 0 |
| class | `Piranha.Data.SiteField` | `data/Piranha.Data.EF/Data/SiteField.cs` | 13-25 | 13 | 0 |
| class | `Piranha.Data.SiteType` | `data/Piranha.Data.EF/Data/SiteType.cs` | 13-14 | 2 | 0 |
| class | `Piranha.Data.Tag` | `data/Piranha.Data.EF/Data/Tag.cs` | 15-29 | 15 | 0 |
| class | `Piranha.Data.Taxonomy` | `data/Piranha.Data.EF/Data/Taxonomy.cs` | 13-25 | 13 | 0 |
| class | `Piranha.Data.TaxonomyBase` | `data/Piranha.Data.EF/Data/TaxonomyBase.cs` | 13-40 | 28 | 0 |
| enum | `Piranha.Data.TaxonomyType` | `data/Piranha.Data.EF/Data/TaxonomyType.cs` | 16-21 | 6 | 0 |
| class | `Piranha.Db` | `data/Piranha.Data.EF/Db.cs` | 16-550 | 535 | 3 |
| class | `PiranhaEFExtensions` | `data/Piranha.Data.EF/Extensions/PiranhaEFExtensions.cs` | 17-93 | 77 | 2 |
| interface | `Piranha.IDb` | `data/Piranha.Data.EF/IDb.cs` | 18-229 | 212 | 3 |
| class | `Piranha.Data.EF.Mapping.DataModelMapper` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 15-391 | 377 | 13 |
| class | `Piranha.Data.EF.Module` | `data/Piranha.Data.EF/Module.cs` | 18-54 | 37 | 1 |
| class | `Piranha.Repositories.AliasRepository` | `data/Piranha.Data.EF/Repositories/AliasRepository.cs` | 16-172 | 157 | 6 |
| class | `Piranha.Repositories.ArchiveRepository` | `data/Piranha.Data.EF/Repositories/ArchiveRepository.cs` | 15-83 | 69 | 4 |
| class | `Piranha.Repositories.ContentGroupRepository` | `data/Piranha.Data.EF/Repositories/ContentGroupRepository.cs` | 18-111 | 94 | 4 |
| class | `Piranha.Repositories.ContentRepository` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 17-617 | 601 | 11 |
| class | `Piranha.Repositories.ContentTypeRepository` | `data/Piranha.Data.EF/Repositories/ContentTypeRepository.cs` | 17-133 | 117 | 5 |
| class | `Piranha.Repositories.LanguageRepository` | `data/Piranha.Data.EF/Repositories/LanguageRepository.cs` | 16-132 | 117 | 5 |
| class | `Piranha.Repositories.MediaRepository` | `data/Piranha.Data.EF/Repositories/MediaRepository.cs` | 18-324 | 307 | 9 |
| class | `Piranha.Repositories.MediaRepository.FolderCount` | `data/Piranha.Data.EF/Repositories/MediaRepository.cs` | 20-24 | 5 | 0 |
| class | `Piranha.Repositories.PageRepository` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 18-980 | 963 | 18 |
| class | `Piranha.Repositories.PageTypeRepository` | `data/Piranha.Data.EF/Repositories/PageTypeRepository.cs` | 17-111 | 95 | 4 |
| class | `Piranha.Repositories.ParamRepository` | `data/Piranha.Data.EF/Repositories/ParamRepository.cs` | 16-137 | 122 | 5 |
| class | `Piranha.Repositories.PostRepository` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 18-1093 | 1076 | 19 |
| class | `Piranha.Repositories.PostTypeRepository` | `data/Piranha.Data.EF/Repositories/PostTypeRepository.cs` | 17-111 | 95 | 4 |
| class | `Piranha.Repositories.SiteRepository` | `data/Piranha.Data.EF/Repositories/SiteRepository.cs` | 20-392 | 373 | 9 |
| class | `Piranha.Repositories.SiteTypeRepository` | `data/Piranha.Data.EF/Repositories/SiteTypeRepository.cs` | 17-110 | 94 | 4 |
| interface | `Piranha.Services.IContentService` | `data/Piranha.Data.EF/Services/IContentService.cs` | 20-77 | 58 | 4 |
| interface | `Piranha.Services.IContentServiceFactory` | `data/Piranha.Data.EF/Services/IContentServiceFactory.cs` | 16-50 | 35 | 5 |
| class | `Piranha.Services.ContentService` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 20-860 | 841 | 15 |
| class | `Piranha.Services.ContentServiceFactory` | `data/Piranha.Data.EF/Services/Internal/ContentServiceFactory.cs` | 14-59 | 46 | 6 |

### Methods (data/Piranha.Data.EF)

- `Piranha.Data.Content`: SetTranslation:73, GetTranslation:99
- `Piranha.Data.ContentBlockField`: SetTranslation:38, GetTranslation:59
- `Piranha.Data.ContentField`: SetTranslation:40, GetTranslation:61
- `Piranha.Data.ContentRevisionBase`: T:39
- `Piranha.Data.ITranslatable`: SetTranslation:24, GetTranslation:26
- `Piranha.Data.Media`: DeSerializeProperties:91, SerializeProperties:108
- `Piranha.Db`: Db:228, OnModelCreating:251, Seed:462
- `PiranhaEFExtensions`: PiranhaServiceBuilder:29, IServiceCollection:65
- `Piranha.IDb`: Set:218, SaveChanges:223, SaveChangesAsync:228
- `Piranha.Data.EF.Mapping.DataModelMapper`: MapToModel:17, MapToData:40, Map:195, MapContentBase:210, MapRoutedContentBase:242, ImageField:288, ToTaxonomy:315, GetPrimaryImageId:326, GetExcerpt:337, GetRedirectUrl:348, GetRedirectType:359, GetEnableComments:370, GetCloseCommentsAfterDays:381
- `Piranha.Data.EF.Module`: Init:53
- `Piranha.Repositories.AliasRepository`: AliasRepository:24, GetAll:34, GetById:60, GetByAliasUrl:84, GetByRedirectUrl:108, Task:160
- `Piranha.Repositories.ArchiveRepository`: ArchiveRepository:26, GetPostCount:31, GetPosts:37, GetQuery:48
- `Piranha.Repositories.ContentGroupRepository`: ContentGroupRepository:26, GetAllAsync:35, GetByIdAsync:56, Task:99
- `Piranha.Repositories.ContentRepository`: ContentRepository:27, GetAll:39, GetById:65, GetAllCategories:84, GetAllTags:94, GetTranslationStatusById:105, GetTranslationStatusByGroup:132, GetAllTaxonomies:489, GetTranslationStatus:512, GetQuery:564, Task:582
- `Piranha.Repositories.ContentTypeRepository`: ContentTypeRepository:25, GetAll:34, GetByGroup:55, GetById:77, Task:121
- `Piranha.Repositories.LanguageRepository`: LanguageRepository:24, GetAll:33, GetById:54, GetDefault:74, Task:120
- `Piranha.Repositories.MediaRepository`: MediaRepository:32, GetAll:42, CountAll:56, GetAllFolders:67, GetById:94, GetFolderById:105, GetStructure:121, Task:278, Sort:299
- `Piranha.Repositories.PageRepository`: PageRepository:28, GetAll:39, GetAllBlogs:56, GetAllDrafts:74, GetAllPendingComments:107, GetStartpage:119, GetById:138, GetByIds:157, GetBySlug:179, GetDraftById:198, Move:231, GetCommentById:260, Delete:385, GetAllComments:485, Save:540, GetQuery:899, Task:925, MovePages:970
- `Piranha.Repositories.PageTypeRepository`: PageTypeRepository:25, GetAll:34, GetById:55, Task:99
- `Piranha.Repositories.ParamRepository`: ParamRepository:24, GetAll:33, GetById:56, GetByKey:77, Task:125
- `Piranha.Repositories.PostRepository`: PostRepository:28, GetAll:41, GetAllBySiteId:71, GetAllCategories:89, GetAllTags:110, GetAllDrafts:132, GetAllPendingComments:165, GetById:177, GetBySlug:197, GetDraftById:217, GetCount:247, GetCategoryBySlug:260, GetCategoryById:277, GetTagBySlug:295, GetTagById:312, GetCommentById:329, GetAllComments:543, GetQuery:1030, Task:1057
- `Piranha.Repositories.PostTypeRepository`: PostTypeRepository:25, GetAll:34, GetById:55, Task:99
- `Piranha.Repositories.SiteRepository`: SiteRepository:30, GetAll:40, GetById:84, GetByInternalId:123, GetDefault:161, GetContentById:211, GetSitemap:244, Task:351, Sort:371
- `Piranha.Repositories.SiteTypeRepository`: SiteTypeRepository:25, GetAll:34, GetById:55, Task:99
- `Piranha.Services.IContentService`: TransformAsync:34, TContent:45, TransformBlocks:68, TransformContentBlocks:76
- `Piranha.Services.IContentServiceFactory`: Create:22, CreateContentService:31, CreatePageService:37, CreatePostService:43, CreateSiteService:49
- `Piranha.Services.ContentService`: ContentService:33, TransformAsync:39, TContent:167, TransformBlocks:374, TransformContentBlocks:433, IEnumerable:519, GetRegion:543, HasRegion:562, MapRegion:583, SetSimpleValue:662, AddSimpleValue:688, SetComplexValue:715, Task:752, DeserializeValue:822, GetComplexValue:843
- `Piranha.Services.ContentServiceFactory`: ContentServiceFactory:22, Create:28, CreateContentService:37, CreatePageService:43, CreatePostService:49, CreateSiteService:55

## data/Piranha.Data.EF.MySql

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.Data.EF.MySql.DbFactory` | `data/Piranha.Data.EF.MySql/DbFactory.cs` | 22-38 | 17 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.InitialCreate` | `data/Piranha.Data.EF.MySql/Migrations/20171129204436_InitialCreate.Designer.cs` | 14-272 | 259 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.InitialCreate` | `data/Piranha.Data.EF.MySql/Migrations/20171129204436_InitialCreate.cs` | 8-230 | 223 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddBlogging` | `data/Piranha.Data.EF.MySql/Migrations/20171215130248_AddBlogging.Designer.cs` | 14-500 | 487 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddBlogging` | `data/Piranha.Data.EF.MySql/Migrations/20171215130248_AddBlogging.cs` | 8-230 | 223 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddMediaVersions` | `data/Piranha.Data.EF.MySql/Migrations/20180124170844_AddMediaVersions.Designer.cs` | 14-533 | 520 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddMediaVersions` | `data/Piranha.Data.EF.MySql/Migrations/20180124170844_AddMediaVersions.cs` | 8-64 | 57 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddAliases` | `data/Piranha.Data.EF.MySql/Migrations/20180203063923_AddAliases.Designer.cs` | 14-570 | 557 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddAliases` | `data/Piranha.Data.EF.MySql/Migrations/20180203063923_AddAliases.cs` | 8-48 | 41 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddCLRContentType` | `data/Piranha.Data.EF.MySql/Migrations/20180331212736_AddCLRContentType.Designer.cs` | 14-576 | 563 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddCLRContentType` | `data/Piranha.Data.EF.MySql/Migrations/20180331212736_AddCLRContentType.cs` | 8-36 | 29 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddBlocks` | `data/Piranha.Data.EF.MySql/Migrations/20180424093712_AddBlocks.Designer.cs` | 14-668 | 655 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddBlocks` | `data/Piranha.Data.EF.MySql/Migrations/20180424093712_AddBlocks.cs` | 8-106 | 99 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddOriginalPageIdToPage` | `data/Piranha.Data.EF.MySql/Migrations/20180430082044_AddOriginalPageIdToPage.Designer.cs` | 15-672 | 658 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddOriginalPageIdToPage` | `data/Piranha.Data.EF.MySql/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 7-23 | 17 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddPostBlocks` | `data/Piranha.Data.EF.MySql/Migrations/20180514215842_AddPostBlocks.Designer.cs` | 14-704 | 691 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddPostBlocks` | `data/Piranha.Data.EF.MySql/Migrations/20180514215842_AddPostBlocks.cs` | 8-56 | 49 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddSiteContent` | `data/Piranha.Data.EF.MySql/Migrations/20180529100047_AddSiteContent.Designer.cs` | 14-765 | 752 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddSiteContent` | `data/Piranha.Data.EF.MySql/Migrations/20180529100047_AddSiteContent.cs` | 8-75 | 68 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddMediaVersionExtension` | `data/Piranha.Data.EF.MySql/Migrations/20180531092411_AddMediaVersionExtension.Designer.cs` | 11-765 | 755 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddMediaVersionExtension` | `data/Piranha.Data.EF.MySql/Migrations/20180531092411_AddMediaVersionExtension.cs` | 6-24 | 19 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddBlockParentId` | `data/Piranha.Data.EF.MySql/Migrations/20180611095956_AddBlockParentId.Designer.cs` | 11-769 | 759 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddBlockParentId` | `data/Piranha.Data.EF.MySql/Migrations/20180611095956_AddBlockParentId.cs` | 7-33 | 27 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddSiteContentLastModified` | `data/Piranha.Data.EF.MySql/Migrations/20181016205919_AddSiteContentLastModified.Designer.cs` | 11-771 | 761 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddSiteContentLastModified` | `data/Piranha.Data.EF.MySql/Migrations/20181016205919_AddSiteContentLastModified.cs` | 7-24 | 18 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddSiteCulture` | `data/Piranha.Data.EF.MySql/Migrations/20181019125207_AddSiteCulture.Designer.cs` | 11-774 | 764 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddSiteCulture` | `data/Piranha.Data.EF.MySql/Migrations/20181019125207_AddSiteCulture.cs` | 6-24 | 19 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.MoveBlockParentId` | `data/Piranha.Data.EF.MySql/Migrations/20190516105914_MoveBlockParentId.Designer.cs` | 11-776 | 766 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.MoveBlockParentId` | `data/Piranha.Data.EF.MySql/Migrations/20190516105914_MoveBlockParentId.cs` | 7-24 | 18 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddPageRevisions` | `data/Piranha.Data.EF.MySql/Migrations/20190528064439_AddPageRevisions.Designer.cs` | 11-802 | 792 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddPageRevisions` | `data/Piranha.Data.EF.MySql/Migrations/20190528064439_AddPageRevisions.cs` | 7-43 | 37 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddPostRevisions` | `data/Piranha.Data.EF.MySql/Migrations/20190712055600_AddPostRevisions.Designer.cs` | 11-828 | 818 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddPostRevisions` | `data/Piranha.Data.EF.MySql/Migrations/20190712055600_AddPostRevisions.cs` | 7-43 | 37 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddComments` | `data/Piranha.Data.EF.MySql/Migrations/20200217163541_AddComments.Designer.cs` | 11-1188 | 1178 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddComments` | `data/Piranha.Data.EF.MySql/Migrations/20200217163541_AddComments.cs` | 7-212 | 206 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddPostInformation` | `data/Piranha.Data.EF.MySql/Migrations/20200306083932_AddPostInformation.Designer.cs` | 11-1194 | 1184 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddPostInformation` | `data/Piranha.Data.EF.MySql/Migrations/20200306083932_AddPostInformation.cs` | 7-33 | 27 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddPageInformation` | `data/Piranha.Data.EF.MySql/Migrations/20200517213814_AddPageInformation.Designer.cs` | 11-1200 | 1190 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddPageInformation` | `data/Piranha.Data.EF.MySql/Migrations/20200517213814_AddPageInformation.cs` | 7-51 | 45 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddSiteLogo` | `data/Piranha.Data.EF.MySql/Migrations/20200622075002_AddSiteLogo.Designer.cs` | 11-1203 | 1193 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddSiteLogo` | `data/Piranha.Data.EF.MySql/Migrations/20200622075002_AddSiteLogo.cs` | 7-24 | 18 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddOgFields` | `data/Piranha.Data.EF.MySql/Migrations/20200810081648_AddOgFields.Designer.cs` | 11-1233 | 1223 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddOgFields` | `data/Piranha.Data.EF.MySql/Migrations/20200810081648_AddOgFields.cs` | 7-95 | 89 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddGenericContent` | `data/Piranha.Data.EF.MySql/Migrations/20201222063921_AddGenericContent.Designer.cs` | 11-1722 | 1712 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddGenericContent` | `data/Piranha.Data.EF.MySql/Migrations/20201222063921_AddGenericContent.cs` | 7-366 | 360 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddContentBlocks` | `data/Piranha.Data.EF.MySql/Migrations/20210406113237_AddContentBlocks.Designer.cs` | 11-1856 | 1846 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddContentBlocks` | `data/Piranha.Data.EF.MySql/Migrations/20210406113237_AddContentBlocks.cs` | 7-119 | 113 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.AddTranslationLastModified` | `data/Piranha.Data.EF.MySql/Migrations/20210429141742_AddTranslationLastModified.Designer.cs` | 11-1859 | 1849 | 1 |
| class | `Piranha.Data.EF.MySql.Migrations.AddTranslationLastModified` | `data/Piranha.Data.EF.MySql/Migrations/20210429141742_AddTranslationLastModified.cs` | 7-26 | 20 | 2 |
| class | `Piranha.Data.EF.MySql.Migrations.DbModelSnapshot` | `data/Piranha.Data.EF.MySql/Migrations/DbModelSnapshot.cs` | 11-1859 | 1849 | 1 |
| class | `Piranha.Data.EF.MySql.MySqlDb` | `data/Piranha.Data.EF.MySql/MySqlDb.cs` | 16-26 | 11 | 1 |

### Methods (data/Piranha.Data.EF.MySql)

- `Piranha.Data.EF.MySql.DbFactory`: MySqlDb:30
- `Piranha.Data.EF.MySql.MySqlDb`: MySqlDb:23

## data/Piranha.Data.EF.PostgreSql

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.Data.EF.PostgreSql.DbFactory` | `data/Piranha.Data.EF.PostgreSql/DbFactory.cs` | 23-37 | 15 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.InitialCreate` | `data/Piranha.Data.EF.PostgreSql/Migrations/20171129204436_InitialCreate.Designer.cs` | 14-272 | 259 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.InitialCreate` | `data/Piranha.Data.EF.PostgreSql/Migrations/20171129204436_InitialCreate.cs` | 8-230 | 223 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddBlogging` | `data/Piranha.Data.EF.PostgreSql/Migrations/20171215130248_AddBlogging.Designer.cs` | 14-500 | 487 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddBlogging` | `data/Piranha.Data.EF.PostgreSql/Migrations/20171215130248_AddBlogging.cs` | 8-230 | 223 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddMediaVersions` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180124170844_AddMediaVersions.Designer.cs` | 14-533 | 520 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddMediaVersions` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180124170844_AddMediaVersions.cs` | 8-64 | 57 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddAliases` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180203063923_AddAliases.Designer.cs` | 14-570 | 557 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddAliases` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180203063923_AddAliases.cs` | 8-48 | 41 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddCLRContentType` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180331212736_AddCLRContentType.Designer.cs` | 14-576 | 563 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddCLRContentType` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180331212736_AddCLRContentType.cs` | 8-36 | 29 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddBlocks` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180424093712_AddBlocks.Designer.cs` | 14-668 | 655 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddBlocks` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180424093712_AddBlocks.cs` | 8-106 | 99 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddOriginalPageIdToPage` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180430082044_AddOriginalPageIdToPage.Designer.cs` | 15-672 | 658 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddOriginalPageIdToPage` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 7-23 | 17 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddPostBlocks` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180514215842_AddPostBlocks.Designer.cs` | 14-704 | 691 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddPostBlocks` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180514215842_AddPostBlocks.cs` | 8-56 | 49 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddSiteContent` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180529100047_AddSiteContent.Designer.cs` | 14-765 | 752 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddSiteContent` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180529100047_AddSiteContent.cs` | 8-75 | 68 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddMediaVersionExtension` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180531092411_AddMediaVersionExtension.Designer.cs` | 11-765 | 755 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddMediaVersionExtension` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180531092411_AddMediaVersionExtension.cs` | 6-24 | 19 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddBlockParentId` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180611095956_AddBlockParentId.Designer.cs` | 11-769 | 759 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddBlockParentId` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180611095956_AddBlockParentId.cs` | 7-33 | 27 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddSiteContentLastModified` | `data/Piranha.Data.EF.PostgreSql/Migrations/20181016205919_AddSiteContentLastModified.Designer.cs` | 11-771 | 761 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddSiteContentLastModified` | `data/Piranha.Data.EF.PostgreSql/Migrations/20181016205919_AddSiteContentLastModified.cs` | 7-24 | 18 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddSiteCulture` | `data/Piranha.Data.EF.PostgreSql/Migrations/20181019125207_AddSiteCulture.Designer.cs` | 11-774 | 764 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddSiteCulture` | `data/Piranha.Data.EF.PostgreSql/Migrations/20181019125207_AddSiteCulture.cs` | 6-24 | 19 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.MoveBlockParentId` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190516105914_MoveBlockParentId.Designer.cs` | 11-776 | 766 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.MoveBlockParentId` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190516105914_MoveBlockParentId.cs` | 7-24 | 18 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddPageRevisions` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190528064439_AddPageRevisions.Designer.cs` | 11-802 | 792 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddPageRevisions` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190528064439_AddPageRevisions.cs` | 7-43 | 37 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddPostRevisions` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190712055600_AddPostRevisions.Designer.cs` | 11-828 | 818 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddPostRevisions` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190712055600_AddPostRevisions.cs` | 7-43 | 37 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddComments` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200220090946_AddComments.Designer.cs` | 12-1190 | 1179 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddComments` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200220090946_AddComments.cs` | 7-212 | 206 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddPostInformation` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200503064322_AddPostInformation.Designer.cs` | 12-1196 | 1185 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddPostInformation` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200503064322_AddPostInformation.cs` | 7-33 | 27 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddPageInformation` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200517214107_AddPageInformation.Designer.cs` | 12-1202 | 1191 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddPageInformation` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200517214107_AddPageInformation.cs` | 7-51 | 45 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddSiteLogo` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200622080300_AddSiteLogo.Designer.cs` | 12-1205 | 1194 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddSiteLogo` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200622080300_AddSiteLogo.cs` | 7-24 | 18 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddOgFields` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200810082042_AddOgFields.Designer.cs` | 12-1235 | 1224 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddOgFields` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200810082042_AddOgFields.cs` | 7-95 | 89 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddGenericContent` | `data/Piranha.Data.EF.PostgreSql/Migrations/20201222064130_AddGenericContent.Designer.cs` | 12-1724 | 1713 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddGenericContent` | `data/Piranha.Data.EF.PostgreSql/Migrations/20201222064130_AddGenericContent.cs` | 7-366 | 360 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddContentBlocks` | `data/Piranha.Data.EF.PostgreSql/Migrations/20210406113524_AddContentBlocks.Designer.cs` | 12-1858 | 1847 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddContentBlocks` | `data/Piranha.Data.EF.PostgreSql/Migrations/20210406113524_AddContentBlocks.cs` | 7-119 | 113 | 2 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddTranslationLastModified` | `data/Piranha.Data.EF.PostgreSql/Migrations/20210429141949_AddTranslationLastModified.Designer.cs` | 12-1861 | 1850 | 1 |
| class | `Piranha.Data.EF.PostgreSql.Migrations.AddTranslationLastModified` | `data/Piranha.Data.EF.PostgreSql/Migrations/20210429141949_AddTranslationLastModified.cs` | 7-26 | 20 | 2 |
| class | `Piranha.Data.EF.PostgreSql.DbModelSnapshot` | `data/Piranha.Data.EF.PostgreSql/Migrations/DbModelSnapshot.cs` | 12-1861 | 1850 | 1 |
| class | `Piranha.Data.EF.PostgreSql.PostgreSqlDb` | `data/Piranha.Data.EF.PostgreSql/PostgreSqlDb.cs` | 16-27 | 12 | 1 |

### Methods (data/Piranha.Data.EF.PostgreSql)

- `Piranha.Data.EF.PostgreSql.DbFactory`: PostgreSqlDb:31
- `Piranha.Data.EF.PostgreSql.PostgreSqlDb`: PostgreSqlDb:23

## data/Piranha.Data.EF.SQLServer

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.Data.EF.SQLServer.DbFactory` | `data/Piranha.Data.EF.SQLServer/DbFactory.cs` | 22-36 | 15 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.InitialCreate` | `data/Piranha.Data.EF.SQLServer/Migrations/20171129204436_InitialCreate.Designer.cs` | 14-272 | 259 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.InitialCreate` | `data/Piranha.Data.EF.SQLServer/Migrations/20171129204436_InitialCreate.cs` | 8-230 | 223 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddBlogging` | `data/Piranha.Data.EF.SQLServer/Migrations/20171215130248_AddBlogging.Designer.cs` | 14-500 | 487 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddBlogging` | `data/Piranha.Data.EF.SQLServer/Migrations/20171215130248_AddBlogging.cs` | 8-230 | 223 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddMediaVersions` | `data/Piranha.Data.EF.SQLServer/Migrations/20180124170844_AddMediaVersions.Designer.cs` | 14-533 | 520 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddMediaVersions` | `data/Piranha.Data.EF.SQLServer/Migrations/20180124170844_AddMediaVersions.cs` | 8-64 | 57 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddAliases` | `data/Piranha.Data.EF.SQLServer/Migrations/20180203063923_AddAliases.Designer.cs` | 14-570 | 557 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddAliases` | `data/Piranha.Data.EF.SQLServer/Migrations/20180203063923_AddAliases.cs` | 8-48 | 41 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddCLRContentType` | `data/Piranha.Data.EF.SQLServer/Migrations/20180331212736_AddCLRContentType.Designer.cs` | 14-576 | 563 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddCLRContentType` | `data/Piranha.Data.EF.SQLServer/Migrations/20180331212736_AddCLRContentType.cs` | 8-36 | 29 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddBlocks` | `data/Piranha.Data.EF.SQLServer/Migrations/20180424093712_AddBlocks.Designer.cs` | 14-668 | 655 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddBlocks` | `data/Piranha.Data.EF.SQLServer/Migrations/20180424093712_AddBlocks.cs` | 8-106 | 99 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddOriginalPageIdToPage` | `data/Piranha.Data.EF.SQLServer/Migrations/20180430082044_AddOriginalPageIdToPage.Designer.cs` | 15-672 | 658 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddOriginalPageIdToPage` | `data/Piranha.Data.EF.SQLServer/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 7-23 | 17 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddPostBlocks` | `data/Piranha.Data.EF.SQLServer/Migrations/20180514215842_AddPostBlocks.Designer.cs` | 14-704 | 691 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddPostBlocks` | `data/Piranha.Data.EF.SQLServer/Migrations/20180514215842_AddPostBlocks.cs` | 8-56 | 49 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddSiteContent` | `data/Piranha.Data.EF.SQLServer/Migrations/20180529100047_AddSiteContent.Designer.cs` | 14-765 | 752 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddSiteContent` | `data/Piranha.Data.EF.SQLServer/Migrations/20180529100047_AddSiteContent.cs` | 8-75 | 68 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddMediaVersionExtension` | `data/Piranha.Data.EF.SQLServer/Migrations/20180531092411_AddMediaVersionExtension.Designer.cs` | 11-765 | 755 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddMediaVersionExtension` | `data/Piranha.Data.EF.SQLServer/Migrations/20180531092411_AddMediaVersionExtension.cs` | 6-24 | 19 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddBlockParentId` | `data/Piranha.Data.EF.SQLServer/Migrations/20180611095956_AddBlockParentId.Designer.cs` | 11-769 | 759 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddBlockParentId` | `data/Piranha.Data.EF.SQLServer/Migrations/20180611095956_AddBlockParentId.cs` | 7-33 | 27 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddSiteContentLastModified` | `data/Piranha.Data.EF.SQLServer/Migrations/20181016205919_AddSiteContentLastModified.Designer.cs` | 11-771 | 761 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddSiteContentLastModified` | `data/Piranha.Data.EF.SQLServer/Migrations/20181016205919_AddSiteContentLastModified.cs` | 7-24 | 18 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddSiteCulture` | `data/Piranha.Data.EF.SQLServer/Migrations/20181019125207_AddSiteCulture.Designer.cs` | 11-774 | 764 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddSiteCulture` | `data/Piranha.Data.EF.SQLServer/Migrations/20181019125207_AddSiteCulture.cs` | 6-24 | 19 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.MoveBlockParentId` | `data/Piranha.Data.EF.SQLServer/Migrations/20190516105914_MoveBlockParentId.Designer.cs` | 11-776 | 766 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.MoveBlockParentId` | `data/Piranha.Data.EF.SQLServer/Migrations/20190516105914_MoveBlockParentId.cs` | 7-24 | 18 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddPageRevisions` | `data/Piranha.Data.EF.SQLServer/Migrations/20190528064439_AddPageRevisions.Designer.cs` | 11-802 | 792 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddPageRevisions` | `data/Piranha.Data.EF.SQLServer/Migrations/20190528064439_AddPageRevisions.cs` | 7-43 | 37 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddPostRevisions` | `data/Piranha.Data.EF.SQLServer/Migrations/20190712055600_AddPostRevisions.Designer.cs` | 11-828 | 818 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddPostRevisions` | `data/Piranha.Data.EF.SQLServer/Migrations/20190712055600_AddPostRevisions.cs` | 7-43 | 37 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddComments` | `data/Piranha.Data.EF.SQLServer/Migrations/20200206101843_AddComments.Designer.cs` | 12-1191 | 1180 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddComments` | `data/Piranha.Data.EF.SQLServer/Migrations/20200206101843_AddComments.cs` | 7-233 | 227 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddPostInformation` | `data/Piranha.Data.EF.SQLServer/Migrations/20200311095244_AddPostInformation.Designer.cs` | 12-1197 | 1186 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddPostInformation` | `data/Piranha.Data.EF.SQLServer/Migrations/20200311095244_AddPostInformation.cs` | 7-33 | 27 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddPageInformation` | `data/Piranha.Data.EF.SQLServer/Migrations/20200519090245_AddPageInformation.Designer.cs` | 12-1203 | 1192 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddPageInformation` | `data/Piranha.Data.EF.SQLServer/Migrations/20200519090245_AddPageInformation.cs` | 6-49 | 44 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddSiteLogo` | `data/Piranha.Data.EF.SQLServer/Migrations/20200625060542_AddSiteLogo.Designer.cs` | 12-1206 | 1195 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddSiteLogo` | `data/Piranha.Data.EF.SQLServer/Migrations/20200625060542_AddSiteLogo.cs` | 6-22 | 17 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddOgFields` | `data/Piranha.Data.EF.SQLServer/Migrations/20200812110105_AddOgFields.Designer.cs` | 12-1236 | 1225 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddOgFields` | `data/Piranha.Data.EF.SQLServer/Migrations/20200812110105_AddOgFields.cs` | 6-93 | 88 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddGenericContent` | `data/Piranha.Data.EF.SQLServer/Migrations/20201109094533_AddGenericContent.Designer.cs` | 12-1725 | 1714 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddGenericContent` | `data/Piranha.Data.EF.SQLServer/Migrations/20201109094533_AddGenericContent.cs` | 6-364 | 359 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddContentBlocks` | `data/Piranha.Data.EF.SQLServer/Migrations/20210406114503_AddContentBlocks.Designer.cs` | 12-1859 | 1848 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddContentBlocks` | `data/Piranha.Data.EF.SQLServer/Migrations/20210406114503_AddContentBlocks.cs` | 6-117 | 112 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddTranslationLastModified` | `data/Piranha.Data.EF.SQLServer/Migrations/20210430061233_AddTranslationLastModified.Designer.cs` | 12-1862 | 1851 | 1 |
| class | `Piranha.Data.EF.SQLServer.Migrations.AddTranslationLastModified` | `data/Piranha.Data.EF.SQLServer/Migrations/20210430061233_AddTranslationLastModified.cs` | 6-24 | 19 | 2 |
| class | `Piranha.Data.EF.SQLServer.Migrations.DbModelSnapshot` | `data/Piranha.Data.EF.SQLServer/Migrations/DbModelSnapshot.cs` | 11-1860 | 1850 | 1 |
| class | `Piranha.Data.EF.SQLServer.SQLServerDb` | `data/Piranha.Data.EF.SQLServer/SQLServerDb.cs` | 16-26 | 11 | 1 |

### Methods (data/Piranha.Data.EF.SQLServer)

- `Piranha.Data.EF.SQLServer.DbFactory`: SQLServerDb:30
- `Piranha.Data.EF.SQLServer.SQLServerDb`: SQLServerDb:23

## data/Piranha.Data.EF.SQLite

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.Data.EF.SQLite.DbFactory` | `data/Piranha.Data.EF.SQLite/DbFactory.cs` | 22-36 | 15 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.InitialCreate` | `data/Piranha.Data.EF.SQLite/Migrations/20171129204436_InitialCreate.Designer.cs` | 14-272 | 259 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.InitialCreate` | `data/Piranha.Data.EF.SQLite/Migrations/20171129204436_InitialCreate.cs` | 8-230 | 223 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddBlogging` | `data/Piranha.Data.EF.SQLite/Migrations/20171215130248_AddBlogging.Designer.cs` | 14-500 | 487 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddBlogging` | `data/Piranha.Data.EF.SQLite/Migrations/20171215130248_AddBlogging.cs` | 8-230 | 223 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddMediaVersions` | `data/Piranha.Data.EF.SQLite/Migrations/20180124170844_AddMediaVersions.Designer.cs` | 14-533 | 520 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddMediaVersions` | `data/Piranha.Data.EF.SQLite/Migrations/20180124170844_AddMediaVersions.cs` | 8-64 | 57 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddAliases` | `data/Piranha.Data.EF.SQLite/Migrations/20180203063923_AddAliases.Designer.cs` | 14-570 | 557 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddAliases` | `data/Piranha.Data.EF.SQLite/Migrations/20180203063923_AddAliases.cs` | 8-48 | 41 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddCLRContentType` | `data/Piranha.Data.EF.SQLite/Migrations/20180331212736_AddCLRContentType.Designer.cs` | 14-576 | 563 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddCLRContentType` | `data/Piranha.Data.EF.SQLite/Migrations/20180331212736_AddCLRContentType.cs` | 8-36 | 29 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddBlocks` | `data/Piranha.Data.EF.SQLite/Migrations/20180424093712_AddBlocks.Designer.cs` | 14-668 | 655 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddBlocks` | `data/Piranha.Data.EF.SQLite/Migrations/20180424093712_AddBlocks.cs` | 8-106 | 99 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddOriginalPageIdToPage` | `data/Piranha.Data.EF.SQLite/Migrations/20180430082044_AddOriginalPageIdToPage.Designer.cs` | 15-672 | 658 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddOriginalPageIdToPage` | `data/Piranha.Data.EF.SQLite/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 7-23 | 17 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddPostBlocks` | `data/Piranha.Data.EF.SQLite/Migrations/20180514215842_AddPostBlocks.Designer.cs` | 14-704 | 691 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddPostBlocks` | `data/Piranha.Data.EF.SQLite/Migrations/20180514215842_AddPostBlocks.cs` | 8-56 | 49 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddSiteContent` | `data/Piranha.Data.EF.SQLite/Migrations/20180529100047_AddSiteContent.Designer.cs` | 14-765 | 752 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddSiteContent` | `data/Piranha.Data.EF.SQLite/Migrations/20180529100047_AddSiteContent.cs` | 8-75 | 68 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddMediaVersionExtension` | `data/Piranha.Data.EF.SQLite/Migrations/20180531092411_AddMediaVersionExtension.Designer.cs` | 11-765 | 755 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddMediaVersionExtension` | `data/Piranha.Data.EF.SQLite/Migrations/20180531092411_AddMediaVersionExtension.cs` | 6-24 | 19 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddBlockParentId` | `data/Piranha.Data.EF.SQLite/Migrations/20180611095956_AddBlockParentId.Designer.cs` | 11-769 | 759 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddBlockParentId` | `data/Piranha.Data.EF.SQLite/Migrations/20180611095956_AddBlockParentId.cs` | 7-33 | 27 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddSiteContentLastModified` | `data/Piranha.Data.EF.SQLite/Migrations/20181016205919_AddSiteContentLastModified.Designer.cs` | 11-771 | 761 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddSiteContentLastModified` | `data/Piranha.Data.EF.SQLite/Migrations/20181016205919_AddSiteContentLastModified.cs` | 7-24 | 18 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddSiteCulture` | `data/Piranha.Data.EF.SQLite/Migrations/20181019125207_AddSiteCulture.Designer.cs` | 11-774 | 764 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddSiteCulture` | `data/Piranha.Data.EF.SQLite/Migrations/20181019125207_AddSiteCulture.cs` | 6-24 | 19 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.MoveBlockParentId` | `data/Piranha.Data.EF.SQLite/Migrations/20190516105914_MoveBlockParentId.Designer.cs` | 11-776 | 766 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.MoveBlockParentId` | `data/Piranha.Data.EF.SQLite/Migrations/20190516105914_MoveBlockParentId.cs` | 7-24 | 18 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddPageRevisions` | `data/Piranha.Data.EF.SQLite/Migrations/20190528064439_AddPageRevisions.Designer.cs` | 11-802 | 792 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddPageRevisions` | `data/Piranha.Data.EF.SQLite/Migrations/20190528064439_AddPageRevisions.cs` | 7-43 | 37 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddPostRevisions` | `data/Piranha.Data.EF.SQLite/Migrations/20190712055600_AddPostRevisions.Designer.cs` | 11-828 | 818 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddPostRevisions` | `data/Piranha.Data.EF.SQLite/Migrations/20190712055600_AddPostRevisions.cs` | 7-43 | 37 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddComments` | `data/Piranha.Data.EF.SQLite/Migrations/20200206085228_AddComments.Designer.cs` | 11-1187 | 1177 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddComments` | `data/Piranha.Data.EF.SQLite/Migrations/20200206085228_AddComments.cs` | 7-212 | 206 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddPostInformation` | `data/Piranha.Data.EF.SQLite/Migrations/20200306083211_AddPostInformation.Designer.cs` | 11-1193 | 1183 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddPostInformation` | `data/Piranha.Data.EF.SQLite/Migrations/20200306083211_AddPostInformation.cs` | 7-33 | 27 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddPageInformation` | `data/Piranha.Data.EF.SQLite/Migrations/20200517212349_AddPageInformation.Designer.cs` | 11-1199 | 1189 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddPageInformation` | `data/Piranha.Data.EF.SQLite/Migrations/20200517212349_AddPageInformation.cs` | 7-33 | 27 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddSiteLogo` | `data/Piranha.Data.EF.SQLite/Migrations/20200619065706_AddSiteLogo.Designer.cs` | 11-1202 | 1192 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddSiteLogo` | `data/Piranha.Data.EF.SQLite/Migrations/20200619065706_AddSiteLogo.cs` | 7-24 | 18 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddOgFields` | `data/Piranha.Data.EF.SQLite/Migrations/20200805065722_AddOgFields.Designer.cs` | 11-1232 | 1222 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddOgFields` | `data/Piranha.Data.EF.SQLite/Migrations/20200805065722_AddOgFields.cs` | 7-95 | 89 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddGenericContent` | `data/Piranha.Data.EF.SQLite/Migrations/20201106125402_AddGenericContent.Designer.cs` | 11-1721 | 1711 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddGenericContent` | `data/Piranha.Data.EF.SQLite/Migrations/20201106125402_AddGenericContent.cs` | 7-366 | 360 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddContentBlocks` | `data/Piranha.Data.EF.SQLite/Migrations/20210401091552_AddContentBlocks.Designer.cs` | 11-1855 | 1845 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddContentBlocks` | `data/Piranha.Data.EF.SQLite/Migrations/20210401091552_AddContentBlocks.cs` | 7-119 | 113 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddTranslationLastModified` | `data/Piranha.Data.EF.SQLite/Migrations/20210429141134_AddTranslationLastModified.Designer.cs` | 11-1858 | 1848 | 1 |
| class | `Piranha.Data.EF.SQLite.Migrations.AddTranslationLastModified` | `data/Piranha.Data.EF.SQLite/Migrations/20210429141134_AddTranslationLastModified.cs` | 7-26 | 20 | 2 |
| class | `Piranha.Data.EF.SQLite.Migrations.DbModelSnapshot` | `data/Piranha.Data.EF.SQLite/Migrations/DbModelSnapshot.cs` | 11-1858 | 1848 | 1 |
| class | `Piranha.Data.EF.SQLite.SQLiteDb` | `data/Piranha.Data.EF.SQLite/SQLiteDb.cs` | 16-26 | 11 | 1 |

### Methods (data/Piranha.Data.EF.SQLite)

- `Piranha.Data.EF.SQLite.DbFactory`: SQLiteDb:30
- `Piranha.Data.EF.SQLite.SQLiteDb`: SQLiteDb:23

## examples/MvcWeb

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `MvcWeb.Controllers.CmsController` | `examples/MvcWeb/Controllers/CmsController.cs` | 9-128 | 120 | 5 |
| class | `MvcWeb.Models.SaveCommentModel` | `examples/MvcWeb/Models/SaveCommentModel.cs` | 3-10 | 8 | 0 |
| class | `MvcWeb.Models.StandardArchive` | `examples/MvcWeb/Models/StandardArchive.cs` | 6-13 | 8 | 0 |
| class | `MvcWeb.Models.StandardPage` | `examples/MvcWeb/Models/StandardPage.cs` | 6-9 | 4 | 0 |
| class | `MvcWeb.Models.StandardPost` | `examples/MvcWeb/Models/StandardPost.cs` | 6-14 | 9 | 0 |
| class | `MvcWeb.Seed` | `examples/MvcWeb/Seed.cs` | 13-272 | 260 | 1 |

### Methods (examples/MvcWeb)

- `MvcWeb.Controllers.CmsController`: CmsController:19, Archive:35, Page:57, Post:77, SavePostComment:101
- `MvcWeb.Seed`: Task:20

## examples/RazorWeb

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `RazorWeb.Controllers.SetupController` | `examples/RazorWeb/Controllers/SetupController.cs` | 15-283 | 269 | 3 |
| class | `RazorWeb.Models.StandardArchive` | `examples/RazorWeb/Models/StandardArchive.cs` | 6-9 | 4 | 0 |
| class | `RazorWeb.Models.StandardPage` | `examples/RazorWeb/Models/StandardPage.cs` | 6-9 | 4 | 0 |
| class | `RazorWeb.Models.StandardPost` | `examples/RazorWeb/Models/StandardPost.cs` | 6-9 | 4 | 0 |
| class | `RazorWeb.Seed` | `examples/RazorWeb/Seed.cs` | 13-272 | 260 | 1 |

### Methods (examples/RazorWeb)

- `RazorWeb.Controllers.SetupController`: SetupController:20, IActionResult:25, Seed:31
- `RazorWeb.Seed`: Task:20

## identity/Piranha.AspNetCore.Identity

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.AspNetCore.Identity.Controllers.RoleController` | `identity/Piranha.AspNetCore.Identity/Controllers/RoleController.cs` | 18-88 | 71 | 2 |
| class | `Piranha.AspNetCore.Identity.Controllers.UserController` | `identity/Piranha.AspNetCore.Identity/Controllers/UserController.cs` | 26-237 | 212 | 7 |
| class | `Piranha.AspNetCore.Identity.Data.Role` | `identity/Piranha.AspNetCore.Identity/Data/Role.cs` | 18-18 | 1 | 0 |
| class | `Piranha.AspNetCore.Identity.Data.User` | `identity/Piranha.AspNetCore.Identity/Data/User.cs` | 18-18 | 1 | 0 |
| class | `Piranha.AspNetCore.Identity.Db` | `identity/Piranha.AspNetCore.Identity/Db.cs` | 18-122 | 105 | 3 |
| class | `Piranha.AspNetCore.Identity.DefaultIdentitySeed` | `identity/Piranha.AspNetCore.Identity/DefaultIdentitySeed.cs` | 19-63 | 45 | 2 |
| class | `IdentityModuleExtensions` | `identity/Piranha.AspNetCore.Identity/Extensions/IdentityModuleExtensions.cs` | 26-226 | 201 | 4 |
| class | `IdentityStartupExtensions` | `identity/Piranha.AspNetCore.Identity/Extensions/IdentityStartupExtensions.cs` | 18-93 | 76 | 2 |
| interface | `Piranha.AspNetCore.Identity.IDb` | `identity/Piranha.AspNetCore.Identity/IDb.cs` | 17-64 | 48 | 2 |
| interface | `Piranha.AspNetCore.Identity.IIdentitySeed` | `identity/Piranha.AspNetCore.Identity/IIdentitySeed.cs` | 16-22 | 7 | 1 |
| class | `Piranha.AspNetCore.Identity.IdentitySecurity` | `identity/Piranha.AspNetCore.Identity/IdentitySecurity.cs` | 18-81 | 64 | 3 |
| class | `Piranha.AspNetCore.Identity.Models.RoleEditModel` | `identity/Piranha.AspNetCore.Identity/Models/RoleEditModel.cs` | 16-109 | 94 | 2 |
| class | `Piranha.AspNetCore.Identity.Models.RoleListModel` | `identity/Piranha.AspNetCore.Identity/Models/RoleListModel.cs` | 13-52 | 40 | 1 |
| class | `Piranha.AspNetCore.Identity.Models.RoleListModel.ListItem` | `identity/Piranha.AspNetCore.Identity/Models/RoleListModel.cs` | 45-51 | 7 | 0 |
| class | `Piranha.AspNetCore.Identity.Models.UserEditModel` | `identity/Piranha.AspNetCore.Identity/Models/UserEditModel.cs` | 16-125 | 110 | 2 |
| class | `Piranha.AspNetCore.Identity.Models.UserListModel` | `identity/Piranha.AspNetCore.Identity/Models/UserListModel.cs` | 13-61 | 49 | 1 |
| class | `Piranha.AspNetCore.Identity.Models.UserListModel.ListItem` | `identity/Piranha.AspNetCore.Identity/Models/UserListModel.cs` | 52-60 | 9 | 0 |
| class | `Piranha.AspNetCore.Identity.Module` | `identity/Piranha.AspNetCore.Identity/Module.cs` | 20-95 | 76 | 1 |
| class | `Piranha.AspNetCore.Identity.Permissions` | `identity/Piranha.AspNetCore.Identity/Permissions.cs` | 16-45 | 30 | 1 |
| class | `Piranha.AspNetCore.Identity.Utils` | `identity/Piranha.AspNetCore.Identity/Utils.cs` | 16-39 | 24 | 1 |

### Methods (identity/Piranha.AspNetCore.Identity)

- `Piranha.AspNetCore.Identity.Controllers.RoleController`: RoleController:24, IActionResult:68
- `Piranha.AspNetCore.Identity.Controllers.UserController`: UserController:40, UserListModel:61, IActionResult:73, UserEditModel:96, Save:108, Delete:194, AsyncResult:227
- `Piranha.AspNetCore.Identity.Db`: Db:43, OnModelCreating:70, Seed:86
- `Piranha.AspNetCore.Identity.DefaultIdentitySeed`: DefaultIdentitySeed:36, Task:45
- `IdentityModuleExtensions`: IServiceCollection:160, SetDefaultOptions:175, SetDefaultCookieOptions:198, IApplicationBuilder:212
- `IdentityStartupExtensions`: PiranhaServiceBuilder:70, PiranhaApplicationBuilder:87
- `Piranha.AspNetCore.Identity.IDb`: SaveChanges:58, SaveChangesAsync:63
- `Piranha.AspNetCore.Identity.IIdentitySeed`: Task:21
- `Piranha.AspNetCore.Identity.IdentitySecurity`: IdentitySecurity:38, SignIn:53, Task:77
- `Piranha.AspNetCore.Identity.Models.RoleEditModel`: RoleEditModel:48, Save:56
- `Piranha.AspNetCore.Identity.Models.RoleListModel`: RoleListModel:22
- `Piranha.AspNetCore.Identity.Models.UserEditModel`: UserEditModel:33, Save:56
- `Piranha.AspNetCore.Identity.Models.UserListModel`: UserListModel:17
- `Piranha.AspNetCore.Identity.Module`: Init:69
- `Piranha.AspNetCore.Identity.Permissions`: All:29
- `Piranha.AspNetCore.Identity.Utils`: GetGravatarUrl:24

## identity/Piranha.AspNetCore.Identity.MySQL

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.AspNetCore.Identity.MySQL.DbFactory` | `identity/Piranha.AspNetCore.Identity.MySQL/DbFactory.cs` | 22-38 | 17 | 1 |
| class | `Piranha.AspNetCore.Identity.MySQL.IdentityMySQLDb` | `identity/Piranha.AspNetCore.Identity.MySQL/IdentityMySQLDb.cs` | 15-22 | 8 | 1 |
| class | `Piranha.AspNetCore.Identity.MySQL.Migrations.InitialCreate` | `identity/Piranha.AspNetCore.Identity.MySQL/Migrations/20180605110313_InitialCreate.Designer.cs` | 13-224 | 212 | 1 |
| class | `Piranha.AspNetCore.Identity.MySQL.Migrations.InitialCreate` | `identity/Piranha.AspNetCore.Identity.MySQL/Migrations/20180605110313_InitialCreate.cs` | 9-220 | 212 | 2 |
| class | `Piranha.AspNetCore.Identity.MySQL.Migrations.IdentityMySQLDbModelSnapshot` | `identity/Piranha.AspNetCore.Identity.MySQL/Migrations/IdentityMySQLDbModelSnapshot.cs` | 14-225 | 212 | 1 |

### Methods (identity/Piranha.AspNetCore.Identity.MySQL)

- `Piranha.AspNetCore.Identity.MySQL.DbFactory`: IdentityMySQLDb:30
- `Piranha.AspNetCore.Identity.MySQL.IdentityMySQLDb`: IdentityMySQLDb:21

## identity/Piranha.AspNetCore.Identity.PostgreSQL

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.AspNetCore.Identity.PostgreSQL.DbFactory` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/DbFactory.cs` | 22-36 | 15 | 1 |
| class | `Piranha.AspNetCore.Identity.PostgreSQL.IdentityPostgreSQLDb` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/IdentityPostgreSQLDb.cs` | 15-22 | 8 | 1 |
| class | `Piranha.AspNetCore.Identity.PostgreSQL.Migrations.InitialCreate` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/Migrations/20190513131618_InitialCreate.Designer.cs` | 14-223 | 210 | 1 |
| class | `Piranha.AspNetCore.Identity.PostgreSQL.Migrations.InitialCreate` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/Migrations/20190513131618_InitialCreate.cs` | 7-217 | 211 | 2 |
| class | `Piranha.AspNetCore.Identity.PostgreSQL.Migrations.IdentityPostgreSQLDbModelSnapshot` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/Migrations/IdentityPostgreSQLDbModelSnapshot.cs` | 15-226 | 212 | 1 |

### Methods (identity/Piranha.AspNetCore.Identity.PostgreSQL)

- `Piranha.AspNetCore.Identity.PostgreSQL.DbFactory`: IdentityPostgreSQLDb:30
- `Piranha.AspNetCore.Identity.PostgreSQL.IdentityPostgreSQLDb`: IdentityPostgreSQLDb:21

## identity/Piranha.AspNetCore.Identity.SQLServer

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.AspNetCore.Identity.SQLServer.DbFactory` | `identity/Piranha.AspNetCore.Identity.SQLServer/DbFactory.cs` | 22-36 | 15 | 1 |
| class | `Piranha.AspNetCore.Identity.SQLServer.IdentitySQLServerDb` | `identity/Piranha.AspNetCore.Identity.SQLServer/IdentitySQLServerDb.cs` | 15-22 | 8 | 1 |
| class | `Piranha.AspNetCore.Identity.SQLServer.Migrations.InitialCreate` | `identity/Piranha.AspNetCore.Identity.SQLServer/Migrations/20180516203540_InitialCreate.Designer.cs` | 13-226 | 214 | 1 |
| class | `Piranha.AspNetCore.Identity.SQLServer.Migrations.InitialCreate` | `identity/Piranha.AspNetCore.Identity.SQLServer/Migrations/20180516203540_InitialCreate.cs` | 9-222 | 214 | 2 |
| class | `Piranha.AspNetCore.Identity.SQLServer.Migrations.IdentitySQLServerDbModelSnapshot` | `identity/Piranha.AspNetCore.Identity.SQLServer/Migrations/IdentitySQLServerDbModelSnapshot.cs` | 14-227 | 214 | 1 |

### Methods (identity/Piranha.AspNetCore.Identity.SQLServer)

- `Piranha.AspNetCore.Identity.SQLServer.DbFactory`: IdentitySQLServerDb:30
- `Piranha.AspNetCore.Identity.SQLServer.IdentitySQLServerDb`: IdentitySQLServerDb:21

## identity/Piranha.AspNetCore.Identity.SQLite

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.AspNetCore.Identity.SQLite.DbFactory` | `identity/Piranha.AspNetCore.Identity.SQLite/DbFactory.cs` | 22-36 | 15 | 1 |
| class | `Piranha.AspNetCore.Identity.SQLite.IdentitySQLiteDb` | `identity/Piranha.AspNetCore.Identity.SQLite/IdentitySQLiteDb.cs` | 15-22 | 8 | 1 |
| class | `Piranha.AspNetCore.Identity.SQLite.Migrations.InitialCreate` | `identity/Piranha.AspNetCore.Identity.SQLite/Migrations/20180516194744_InitialCreate.Designer.cs` | 13-223 | 211 | 1 |
| class | `Piranha.AspNetCore.Identity.SQLite.Migrations.InitialCreate` | `identity/Piranha.AspNetCore.Identity.SQLite/Migrations/20180516194744_InitialCreate.cs` | 8-219 | 212 | 2 |
| class | `Piranha.AspNetCore.Identity.SQLite.Migrations.IdentitySQLiteDbModelSnapshot` | `identity/Piranha.AspNetCore.Identity.SQLite/Migrations/IdentitySQLiteDbModelSnapshot.cs` | 14-224 | 211 | 1 |

### Methods (identity/Piranha.AspNetCore.Identity.SQLite)

- `Piranha.AspNetCore.Identity.SQLite.DbFactory`: IdentitySQLiteDb:30
- `Piranha.AspNetCore.Identity.SQLite.IdentitySQLiteDb`: IdentitySQLiteDb:21

## test/Piranha.AspNetCore.Identity.Tests

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.AspNetCore.Identity.Tests.UserListModelTests` | `test/Piranha.AspNetCore.Identity.Tests/UserListModelTests.cs` | 11-59 | 49 | 1 |

### Methods (test/Piranha.AspNetCore.Identity.Tests)

- `Piranha.AspNetCore.Identity.Tests.UserListModelTests`: Get_ReturnsUsersWithTheirRoles:13

## test/Piranha.Manager.Tests

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.Manager.Tests.ManagerScriptingTests` | `test/Piranha.Manager.Tests/ManagerScriptingTests.cs` | 16-58 | 43 | 2 |

### Methods (test/Piranha.Manager.Tests)

- `Piranha.Manager.Tests.ManagerScriptingTests`: CustomScriptListTest:23, ManagerScriptingTests:54

## test/Piranha.Tests

| Kind | Qualified name | File | Lines | line_count | method_count |
| --- | --- | --- | --- | ---: | ---: |
| class | `Piranha.Tests.App` | `test/Piranha.Tests/App.cs` | 17-108 | 92 | 10 |
| class | `Piranha.Tests.AttributeBuilder.TypeBuilderTests` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 18-590 | 573 | 1 |
| class | `Piranha.Tests.AttributeBuilder.TypeBuilderTests.MyContent` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 21-26 | 6 | 0 |
| class | `Piranha.Tests.AttributeBuilder.TypeBuilderTests.SimpleContentType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 28-31 | 4 | 0 |
| class | `Piranha.Tests.AttributeBuilder.TypeBuilderTests.CategorizedContentType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 33-37 | 5 | 0 |
| class | `Piranha.Tests.AttributeBuilder.TypeBuilderTests.TaggedContentType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 39-43 | 5 | 0 |
| class | `Piranha.Tests.AttributeBuilder.TypeBuilderTests.ComplexContentType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 45-64 | 20 | 0 |
| class | `Piranha.Tests.AttributeBuilder.ComplexContentType.BodyRegion` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 51-57 | 7 | 0 |
| class | `Piranha.Tests.AttributeBuilder.TypeBuilderTests.SimplePageType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 66-71 | 6 | 0 |
| class | `Piranha.Tests.AttributeBuilder.TypeBuilderTests.RoutedPageType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 73-77 | 5 | 0 |
| class | `Piranha.Tests.AttributeBuilder.TypeBuilderTests.ArchivePageType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 79-83 | 5 | 0 |
| class | `Piranha.Tests.AttributeBuilder.TypeBuilderTests.ComplexPageType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 85-105 | 21 | 0 |
| class | `Piranha.Tests.AttributeBuilder.ComplexPageType.BodyRegion` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 92-98 | 7 | 0 |
| class | `Piranha.Tests.AttributeBuilder.TypeBuilderTests.SimplePostType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 107-112 | 6 | 0 |
| class | `Piranha.Tests.AttributeBuilder.TypeBuilderTests.RoutedPostType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 114-118 | 5 | 0 |
| class | `Piranha.Tests.AttributeBuilder.TypeBuilderTests.ComplexPostType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 120-140 | 21 | 0 |
| class | `Piranha.Tests.AttributeBuilder.ComplexPostType.BodyRegion` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 127-133 | 7 | 0 |
| class | `Piranha.Tests.AttributeBuilder.TypeBuilderTests.SimpleSiteType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 142-147 | 6 | 0 |
| class | `Piranha.Tests.AttributeBuilder.TypeBuilderTests.ComplexSiteType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 149-165 | 17 | 0 |
| class | `Piranha.Tests.AttributeBuilder.ComplexSiteType.BodyRegion` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 152-158 | 7 | 0 |
| class | `Piranha.Tests.BaseTests` | `test/Piranha.Tests/BaseTests.cs` | 20-61 | 42 | 5 |
| class | `Piranha.Tests.BaseTestsAsync` | `test/Piranha.Tests/BaseTestsAsync.cs` | 24-87 | 64 | 4 |
| class | `Piranha.Tests.Blocks` | `test/Piranha.Tests/Blocks.cs` | 18-511 | 494 | 25 |
| class | `Piranha.Tests.Config` | `test/Piranha.Tests/Config.cs` | 15-162 | 148 | 10 |
| class | `Piranha.Tests.DataModelMapperTests` | `test/Piranha.Tests/DataModelMapperTests.cs` | 17-191 | 175 | 5 |
| class | `Piranha.Tests.DataModelMapperTests.TestPage` | `test/Piranha.Tests/DataModelMapperTests.cs` | 19-19 | 1 | 0 |
| class | `Piranha.Tests.DataModelMapperTests.TestPost` | `test/Piranha.Tests/DataModelMapperTests.cs` | 21-21 | 1 | 0 |
| class | `Piranha.Tests.DataModelMapperTests.TestSiteContent` | `test/Piranha.Tests/DataModelMapperTests.cs` | 23-23 | 1 | 0 |
| class | `Piranha.Tests.Fields` | `test/Piranha.Tests/Fields.cs` | 21-972 | 952 | 73 |
| class | `Piranha.Tests.Fields.MyFirstField` | `test/Piranha.Tests/Fields.cs` | 23-24 | 2 | 0 |
| class | `Piranha.Tests.Fields.MySecondField` | `test/Piranha.Tests/Fields.cs` | 26-27 | 2 | 0 |
| class | `Piranha.Tests.Fields.MyThirdField` | `test/Piranha.Tests/Fields.cs` | 29-30 | 2 | 0 |
| enum | `Piranha.Tests.Fields.MyEnum` | `test/Piranha.Tests/Fields.cs` | 34-37 | 4 | 0 |
| class | `Piranha.Tests.Hooks.AliasHookTests` | `test/Piranha.Tests/Hooks/AliasHookTests.cs` | 16-148 | 133 | 1 |
| class | `Piranha.Tests.Hooks.AliasHookTests.AliasOnLoadException` | `test/Piranha.Tests/Hooks/AliasHookTests.cs` | 23-23 | 1 | 0 |
| class | `Piranha.Tests.Hooks.AliasHookTests.AliasOnBeforeSaveException` | `test/Piranha.Tests/Hooks/AliasHookTests.cs` | 24-24 | 1 | 0 |
| class | `Piranha.Tests.Hooks.AliasHookTests.AliasOnAfterSaveException` | `test/Piranha.Tests/Hooks/AliasHookTests.cs` | 25-25 | 1 | 0 |
| class | `Piranha.Tests.Hooks.AliasHookTests.AliasOnBeforeDeleteException` | `test/Piranha.Tests/Hooks/AliasHookTests.cs` | 26-26 | 1 | 0 |
| class | `Piranha.Tests.Hooks.AliasHookTests.AliasOnAfterDeleteException` | `test/Piranha.Tests/Hooks/AliasHookTests.cs` | 27-27 | 1 | 0 |
| class | `Piranha.Tests.Hooks.ParamHookTests` | `test/Piranha.Tests/Hooks/ParamHookTests.cs` | 16-131 | 116 | 1 |
| class | `Piranha.Tests.Hooks.ParamHookTests.ParamOnLoadException` | `test/Piranha.Tests/Hooks/ParamHookTests.cs` | 22-22 | 1 | 0 |
| class | `Piranha.Tests.Hooks.ParamHookTests.ParamOnBeforeSaveException` | `test/Piranha.Tests/Hooks/ParamHookTests.cs` | 23-23 | 1 | 0 |
| class | `Piranha.Tests.Hooks.ParamHookTests.ParamOnAfterSaveException` | `test/Piranha.Tests/Hooks/ParamHookTests.cs` | 24-24 | 1 | 0 |
| class | `Piranha.Tests.Hooks.ParamHookTests.ParamOnBeforeDeleteException` | `test/Piranha.Tests/Hooks/ParamHookTests.cs` | 25-25 | 1 | 0 |
| class | `Piranha.Tests.Hooks.ParamHookTests.ParamOnAfterDeleteException` | `test/Piranha.Tests/Hooks/ParamHookTests.cs` | 26-26 | 1 | 0 |
| class | `Piranha.Tests.Hooks.SiteHookTests` | `test/Piranha.Tests/Hooks/SiteHookTests.cs` | 16-131 | 116 | 1 |
| class | `Piranha.Tests.Hooks.SiteHookTests.SiteOnLoadException` | `test/Piranha.Tests/Hooks/SiteHookTests.cs` | 22-22 | 1 | 0 |
| class | `Piranha.Tests.Hooks.SiteHookTests.SiteOnBeforeSaveException` | `test/Piranha.Tests/Hooks/SiteHookTests.cs` | 23-23 | 1 | 0 |
| class | `Piranha.Tests.Hooks.SiteHookTests.SiteOnAfterSaveException` | `test/Piranha.Tests/Hooks/SiteHookTests.cs` | 24-24 | 1 | 0 |
| class | `Piranha.Tests.Hooks.SiteHookTests.SiteOnBeforeDeleteException` | `test/Piranha.Tests/Hooks/SiteHookTests.cs` | 25-25 | 1 | 0 |
| class | `Piranha.Tests.Hooks.SiteHookTests.SiteOnAfterDeleteException` | `test/Piranha.Tests/Hooks/SiteHookTests.cs` | 26-26 | 1 | 0 |
| class | `Piranha.Tests.ImageSharp.MediaServiceTests` | `test/Piranha.Tests/ImageSharp/MediaServiceTests.cs` | 15-105 | 91 | 1 |
| class | `Piranha.Tests.ImageSharp.ProcessorTests` | `test/Piranha.Tests/ImageSharp/ProcessorTests.cs` | 16-99 | 84 | 5 |
| class | `Piranha.Tests.MediaMgr` | `test/Piranha.Tests/MediaMgr.cs` | 16-80 | 65 | 8 |
| class | `Piranha.Tests.MemCache` | `test/Piranha.Tests/MemCache.cs` | 16-74 | 59 | 1 |
| class | `Piranha.Tests.Permissions` | `test/Piranha.Tests/Permissions.cs` | 15-72 | 58 | 6 |
| class | `Piranha.Tests.Searchable` | `test/Piranha.Tests/Searchable.cs` | 19-146 | 128 | 8 |
| class | `Piranha.Tests.Serializers` | `test/Piranha.Tests/Serializers.cs` | 18-539 | 522 | 48 |
| enum | `Piranha.Tests.Serializers.ColorType` | `test/Piranha.Tests/Serializers.cs` | 20-25 | 6 | 0 |
| class | `Piranha.Tests.Services.AliasTestsMemoryCache` | `test/Piranha.Tests/Services/AliasTests.cs` | 18-26 | 9 | 1 |
| class | `Piranha.Tests.Services.AliasTestsDistributedCache` | `test/Piranha.Tests/Services/AliasTests.cs` | 28-36 | 9 | 1 |
| class | `Piranha.Tests.Services.AliasTests` | `test/Piranha.Tests/Services/AliasTests.cs` | 38-363 | 326 | 2 |
| class | `Piranha.Tests.Services.CommentTestsMemoryCache` | `test/Piranha.Tests/Services/CommentTests.cs` | 20-28 | 9 | 1 |
| class | `Piranha.Tests.Services.CommentTestsDistributedCache` | `test/Piranha.Tests/Services/CommentTests.cs` | 30-38 | 9 | 1 |
| class | `Piranha.Tests.Services.CommentTests` | `test/Piranha.Tests/Services/CommentTests.cs` | 40-411 | 372 | 2 |
| class | `Piranha.Tests.Services.CommentTests.BlogArchive` | `test/Piranha.Tests/Services/CommentTests.cs` | 49-50 | 2 | 0 |
| class | `Piranha.Tests.Services.CommentTests.BlogPost` | `test/Piranha.Tests/Services/CommentTests.cs` | 52-53 | 2 | 0 |
| class | `Piranha.Tests.Services.ContentTestsMemoryCache` | `test/Piranha.Tests/Services/ContentTests.cs` | 21-29 | 9 | 1 |
| class | `Piranha.Tests.Services.ContentTestsDistributedCache` | `test/Piranha.Tests/Services/ContentTests.cs` | 31-39 | 9 | 1 |
| class | `Piranha.Tests.Services.ContentTests` | `test/Piranha.Tests/Services/ContentTests.cs` | 41-212 | 172 | 1 |
| class | `Piranha.Tests.Services.ContentTests.MyContentGroup` | `test/Piranha.Tests/Services/ContentTests.cs` | 50-53 | 4 | 0 |
| class | `Piranha.Tests.Services.ContentTests.MyContent` | `test/Piranha.Tests/Services/ContentTests.cs` | 55-60 | 6 | 0 |
| class | `Piranha.Tests.Services.MediaTestsMemoryCache` | `test/Piranha.Tests/Services/MediaTests.cs` | 18-26 | 9 | 1 |
| class | `Piranha.Tests.Services.MediaTestsDistributedCache` | `test/Piranha.Tests/Services/MediaTests.cs` | 28-36 | 9 | 1 |
| class | `Piranha.Tests.Services.MediaTests` | `test/Piranha.Tests/Services/MediaTests.cs` | 38-348 | 311 | 2 |
| class | `Piranha.Tests.Services.PageTestsMemoryCache` | `test/Piranha.Tests/Services/PageTests.cs` | 23-31 | 9 | 1 |
| class | `Piranha.Tests.Services.PageTestsDistributedCache` | `test/Piranha.Tests/Services/PageTests.cs` | 33-41 | 9 | 1 |
| class | `Piranha.Tests.Services.PageTests` | `test/Piranha.Tests/Services/PageTests.cs` | 43-1141 | 1099 | 2 |
| interface | `Piranha.Tests.Services.PageTests.IMyService` | `test/Piranha.Tests/Services/PageTests.cs` | 55-58 | 4 | 0 |
| class | `Piranha.Tests.Services.PageTests.MyService` | `test/Piranha.Tests/Services/PageTests.cs` | 60-63 | 4 | 0 |
| class | `Piranha.Tests.Services.PageTests.MyFourthField` | `test/Piranha.Tests/Services/PageTests.cs` | 65-72 | 8 | 1 |
| class | `Piranha.Tests.Services.PageTests.ComplexRegion` | `test/Piranha.Tests/Services/PageTests.cs` | 74-80 | 7 | 0 |
| class | `Piranha.Tests.Services.PageTests.MyPage` | `test/Piranha.Tests/Services/PageTests.cs` | 82-89 | 8 | 0 |
| class | `Piranha.Tests.Services.PageTests.MyBlogPage` | `test/Piranha.Tests/Services/PageTests.cs` | 91-98 | 8 | 0 |
| class | `Piranha.Tests.Services.PageTests.MissingPage` | `test/Piranha.Tests/Services/PageTests.cs` | 100-107 | 8 | 0 |
| class | `Piranha.Tests.Services.PageTests.MyCollectionPage` | `test/Piranha.Tests/Services/PageTests.cs` | 109-116 | 8 | 0 |
| class | `Piranha.Tests.Services.PageTests.MyDIPage` | `test/Piranha.Tests/Services/PageTests.cs` | 118-123 | 6 | 0 |
| class | `Piranha.Tests.Services.PageTypeTestsMemoryCache` | `test/Piranha.Tests/Services/PageTypeTests.cs` | 18-26 | 9 | 1 |
| class | `Piranha.Tests.Services.PageTypeTestsDistributedCache` | `test/Piranha.Tests/Services/PageTypeTests.cs` | 28-36 | 9 | 1 |
| class | `Piranha.Tests.Services.PageTypeTests` | `test/Piranha.Tests/Services/PageTypeTests.cs` | 38-258 | 221 | 2 |
| class | `Piranha.Tests.Services.ParamTestsMemoryCache` | `test/Piranha.Tests/Services/ParamTests.cs` | 19-27 | 9 | 1 |
| class | `Piranha.Tests.Services.ParamTestsDistributedCache` | `test/Piranha.Tests/Services/ParamTests.cs` | 29-37 | 9 | 1 |
| class | `Piranha.Tests.Services.ParamTests` | `test/Piranha.Tests/Services/ParamTests.cs` | 39-247 | 209 | 2 |
| class | `Piranha.Tests.Services.PostTestsMemoryCache` | `test/Piranha.Tests/Services/PostTests.cs` | 23-31 | 9 | 1 |
| class | `Piranha.Tests.Services.PostTestsDistributedCache` | `test/Piranha.Tests/Services/PostTests.cs` | 33-41 | 9 | 1 |
| class | `Piranha.Tests.Services.PostTests` | `test/Piranha.Tests/Services/PostTests.cs` | 43-825 | 783 | 2 |
| interface | `Piranha.Tests.Services.PostTests.IMyService` | `test/Piranha.Tests/Services/PostTests.cs` | 54-57 | 4 | 0 |
| class | `Piranha.Tests.Services.PostTests.MyService` | `test/Piranha.Tests/Services/PostTests.cs` | 59-62 | 4 | 0 |
| class | `Piranha.Tests.Services.PostTests.MyFourthField` | `test/Piranha.Tests/Services/PostTests.cs` | 64-71 | 8 | 1 |
| class | `Piranha.Tests.Services.PostTests.BlogPage` | `test/Piranha.Tests/Services/PostTests.cs` | 73-74 | 2 | 0 |
| class | `Piranha.Tests.Services.PostTests.MyPost` | `test/Piranha.Tests/Services/PostTests.cs` | 76-83 | 8 | 0 |
| class | `Piranha.Tests.Services.PostTests.MissingPost` | `test/Piranha.Tests/Services/PostTests.cs` | 85-92 | 8 | 0 |
| class | `Piranha.Tests.Services.PostTests.MyCollectionPost` | `test/Piranha.Tests/Services/PostTests.cs` | 94-99 | 6 | 0 |
| class | `Piranha.Tests.Services.PostTests.MyDIPost` | `test/Piranha.Tests/Services/PostTests.cs` | 101-106 | 6 | 0 |
| class | `Piranha.Tests.Repositories.PostTypeTestsMemoryCache` | `test/Piranha.Tests/Services/PostTypeTests.cs` | 18-26 | 9 | 1 |
| class | `Piranha.Tests.Repositories.PostTypeTestsDistributedCache` | `test/Piranha.Tests/Services/PostTypeTests.cs` | 28-36 | 9 | 1 |
| class | `Piranha.Tests.Repositories.PostTypeTests` | `test/Piranha.Tests/Services/PostTypeTests.cs` | 38-258 | 221 | 2 |
| class | `Piranha.Tests.Services.SiteTestsMemoryCache` | `test/Piranha.Tests/Services/SiteTests.cs` | 22-30 | 9 | 1 |
| class | `Piranha.Tests.Services.SiteTestsDistributedCache` | `test/Piranha.Tests/Services/SiteTests.cs` | 32-40 | 9 | 1 |
| class | `Piranha.Tests.Services.SiteTests` | `test/Piranha.Tests/Services/SiteTests.cs` | 42-616 | 575 | 2 |
| class | `Piranha.Tests.Services.SiteTests.MyPage` | `test/Piranha.Tests/Services/SiteTests.cs` | 54-59 | 6 | 0 |
| class | `Piranha.Tests.Services.SiteTests.MySiteContent` | `test/Piranha.Tests/Services/SiteTests.cs` | 61-69 | 9 | 0 |
| class | `Piranha.Tests.Services.SiteTypeTestsMemoryCache` | `test/Piranha.Tests/Services/SiteTypeTests.cs` | 18-26 | 9 | 1 |
| class | `Piranha.Tests.Services.SiteTypeTestsDistributedCache` | `test/Piranha.Tests/Services/SiteTypeTests.cs` | 28-36 | 9 | 1 |
| class | `Piranha.Tests.Services.SiteTypeTests` | `test/Piranha.Tests/Services/SiteTypeTests.cs` | 38-257 | 220 | 2 |
| class | `Piranha.Tests.Sitemaps` | `test/Piranha.Tests/Sitemaps.cs` | 16-103 | 88 | 10 |
| class | `Piranha.Tests.Taxonomies` | `test/Piranha.Tests/Taxonomies.cs` | 15-26 | 12 | 1 |
| class | `Piranha.Tests.Utils.DeepClone` | `test/Piranha.Tests/Utils/DeepClone.cs` | 16-56 | 41 | 3 |
| class | `Piranha.Tests.Utils.ETag` | `test/Piranha.Tests/Utils/ETag.cs` | 15-48 | 34 | 3 |
| class | `Piranha.Tests.Utils.FormatBytes` | `test/Piranha.Tests/Utils/FormatBytes.cs` | 16-51 | 36 | 5 |
| class | `Piranha.Tests.Utils.InternalId` | `test/Piranha.Tests/Utils/InternalId.cs` | 15-22 | 8 | 1 |
| class | `Piranha.Tests.Utils.Slug` | `test/Piranha.Tests/Utils/Slug.cs` | 15-556 | 542 | 17 |
| class | `Piranha.Tests.Utils.Subset` | `test/Piranha.Tests/Utils/Subset.cs` | 15-46 | 32 | 3 |
| class | `Piranha.Tests.Utils.UI` | `test/Piranha.Tests/Utils/UI.cs` | 17-102 | 86 | 9 |

### Methods (test/Piranha.Tests)

- `Piranha.Tests.App`: Init:22, Cleanup:33, AppInit:35, Markdown:43, MarkdownEmptyString:55, MarkdownNullString:60, Fields:65, Modules:71, PropertyBindings:76, IApi:83
- `Piranha.Tests.AttributeBuilder.TypeBuilderTests`: Task:565
- `Piranha.Tests.BaseTests`: BaseTests:29, Dispose:36, Init:43, Cleanup:49, IDb:54
- `Piranha.Tests.BaseTestsAsync`: Task:32, IServiceCollection:34, IDb:48, IApi:59
- `Piranha.Tests.Blocks`: AudioBlockNoTitle:66, ImageBlockNoTitle:97, Task:106, HtmlBlockNoTitle:128, HtmlBlockHasTitle:137, HtmlBlockHasLongTitle:152, PageBlockNoTitle:168, PageBlockHasTitle:177, PostBlockNoTitle:197, PostBlockHasTitle:206, QuoteBlockNoTitle:226, QuoteBlockHasTitle:235, SeparatorBlockTitle:250, TextBlockNoTitle:259, TextBlockHasTitle:268, VideoBlockNoTitle:283, VideoBlockHasTitle:292, DeserializeHtmlBlock:310, SerializeHtmlBlock:338, DeserializeImageBlock:359, SerializeImageBlock:387, DeserializeTextBlock:408, SerializeTextBlock:436, DeserializeQuoteBlock:457, SerializeQuoteBlock:485
- `Piranha.Tests.Config`: Task:45, ArchivePageSize:50, CacheExpiresPages:63, CacheExpiresPosts:76, CommentsApprove:89, CommentsPageSize:102, HierarchicalPageSlugs:115, ManagerExpandedSitemapLevels:128, MediaCDN:141, MediaCDNTrailingSlash:152
- `Piranha.Tests.DataModelMapperTests`: MapsPageDataToModel:25, MapsPageModelToDataWithoutOverwritingManagedCollections:60, MapsPostTaxonomies:99, MapsSitemapPermissions:142, MapsSiteModelToDataWithoutOverwritingSiteSettings:163
- `Piranha.Tests.Fields`: Init:42, Cleanup:57, RegisterSelect:59, GetByType:66, GetByTypeLocal:74, GetByTypeName:82, GetByTypeNameLocal:90, GetByShorthand:98, GetByShorthandLocal:106, Register:114, RegisterLocal:123, UnRegister:132, UnRegisterLocal:141, Enumerate:150, EnumerateLocal:157, CheckBoxFieldConversions:164, CheckBoxFieldEquals:174, CheckBoxFieldNotEquals:188, ColorFieldConversions:202, ColorFieldEquals:214, ColorFieldNotEquals:231, DateFieldConversions:248, DateFieldEquals:256, DateFieldNotEquals:270, HtmlFieldConversions:284, HtmlFieldEquals:295, HtmlFieldNotEquals:309, HtmlFieldTitle:323, HtmlFieldTitleMaxLength:330, ImageFieldConversions:341, ImageFieldEquals:365, ImageFieldNotEquals:379, DocumentFieldConversions:393, DocumentFieldEquals:417, DocumentFieldNotEquals:431, VideoFieldConversions:445, VideoFieldEquals:469, VideoFieldNotEquals:483, AudioFieldConversions:497, AudioFieldEquals:525, AudioFieldNotEquals:542, MediaFieldConversions:559, Task:570, MediaFieldEquals:583, MediaFieldNotEquals:597, ImageFieldConversionsNullImage:611, DocumentFieldConversionsNullDocument:622, VideoFieldConversionsNullVideo:633, AudioFieldConversionsNullAudio:644, MediaFieldConversionsNullMedia:656, MarkdownFieldConversions:667, MarkdownFieldEquals:679, MarkdownFieldNotEquals:693, NumberFieldConversions:707, NumberFieldEquals:719, NumberFieldNotEquals:733, PageFieldEquals:747, PageFieldNotEquals:761, PostFieldEquals:775, PostFieldNotEquals:789, SelectFieldEquals:803, SelectFieldNotEquals:817, StringFieldConversions:831, StringFieldEquals:842, StringFieldNotEquals:856, TextFieldConversions:870, TextFieldEquals:881, TextFieldNotEquals:895, GetFieldTitleNull:909, GetFieldTitle:916, GetFieldTitleMaxLength:923, ReadonlyFieldConversions:935, IApi:947
- `Piranha.Tests.Hooks.AliasHookTests`: Task:135
- `Piranha.Tests.Hooks.ParamHookTests`: Task:118
- `Piranha.Tests.Hooks.SiteHookTests`: Task:118
- `Piranha.Tests.ImageSharp.MediaServiceTests`: Task:94
- `Piranha.Tests.ImageSharp.ProcessorTests`: GetSizeStream:18, GetSizeBytes:30, Crop:46, Scale:64, CropScale:82
- `Piranha.Tests.MediaMgr`: Init:23, Cleanup:37, GetDocumentMediaType:39, GetDocumentContentType:46, GetImageMediaType:53, GetVideoMediaType:60, GetAudioMediaType:67, GetAudioContentType:74
- `Piranha.Tests.MemCache`: Task:65
- `Piranha.Tests.Permissions`: Permissions:19, PermissionCount:40, AllHasPagePreview:47, AllHasPostPreview:54, GetPermissionManagerModuleCount:61, GetPermissionManagerCount:66
- `Piranha.Tests.Searchable`: SearchHtmlField:22, SearchMarkdownField:34, SearchStringField:46, SearchTextField:58, SearchColumnBlock:70, SearchHtmlBlock:102, SearchQuoteBlock:117, SearchTextBlock:132
- `Piranha.Tests.Serializers`: SerializerManager:27, GetSerializer:35, UnRegister:44, SerializeCheckBoxField:53, DeserializeCheckBoxField:67, WrongInputCheckBoxField:78, SerializeDateField:89, SerializeEmptyDateField:101, DeserializeDateField:110, DeserializeEmptyDateField:122, WrongInputToDateField:131, SerializeImageField:141, DeserializeImageField:154, DeserializeEmptyImageField:164, WrongInputToImageField:173, SerializeDocumentField:183, DeserializeDocumentField:196, DeserializeEmptyDocumentField:206, WrongInputToDocumentField:215, SerializeVideoField:225, DeserializeVideoField:238, DeserializeEmptyVideoField:248, WrongInputToVideoField:257, SerializeAudioField:267, DeserializeAudioField:281, DeserializeEmptyAudioField:292, WrongInputToAudioField:302, SerializeMediaField:313, DeserializeMediaField:326, DeserializeEmptyMediaField:336, WrongInputToMediaField:345, SerializeNumberField:355, SerializeEmptyNumberField:367, DeserializeNumberField:376, DeserializeEmptyNumberField:391, WrongInputToNumberField:400, SerializeStringField:410, DeserializeStringField:423, WrongInputStringField:433, SerializePageField:443, DeserializePageField:456, WrongInputPageField:466, SerializePostField:476, DeserializePostField:489, WrongInputPostField:499, SerializeSelectField:509, DeserializeSelectField:521, DeserializeEmptySelectField:530
- `Piranha.Tests.Services.AliasTestsMemoryCache`: Task:21
- `Piranha.Tests.Services.AliasTestsDistributedCache`: Task:31
- `Piranha.Tests.Services.AliasTests`: IsCached:105, Task:351
- `Piranha.Tests.Services.CommentTestsMemoryCache`: Task:23
- `Piranha.Tests.Services.CommentTestsDistributedCache`: Task:33
- `Piranha.Tests.Services.CommentTests`: IsCached:139, Task:385
- `Piranha.Tests.Services.ContentTestsMemoryCache`: Task:24
- `Piranha.Tests.Services.ContentTestsDistributedCache`: Task:34
- `Piranha.Tests.Services.ContentTests`: Task:198
- `Piranha.Tests.Services.MediaTestsMemoryCache`: Task:21
- `Piranha.Tests.Services.MediaTestsDistributedCache`: Task:31
- `Piranha.Tests.Services.MediaTests`: IsCached:149, Task:340
- `Piranha.Tests.Services.PageTestsMemoryCache`: Task:26
- `Piranha.Tests.Services.PageTestsDistributedCache`: Task:36
- `Piranha.Tests.Services.PageTests`: IsCached:279, Task:1129
- `Piranha.Tests.Services.PageTests.MyFourthField`: Init:68
- `Piranha.Tests.Services.PageTypeTestsMemoryCache`: Task:21
- `Piranha.Tests.Services.PageTypeTestsDistributedCache`: Task:31
- `Piranha.Tests.Services.PageTypeTests`: IsCached:163, Task:246
- `Piranha.Tests.Services.ParamTestsMemoryCache`: Task:22
- `Piranha.Tests.Services.ParamTestsDistributedCache`: Task:32
- `Piranha.Tests.Services.ParamTests`: IsCached:85, Task:235
- `Piranha.Tests.Services.PostTestsMemoryCache`: Task:26
- `Piranha.Tests.Services.PostTestsDistributedCache`: Task:36
- `Piranha.Tests.Services.PostTests`: IsCached:241, Task:814
- `Piranha.Tests.Services.PostTests.MyFourthField`: Init:67
- `Piranha.Tests.Repositories.PostTypeTestsMemoryCache`: Task:21
- `Piranha.Tests.Repositories.PostTypeTestsDistributedCache`: Task:31
- `Piranha.Tests.Repositories.PostTypeTests`: IsCached:163, Task:246
- `Piranha.Tests.Services.SiteTestsMemoryCache`: Task:25
- `Piranha.Tests.Services.SiteTestsDistributedCache`: Task:35
- `Piranha.Tests.Services.SiteTests`: IsCached:192, Task:606
- `Piranha.Tests.Services.SiteTypeTestsMemoryCache`: Task:21
- `Piranha.Tests.Services.SiteTypeTestsDistributedCache`: Task:31
- `Piranha.Tests.Services.SiteTypeTests`: IsCached:162, Task:245
- `Piranha.Tests.Sitemaps`: Init:22, Cleanup:42, GetNoNavigationTitle:47, GetNavigationTitle:54, GetPartial:61, GetPartialMissing:70, HasChild:77, HasChildMissing:82, GetBreadcrumb:87, GetBreadcrumbMissing:97
- `Piranha.Tests.Taxonomies`: StringToTaxonomy:17
- `Piranha.Tests.Utils.DeepClone`: WithBoolean:18, WithAliasNull:31, WithAliasObject:44
- `Piranha.Tests.Utils.ETag`: UniqueById:17, UniqueByDate:27, EqualTags:38
- `Piranha.Tests.Utils.FormatBytes`: FormatBytes:20, FormatToBytes:24, FormatToKB:31, FormatToMB:38, FormatToGB:45
- `Piranha.Tests.Utils.InternalId`: ToTitleCase:18
- `Piranha.Tests.Utils.Slug`: ToLowerCase:17, Trim:22, ReplaceWhitespace:27, ReplaceDoubleDashes:32, TrimDashes:38, ReplaceLatinCharacters:43, ReplaceGreekCharacters:123, ReplaceTurkishCharacters:205, ReplaceCyrillicCharacters:230, ReplaceKazakhCharacters:317, ReplaceCzechCharacters:346, ReplacePolishCharacters:377, ReplaceLatvianCharacters:407, ReplaceSerbianCharacters:442, ReplaceCurrencyCharacters:473, ReplaceSymbolCharacters:520, RemoveSlashesForNonHierarchical:552
- `Piranha.Tests.Utils.Subset`: WithStart:17, WithStartAndEnd:27, LengthExceeded:37
- `Piranha.Tests.Utils.UI`: Init:22, Cleanup:33, FirstParagraphString:35, NoFirstParagraphString:42, FirstParagraphMarkdown:49, NoFirstParagraphMarkdown:56, FirstParagraphHtml:63, NoFirstParagraphHtml:70, IApi:77

## Front-end modules (JavaScript / Vue sources)

| File | Language | Functions |
| --- | --- | ---: |
| `core/Piranha.Manager.TinyMCE/assets/piranha.editor.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/components/block-group-horizontal.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/block-group-vertical.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/block-group.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/blocks/audio-block.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/blocks/content-block.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/blocks/html-block.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/blocks/html-column-block.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/blocks/image-block.vue` | vue | 1 |
| `core/Piranha.Manager/assets/src/js/components/blocks/markdown-block.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/blocks/missing-block.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/blocks/page-block.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/blocks/post-block.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/blocks/quote-block.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/blocks/separator-block.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/blocks/text-block.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/blocks/video-block.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/archivepage-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/audio-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/checkbox-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/color-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/content-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/data-select-field.vue` | vue | 1 |
| `core/Piranha.Manager/assets/src/js/components/fields/date-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/document-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/html-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/image-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/markdown-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/media-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/missing-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/number-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/page-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/post-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/readonly-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/select-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/string-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/text-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/fields/video-field.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/folder-item.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/generic-block.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/page-item.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/pagecopy-item.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/post-archive.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/region.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/components/sitemap-item.vue` | vue | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.accessibility.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.alert.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.alias.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.archivepicker.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.blockpicker.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.comment.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.config.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.contentedit.js` | javascript | 3 |
| `core/Piranha.Manager/assets/src/js/piranha.contentlist.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.contentpicker.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.dropzone.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.editor.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.eventbus.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.languageedit.js` | javascript | 1 |
| `core/Piranha.Manager/assets/src/js/piranha.media.js` | javascript | 1 |
| `core/Piranha.Manager/assets/src/js/piranha.mediapicker.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.module.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.notifications.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.pageedit.js` | javascript | 3 |
| `core/Piranha.Manager/assets/src/js/piranha.pagelist.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.pagepicker.js` | javascript | 1 |
| `core/Piranha.Manager/assets/src/js/piranha.permissions.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.postedit.js` | javascript | 3 |
| `core/Piranha.Manager/assets/src/js/piranha.postpicker.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.preview.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.resources.js` | javascript | 0 |
| `core/Piranha.Manager/assets/src/js/piranha.siteedit.js` | javascript | 1 |
| `core/Piranha.Manager/assets/src/js/piranha.utils.js` | javascript | 1 |
| `core/Piranha.Manager/gulpfile.js` | javascript | 2 |
| `examples/MvcWeb/gulpfile.js` | javascript | 0 |
| `examples/RazorWeb/gulpfile.js` | javascript | 0 |
| `identity/Piranha.AspNetCore.Identity/assets/piranha.useredit.js` | javascript | 0 |
| `identity/Piranha.AspNetCore.Identity/assets/piranha.userlist.js` | javascript | 0 |
