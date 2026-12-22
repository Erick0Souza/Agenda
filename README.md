# Agenda

Sistema de agendamento de serviços desenvolvido em **C# com ASP.NET Core**.

## Stack

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL 16
- Npgsql
- JWT
- BCrypt
- HTML, CSS e JavaScript
- xUnit
- Docker Compose
- GitHub Actions

## Funcionalidades

- Cadastro e login com JWT
- Perfis `Admin`, `Profissional` e `Cliente`
- Senhas protegidas com BCrypt
- Cadastro de clientes
- Cadastro de profissionais pelo Admin
- Cadastro e edição de serviços
- Serviços de demonstração automáticos
- Criação de agendamentos
- Cálculo automático da duração
- Bloqueio de conflito de horário para o mesmo profissional
- Cancelamento
- Confirmação e conclusão de atendimento
- Área administrativa
- Dashboard
- Ativação/desativação de usuários
- Frontend responsivo em tons roxo e verde-petróleo
- OpenAPI
- Testes xUnit
- CI no GitHub Actions

## Serviços de exemplo

Na primeira execução são criados:

| Serviço | Duração | Preço |
|---|---:|---:|
| Avaliação Inicial | 30 min | R$ 80,00 |
| Atendimento Essencial | 30 min | R$ 65,00 |
| Atendimento Completo | 60 min | R$ 120,00 |
| Retorno / Acompanhamento | 20 min | R$ 45,00 |
| Consultoria Express | 25 min | R$ 55,00 |
| Atendimento Premium | 90 min | R$ 180,00 |

## Contas para teste

### Admin

```text
admin@agenda.local
Admin@123
```

### Profissional

```text
profissional@agenda.local
Prof@123
```

### Cliente

```text
cliente@agenda.local
Cliente@123
```

Use essas credenciais somente no ambiente local.

## Portas

```text
Frontend/API: http://localhost:5090
PostgreSQL:   localhost:5440
Banco:        agenda
Usuário:      postgres
Senha:        postgres
```

As portas foram escolhidas para reduzir conflitos com as versões anteriores do projeto.

## Como rodar

### Opção simples

Execute:

```text
iniciar.bat
```

O script inicia o banco, aguarda o healthcheck, restaura pacotes, compila e inicia a aplicação.

Depois acesse:

```text
http://localhost:5090
```

### Pelo terminal

```powershell
docker compose up -d
dotnet restore
dotnet build
dotnet test
dotnet run --project Agenda.Api
```

## Resetar o banco

Para apagar os dados locais e recriar os usuários e serviços de demonstração:

```text
resetar-banco.bat
```

## OpenAPI

Em Development:

```text
http://localhost:5090/openapi/v1.json
```

## Estrutura

```text
Agenda/
├── Agenda.Api/
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Entities/
│   ├── Enums/
│   ├── Services/
│   ├── wwwroot/
│   ├── Program.cs
│   ├── appsettings.json
│   └── Agenda.Api.csproj
├── Agenda.Tests/
├── .github/workflows/ci.yml
├── Agenda.sln
├── docker-compose.yml
├── iniciar.bat
├── testar.bat
├── resetar-banco.bat
└── README.md
```

## Imagens do projeto

As telas abaixo mostram as principais funcionalidades do sistema (com dados de exemplo).

### Login

![Login](img/login.png)

Acesso ao sistema com autenticação JWT.

### Visão geral

![Visão geral](img/inicio.png)

Painel do administrador com totais de usuários, serviços e agendamentos.

### Agendamentos

![Agendamentos](img/agendamentos.png)

Lista de agendamentos com confirmação, conclusão e cancelamento.

### Serviços

![Serviços](img/servicos.png)

Cadastro de serviços com duração e preço.

### Usuários

![Usuários](img/usuarios.png)

Criação de usuários e ativação/desativação pelo administrador.


## Autor

- Erick Souza
