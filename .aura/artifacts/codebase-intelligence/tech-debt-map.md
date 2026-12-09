# Tech Debt Map

## Summary

25 debt candidates (6 high-coupling, 3 dependency-cycle, 16 large-component) derived only from this scan's artifacts at commit `9df96ffd33bf6b61a3f201f22a2528ff06486898`: `risk-areas.md`, `dependency-graph.json`, `dependency-graph.md`, `component-inventory.md` and `classification.json`. Scan mode was **crg-only**: no semantic index, no GitNexus scores. The call graph resolves 467 of 72426 C# call edges, so coupling scores are lower bounds and every `high-coupling` item also cites a second signal (referencing files, inheritors or project references). This is a candidate map for `codebase-intelligence.debt-scoring`, not a prioritized roadmap.

## Debt Items

```json
{
  "schema_version": "1.0",
  "items": [
    {
      "id": "DEBT-001",
      "title": "Static singleton `Piranha.App` is a process-wide hub",
      "category": "high-coupling",
      "affected_component": "Piranha.App",
      "risk": "HIGH",
      "impact": "HIGH",
      "confidence": "HIGH",
      "evidence": [
        "risk-areas.md lists Piranha.App as HIGH (in-degree 9, 53 referencing files, 0 inheritors).",
        "risk-areas.md \u00a7 Structural caveats: static application state shared by code and tests."
      ],
      "suggested_remediation": "Treat App's static registries as frozen API; route new code through injected services and keep App mutations inside startup.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Hub types: Piranha.App"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Structural caveats: Static application state"
        }
      ]
    },
    {
      "id": "DEBT-002",
      "title": "`Piranha.IApi` facade is referenced across most packages",
      "category": "high-coupling",
      "affected_component": "Piranha.IApi",
      "risk": "HIGH",
      "impact": "HIGH",
      "confidence": "HIGH",
      "evidence": [
        "risk-areas.md lists Piranha.IApi as HIGH (in-degree 0, 56 referencing files, 1 inheritors).",
        "dependency-graph.md: core/Piranha has 18 direct and 25 transitive inbound project references."
      ],
      "suggested_remediation": "Keep IApi additive: add members rather than change or remove them, and check every implementing and consuming package before a signature change.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Hub types: Piranha.IApi"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/dependency-graph.md",
          "reference": "Top inbound projects"
        }
      ]
    },
    {
      "id": "DEBT-003",
      "title": "`DataModelMapper` couples the public models to the EF entities",
      "category": "high-coupling",
      "affected_component": "Piranha.Data.EF.Mapping.DataModelMapper",
      "risk": "HIGH",
      "impact": "HIGH",
      "confidence": "HIGH",
      "evidence": [
        "risk-areas.md lists Piranha.Data.EF.Mapping.DataModelMapper as HIGH (in-degree 26, 4 referencing files, 0 inheritors).",
        "risk-areas.md \u00a7 Structural caveats: two parallel model hierarchies with the same type names, mapped by DataModelMapper."
      ],
      "suggested_remediation": "Add a mapping round-trip test for every model/entity pair before changing either hierarchy.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Hub types: Piranha.Data.EF.Mapping.DataModelMapper"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Structural caveats: Two parallel model hierarchies"
        }
      ]
    },
    {
      "id": "DEBT-004",
      "title": "`Piranha.Config` is the most-called type in the resolved call graph",
      "category": "high-coupling",
      "affected_component": "Piranha.Config",
      "risk": "HIGH",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "risk-areas.md lists Piranha.Config as HIGH (in-degree 19, 18 referencing files, 0 inheritors); Config.SetParam is the most-called method (19)."
      ],
      "suggested_remediation": "Characterize Config's param keys and defaults with tests before changing how configuration is stored or cached.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Hub types: Piranha.Config; Most-called methods: Config.SetParam"
        }
      ]
    },
    {
      "id": "DEBT-005",
      "title": "Content extension base types have many inheritors",
      "category": "high-coupling",
      "affected_component": "Piranha.Extend (Block, ISerializer, Fields.SimpleField)",
      "risk": "HIGH",
      "impact": "HIGH",
      "confidence": "HIGH",
      "evidence": [
        "risk-areas.md: Piranha.Extend.Block (in-degree 1, 21 referencing files, 12 inheritors), Piranha.Extend.ISerializer (in-degree 0, 15 referencing files, 14 inheritors), Piranha.Extend.Fields.SimpleField (in-degree 5, 12 referencing files, 14 inheritors).",
        "dependency-graph.md \u00a7 Inheritance fan-in lists the same base types; downstream applications add their own inheritors that this graph cannot see."
      ],
      "suggested_remediation": "Treat these base types as public extension contracts: no signature changes without a deprecation path.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Hub types: Piranha.Extend.Block, Piranha.Extend.ISerializer, Piranha.Extend.Fields.SimpleField"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/dependency-graph.md",
          "reference": "Inheritance fan-in"
        }
      ]
    },
    {
      "id": "DEBT-006",
      "title": "`PiranhaUrlExtensions` has the highest resolved in-degree",
      "category": "high-coupling",
      "affected_component": "PiranhaUrlExtensions",
      "risk": "HIGH",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "risk-areas.md lists PiranhaUrlExtensions as HIGH (in-degree 29, 0 referencing files, 0 inheritors); its Url and AbsoluteUrlStart methods are among the five most-called."
      ],
      "suggested_remediation": "Cover URL generation with tests before touching it; no test project references core/Piranha.AspNetCore today.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Hub types: PiranhaUrlExtensions; Most-called methods"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/dependency-graph.md",
          "reference": "Project reference graph: core/Piranha.AspNetCore inbound"
        }
      ]
    },
    {
      "id": "DEBT-007",
      "title": "Namespace cycle `Piranha.Extend.Fields` <-> `Piranha.Models`",
      "category": "dependency-cycle",
      "affected_component": "Piranha.Extend.Fields <-> Piranha.Models",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "dependency-graph.json cycles.namespace_direct contains [Piranha.Extend.Fields, Piranha.Models]; namespace_edges holds an IMPORTS_FROM edge in each direction.",
        "dependency-graph.md \u00a7 Cycles lists the pair with both edge counts."
      ],
      "suggested_remediation": "Break the back-edge (move the shared contract to the lower namespace) before splitting these namespaces into separate packages.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/dependency-graph.json",
          "reference": "cycles.namespace_direct: Piranha.Extend.Fields / Piranha.Models"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/dependency-graph.md",
          "reference": "Cycles"
        }
      ]
    },
    {
      "id": "DEBT-008",
      "title": "Namespace cycle `Piranha.Repositories` <-> `Piranha.Services`",
      "category": "dependency-cycle",
      "affected_component": "Piranha.Repositories <-> Piranha.Services",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "dependency-graph.json cycles.namespace_direct contains [Piranha.Repositories, Piranha.Services]; namespace_edges holds an IMPORTS_FROM edge in each direction.",
        "dependency-graph.md \u00a7 Cycles lists the pair with both edge counts."
      ],
      "suggested_remediation": "Break the back-edge (move the shared contract to the lower namespace) before splitting these namespaces into separate packages.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/dependency-graph.json",
          "reference": "cycles.namespace_direct: Piranha.Repositories / Piranha.Services"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/dependency-graph.md",
          "reference": "Cycles"
        }
      ]
    },
    {
      "id": "DEBT-009",
      "title": "Namespace cycle across Piranha.AspNetCore.Helpers, Piranha.AspNetCore.Models, Piranha.AspNetCore.Services",
      "category": "dependency-cycle",
      "affected_component": "Piranha.AspNetCore.Helpers <-> Piranha.AspNetCore.Models <-> Piranha.AspNetCore.Services",
      "risk": "LOW",
      "impact": "LOW",
      "confidence": "HIGH",
      "evidence": [
        "dependency-graph.json cycles.namespaces contains this strongly connected group of 3 namespaces."
      ],
      "suggested_remediation": "Leave as is unless the package is being split; the cycle is inside one assembly.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/dependency-graph.json",
          "reference": "cycles.namespaces"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/dependency-graph.md",
          "reference": "Cycles"
        }
      ]
    },
    {
      "id": "DEBT-010",
      "title": "Large component `Piranha.Repositories.PostRepository` (1076 lines, 19 methods)",
      "category": "large-component",
      "affected_component": "Piranha.Repositories.PostRepository",
      "risk": "HIGH",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.Repositories.PostRepository (data/Piranha.Data.EF/Repositories/PostRepository.cs): line_count 1076, method_count 19.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.Repositories.PostRepository in data/Piranha.Data.EF/Repositories/PostRepository.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    },
    {
      "id": "DEBT-011",
      "title": "Large component `Piranha.Services.PageService` (1072 lines, 20 methods)",
      "category": "large-component",
      "affected_component": "Piranha.Services.PageService",
      "risk": "HIGH",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.Services.PageService (core/Piranha/Services/Internal/PageService.cs): line_count 1072, method_count 20.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.Services.PageService in core/Piranha/Services/Internal/PageService.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    },
    {
      "id": "DEBT-012",
      "title": "Large component `Piranha.Services.PostService` (1014 lines, 22 methods)",
      "category": "large-component",
      "affected_component": "Piranha.Services.PostService",
      "risk": "HIGH",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.Services.PostService (core/Piranha/Services/Internal/PostService.cs): line_count 1014, method_count 22.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.Services.PostService in core/Piranha/Services/Internal/PostService.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    },
    {
      "id": "DEBT-013",
      "title": "Large component `Piranha.Utils` (977 lines, 15 methods)",
      "category": "large-component",
      "affected_component": "Piranha.Utils",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.Utils (core/Piranha/Utils.cs): line_count 977, method_count 15.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.Utils in core/Piranha/Utils.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    },
    {
      "id": "DEBT-014",
      "title": "Large component `Piranha.Repositories.PageRepository` (963 lines, 18 methods)",
      "category": "large-component",
      "affected_component": "Piranha.Repositories.PageRepository",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.Repositories.PageRepository (data/Piranha.Data.EF/Repositories/PageRepository.cs): line_count 963, method_count 18.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.Repositories.PageRepository in data/Piranha.Data.EF/Repositories/PageRepository.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    },
    {
      "id": "DEBT-015",
      "title": "Large component `Piranha.Manager.Services.PageService` (863 lines, 19 methods)",
      "category": "large-component",
      "affected_component": "Piranha.Manager.Services.PageService",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.Manager.Services.PageService (core/Piranha.Manager/Services/PageService.cs): line_count 863, method_count 19.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.Manager.Services.PageService in core/Piranha.Manager/Services/PageService.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    },
    {
      "id": "DEBT-016",
      "title": "Large component `Piranha.Services.ContentService` (841 lines, 15 methods)",
      "category": "large-component",
      "affected_component": "Piranha.Services.ContentService",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.Services.ContentService (data/Piranha.Data.EF/Services/Internal/ContentService.cs): line_count 841, method_count 15.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.Services.ContentService in data/Piranha.Data.EF/Services/Internal/ContentService.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    },
    {
      "id": "DEBT-017",
      "title": "Large component `Piranha.AttributeBuilder.ContentTypeBuilder` (706 lines, 15 methods)",
      "category": "large-component",
      "affected_component": "Piranha.AttributeBuilder.ContentTypeBuilder",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.AttributeBuilder.ContentTypeBuilder (core/Piranha.AttributeBuilder/ContentTypeBuilder.cs): line_count 706, method_count 15.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.AttributeBuilder.ContentTypeBuilder in core/Piranha.AttributeBuilder/ContentTypeBuilder.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    },
    {
      "id": "DEBT-018",
      "title": "Large component `Piranha.Manager.Services.PostService` (680 lines, 7 methods)",
      "category": "large-component",
      "affected_component": "Piranha.Manager.Services.PostService",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.Manager.Services.PostService (core/Piranha.Manager/Services/PostService.cs): line_count 680, method_count 7.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.Manager.Services.PostService in core/Piranha.Manager/Services/PostService.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    },
    {
      "id": "DEBT-019",
      "title": "Large component `Piranha.Services.MediaService` (674 lines, 13 methods)",
      "category": "large-component",
      "affected_component": "Piranha.Services.MediaService",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.Services.MediaService (core/Piranha/Services/Internal/MediaService.cs): line_count 674, method_count 13.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.Services.MediaService in core/Piranha/Services/Internal/MediaService.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    },
    {
      "id": "DEBT-020",
      "title": "Large component `Piranha.Repositories.ContentRepository` (601 lines, 11 methods)",
      "category": "large-component",
      "affected_component": "Piranha.Repositories.ContentRepository",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.Repositories.ContentRepository (data/Piranha.Data.EF/Repositories/ContentRepository.cs): line_count 601, method_count 11.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.Repositories.ContentRepository in data/Piranha.Data.EF/Repositories/ContentRepository.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    },
    {
      "id": "DEBT-021",
      "title": "Large component `Piranha.Services.ContentFactory` (584 lines, 14 methods)",
      "category": "large-component",
      "affected_component": "Piranha.Services.ContentFactory",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.Services.ContentFactory (core/Piranha/Services/Internal/ContentFactory.cs): line_count 584, method_count 14.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.Services.ContentFactory in core/Piranha/Services/Internal/ContentFactory.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    },
    {
      "id": "DEBT-022",
      "title": "Large component `Piranha.Manager.Services.ContentService` (549 lines, 6 methods)",
      "category": "large-component",
      "affected_component": "Piranha.Manager.Services.ContentService",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.Manager.Services.ContentService (core/Piranha.Manager/Services/ContentService.cs): line_count 549, method_count 6.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.Manager.Services.ContentService in core/Piranha.Manager/Services/ContentService.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    },
    {
      "id": "DEBT-023",
      "title": "Large component `Piranha.Services.SiteService` (543 lines, 10 methods)",
      "category": "large-component",
      "affected_component": "Piranha.Services.SiteService",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.Services.SiteService (core/Piranha/Services/Internal/SiteService.cs): line_count 543, method_count 10.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.Services.SiteService in core/Piranha/Services/Internal/SiteService.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    },
    {
      "id": "DEBT-024",
      "title": "Large component `Piranha.Db` (535 lines, 3 methods)",
      "category": "large-component",
      "affected_component": "Piranha.Db",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.Db (data/Piranha.Data.EF/Db.cs): line_count 535, method_count 3.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.Db in data/Piranha.Data.EF/Db.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    },
    {
      "id": "DEBT-025",
      "title": "Large component `Piranha.AspNetCore.Http.RoutingMiddleware` (528 lines, 4 methods)",
      "category": "large-component",
      "affected_component": "Piranha.AspNetCore.Http.RoutingMiddleware",
      "risk": "MEDIUM",
      "impact": "MEDIUM",
      "confidence": "HIGH",
      "evidence": [
        "component-inventory.md row for Piranha.AspNetCore.Http.RoutingMiddleware (core/Piranha.AspNetCore/Http/RoutingMiddleware.cs): line_count 528, method_count 4.",
        "risk-areas.md \u00a7 Largest types lists it."
      ],
      "suggested_remediation": "Characterize behavior with tests, then extract cohesive groups of methods; do not split and change behavior in the same step.",
      "source_artifacts": [
        {
          "path": ".aura/artifacts/codebase-intelligence/component-inventory.md",
          "reference": "Piranha.AspNetCore.Http.RoutingMiddleware in core/Piranha.AspNetCore/Http/RoutingMiddleware.cs"
        },
        {
          "path": ".aura/artifacts/codebase-intelligence/risk-areas.md",
          "reference": "Largest types"
        }
      ]
    }
  ]
}
```

## Notes

- **`deprecated-api` omitted.** No upstream artifact identifies deprecated API usage. Package versions in `classification.json` and `dependency-graph.json` `modules[].package_references` (Vue 2.6.10, Bootstrap 4.4.1, SixLabors.ImageSharp 2.1.13, Newtonsoft.Json 13.0.3) are recorded there for the planner; age alone is not treated as deprecation.
- **`framework-mismatch` omitted.** No modernization target is stated for this repository (`user-project-description.md` § Open Items), so there is nothing to measure a mismatch against.
- **`missing-abstraction` omitted.** No graph signal shows repeated cross-boundary access that an abstraction would remove.
- **`dependency-cycle` items are namespace-level, inside one assembly each.** The project reference graph is acyclic.
- **`large-component` uses `line_count > 500` or `method_count > 30`** as exposed by `component-inventory.md`; generated `Migrations/` classes, tests and `examples/` are left out.
- **Not derivable from these artifacts and therefore not items:** the eight parallel migration sets and the committed Manager bundle are recorded as caveats in `risk-areas.md`; test-suite gaps are in `test-infrastructure.md`.
