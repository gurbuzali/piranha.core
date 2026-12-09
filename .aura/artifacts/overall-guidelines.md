---
id: overall-guidelines
description: Organization-wide rules that apply to this repository regardless of team — the AURA and OBSS policy layers, plus the upstream Piranha CMS / .NET Foundation project rules.
priority: P0
---

# Overall Guidelines

> Organization-wide guidelines: rules that come from outside this team and are not this team's to change. Two sources apply here: the AURA / OBSS policy layers installed by `aura init`, and the rules of the upstream open-source project (Piranha CMS under the .NET Foundation). Team-level conventions are in `project-guidelines.md`.
>
> The repository contains no other organization standard (no `.editorconfig`, analyzer ruleset or coding-standard document). Where a topic has no rule from either source, this file says so; nothing here is invented.

## Policy Layers (authoritative, read from their own files)

These files win over everything in this document. They are resolved through `aura context resolve --phase bootstrap --json`; do not restate or paraphrase them into code review rules.

| Layer | Location | Overridable |
|-------|----------|-------------|
| Constitutions: compliance, ethics, security | `.aura/assets/policies/constitutions/` | No |
| Standards: guardrails, quality gates | `.aura/assets/policies/standards/` | Yes, explicitly |
| OBSS-AURA governance constitution | `.aura/assets/org/policies/constitutions/governance.md` | No |
| OBSS-AURA guardrails standard | `.aura/assets/org/policies/standards/guardrails.md` | Yes, explicitly |

Precedence on conflict: constitution, standard, org layer, project-state guidelines, project config (`AGENTS.md` § Policy Resolution Order).

## Code Quality Standards

### General Principles

- **Framework, not product.** Nothing that produces site front-end code goes into the core packages; that belongs in a community package (`CONTRIBUTING.md`).
- **Cross-platform.** No dependency on a specific operating system or runtime environment in the core packages (`CONTRIBUTING.md`). CI builds and tests on both Ubuntu and Windows.
- **Lightweight.** A feature that can be added is not automatically one that should be; open an issue first when unsure (`CONTRIBUTING.md`).
- **Public API stability.** The packages are published to NuGet under one version (`Directory.Build.props`). Treat every public type and member as a contract with downstream applications.
- **XML documentation.** `GenerateDocumentationFile` is on for every project; public members carry `/// <summary>` comments.

### Naming Conventions

No organization-wide naming standard is defined. The conventions in use are recorded in `project-guidelines.md` § Coding Conventions.

### Error Handling

No organization-wide rule beyond the AURA guardrails standard. Project practice is in `project-guidelines.md`.

## Security Requirements

- No secrets in source code, commits, logs or artifacts (security constitution; OBSS governance § Security and Secrets). AURA's secret gate scans every commit; `.aura/secret-allowlist.json` is the only place to record a reviewed false positive.
- Publishing credentials (NuGet key, Azure client and tenant, Key Vault URL and certificate) exist only as GitHub secrets (`publish_to_nuget.yml`). `sign.json` holds public identifiers only.
- Vulnerabilities are reported by email as described in `SECURITY.md`, not in public issues.
- CodeQL analysis runs on every push and pull request to the default branch and weekly (`codeql-analysis.yml`).
- The seeded `admin` / `password` account and the relaxed default password policy are for development; `README.md` requires changing both for production. Do not weaken them further and do not add new default credentials.

## Testing Standards

- New functionality comes with tests, in the test project that matches the changed project; a new project gets a new matching test project (`CONTRIBUTING.md`).
- Coverage must go up or stay the same with each change (`CONTRIBUTING.md`). No numeric threshold is defined.
- Integration tests must run on SQLite so they run on the build servers, must seed their data before the tests start and delete it afterwards, and must be repeatable without resetting the environment (`CONTRIBUTING.md`).
- The test framework is xUnit (`CONTRIBUTING.md`).
- AURA quality gates (`.aura/assets/policies/standards/quality-gates.md`) bind only for the checks this project has configured: build and test. Lint and format gates are advisory gaps here because no linter or formatter is configured.

## Documentation

- Each package has a `README.md` in its project folder that is its NuGet description; keep it accurate when the package's purpose changes.
- User-facing documentation lives outside this repository at `piranhacms.org/docs`.
- No ADR practice is defined in the repository. AURA records decisions under `memory/decisions/`.

## Performance & Observability

No organization-wide rule is defined. Only the ASP.NET Core middleware (`core/Piranha.AspNetCore/Http`) logs, through `ILogger` as configured by the host application.

## Accessibility & Internationalization

- All Manager UI strings are externalized in `core/Piranha.Manager.Localization/Resources/*.resx`. Translations are managed in Crowdin (`crowdin.yml`): add or change the neutral `.resx` only; translated `*.<culture>.resx` files are synchronized from Crowdin.
- Right-to-left styles are generated by the `rtl:min:css` gulp task.
- No accessibility standard is stated.

## Compliance & Legal

- **License**: MIT (`LICENSE`, `PackageLicenseExpression`). Third-party dependencies must be compatible with MIT.
- **License header**: every C# source file starts with the header below; new files carry it too.

  ```csharp
  /*
   * Copyright (c) .NET Foundation and Contributors
   *
   * This software may be modified and distributed under the terms
   * of the MIT license. See the LICENSE file for details.
   *
   * https://github.com/piranhacms/piranha.core
   *
   */
  ```

- **Code of conduct**: Contributor Covenant, as adopted by the .NET Foundation (`README.md`).
- **Traceability**: changes are traceable to a brief, plan and tasks under the AURA workflow (compliance constitution; OBSS governance § Audit and Traceability).
- **Personal data**: the Identity module stores user names, emails and password hashes. No data-protection regime (KVKK / GDPR scope) is stated for this fork; follow the OBSS governance § Data Handling rules and treat it as an open item until the operator states one.

## AI/LLM-Specific Guidelines

- AI agents work under the AURA Project Contract in `AGENTS.md`: load policies before acting, respect the autonomy levels in `.aura/settings.json` (planning allowed; execution and refactor need approval), and close work only against fresh, machine-checked evidence.
