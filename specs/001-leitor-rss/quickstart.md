# Quickstart: Leitor de RSS Local

## Prerequisitos

- .NET 10 SDK
- .NET MAUI workload

## Setup

```bash
# instalar workload MAUI

dotnet workload install maui
```

## Build e Run (apos implementacao)

```bash
# restaurar dependencias
dotnet restore src/RssReader.slnx

# build da solucao

dotnet build

# executar (ajuste target conforme plataforma)

dotnet build src/RssReader.Presentation -t:Run -f net10.0-windows
```

## Validacao rapida

1. Iniciar o app e adicionar um feed via URL.
2. Verificar ordenacao por data (mais recente primeiro).
3. Filtrar por feed usando o seletor no topo da lista.
4. Marcar um artigo como lido usando o botao "Toggle read".
5. Reiniciar o app e confirmar que o status de leitura foi preservado.

## Notas de validacao (2026-05-09)

- `dotnet restore src/RssReader.slnx` falhou por falta do pacote Ganss.Xss nas fontes locais. Certifique-se de ter acesso ao nuget.org ou configure uma fonte interna que contenha o pacote.
