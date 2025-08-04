# Importação de Clientes - .NET 8 + AWS + RabbitMQ

Este projeto demonstra uma solução escalável, resiliente e assíncrona para importação de arquivos CSV contendo dados de clientes, utilizando .NET 8 com Clean Architecture, Amazon S3, RabbitMQ e PostgreSQL.

## 🧱 Arquitetura

```
API (.NET 8) --> S3 --> RabbitMQ --> Worker (.NET 8) --> PostgreSQL
```

- A API recebe o CSV via endpoint `/clientes/importar`
- O arquivo é enviado para o Amazon S3
- Uma mensagem com as informações do arquivo é enviada para o RabbitMQ
- Um Worker Service consome a fila, lê e processa o CSV
- Dados válidos são armazenados no banco PostgreSQL via Entity Framework Core

## 📁 Estrutura do Projeto

```
/src
  ├── Api               # ASP.NET Core Web API
  ├── Application       # Casos de uso, DTOs, interfaces
  ├── Domain            # Entidades, interfaces de repositório
  ├── Infrastructure    # Serviços S3, RabbitMQ, EF Core
  └── Worker            # Serviço de background que consome a fila
```

## 📦 Tecnologias Utilizadas

- ASP.NET Core 8
- Amazon S3 (upload de arquivos)
- RabbitMQ (mensageria)
- PostgreSQL + Entity Framework Core (persistência)
- FluentValidation (validação de dados)
- Serilog (logs estruturados)
- Docker (RabbitMQ local)

## 🚀 Como Executar Localmente

1. Clone o repositório
2. Execute o RabbitMQ com Docker:
   ```bash
   docker-compose up -d
   ```
3. Configure o `appsettings.json` com a conexão do S3 e PostgreSQL
4. Rode o projeto `Api` e o projeto `Worker`

## 🔍 Monitoramento

- Logs: CloudWatch / Serilog
- RabbitMQ: `http://localhost:15672` (guest/guest)
- Falhas podem ser tratadas com Dead Letter Queue (DLQ)

## ✅ Requisitos Atendidos

- Upload de arquivos CSV grandes (100k+ registros)
- Processamento assíncrono e desacoplado
- Resiliência com reprocessamento de mensagens
- Escalabilidade horizontal com múltiplos workers

