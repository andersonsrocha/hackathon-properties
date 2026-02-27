<div align="center">

<h1>
  <br/>
  <br/>
  <div>🌽</div>
  <b>Hackathon Properties</b>
  <br/>
  <br/>
  <br/>
</h1>

Sistema de gerenciamento de propriedades e talhões agrícolas para a **AgroSolutions**,
uma cooperativa que busca se modernizar através da tecnologia. O sistema permite o
cadastro e gerenciamento de propriedades rurais e seus respectivos talhões com
diferentes cultivos (soja, milho, trigo, algodão, arroz, etc.). A aplicação conta
com arquitetura Domain-Driven Design (DDD), ASP.NET Core 8, autenticação via JWT
e banco de dados SQL Server, seguindo boas práticas de arquitetura, segurança e
escalabilidade.

</div>

> \[!NOTE]
>
> Este projeto visa oferecer uma aplicação robusta, escalável e segura. O desenvolvimento deste projeto é baseado exclusivamente nas suas necessidades guiadas pelo curso de pós graduação Fiap.

<div align="center">

![.NET Core](https://img.shields.io/badge/.NET%20Core-8.0-512BD4?style=flat&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=flat&logo=microsoft-sql-server&logoColor=white)
![xUnit](https://img.shields.io/badge/xUnit-512BD4?style=flat&logo=.net&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=flat&logo=docker&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-000000?style=flat&logo=jsonwebtokens&logoColor=white)
![DDD](https://img.shields.io/badge/DDD-Domain--Driven%20Design-FF6B6B?style=flat)

</div>

<details>

<summary>
  <b>Table of contents</b>
</summary>

#### TOC

- [📦 Começando](#-começando)
- [🖱️ Primeiro acesso](#️-primeiro-acesso)
- [🚧 Contruindo e publicando a aplicação](#-contruindo-e-publicando-a-aplicação)
- [✨ Características](#-características)
- [🚀 Recursos](#-recursos)

####

</details>

## 📦 Começando

### Pré-requisitos

- [**.NET 8 SDK**](https://dotnet.microsoft.com/download/dotnet/8.0) - Framework de desenvolvimento
- **SQL Server** - Banco de dados (pode ser SQL Server Express, LocalDB ou Docker)
- **Serviço de Usuários** - O projeto [hackathon-users](https://github.com/andersonsrocha/hackathon-users) deve estar executando

### Instalação

Comece clonando o repositório `hackathon-properties`, executando o comando:

```bash
git clone https://github.com/andersonsrocha/hackathon-properties.git
```

Agora acesse o projeto usando:

```bash
cd hackathon-properties
```

Atualize a string de conexão do banco em `appsettings.json` (a configuração atual já está pronta para SQL Server local) e realize a restauração dos pacotes:

> 💡 **Dica**: Certifique-se de que o SQL Server está executando localmente ou ajuste a string de conexão `SqlConnection` conforme necessário.

```bash
dotnet restore
```

Agora precisaremos aplicar as migrações, para isso acesse a pasta `src` e depois execute o comando:

```bash
dotnet ef database update -p HackathonProperties.Data -s HackathonProperties.Api
```

Ainda dentro da pasta `src`, execute o comando abaixo para iniciar a aplicação:

```bash
dotnet run -p HackathonProperties.Api
```

E por fim poderá acessar a aplicação através do link [Documentação](https://localhost:5129/scalar).

<br/>

## ⚙️ Configuração

O projeto depende de alguns serviços externos que podem ser configurados no `appsettings.json`:

```json
{
  "Services": {
    "AuthService": {
      "BaseUrl": "http://localhost:5296/api/auth"
    },
    "UserService": {
      "BaseUrl": "http://localhost:5296/api/users"
    }
  }
}
```

**Certificar-se de que:**

1. O SQL Server está executando na conexão configurada
2. O serviço de usuários ([hackathon-users](https://github.com/andersonsrocha/hackathon-users)) está executando
3. As credenciais JWT estão configuradas corretamente

<br/>

## 🖱️ Primeiro acesso

Para acessar as funcionalidades da API, você precisará de um token JWT válido do serviço de usuários.

**Etapas:**

1. Certifique-se de que o serviço [hackathon-users](https://github.com/andersonsrocha/hackathon-users) esteja executando
2. Faça login através do serviço de usuários para obter um token JWT
3. Inclua o token no header `Authorization: Bearer <token>` nas requisições
4. Apenas usuários com perfil "Admin" podem acessar os endpoints de propriedades e talhões

> 📋 **Consulte o projeto [hackathon-users](https://github.com/andersonsrocha/hackathon-users) para credenciais de acesso e configuração de usuários.**

## 🚧 Contruindo e publicando a aplicação

Agora para construirmos a aplicação, basta executar o comando abaixo no diretório raiz do projeto:

```bash
dotnet build
```

E por fim, para publicar a aplicação:

> \[!TIP]
>
> É possível trocar a pasta de destino substituindo `./publish` pelo diretório desejado.

```bash
dotnet publish -c Release -o ./publish
```

## ✨ Características

- [x] ~~Arquitetura Domain-Driven Design (DDD).~~
- [x] ~~Autenticação JWT integrada com serviço externo.~~
- [x] ~~Gerenciamento de propriedades rurais.~~
- [x] ~~Gerenciamento de talhões por propriedade.~~
- [x] ~~Suporte a múltiplos tipos de cultivo.~~
- [x] ~~API RESTful com documentação Scalar.~~
- [x] ~~Middleware para correlação de requisições.~~
- [x] ~~Tratamento global de exceções.~~
- [x] ~~Containerização com Docker.~~
- [x] ~~Configuração para Kubernetes.~~
- [x] ~~Logs estruturados com Serilog.~~
- [x] ~~Testes unitários.~~

<br/>

## 🚀 Recursos

- 🎨 **.NET 8 SDK**: Framework moderno e multiplataforma da Microsoft que oferece alta performance, suporte nativo para contêineres, APIs mínimas e recursos avançados de desenvolvimento. Inclui melhorias significativas em performance, garbage collection otimizado e suporte completo para desenvolvimento de aplicações web robustas e escaláveis.
- 🗄️ **SQL Server**: Sistema de gerenciamento de banco de dados relacional utilizado para armazenar informações das propriedades, talhões e cultivos. Configurado com Entity Framework Core para mapeamento objeto-relacional.
- 🧪 **xUnit**: Framework de testes unitários para .NET que fornece uma base sólida para testes automatizados, com suporte para testes parametrizados, fixtures e execução paralela.
- 🐳 **Docker**: Containerização da aplicação para garantir consistência entre ambientes de desenvolvimento, teste e produção, facilitando deploy e escalabilidade.
- 🔐 **JWT Authentication**: Sistema de autenticação baseado em tokens seguros e stateless, integrado com serviço externo de usuários.
- 🏗️ **Domain-Driven Design (DDD)**: Arquitetura que foca no domínio do negócio, promovendo código mais organizado, manutenível e alinhado com as regras de negócio agrícola.

<br/>

## 🌱 Funcionalidades do Sistema

### Propriedades Rurais

- **Cadastro de propriedades**: Nome, tamanho e identificação do proprietário
- **Listagem e consulta**: APIs para buscar propriedades individuais ou todas as propriedades
- **Atualização**: Modificação de dados das propriedades existentes

### Talhões Agrícolas

- **Gerenciamento de talhões**: Divisões das propriedades para cultivos específicos
- **Tipos de cultivo**: Suporte a múltiplas culturas (soja, milho, trigo, algodão, arroz, cevada, aveia, sorgo, canola, girassol)
- **Associação**: Cada talhão está vinculado a uma propriedade específica
- **CRUD completo**: Criação, leitura, atualização dos talhões

### Segurança e Autenticação

- **Autorização baseada em roles**: Acesso restrito a usuários com perfil "Admin"
- **Integração externa**: Autenticação via serviço de usuários dedicado
- **Tokens JWT**: Autenticação segura e stateless

### Endpoints da API

#### Properties Controller

- `GET /api/properties/{id}` - Buscar propriedade por ID
- `GET /api/properties` - Listar todas as propriedades
- `POST /api/properties` - Criar nova propriedade
- `PUT /api/properties` - Atualizar propriedade existente

#### Plots Controller

- `GET /api/plots/{id}` - Buscar talhão por ID
- `GET /api/plots` - Listar todos os talhões
- `POST /api/plots` - Criar novo talhão
- `PUT /api/plots` - Atualizar talhão existente

> 🔒 **Nota**: Todos os endpoints requerem autenticação JWT e perfil de "Admin"

<br/>

Copyright © 2026.
