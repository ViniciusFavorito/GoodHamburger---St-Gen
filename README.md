# Good Hamburger

Sistema de registro de pedidos da lanchonete **Good Hamburger**, composto por uma REST API em ASP.NET Core (.NET 9), frontend em Blazor Server e testes automatizados com MSTest.

---

## Pré-requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9)
- SQL Server local (ou outra instância acessível)
- Visual Studio 2022 17.x ou superior
- `dotnet-ef` global tool

```bash
dotnet tool install --global dotnet-ef --version 9.0.4
```

---

## Estrutura da solução

```
GoodHamburger.slnx
├── GoodHamburger.API/       # REST API (ASP.NET Core)
│   ├── Controllers/         # Endpoints HTTP
│   ├── Data/                # DbContext (EF Core)
│   ├── DTOs/                # Contratos de entrada e saída
│   ├── Migrations/          # Histórico de migrations do EF Core
│   ├── Models/              # Entidades do domínio
│   └── Services/            # Regras de negócio
├── GoodHamburger.Web/       # Frontend (Blazor Server)
│   ├── Components/Pages/    # Páginas: Cardápio e Pedidos
│   ├── Models/              # DTOs de consumo da API
│   └── Services/            # Cliente HTTP para a API
└── GoodHamburger.Tests/     # Testes automatizados (MSTest)
    └── OrderServiceTests.cs # 12 testes cobrindo descontos, validações e CRUD
```

---

## Como executar

### 1. Banco de dados

Confirme que a connection string em `GoodHamburger.API/appsettings.json` aponta para sua instância:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=GoodBurger;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### 2. Aplicar migrations

```bash
cd GoodHamburger.API
dotnet ef database update
```

Isso cria as tabelas e já popula o cardápio via seed automático.

### 3. Rodar os dois projetos juntos (Visual Studio)

1. Clique com botão direito na **Solution**
2. **Set Startup Projects** → **Multiple startup projects**
3. Defina ambos como **Start**:

| Projeto | URL |
|---------|-----|
| `GoodHamburger.API` | https://localhost:7001/swagger |
| `GoodHamburger.Web` | https://localhost:7002 |

4. Pressione **F5**

### 4. Rodar via terminal (alternativa)

```bash
# Terminal 1 — API
cd GoodHamburger.API
dotnet run

# Terminal 2 — Blazor
cd GoodHamburger.Web
dotnet run
```

---

## Testes automatizados

O projeto `GoodHamburger.Tests` usa **MSTest** com **EF Core InMemory** — nenhum banco de dados real é necessário para rodar os testes.

### Rodar pelo terminal

```bash
cd GoodHamburger.Tests
dotnet test
```

### Rodar pelo Visual Studio

Abra o **Test Explorer** (`Ctrl+E, T`) e clique em **Run All**.

### Cobertura dos testes (12 testes)

| Categoria | Casos testados |
|-----------|---------------|
| **Descontos** | 20% (sanduíche + batata + refri), 15% (sanduíche + refri), 10% (sanduíche + batata), sem desconto (só sanduíche), sem desconto (só acompanhamentos) |
| **Validações** | 2 sanduíches, 2 batatas, 2 refrigerantes, item inexistente, pedido vazio |
| **CRUD** | Buscar por ID após criar, deletar e não encontrar, atualizar recalcula desconto |

---

## Endpoints da API

### Cardápio

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/menu` | Lista todos os itens do cardápio |

### Pedidos

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/orders` | Lista todos os pedidos |
| GET | `/api/orders/{id}` | Busca pedido por ID |
| POST | `/api/orders` | Cria um novo pedido |
| PUT | `/api/orders/{id}` | Atualiza um pedido existente |
| DELETE | `/api/orders/{id}` | Remove um pedido |

**Exemplo de criação de pedido:**

```json
POST /api/orders
{
  "itemIds": [1, 4, 5]
}
```

**Resposta:**

