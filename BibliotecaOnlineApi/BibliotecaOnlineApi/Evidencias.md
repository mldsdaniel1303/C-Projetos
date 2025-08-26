# Evidências – Biblioteca Online (API .NET 8)

**Tema**: Biblioteca Online – gerenciamento de publicações (Livros, Revistas, Jornais).  
**Tecnologia**: ASP.NET Core Web API (.NET 8) com Controllers, Services e Models.

## Conceitos de POO aplicados
- **Abstração**: `Publicacao` é uma **classe abstrata** que define membros comuns (Id, Titulo, Autor, Ano) e obriga as subclasses a implementarem `CalcularTaxaEmprestimo()`.
- **Herança**: `Livro`, `Revista` e `Jornal` **herdam** de `Publicacao`.
- **Polimorfismo**: cada tipo implementa `CalcularTaxaEmprestimo()` de forma diferente; o controlador/serviço usa o tipo base `Publicacao` e o **método correto é resolvido em tempo de execução**.
- **Interface**: `IEmprestavel` define o contrato `CalcularTaxaEmprestimo()` e é implementada por `Publicacao`.

## Camadas
- **Models**: `Publicacao` (abstrata), `Livro`, `Revista`, `Jornal`.
- **Services**: `IPublicacaoService` + `PublicacaoService` (CRUD **em memória** com dados de *seed*).
- **Controllers**: `PublicacoesController` expõe endpoints REST.
- **DTOs**: `PublicacaoCreateDto` (entrada) e `PublicacaoReadDto` (saída).

## Como executar
1. Instale o SDK do **.NET 8**.
2. Na pasta do projeto, rode:
   ```bash
   dotnet restore
   dotnet run
   ```
3. A API abre em `http://localhost:5166` (HTTP) e `https://localhost:7166` (HTTPS).  
   A **Swagger UI** fica em `/swagger`.

## Testes rápidos (arquivo `requests.http`)
Use o VS Code com a extensão **REST Client** e execute as requisições de exemplo (GET, POST, PUT, DELETE).

## Estrutura
```
BibliotecaOnlineApi/
├─ Controllers/
│  └─ PublicacoesController.cs
├─ Dtos/
│  └─ PublicacaoDtos.cs
├─ Models/
│  └─ Publicacao.cs
├─ Services/
│  └─ PublicacaoService.cs
├─ Properties/
│  └─ launchSettings.json
├─ Program.cs
├─ BibliotecaOnlineApi.csproj
├─ requests.http
└─ Evidencias.md
```

Gerado em 2025-08-26 18:28:13.
