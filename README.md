# Clean Architecture Project - .NET 9.0

Web API desenvolvida seguindo os princípios da Clean Architecture e SOLID.

## 🚀 Tecnologias
- **.NET 9.0**
- **Entity Framework Core** (SQLite)
- **AutoMapper**
- **Swagger UI**
- **Injeção de Dependência**

## 🏗 Estrutura
- **Domain:** Entidades e Interfaces (Core).
- **Application:** DTOs, Services e Mappings.
- **Infra.Data:** Contexto do Banco (EF Core) e Repositórios.
- **Infra.IoC:** Configuração de Injeção de Dependência.
- **API:** Controllers e Endpoints.

## ▶️ Como rodar
1. Clone o repositório.
2. Na pasta `CleanArch.API`, execute:
   ```bash
   dotnet ef database update
   dotnet run
3. Acesse http://localhost:5xxx/swagger