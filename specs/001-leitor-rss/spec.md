# Feature Specification: Leitor de RSS Local

**Feature Branch**: `001-leitor-rss`  
**Created**: 2026-05-07  
**Status**: Draft  
**Input**: User description: "Crie um aplicativo leitor de feeds RSS que permita aos usuarios se inscreverem em feeds por URL, visualizar artigos classificados do mais recente para o mais antigo e acompanhar o status de leitura/nao leitura. Os dados devem ser armazenados localmente no dispositivo."

## Clarifications

### Session 2026-05-09

- Q: Como deve ser exibida a lista de artigos? → A: Ambas: padrao agregado com opcao de filtrar por feed.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Assinar feed e ver artigos recentes (Priority: P1)

Como usuario, quero adicionar um feed por URL e ver os artigos ordenados do
mais recente para o mais antigo, com uma lista agregada por padrao e opcao de
filtrar por feed, para acompanhar novidades rapidamente.

**Why this priority**: Sem assinatura e listagem ordenada, o aplicativo nao gera
valor imediato.

**Independent Test**: Pode ser testado adicionando um feed valido, verificando
que a lista agregada exibe os artigos em ordem decrescente de data e aplicando
o filtro por feed.

**Acceptance Scenarios**:

1. **Given** um usuario sem assinaturas, **When** ele informa uma URL valida de
   feed, **Then** o feed e salvo e seus artigos sao exibidos do mais recente
   para o mais antigo.
2. **Given** um feed ja salvo, **When** o usuario abre o aplicativo, **Then** a
  lista de artigos aparece ordenada por data decrescente e agregada por padrao.
3. **Given** multiplos feeds salvos, **When** o usuario aplica filtro por feed,
  **Then** a lista mostra apenas artigos daquele feed em ordem decrescente.

---

### User Story 2 - Marcar artigos como lidos/nao lidos (Priority: P2)

Como usuario, quero marcar artigos como lidos ou nao lidos para acompanhar o
que ja foi consumido.

**Why this priority**: Ajuda a organizacao pessoal e melhora a experiencia
contendo progresso de leitura.

**Independent Test**: Pode ser testado marcando um artigo como lido e verificando
que o status permanece apos fechar e reabrir o aplicativo.

**Acceptance Scenarios**:

1. **Given** uma lista de artigos, **When** o usuario marca um artigo como lido,
   **Then** o status de leitura e atualizado e exibido na lista.
2. **Given** um artigo marcado como lido, **When** o usuario altera para nao lido,
   **Then** o status e atualizado imediatamente.

---

### User Story 3 - Persistencia local das assinaturas e status (Priority: P3)

Como usuario, quero que assinaturas e status de leitura sejam armazenados
localmente para manter meus dados no dispositivo.

**Why this priority**: A persistencia local garante continuidade de uso mesmo
sem conexao e atende ao requisito de dados locais.

**Independent Test**: Pode ser testado fechando e reabrindo o aplicativo e
confirmando que feeds e status permanecem.

**Acceptance Scenarios**:

1. **Given** feeds e artigos com status definidos, **When** o usuario reinicia o
   aplicativo, **Then** os dados locais sao carregados sem perda.

### Edge Cases

- URL invalida: mostrar mensagem com causa e como corrigir, sem salvar.
- Feed indisponivel: mostrar mensagem e manter dados locais existentes.
- Feed sem artigos: exibir estado vazio com orientacao.
- Assinatura duplicada: impedir nova entrada e informar ao usuario.
- Itens com dados faltantes: usar placeholders para titulo/link/data.

## Requirements *(mandatory)*

### Definitions

- **Feed valido**: URL bem formada e conteudo com formato RSS/Atom parseavel.
- **Lista agregada**: unica lista com artigos de todos os feeds assinados.
- **Filtro por feed**: opcao de limitar a lista a um feed especifico.
- **Erro claro**: mensagem visivel com causa e acao sugerida.

### Functional Requirements

- **FR-001**: O sistema MUST permitir que usuarios se inscrevam em feeds por URL.
- **FR-002**: O sistema MUST validar a URL do feed e informar erro claro quando
  invalida.
- **FR-003**: O sistema MUST listar artigos do mais recente para o mais antigo.
- **FR-003a**: O sistema MUST exibir por padrao uma lista agregada de artigos e
  permitir filtrar por feed.
- **FR-004**: O sistema MUST permitir marcar artigos como lidos e nao lidos.
- **FR-005**: O sistema MUST persistir localmente feeds, artigos e status de
  leitura no dispositivo.
- **FR-006**: O sistema MUST carregar dados locais ao iniciar o aplicativo.
- **FR-007**: O sistema MUST evitar assinaturas duplicadas para a mesma URL.
- **FR-008**: O sistema MUST exibir estado vazio quando um feed nao possui artigos.
- **FR-009**: O sistema MUST lidar com feed indisponivel exibindo mensagem e
  mantendo dados locais existentes.
- **FR-010**: O sistema MUST tratar itens com campos ausentes (titulo, link ou
  data) exibindo placeholders quando necessario.
- **FR-011**: O sistema MUST sanitizar HTML de resumo/descricao antes de exibir.
- **FR-012**: O sistema MUST definir desempate na ordenacao por data usando a
  data de importacao quando `PublishedAt` estiver ausente e, em seguida, titulo.
- **FR-013**: O sistema MUST registrar eventos de operacoes principais
  (assinatura, leitura, persistencia) sem dados sensiveis.
- **FR-014**: O sistema MUST garantir que alternancias rapidas de leitura
  resultem no ultimo estado escolhido pelo usuario.

### Key Entities *(include if feature involves data)*

- **Feed**: Representa uma assinatura de feed com URL e informacoes basicas.
- **Artigo**: Representa um item do feed com titulo, data e link.
- **Status de Leitura**: Representa se um artigo esta lido ou nao lido.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Usuarios conseguem adicionar um feed valido em ate 1 minuto.
- **SC-002**: A lista de artigos aparece ordenada corretamente em 100% das
  verificacoes manuais, incluindo filtro por feed.
- **SC-003**: Em 90% dos testes de usabilidade, usuarios marcam um artigo como
  lido sem ajuda.
- **SC-004**: O status de leitura permanece apos reiniciar o aplicativo em 100%
  dos testes.
- **SC-005**: A lista agregada com 1k itens carrega em ate 1s no dispositivo
  alvo.

## Non-Functional Requirements

- **NFR-001**: O app SHOULD manter tempo de carregamento da lista agregada de
  1k itens em ate 1s no dispositivo alvo.
- **NFR-002**: O app SHOULD oferecer acessibilidade basica (foco visivel,
  contraste suficiente e labels para controles principais).
- **NFR-003**: Os dados permanecem locais; nao ha sincronizacao externa e nao
  ha telemetria com dados pessoais.

## Assumptions

- O aplicativo e de uso individual no dispositivo (sem contas ou multiusuario).
- Os feeds seguem formatos comuns de mercado e estao acessiveis pela URL.
- O escopo inicial nao inclui sincronizacao entre dispositivos.
- A ordenacao usa a data informada pelo feed e o relogio do dispositivo.
- O uso offline permite consultar dados persistidos localmente, sem novas
  atualizacoes de feeds.
