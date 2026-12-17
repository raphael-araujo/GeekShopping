# GeekShopping

Aplicação de comércio eletrônico em **ASP.NET Core .NET 10**, organizada como microsserviços.

## Arquitetura

- `GeekShopping.Web`: interface MVC/Razor na porta HTTPS 4430
- `GeekShopping.APIGateway`: API Gateway com Ocelot na porta HTTPS 4480
- `GeekShopping.IdentityServer`: autenticação OpenID Connect na porta HTTPS 4435
- `GeekShopping.ProductAPI`: catálogo de produtos na porta HTTPS 4440
- `GeekShopping.CartAPI`: carrinho e checkout na porta HTTPS 4445
- `GeekShopping.CouponAPI`: cupons na porta HTTPS 4450
- `GeekShopping.OrderAPI`: pedidos na porta HTTPS 4455
- `GeekShopping.PaymentAPI`: processamento de pagamentos na porta HTTPS 7198
- `GeekShopping.Email`: registros de notificações por email na porta HTTPS 4460
- `GeekShopping.MessageBus`: contratos de integração por mensagens
- `GeekShopping.PaymentProcessor`: processamento de pagamento
- Projetos `*.Tests`: testes unitários com xUnit

```text
Web --> API Gateway --> APIs de domínio
IdentityServer --> autenticação dos clientes e APIs
Cart --> RabbitMQ --> Order --> RabbitMQ --> Payment --> RabbitMQ --> Email
Microsserviços --> MySQL
```

## Tecnologias

- ASP.NET Core .NET 10
- MVC/Razor Pages
- Duende IdentityServer
- OpenID Connect e OAuth 2.0
- Ocelot API Gateway
- Entity Framework Core e MySQL
- Pomelo Entity Framework Provider
- RabbitMQ
- Swagger/OpenAPI
- AutoMapper
- xUnit e Coverlet

## Pré-requisitos

- SDK do .NET 10
- Visual Studio 2026 ou VS Code
- MySQL Server
- RabbitMQ Server
- Ferramenta EF Core:

```bash
dotnet tool install --global dotnet-ef
```

## Configuração

### 1. Clonar o repositório

```bash
git clone https://github.com/raphael-araujo/GeekShopping.git
cd GeekShopping
```

### 2. Configurar o MySQL

Cada domínio utiliza um banco separado:

- `geek_shopping_identity_server`
- `geek_shopping_product_api`
- `geek_shopping_cart_api`
- `geek_shopping_coupon_api`
- `geek_shopping_order_api`
- `geek_shopping_email`

Atualize `MySQLConnectionString` nos arquivos `appsettings.json` dos projetos correspondentes:

```json
{
  "ConnectionStrings": {
    "MySQLConnectionString": "server=localhost;database=geek_shopping_product_api;user=root;password=<SUA_SENHA>"
  }
}
```

Não faça commit de credenciais reais. Para configuração local, use o gerenciador de segredos do .NET:

```bash
dotnet user-secrets set "ConnectionStrings:MySQLConnectionString" "server=localhost;database=geek_shopping_product_api;user=root;password=<SUA_SENHA>"
```

### 3. Aplicar as migrações

```bash
dotnet ef database update --project GeekShopping.IdentityServer --startup-project GeekShopping.IdentityServer
dotnet ef database update --project GeekShopping.ProductAPI --startup-project GeekShopping.ProductAPI
dotnet ef database update --project GeekShopping.CartAPI --startup-project GeekShopping.CartAPI
dotnet ef database update --project GeekShopping.CouponAPI --startup-project GeekShopping.CouponAPI
dotnet ef database update --project GeekShopping.OrderAPI --startup-project GeekShopping.OrderAPI
dotnet ef database update --project GeekShopping.Email --startup-project GeekShopping.Email
```

### 4. Iniciar o RabbitMQ

Inicie o RabbitMQ localmente na porta padrão `5672`. O painel administrativo costuma estar disponível em `http://localhost:15672`.

## Executando

### Visual Studio

Abra `GeekShoping.slnx`, selecione os projetos necessários como projetos de inicialização múltipla e execute a solução.

### Linha de comando

Restaure e compile:

```bash
dotnet restore GeekShoping.slnx
dotnet build GeekShoping.slnx
```

Em terminais separados, execute:

```bash
dotnet run --project GeekShopping.IdentityServer
dotnet run --project GeekShopping.ProductAPI
dotnet run --project GeekShopping.CartAPI
dotnet run --project GeekShopping.CouponAPI
dotnet run --project GeekShopping.OrderAPI
dotnet run --project GeekShopping.PaymentAPI
dotnet run --project GeekShopping.Email
dotnet run --project GeekShopping.APIGateway
dotnet run --project GeekShopping.Web
```

Acesse:

- Web: `https://localhost:4430`
- IdentityServer: `https://localhost:4435`
- API Gateway: `https://localhost:4480`

## Testes

```bash
dotnet test GeekShoping.slnx
```

## Estrutura

```text
GeekShopping/
├── GeekShopping.Web/
├── GeekShopping.APIGateway/
├── GeekShopping.IdentityServer/
├── GeekShopping.ProductAPI/
├── GeekShopping.CartAPI/
├── GeekShopping.CouponAPI/
├── GeekShopping.OrderAPI/
├── GeekShopping.PaymentAPI/
├── GeekShopping.Email/
├── GeekShopping.MessageBus/
├── GeekShopping.PaymentProcessor/
└── *.Tests/
```

<!-- ## Desenvolvimento

- Não faça commit de strings de conexão ou credenciais reais.
- Adicione migrações em cada microsserviço com seu próprio contexto EF.
- Atualize `GeekShopping.APIGateway/appsettings.json` ao alterar rotas do Gateway.
- Sincronize portas e URLs entre `launchSettings.json`, `appsettings.json` e `ServiceUrls`. -->