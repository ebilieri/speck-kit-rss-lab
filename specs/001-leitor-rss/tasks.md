---

description: "Lista de tarefas para implementacao da feature"

---

# Tasks: Leitor de RSS Local

**Input**: Documentos de design em `/specs/001-leitor-rss/`
**Prerequisites**: plan.md (obrigatorio), spec.md (obrigatorio), research.md, data-model.md, contracts/

**Tests**: Nao solicitados na especificacao. Nenhuma tarefa de teste incluida.

**Organization**: Tarefas agrupadas por historia de usuario para permitir implementacao e validacao independente.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Pode rodar em paralelo (arquivos diferentes, sem dependencias)
- **[Story]**: Historia de usuario (ex.: US1, US2, US3)
- Incluir caminhos de arquivos nas descricoes

## Path Conventions

- **Projeto unico**: `src/`, `tests/` na raiz do repositorio
- Caminhos seguem o layout de Clean Architecture do plan.md

---

## Phase 1: Setup (Infraestrutura compartilhada)

**Purpose**: Inicializacao do projeto e estrutura basica

- [X] T001 Criar solucao e projetos em src/RssReader.sln, src/RssReader.Domain/RssReader.Domain.csproj, src/RssReader.Application/RssReader.Application.csproj, src/RssReader.Infrastructure/RssReader.Infrastructure.csproj, src/RssReader.Presentation/RssReader.Presentation.csproj, tests/RssReader.UnitTests/RssReader.UnitTests.csproj, tests/RssReader.IntegrationTests/RssReader.IntegrationTests.csproj
- [X] T002 Adicionar referencias entre projetos em src/RssReader.sln, src/RssReader.Application/RssReader.Application.csproj, src/RssReader.Infrastructure/RssReader.Infrastructure.csproj, src/RssReader.Presentation/RssReader.Presentation.csproj, tests/RssReader.UnitTests/RssReader.UnitTests.csproj
- [X] T003 [P] Adicionar pacotes EF Core Sqlite e Ganss.Xss em src/RssReader.Infrastructure/RssReader.Infrastructure.csproj e dependencias MAUI em src/RssReader.Presentation/RssReader.Presentation.csproj
- [X] T004 Configurar shell do MAUI e bootstrap de DI em src/RssReader.Presentation/MauiProgram.cs, src/RssReader.Presentation/App.xaml, src/RssReader.Presentation/AppShell.xaml

---

## Phase 2: Foundational (Prerequisitos bloqueantes)

**Purpose**: Dominio e contratos base requeridos por todas as historias

**Checkpoint**: Fundacao pronta - historias de usuario podem comecar

- [X] T005 Definir entidade Feed em src/RssReader.Domain/Entities/Feed.cs
- [X] T006 Definir entidade Article em src/RssReader.Domain/Entities/Article.cs
- [X] T007 [P] Adicionar value object de URL e regras de validacao em src/RssReader.Domain/ValueObjects/FeedUrl.cs
- [X] T008 Adicionar ports de repositorio e servicos em src/RssReader.Application/Ports/IFeedRepository.cs, src/RssReader.Application/Ports/IArticleRepository.cs, src/RssReader.Application/Ports/IRssFetcher.cs, src/RssReader.Application/Ports/IHtmlSanitizer.cs, src/RssReader.Application/Ports/IClock.cs
- [X] T009 Adicionar tipos compartilhados de erro/resultado em src/RssReader.Application/Services/Result.cs e src/RssReader.Application/Services/AppErrors.cs

---

## Phase 3: User Story 1 - Assinar feed e ver artigos recentes (Prioridade: P1)

**Goal**: Assinar feed por URL, buscar itens e exibir artigos em ordem de data com lista agregada e filtro por feed

**Independent Test**: Adicionar URL valida, confirmar lista agregada ordenada e aplicar filtro por feed

### Implementation for User Story 1

- [X] T010 [P] [US1] Implementar fetcher de RSS usando Syndication em src/RssReader.Infrastructure/Rss/SyndicationRssFetcher.cs
- [X] T011 [P] [US1] Implementar adaptador de sanitizacao HTML em src/RssReader.Infrastructure/Sanitization/HtmlSanitizerAdapter.cs
- [X] T012 [P] [US1] Implementar repositorio de feeds em memoria em src/RssReader.Infrastructure/Persistence/InMemoryFeedRepository.cs
- [X] T013 [P] [US1] Implementar repositorio de artigos em memoria em src/RssReader.Infrastructure/Persistence/InMemoryArticleRepository.cs
- [X] T014 [US1] Implementar caso de uso de assinatura com validacao de URL e duplicidade em src/RssReader.Application/UseCases/SubscribeFeedUseCase.cs
- [X] T015 [US1] Implementar caso de uso de listagem com ordenacao e fallback de data em src/RssReader.Application/UseCases/ListArticlesUseCase.cs
- [X] T016 [US1] Adicionar suporte a filtro por feed no caso de uso de listagem em src/RssReader.Application/UseCases/ListArticlesUseCase.cs
- [X] T017 [US1] Registrar DI ligando ports a implementacoes em src/RssReader.Presentation/MauiProgram.cs
- [X] T018 [US1] Construir UI de assinatura de feed em src/RssReader.Presentation/ViewModels/FeedSubscriptionViewModel.cs e src/RssReader.Presentation/Views/FeedSubscriptionPage.xaml
- [X] T019 [US1] Construir UI da lista de artigos com filtro por feed em src/RssReader.Presentation/ViewModels/ArticleListViewModel.cs e src/RssReader.Presentation/Views/ArticleListPage.xaml
- [X] T020 [US1] Adicionar logs e mensagens de erro para falhas de assinatura e fetch em src/RssReader.Presentation/ViewModels/FeedSubscriptionViewModel.cs e src/RssReader.Infrastructure/Rss/SyndicationRssFetcher.cs