```json
{
  "id": "...",
  "items": [
    { "id": 1, "name": "X Burger", "price": 5.00, "type": "Sandwich" },
    { "id": 4, "name": "Batata frita", "price": 2.00, "type": "Fries" },
    { "id": 5, "name": "Refrigerante", "price": 2.50, "type": "Soda" }
  ],
  "subtotal": 9.50,
  "discountPercent": 20.0,
  "discountAmount": 1.90,
  "total": 7.60,
  "createdAt": "...",
  "updatedAt": "..."
}
```

---

## Regras de negócio

### Cardápio

| Item | Tipo | Preço |
|------|------|-------|
| X Burger | Sanduíche | R$ 5,00 |
| X Egg | Sanduíche | R$ 4,50 |
| X Bacon | Sanduíche | R$ 7,00 |
| Batata frita | Acompanhamento | R$ 2,00 |
| Refrigerante | Bebida | R$ 2,50 |

### Descontos

| Combinação | Desconto |
|------------|----------|
| Sanduíche + Batata + Refrigerante | 20% |
| Sanduíche + Refrigerante | 15% |
| Sanduíche + Batata | 10% |
| Qualquer outra combinação | Sem desconto |

### Validações

- Cada pedido aceita **no máximo um item de cada tipo** (1 sanduíche, 1 batata, 1 refrigerante)
- Itens duplicados retornam `400 Bad Request` com mensagem descritiva
- IDs de itens inexistentes retornam `400 Bad Request`
- Pedido não encontrado retorna `404 Not Found`

---

## Como criar e rodar novas migrations

Sempre que um modelo for alterado:

```bash
# 1. Criar a migration
cd GoodHamburger.API
dotnet ef migrations add NomeDaMigration --output-dir Migrations

# 2. Aplicar no banco
dotnet ef database update

# 3. Desfazer (se ainda não foi aplicada ao banco)
dotnet ef migrations remove
```

---

## Decisões de arquitetura

### API

- **Seed via `HasData`**: O cardápio é fixo por regra de negócio, portanto os itens são semeados diretamente na migration inicial em vez de serem gerenciados via CRUD.
- **Scoped service**: O `OrderService` é registrado como `Scoped` para alinhar com o ciclo de vida do `DbContext` no ASP.NET Core.
- **Enums como string no JSON**: Configurado `JsonStringEnumConverter` globalmente para que o campo `Type` trafegue como `"Sandwich"`, `"Fries"`, `"Soda"` em vez de `0`, `1`, `2` — facilita o consumo por qualquer cliente.
- **CORS por origem fixa**: Permite apenas as origens do Blazor (`localhost:7002` e `localhost:5002`) em vez de liberar tudo com `AllowAnyOrigin`.

### Blazor

- **Blazor Server (InteractiveServer)**: Escolhido por simplicidade — as chamadas HTTP acontecem no servidor, eliminando a necessidade de CORS no navegador.
- **`ApiService` via `HttpClient` tipado**: Registrado com `AddHttpClient<ApiService>`, permitindo que a URL base venha do `appsettings.json` sem hardcode no código.
- **Validação no cliente**: O formulário impede seleção de dois itens do mesmo tipo antes de chamar a API, dando feedback imediato ao usuário.

### Testes

- **EF Core InMemory**: Cada teste cria um banco isolado via `Guid.NewGuid()` como nome do banco, garantindo que os testes sejam independentes entre si e não precisem de SQL Server.
- **`db.Database.EnsureCreated()`**: Garante que o seed do cardápio seja aplicado no banco em memória antes de cada teste, sem precisar de migrations.

---

## O que ficou de fora

Por se tratar de um projeto de demonstração técnica, os itens abaixo foram conscientemente deixados de fora:

| Item | Motivo |
|------|--------|
| Autenticação / Autorização | Fora do escopo do desafio |
| Paginação na listagem de pedidos | Volume baixo no contexto de demo |
| Atualização parcial (`PATCH`) | `PUT` cobre o caso de uso descrito |
| Logs estruturados (Serilog etc.) | Logging padrão do ASP.NET Core suficiente para dev |
| Docker / containerização | Ambiente local com SQL Server já disponível |
| CI/CD pipeline | Fora do escopo |
| Tratamento global de exceções (`ProblemDetails`) | Respostas de erro simples atendem o requisito |
| Variáveis de ambiente para connection string | Configuração direta no `appsettings.json` por simplicidade |
