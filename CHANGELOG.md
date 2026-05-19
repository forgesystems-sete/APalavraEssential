# Changelog

Todas as mudanças notáveis deste projeto são documentadas neste arquivo.

O formato é baseado em [Keep a Changelog](https://keepachangelog.com/pt-BR/1.0.0/),
e o projeto adere ao [Versionamento Semântico](https://semver.org/lang/pt-BR/).

---

## [1.0.0] – 2024-07-20

### ✨ Adicionado
- Páginas públicas: Home, Palavras (agrupadas por categoria), Livro (placeholder), Sobre
- Cadastro de usuários com validação de campos
- Login com autenticação via BCrypt e cookie
- Painel administrativo restrito à role `Admin`
- CRUD de palavras no painel admin
- Categorias padrão: "Conhecimento" e "Sabedoria"
- Tema escuro responsivo com CSS puro
- Cabeçalhos de segurança HTTP
- Proteção CSRF nos formulários
- Arquivos de deploy: Docker, Render, Fly.io, MonsterASP, Railway
- Documentação completa: README, CHANGELOG, diagrama de arquitetura, .gitignore

### 🔧 Corrigido
- Conflito de namespace `Palavra` (model vs página)
- Acesso ao painel admin por usuários comuns (role `Usuario`)
- Layout não encontrado após publish (`_Layout.cshtml`)

### 🔒 Segurança
- Hash de senhas com BCrypt
- Cookie HttpOnly, SameSite=Lax
- Senha do admin via variável de ambiente (`Admin__Senha`)

### 📝 Documentação
- README com badges, índice, rotas e instruções de deploy
- CHANGELOG estruturado
- Diagramas PlantUML (Contexto, Container, Componente)
- Comentários XML em todos os modelos e pages

---

## [0.1.0] – 2024-06-01

### ✨ Adicionado
- Versão inicial com Razor Pages e SQLite
- Página pública de listagem de palavras
- Login básico para administração
- Cadastro de palavras
