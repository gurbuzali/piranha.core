# Piranha CMS (piranha.core)

> Written by `/aura.bootstrap` from repository evidence, at the operator's request, then completed with the operator's answers (marked "from the operator").

## Purpose

Piranha CMS is a decoupled, cross-platform, package-based CMS framework for .NET and Entity Framework Core (from `README.md`, `core/Piranha/README.md`). It is a library that a host ASP.NET Core application adds through `builder.AddPiranha(...)` / `app.UsePiranha(...)` (from `examples/RazorWeb/Program.cs`), not a standalone product. It ships as a set of NuGet packages, version `12.2.0` (from `Directory.Build.props`, `pack.sh`).

This repository is a fork that is **detached from upstream** `PiranhaCMS/piranha.core`: development continues here independently, as normal ongoing work (new features, improvements to existing ones, bug fixes). Upstream's contribution rules are kept as this project's own conventions, not as a requirement to stay mergeable (from the operator).

## Users and Stakeholders

- **Application developers** who build websites on the framework by referencing the NuGet packages and defining their own content types (from `README.md`, `examples/`).
- **Content editors and administrators** who manage content in the Manager interface at `~/manager` (from `README.md`, `core/Piranha.Manager`).
- **API consumers** of the headless Web API module (from `core/Piranha.WebApi`).
- **Owner of this fork**: the operator's team, developing it independently of upstream (from the operator). The code originates from Piranha CMS under the .NET Foundation and is MIT licensed (from `README.md`, `LICENSE`).

## Non-Goals

Stated by `CONTRIBUTING.md`:

- The framework does **not** contain components that produce client (front-end site) code; those belong in community packages.
- Nothing in the core packages may depend on a specific operating system or runtime environment.
- The framework stays lightweight: a feature that can be added is not automatically one that should be.

## Domain Terms

From `core/Piranha/IApi.cs`, `core/Piranha/Models`, `core/Piranha/Extend` and `core/Piranha/Runtime`:

- **Site**: one website managed by the CMS; has a site type, languages and a sitemap.
- **Page / Post**: the two built-in content kinds. Pages form the sitemap hierarchy; posts belong to an archive page.
- **Archive**: a page that lists posts.
- **Content / Content Group**: generic content that is neither a page nor a post, grouped by content group.
- **Content type** (page type, post type, site type): the schema of a content item, defined in code with attributes and built by `ContentTypeBuilder` (`core/Piranha.AttributeBuilder`).
- **Region**: a named, typed part of a content type, made of fields.
- **Field**: a typed value inside a region or block (string, HTML, image, ...).
- **Block / Block group**: a reusable content piece placed in a content item's body; a group holds child blocks.
- **Alias**: a redirect from an old URL to a new one.
- **Param**: a named configuration value stored in the database.
- **Media**: uploaded files, stored through an `IStorage` provider and processed by an `IImageProcessor`.
- **Hook**: a callback registered in `App.Hooks` that runs on model load, save or delete.
- **Module**: an extension that registers itself with `App.Modules` (`IModule`).
- **Manager**: the administration UI (`core/Piranha.Manager`).

## Constraints

- **Target frameworks**: every project multi-targets `net8.0;net9.0` (from `Directory.Build.props`).
- **Cross-platform**: CI builds and tests on Ubuntu and Windows (from `.github/workflows/dotnet.yml`, `dotnet_win.yml`).
- **Databases**: SQLite, SQL Server, MySQL and PostgreSQL, each with its own EF Core migration package (from `data/`, `identity/`).
- **Integration tests must run on SQLite**, seed their own data and delete it afterwards (from `CONTRIBUTING.md`).
- **Test coverage must go up or stay the same** with each contribution; tests use xUnit (from `CONTRIBUTING.md`).
- **Public API surface**: the packages are published to NuGet and signed (from `.github/workflows/publish_to_nuget.yml`), so a change to a public type is a change for every downstream application.
- **Manager localization** goes through Crowdin over the `.resx` files in `core/Piranha.Manager.Localization/Resources` (from `crowdin.yml`).
- **Branching**: feature branches and pull requests into `main`, the base branch (from the operator); never commit to it directly (from `CONTRIBUTING.md`, which still says `master`).

## Existing System

A 27-project .NET solution (`Piranha.sln` lists 26; `test/Piranha.AspNetCore.Identity.Tests` exists on disk but is not in the solution):

- `core/`: the core library (`Piranha`: models, services, repositories contracts, runtime, extension points), ASP.NET Core middleware and hosting (`Piranha.AspNetCore`, `Piranha.AspNetCore.Hosting`), attribute-based content types (`Piranha.AttributeBuilder`), the Manager UI and its add-ons (`Piranha.Manager`, `.LocalAuth`, `.Localization`, `.TinyMCE`), the Web API (`Piranha.WebApi`), and media providers (`Piranha.Local.FileStorage`, `Piranha.Azure.BlobStorage`, `Piranha.ImageSharp`).
- `data/`: the EF Core data layer (`Piranha.Data.EF`) and one migration package per database.
- `identity/`: the ASP.NET Core Identity security provider and one package per database.
- `examples/`: two runnable sample sites, `MvcWeb` and `RazorWeb`, both on SQLite.
- `test/`: xUnit test projects (`Piranha.Tests`, `Piranha.Manager.Tests`, `Piranha.AspNetCore.Identity.Tests`).

The Manager front end is Vue 2.6 + Bootstrap 4 + jQuery, built with gulp into `core/Piranha.Manager/assets/dist`, which is committed and embedded into the assembly (from `core/Piranha.Manager/package.json`, `gulpfile.js`, `Piranha.Manager.csproj`).

## Open Items

None. Scope and success criteria are not fixed up front: this is ongoing development, and each piece of work defines its own in its brief (`/aura.brief`).
