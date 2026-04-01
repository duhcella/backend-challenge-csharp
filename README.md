# Backend Challenge - C#

Implementação do desafio backend da Juntos Somos Mais usando ASP.NET Core e armazenamento em memória.

## O que foi implementado

- carga de dados CSV e JSON na inicialização da aplicação
- transformação dos dados conforme as regras do desafio
- armazenamento em memória
- endpoint principal `GET /users`
- compatibilidade adicional com `GET /api/v1/users`
- filtros por `region` e `type`
- paginação com `pageNumber` e `pageSize`
- health check em `/health`
- Docker para execução em `localhost:8080`
- testes unitários e teste de integração do endpoint principal
- pasta `ai-journey` documentando como a IA foi usada durante o desenvolvimento

## Stack

- .NET 8
- ASP.NET Core Web API
- CsvHelper
- xUnit
- FluentAssertions
- Docker

## Como rodar localmente

```bash
dotnet restore
dotnet run --project src/BackendChallenge.Api