**Checkpoint**: Historia de usuario 1 funcional e testavel

---

## Phase 4: User Story 2 - Marcar artigos como lidos/nao lidos (Prioridade: P2)

**Goal**: Alternar status de leitura na lista de artigos

**Independent Test**: Marcar artigo como lido e confirmar atualizacao na UI

### Implementation for User Story 2

- [X] T021 [US2] Implementar caso de uso de toggle de leitura em src/RssReader.Application/UseCases/ToggleArticleReadUseCase.cs
- [X] T022 [US2] Atualizar contrato e implementacao em memoria do repositorio em src/RssReader.Application/Ports/IArticleRepository.cs e src/RssReader.Infrastructure/Persistence/InMemoryArticleRepository.cs
- [X] T023 [US2] Atualizar UI para exibir e alternar status em src/RssReader.Presentation/ViewModels/ArticleListViewModel.cs e src/RssReader.Presentation/Views/ArticleListPage.xaml
- [X] T024 [US2] Adicionar logs para alternancia de leitura em src/RssReader.Presentation/ViewModels/ArticleListViewModel.cs e src/RssReader.Application/UseCases/ToggleArticleReadUseCase.cs

**Checkpoint**: Historias 1 e 2 funcionais

---

## Phase 5: User Story 3 - Persistencia local das assinaturas e status (Prioridade: P3)

**Goal**: Persistir feeds, artigos e status localmente com SQLite

**Independent Test**: Reiniciar app e confirmar persistencia de feeds e status

### Implementation for User Story 3

- [X] T025 [P] [US3] Adicionar DbContext e configuracoes de entidade em src/RssReader.Infrastructure/Persistence/RssReaderDbContext.cs e src/RssReader.Infrastructure/Persistence/EntityConfigurations/FeedConfiguration.cs
- [X] T026 [P] [US3] Adicionar configuracao de Article em src/RssReader.Infrastructure/Persistence/EntityConfigurations/ArticleConfiguration.cs
- [X] T027 [P] [US3] Implementar helper de inicializacao do SQLite em src/RssReader.Infrastructure/Persistence/DatabaseInitializer.cs
- [X] T028 [US3] Implementar repositorios EF Core em src/RssReader.Infrastructure/Persistence/EfFeedRepository.cs e src/RssReader.Infrastructure/Persistence/EfArticleRepository.cs
- [X] T029 [US3] Trocar DI para repositorios EF Core e configurar conexao SQLite em src/RssReader.Presentation/MauiProgram.cs
- [X] T030 [US3] Carregar feeds e artigos persistidos no startup em src/RssReader.Presentation/App.xaml.cs
- [X] T031 [US3] Garantir persistencia do status de leitura integrando o caso de uso em src/RssReader.Application/UseCases/ToggleArticleReadUseCase.cs
- [X] T032 [US3] Adicionar logs para inicializacao e persistencia em src/RssReader.Infrastructure/Persistence/DatabaseInitializer.cs e src/RssReader.Presentation/App.xaml.cs

**Checkpoint**: Todas as historias funcionais com persistencia local

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Melhorias que afetam multiplas historias

- [X] T033 [P] Atualizar passos de validacao no quickstart em specs/001-leitor-rss/quickstart.md
- [X] T034 Executar comandos do quickstart e registrar ajustes em specs/001-leitor-rss/quickstart.md

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: Sem dependencias - pode iniciar imediatamente
- **Foundational (Phase 2)**: Depende do Setup - BLOQUEIA historias
- **User Stories (Phase 3+)**: Dependem do Foundational
- **Polish (Phase 6)**: Depende das historias desejadas completas

### User Story Dependencies

- **User Story 1 (P1)**: Pode iniciar apos Foundational - sem dependencias
- **User Story 2 (P2)**: Pode iniciar apos Foundational - integra com US1
- **User Story 3 (P3)**: Pode iniciar apos Foundational - substitui persistencia em memoria

### Within Each User Story

- Modelos e contratos antes de casos de uso
- Casos de uso antes da UI
- UI antes do polish

---

## Parallel Opportunities

- Phase 1: T003 pode rodar em paralelo com T001/T002
- Phase 2: T007 pode rodar em paralelo com T005/T006
- US1: T010-T013 podem rodar em paralelo
- US3: T025-T027 podem rodar em paralelo

---

## Parallel Example: User Story 1

```bash
# Terminal A
# Implementar fetcher de RSS

# Terminal B
# Implementar adaptador de sanitizacao HTML

# Terminal C
# Implementar repositorios em memoria
```

---

## Implementation Strategy

- Entregar MVP completando Phases 1-3 (US1)
- Adicionar status de leitura na Phase 4 (US2)
- Adicionar persistencia local na Phase 5 (US3)
- Finalizar com polish na Phase 6
