# 📌 TaskManagement API

Uma API REST desenvolvida em **.NET 8** para gerenciamento de tarefas, permitindo criar, listar, atualizar e deletar tarefas.

---

## 🚀 Tecnologias utilizadas

- .NET 8
- ASP.NET Core Web API
- C#
- Swagger / OpenAPI
- Dependency Injection

---

## 📂 Estrutura do projeto

Controllers/ → Endpoints da API  
Models/ → Entidades do sistema  
Services/ → Lógica de negócio  
Program.cs → Configuração da aplicação  

---

## ⚙️ Como executar o projeto

### 1. Clonar o repositório

git clone https://github.com/alisonfulldev/TaskManagementAPI.git

### 2. Acessar a pasta

cd TaskManagementAPI

### 3. Restaurar dependências

dotnet restore

### 4. Executar o projeto

dotnet run

---

## 📡 Endpoints principais

- GET /api/tasks → Lista todas as tarefas  
- GET /api/tasks/{id} → Busca tarefa por ID  
- POST /api/tasks → Cria uma nova tarefa  
- PUT /api/tasks/{id} → Atualiza uma tarefa  
- DELETE /api/tasks/{id} → Remove uma tarefa  

---

## 📖 Swagger

https://localhost:{porta}/swagger

---

## 🧠 Objetivo do projeto

Projeto criado para estudo de:
- APIs REST com .NET
- Injeção de dependência
- Organização em camadas
- Boas práticas de backend

---

## 📌 Autor

Desenvolvido por **Alison Lima**
