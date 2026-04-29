# OrderFlow - Plataforma de Processamento de Pedidos em Tempo Real

OrderFlow é um sistema distribuído de processamento de pedidos construído com .NET 8, seguindo os princípios de Clean Architecture, DDD (Domain-Driven Design) e Arquitetura Orientada a Eventos (EDA).

O objetivo do projeto é demonstrar o domínio de tecnologias modernas para construção de sistemas escaláveis, resilientes e de alta performance.

## Demonstração

![Swagger API](docs/images/swagger-sucesso.png)

### Fluxo de Eventos e Processamento
O sistema utiliza mensageria assíncrona para garantir o desacoplamento e a escalabilidade.

![Serviços e Containers](docs/images/servicos.png)

### Resiliência e Concorrência
Demonstração do controle de concorrência otimista para evitar inconsistências no estoque.

![Teste de Concorrência](docs/images/concorrencia.png)

### Cache Aside com Redis
Uso de Redis para acelerar a leitura de pedidos e reduzir a carga no banco de dados.

![Cache Redis](docs/images/redis.png)

## Arquitetura e Padrões

- Clean Architecture: Separação clara entre Domínio, Aplicação, Infraestrutura e API.
- Domain-Driven Design (DDD): Uso de Aggregate Roots, Entidades ricas e Objetos de Valor.
- CQRS com MediatR: Separação de responsabilidades entre leitura e escrita.
- Arquitetura Orientada a Eventos: Comunicação assíncrona entre serviços utilizando MassTransit e RabbitMQ.
- Concorrência Otimista: Controle de estoque resiliente utilizando xmin (PostgreSQL).
- Idempotência: Implementação do Inbox Pattern para garantir que eventos duplicados não causem inconsistências.

## Tecnologias

- .NET 8 (ASP.NET Core & Worker Services)
- PostgreSQL (Persistência de Dados)
- Redis (Cache Distribuído - Estratégia Cache Aside)
- RabbitMQ (Message Broker)
- MassTransit (Abstração de Mensageria)
- Entity Framework Core (ORM)
- Serilog (Logs Estruturados)
- JWT (Autenticação e Autorização)
- xUnit & FluentAssertions (Testes de Unidade e Concorrência)

## Fluxo do Sistema

1. O cliente realiza um pedido via API (Autenticado via JWT).
2. A API valida o estoque, cria o pedido e publica o evento PedidoCriado no RabbitMQ.
3. O Worker consome o evento, processa o pagamento (simulado) e atualiza o status.
4. O Worker publica o evento PedidoPago.
5. A logística consome o evento e marca o pedido como Enviado e, posteriormente, Entregue.

## Como Executar

### Pré-requisitos
- Docker e Docker Compose
- .NET 8 SDK

### Passos
1. Clone o repositório.
2. Inicie a infraestrutura:
   ```bash
   docker-compose up -d
   ```
3. Execute a API:
   ```bash
   cd OrderFlow.API
   dotnet run
   ```
4. Execute o Worker:
   ```bash
   cd OrderFlow.Worker
   dotnet run
   ```

A API estará disponível em: http://localhost:5250 (O Swagger abrirá automaticamente na raiz).

## Variáveis de Ambiente

As configurações sensíveis podem ser sobrescritas via variáveis de ambiente ou através de arquivos appsettings.Development.json (não incluídos no controle de versão). Veja o arquivo appsettings.Example.json para referência das chaves necessárias.

## Segurança e Resiliência

- Autenticação via JWT com controle de roles.
- Políticas de Retry e Dead Letter Queues (DLQ) configuradas no MassTransit.
- Controle de estoque com bloqueio otimista para evitar overbooking.
- Idempotência garantida na camada de persistência.
