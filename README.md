# MiniCommerce

[![CI](https://github.com/BotterPedro/MiniCommerce/actions/workflows/ci.yml/badge.svg)](https://github.com/BotterPedro/MiniCommerce/actions/workflows/ci.yml)

> **API pública:** [https://minicommerce-huqk.onrender.com/swagger](https://minicommerce-huqk.onrender.com/swagger)
>
> Para testar uma compra, faça login com `pedro@minicommerce.com` / `cliente123`, clique em **Authorize** (cadeado no topo) e cole o `token` da resposta.
> A primeira requisição pode demorar ~30 segundos (o plano gratuito do Render "dorme" após 15 minutos sem uso).

API REST de e-commerce construída com **.NET 10**, **ASP.NET Core**, **Entity Framework Core** e **PostgreSQL**. Cobre o fluxo completo de uma loja: vitrine de produtos, carrinho, cupons de desconto e pedidos com controle de estoque, com dois perfis de acesso (cliente e administrador).

Projeto de portfólio com foco em **regras de negócio no domínio**, **arquitetura em camadas** e **testes automatizados**.

---

## Funcionalidades

**Cliente**
- Cadastro e login com **JWT** (senhas com hash **BCrypt**)
- Vitrine pública com **filtro por categoria, busca por nome e paginação**
- Carrinho: adicionar, alterar quantidade, remover e limpar, sempre validando o estoque disponível
- Validação de cupom antes de fechar a compra
- **Checkout**: transforma o carrinho em pedido, aplica o cupom, baixa o estoque e esvazia o carrinho
- Consulta e cancelamento dos próprios pedidos (o estoque é devolvido)

**Administrador**
- CRUD de categorias e produtos, ajuste de estoque
- Criação, ativação e desativação de cupons
- Gestão de pedidos: **Pendente → Pago → Enviado → Entregue**
- Gestão de usuários e perfis de acesso

---

## Regras de negócio

As regras ficam nas próprias entidades de domínio, e não espalhadas pelos controllers:

| Entidade | Regras |
|---|---|
| `Produto` | Preço e estoque nunca negativos; não vende acima do estoque |
| `Carrinho` | Um carrinho por usuário; produto repetido soma a quantidade; quantidade zero remove o item |
| `Cupom` | Percentual (1–100%) ou valor fixo; validade, limite de usos e valor mínimo do pedido; desconto nunca maior que o subtotal |
| `Pedido` | Guarda nome e preço do produto no momento da compra; transições de status só na ordem permitida; pedido entregue não pode ser cancelado |

Erros de regra de negócio (estoque insuficiente, cupom esgotado, transição de status inválida) retornam **409 Conflict** com `ProblemDetails`; dados inválidos retornam **400** e recursos inexistentes **404**.

---

## Tecnologias

| Categoria | Tecnologia |
|---|---|
| Linguagem / plataforma | C# · .NET 10 |
| Web | ASP.NET Core Web API · Swagger |
| Banco de dados | PostgreSQL 16 · Entity Framework Core 10 (migrations) |
| Autenticação | JWT · BCrypt · autorização por perfil (`Admin` / `Cliente`) |
| Logs | Serilog (console e arquivo) |
| Testes | xUnit v3 · EF Core InMemory · WebApplicationFactory |
| Infra | Docker · Docker Compose · GitHub Actions (CI) · Render (API) · Neon (PostgreSQL) |
| Pacotes | Central Package Management (`Directory.Packages.props`) |

---

## Arquitetura

```
MiniCommerce/
├── src/
│   ├── MiniCommerce.Domain/          → Entidades e regras de negócio
│   ├── MiniCommerce.Application/     → DTOs e interfaces dos serviços
│   ├── MiniCommerce.Infrastructure/  → EF Core, serviços, migrations, seed
│   └── MiniCommerce.Api/             → Controllers, autenticação, tratamento de erros
└── tests/
    ├── MiniCommerce.UnitTests/        → Domínio e serviços
    └── MiniCommerce.IntegrationTests/ → Endpoints HTTP de ponta a ponta
```

O checkout grava pedido, baixa de estoque, uso do cupom e limpeza do carrinho em **um único `SaveChanges`**, então no PostgreSQL a operação é atômica.

---

## Como rodar

### Com Docker (API + banco)

```bash
docker compose up -d --build
```

Swagger em **http://localhost:8080/swagger**.

### Localmente (só o banco no Docker)

Pré-requisitos: [.NET 10 SDK](https://dotnet.microsoft.com/download) e Docker.

```bash
docker compose up -d postgres
dotnet run --project src/MiniCommerce.Api
```

Swagger em **http://localhost:5062/swagger**. As migrations e os dados de exemplo são aplicados automaticamente na primeira execução.

### Usuários e cupons de exemplo

| Perfil | E-mail | Senha |
|---|---|---|
| Admin | `admin@minicommerce.com` | `admin123` (só no ambiente local; na API pública a senha foi trocada) |
| Cliente | `pedro@minicommerce.com` | `cliente123` |

Cupons: `BEMVINDO10` (10% em pedidos a partir de R$ 100) e `BLACK50` (R$ 50 em pedidos a partir de R$ 300).

> As credenciais acima e a chave JWT do `appsettings.Development.json` existem só para desenvolvimento. Em produção, configure `ConnectionStrings__Default` e `Jwt__Secret` por variáveis de ambiente.

---

## Testes

```bash
dotnet test
```

**124 testes** (77 unitários e 47 de integração), executados a cada push pelo GitHub Actions.

---

## Endpoints principais

| Método | Rota | Acesso |
|---|---|---|
| POST | `/api/auth/registrar` · `/api/auth/login` | Público |
| GET | `/api/produtos?categoriaId=&busca=&pagina=&tamanhoPagina=` | Público |
| GET | `/api/categorias` | Público |
| GET · POST · PUT · DELETE | `/api/carrinho` · `/api/carrinho/itens/{produtoId}` | Cliente |
| GET | `/api/cupons/{codigo}/validar?subtotal=` | Autenticado |
| POST | `/api/pedidos` (checkout) | Cliente |
| GET | `/api/pedidos/meus` · `/api/pedidos/{id}` | Cliente |
| POST | `/api/pedidos/{id}/cancelar` | Cliente / Admin |
| POST | `/api/pedidos/{id}/pagar` · `/enviar` · `/entregar` | Admin |
| POST · PUT · PATCH · DELETE | `/api/produtos` · `/api/categorias` · `/api/cupons` | Admin |

A documentação completa está no Swagger.

---

## Próximos passos

- Controle de concorrência no estoque (token de versão) para compras simultâneas
- Front-end em Blazor WebAssembly

---

## Autor

**Pedro Botter**

- GitHub: [@BotterPedro](https://github.com/BotterPedro)
- LinkedIn: [pedro-botter](https://www.linkedin.com/in/pedro-botter-22b936437/)
