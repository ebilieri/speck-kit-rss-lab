# Implementation Plan: Leitor de RSS Local

**Branch**: `001-leitor-rss` | **Date**: 2026-05-07 | **Spec**: specs/001-leitor-rss/spec.md
**Input**: Feature specification from `/specs/001-leitor-rss/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/plan-template.md` for the execution workflow.

## Summary

Construir um aplicativo leitor de RSS/Atom que permite assinar feeds por URL,
exibir artigos do mais recente para o mais antigo e controlar status de
leitura. A solucao usa .NET 10 com SQLite local, parsing via
System.ServiceModel.Syndication e sanitizacao de HTML. A arquitetura segue
Clean Architecture e SOLID.

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: C# on .NET 10
**Primary Dependencies**: .NET MAUI, System.ServiceModel.Syndication, SQLite
  (via Microsoft.EntityFrameworkCore.Sqlite), Ganss.Xss (HtmlSanitizer)
**Storage**: SQLite local
**Testing**: xUnit (unit), possivel integracao para repositorios SQLite
**Target Platform**: .NET MAUI (Windows + Android)
**Project Type**: mobile/desktop app (MAUI)
**Performance Goals**: Listagem local responsiva (<= 500 ms para 1k itens)
**Constraints**: Armazenamento local-only, offline-capable, sanitizacao de HTML
**Scale/Scope**: Uso individual, ~100 feeds, ate 10k artigos no dispositivo

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- I. Escopo Claro e Entregas Independentes: PASS. Historias P1/P2/P3 sao
  independentes e testaveis.
- II. Reprodutibilidade e Automacao: PASS. Quickstart documenta comandos e
  fluxo de build/run.
- III. Testes Guiados por Especificacao: PASS. A especificacao nao exige testes
  explicitos; recomendacao de testes unitarios para dominio e repositorios.
- IV. Observabilidade Basica: PASS. Logging planejado para importacao e
  falhas de parsing.
- V. Mudancas Seguras e Versionamento: PASS. Semver adotado para releases.
- VI. Clean Architecture e SOLID obrigatorios: PASS. Estrutura por camadas e
  dependencias direcionadas ao dominio.

## Project Structure

### Documentation (this feature)

```text
specs/001-leitor-rss/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)
<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., apps/admin, packages/something). The delivered plan must
  not include Option labels.
-->

```text
src/
├── RssReader.Domain/
│   ├── Entities/
│   └── ValueObjects/
├── RssReader.Application/
│   ├── UseCases/
│   ├── Ports/
│   └── Services/
├── RssReader.Infrastructure/
│   ├── Persistence/
│   ├── Rss/
│   └── Sanitization/
└── RssReader.Presentation/
  ├── Views/
  └── ViewModels/

tests/
├── RssReader.UnitTests/
└── RssReader.IntegrationTests/
```

**Structure Decision**: Multi-projeto em Clean Architecture para isolar
dominio e infraestrutura, com aplicacao MAUI na camada de apresentacao.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| [e.g., 4th project] | [current need] | [why 3 projects insufficient] |
| [e.g., Repository pattern] | [specific problem] | [why direct DB access insufficient] |
