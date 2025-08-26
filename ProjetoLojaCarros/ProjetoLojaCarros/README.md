# ProjetoLojaCarros (.NET 8)

Este pacote contém:
- **ApiCarros**: API REST em ASP.NET Core (.NET 8), simulando uma loja de carros.
- **ClienteConsole**: cliente console que consome a API usando `HttpClient`.
- Arquivo `tests.http` para testar a API via extensão *REST Client* do VS Code.

## Como rodar

1. **API**
   ```bash
   cd ApiCarros
   dotnet restore
   dotnet run
   ```
   A API sobe em **http://localhost:5000**.  
   Acesse o Swagger em: `http://localhost:5000/swagger`.

2. **Cliente Console**
   Em outro terminal:
   ```bash
   cd ClienteConsole
   dotnet restore
   dotnet run
   ```

   Opcionalmente, para apontar para outra URL:
   ```bash
   API_BASE_URL=http://localhost:5000 dotnet run
   ```

## Endpoints
- `GET /api/carros`
- `GET /api/carros/{id}`
- `POST /api/carros`

