# Data Model: Leitor de RSS Local

## Entities

### Feed

- **Fields**:
  - `Id` (GUID)
  - `Url` (string, unica)
  - `Title` (string, opcional)
  - `LastFetchedAt` (datetime, opcional)
- **Validation**:
  - `Url` MUST ser uma URL valida.
  - `Url` MUST ser unica (sem duplicatas).
- **Relationships**:
  - 1 Feed -> N Artigos

### Artigo

- **Fields**:
  - `Id` (GUID)
  - `FeedId` (GUID, FK)
  - `Title` (string)
  - `Link` (string)
  - `PublishedAt` (datetime, opcional)
  - `SummaryHtml` (string, opcional)
  - `IsRead` (bool)
- **Validation**:
  - `Title` MUST existir.
  - `Link` SHOULD ser URL valida.
- **Relationships**:
  - N Artigos -> 1 Feed

## State Transitions

### Leitura de Artigo

- **Unread -> Read**: ao marcar como lido.
- **Read -> Unread**: ao desmarcar como lido.

## Derived Rules

- A lista de artigos MUST ser ordenada por `PublishedAt` desc, com fallback
  para data de importacao quando `PublishedAt` estiver ausente.
- `SummaryHtml` MUST ser sanitizado antes de renderizacao na UI.
