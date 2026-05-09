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

dotnet restore

# build da solucao

dotnet build

# executar (ajuste target conforme plataforma)

dotnet build src/RssReader.Presentation -t:Run -f net10.0-windows
```

## Validacao rapida

1. Iniciar o app e adicionar um feed via URL.
2. Verificar ordenacao por data (mais recente primeiro).
3. Marcar um artigo como lido e reiniciar o app.
4. Confirmar que o status de leitura foi preservado.
