# APalavra Essential

> 📖 Plataforma de conteúdo espiritual – minimalista, rápida e elegante.

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Razor Pages](https://img.shields.io/badge/Razor_Pages-512BD4?logo=html5)](https://docs.microsoft.com/aspnet/core/razor-pages/)
[![SQLite](https://img.shields.io/badge/SQLite-003B57?logo=sqlite)](https://sqlite.org/)
[![BCrypt](https://img.shields.io/badge/BCrypt-🔐-6B5B95)](https://github.com/BcryptNet/bcrypt.net)

---

## 📚 Índice

- [Sobre](#-sobre)
- [Funcionalidades](#-funcionalidades)
- [Tecnologias](#-tecnologias)
- [Arquitetura](#-arquitetura)
- [Estrutura de Diretórios](#-estrutura-de-diretórios)
- [Como Executar](#-como-executar)
- [Primeiro Acesso](#-primeiro-acesso)
- [Rotas Principais](#-rotas-principais)
- [Deploy](#-deploy)
- [Documentação](#-documentação)
- [Contribuição](#-contribuição)

---

## 📖 Sobre

**APalavra Essential** é a versão mais enxuta e direta da plataforma APalavra.  
Construída com **ASP.NET Core 8 Razor Pages** e **SQLite**, oferece páginas públicas para leitura de reflexões, cadastro de usuários e um painel administrativo protegido para publicação de conteúdo.  
O visual é um tema escuro responsivo, implementado com CSS puro, sem dependências externas.

Ideal para quem quer um blog pessoal, devocional ou site de conteúdo espiritual com o mínimo de complexidade.

---

## ✨ Funcionalidades

### 🏠 Páginas Públicas
- **Home** – boas-vindas e links rápidos
- **Palavras** – listagem das reflexões agrupadas por categoria
- **Livro** – leitura contínua de todas as palavras (placeholder)
- **Sobre** – descrição do projeto

### 🔐 Autenticação e Autorização
- Cadastro de usuários com validação
- Login com BCrypt (hash seguro)
- Cookie de autenticação com políticas de segurança
- Papéis: `Admin` e `Usuario`

### 🛠️ Painel Administrativo
- Protegido com `[Authorize(Roles = "Admin")]`
- Criação de novas palavras com escolha de categoria
- Validação de dados (título obrigatório, máx. 200 caracteres; conteúdo máx. 5000)
- Mensagens de feedback (sucesso/erro)

### 🔒 Segurança
- Senhas nunca armazenadas em texto plano
- Cabeçalhos HTTP de proteção (X-Frame-Options, X-Content-Type-Options, Referrer-Policy, Permissions-Policy)
- Cookie configurado com HttpOnly, SameSite e SecurePolicy adequados

### 🎨 Visual
- Tema escuro profissional
- Design responsivo (desktop e mobile)
- CSS puro, sem frameworks

---

## 🧰 Tecnologias

| Camada        | Tecnologia                     |
|---------------|--------------------------------|
| Backend       | ASP.NET Core 8 (Razor Pages)   |
| ORM           | Entity Framework Core          |
| Banco de Dados| SQLite                         |
| Autenticação  | Cookie Authentication + BCrypt |
| Frontend      | HTML5 + CSS3 (tema escuro)     |
| Deploy        | Docker, Render, Fly.io, etc.   |

---

## 🏗️ Arquitetura

O projeto segue uma arquitetura simples e direta:

```

[ Navegador ] → [ Razor Pages ] → [ AppDbContext ] → [ SQLite ]
↕
[ Cookie Auth ]

```

- **Razor Pages** – lida com as requisições e renderiza as views
- **AppDbContext** – centraliza o acesso aos dados via EF Core
- **SQLite** – banco de dados local (arquivo único)
- **Cookie Auth** – gerencia a sessão do usuário

> Para um diagrama visual completo, veja o arquivo [architecture.puml](architecture.puml).

---

## 📁 Estrutura de Diretórios

```

APalavraEssential/
├── Models/                 # Classes de domínio
│   ├── Categoria.cs
│   ├── Palavra.cs
│   └── Usuario.cs
├── Data/                   # Contexto do EF Core
│   └── AppDbContext.cs
├── Pages/                  # Razor Pages
│   ├── Shared/
│   │   └── _Layout.cshtml
│   ├── Index.cshtml/.cs
│   ├── Login.cshtml/.cs
│   ├── Cadastro.cshtml/.cs
│   ├── Sobre.cshtml/.cs
│   ├── Palavra/
│   │   └── Index.cshtml/.cs
│   ├── Livro/
│   │   └── Index.cshtml/.cs
│   └── Admin/
│       ├── Index.cshtml/.cs
│       ├── Login.cshtml/.cs
│       └── Logout.cshtml/.cs
├── wwwroot/
│   └── css/
│       └── app.css          # Tema escuro
├── Program.cs               # Configuração da app
├── appsettings.json          # Configurações
├── Dockerfile
├── render.yaml
├── fly.toml
├── web.config
├── railway.json
├── README.md
├── CHANGELOG.md
└── architecture.puml

```

---

## 🚀 Como Executar

### Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Clonar e Rodar
```bash
git clone https://github.com/seu-usuario/apalavra-essential.git
cd apalavra-essential/APalavraEssential
dotnet run
```

Acesse: http://localhost:5000

---

🔑 Primeiro Acesso

Campo Valor
Admin admin@apalavra.com
Senha Admin@123!
Login /Login
Cadastro /Cadastro

Após o primeiro login, acesse o painel em /Admin

---

🌐 Rotas Principais

Rota Descrição Acesso
/ Home Público
/Palavra Reflexões Público
/Livro Livro (placeholder) Público
/Sobre Sobre o projeto Público
/Login Entrar Público
/Cadastro Criar conta Público
/Admin Painel administrativo Admin

---

🚢 Deploy

O projeto inclui configurações prontas para:

Plataforma Arquivo
Docker Dockerfile
Render render.yaml
Fly.io fly.toml
MonsterASP web.config
Railway railway.json

Para deploy em cada plataforma, consulte a documentação oficial e ajuste a variável Admin__Senha conforme necessário.

---

📄 Documentação

· README.md – este arquivo
· CHANGELOG.md – histórico de versões
· architecture.puml – diagramas de arquitetura (PlantUML)

---

🤝 Contribuição

Contribuições são bem-vindas!
Sinta-se à vontade para abrir issues e pull requests no repositório.

1. Faça um fork
2. Crie uma branch (git checkout -b feature/nova-funcionalidade)
3. Commit suas alterações (git commit -m 'Adiciona ...')
4. Push para a branch (git push origin feature/nova-funcionalidade)
5. Abra um Pull Request

---

💡 “Lâmpada para os meus pés é a tua palavra, e luz para o meu caminho.” — Salmo 119:105
