# Piranha CMS (piranha.core)

## Purpose

Piranha CMS is a free, open-source, decoupled, cross-platform CMS framework for .NET and
Entity Framework Core, shipped as NuGet packages that are hosted inside an ASP.NET Core
application (from `README.md`, `core/Piranha/README.md`). It is a framework, not a product
that generates client code (from `CONTRIBUTING.md`).

This repository is a fork of `PiranhaCMS/piranha.core` (from `git remote`) and is used as a
normal development environment: regular feature development and bug fixes are done on it
(from the operator).

## Users and Stakeholders

- .NET developers who build sites on the packages (from `README.md`, `examples/`).
- Editors and administrators who use the Manager UI at `~/manager` (from `core/Piranha.Manager/README.md`).
- Upstream: PiranhaCMS, supported by the .NET Foundation; MIT licensed (from `README.md`, `LICENSE`).

## Scope (First Increment)

There is no fixed first increment. Each brief decides what it changes and what it must
preserve (from the operator).

## Non-Goals

- Components that produce client code, OS- or runtime-specific dependencies in core packages,
  and features that make the framework heavier without clear need: these belong in community
  packages (from `CONTRIBUTING.md`).

## Domain Terms

- Site, Page, Post, Archive, Alias, Media, Param, Language, Taxonomy, Comment: content models
  and services exposed through `IApi` (from `core/Piranha/IApi.cs`, `core/Piranha/Models`).
- Content type (page/post/site type): the developer-defined shape of content, made of Regions,
  Fields and Blocks (from `core/Piranha/Extend`).
- Manager: the administrative and editorial web interface.
- Module: an extension unit registered with the app (`IModule`).

## Constraints

- Targets `net8.0` and `net9.0`; package version 12.2.0 (from `Directory.Build.props`). The
  build target is authoritative: `README.md` (".NET8") and `SECURITY.md` ("10.x supported")
  may be stale (from the operator). The .NET 10 SDK is installed locally (from the operator).
- Core packages must stay cross-platform (from `CONTRIBUTING.md`).
- Databases through EF Core: SQLite, SQL Server, MySQL, PostgreSQL (from `data/`, `identity/`).
- Tests use xunit; integration tests must run on SQLite, seed and clean their own data, and
  coverage must not go down (from `CONTRIBUTING.md`).
- Work happens on feature branches, never on `master`; changes arrive by pull request (from `CONTRIBUTING.md`).
- Manager translations are managed through Crowdin (from `crowdin.yml`).

## Existing System

One solution, `Piranha.sln` (from the repository layout):

- `core/`: `Piranha` (models, services, abstractions), ASP.NET Core integration and hosting,
  `Piranha.Manager` (the Manager UI), LocalAuth, Localization, TinyMCE, `Piranha.WebApi`
  (page, post, media, sitemap endpoints), AttributeBuilder, ImageSharp, local and Azure Blob storage.
- `data/`: EF Core data layer and one provider package per database.
- `identity/`: ASP.NET Core Identity integration and one provider package per database.
- `examples/`: `MvcWeb` and `RazorWeb` sample sites. `test/`: three xunit projects.
- CI: GitHub Actions on Linux and Windows, CodeQL, NuGet publishing; `pack.sh` packs all packages.

The stack has two parts. The backend is C# on .NET with NuGet. The Manager UI is a
JavaScript front end inside `core/Piranha.Manager`: Razor views plus Vue 2 and Bootstrap 4,
built with npm and gulp, with SignalR for live updates (from `core/Piranha.Manager/package.json`,
`gulpfile.js`). `aura init` recorded only the C#/.NET part.

## Open Items

- None.
