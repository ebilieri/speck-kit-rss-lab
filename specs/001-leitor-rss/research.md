# Research: Leitor de RSS Local

## Decision 1: Plataforma e UI

- **Decision**: Usar .NET MAUI para UI cross-platform (Windows + Android).
- **Rationale**: Requisito de aplicativo no dispositivo e desejo de cobertura
  multiplataforma com .NET 10 em um unico codebase.
- **Alternatives considered**: WPF/WinUI (Windows-only), console app (sem UI).

## Decision 2: Persistencia local

- **Decision**: SQLite com Entity Framework Core (Microsoft.EntityFrameworkCore.Sqlite).
- **Rationale**: SQLite atende a persistencia local e EF Core simplifica mapeamento
  e consultas, mantendo o dominio isolado via repositorios.
- **Alternatives considered**: SQLite com ADO.NET direto (mais verboso), LiteDB
  (nao exigido e menos padrao).

## Decision 3: Parsing de RSS/Atom

- **Decision**: System.ServiceModel.Syndication com XmlReader seguro.
- **Rationale**: Biblioteca do framework, suporta RSS/Atom e reduz dependencia
  externa.
- **Alternatives considered**: CodeHollow.FeedReader (dependencia adicional).

## Decision 4: Sanitizacao de HTML

- **Decision**: Ganss.Xss (HtmlSanitizer).
- **Rationale**: Biblioteca conhecida, simples de configurar para remover tags
  perigosas e atributos maliciosos.
- **Alternatives considered**: AngleSharp com sanitizer customizado (mais complexo).

## Decision 5: Testes

- **Decision**: xUnit para testes de dominio e repositorios.
- **Rationale**: Padrao no ecossistema .NET, boa integracao com tooling.
- **Alternatives considered**: NUnit, MSTest.
