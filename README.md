# Quartz Scheduler API – Backend (C# .NET 8)

## Visão Geral
Agendador de jobs via HTTP usando Quartz.NET.

## Funcionalidades
- Endpoint para agendar execução futura
- Logs no console
- Múltiplos jobs paralelos

## Tecnologias Utilizadas
- ASP.NET Core
- Quartz.NET

## Pré-requisitos
- .NET SDK 8.0+

## Como Executar
Clone o repositório:
```bash
git clone https://github.com/seu-usuario/quartz-scheduler-api.git
cd quartz-scheduler-api
```

Restaurar e executar:
```bash
dotnet restore
dotnet run
```

Acessar:
```text
POST http://localhost:5217/schedule?msg=ol%C3%A1&delay=10
```

## Estrutura do Projeto
```
Program.cs
*.csproj
```

## Habilidades Demonstradas
Agendamento, jobs, orquestração simples via API.
