# 🧵 Make Cotton

Sistema desktop para gestão de recebimento de amostras de algodão, desenvolvido em **C# / WinForms**, com integração a bancos de dados **PostgreSQL** e **Oracle**, controle de acesso por níveis de usuário e geração de relatórios de análise laboratorial (HVI).

![Status](https://img.shields.io/badge/status-em%20desenvolvimento-yellow)
![.NET](https://img.shields.io/badge/.NET-WinForms-blue)
![License](https://img.shields.io/badge/license-privado-lightgrey)

---

## 📋 Sobre o projeto

O **Make Cotton** foi criado para digitalizar e agilizar o processo de recebimento e análise de amostras de algodão em usinas/algodoeiras, substituindo controles manuais por um fluxo estruturado, rastreável e integrado ao banco de dados da operação.

O sistema cobre duas frentes principais:

- **Recebimento de amostras** — registro de produtores, romaneios, fardos e modo de envio (PQAB ou Inconformidade), com resumo detalhado de divergências quando aplicável.
- **Análise de parâmetros HVI** — leitura e validação de métricas de qualidade da fibra (MIC, LEN, UNF, STR, RD, +B, AREA), com faixas mínimas/máximas configuráveis por classificação.

---

## ✨ Funcionalidades

- 🔐 **Login com controle de acesso por nível** (Admin, Analista, Analista Júnior, Consultor), cada um com permissões e telas específicas
- 📥 **Registro de recebimento** de amostras, com separação clara entre fluxo PQAB e fluxo de Inconformidades
- 📊 **Histórico consultável** com grid customizada, filtros e formatação visual por modo de envio
- 🧪 **Análise por parâmetro** com validação automática de faixas (mínimo/máximo) por métrica
- 🗄️ **Persistência em PostgreSQL** (via Neon) para dados de operação
- 🔗 **Integração com Oracle** para sincronização com sistemas laboratoriais legados (HVI)
- 👥 **Gestão de sessão** com identificação do usuário logado
- 🎨 Interface moderna construída com **ReaLTaiizor UI**

---

## 🛠️ Stack técnica

| Camada | Tecnologia |
|---|---|
| Linguagem | C# |
| UI | Windows Forms + ReaLTaiizor |
| Banco (operacional) | PostgreSQL (Neon) |
| Banco (laboratorial) | Oracle |
| Driver PostgreSQL | Npgsql |
| Driver Oracle | Oracle.ManagedDataAccess |

---

## 🚀 Como rodar o projeto

### Pré-requisitos

- Visual Studio 2022 (ou superior)
- .NET SDK compatível com o projeto
- Acesso a uma instância PostgreSQL (Neon ou local)
- (Opcional) Acesso a um banco Oracle, para funcionalidades de sincronização HVI

### Passos

```bash
# Clone o repositório
git clone https://github.com/SEU_USUARIO/MakeCotton.git

# Abra a solução no Visual Studio
cd MakeCotton
start MakeCotton.sln
```

1. Restaure os pacotes NuGet (Visual Studio faz isso automaticamente ao abrir).
2. Configure sua string de conexão com o banco (**nunca commitar credenciais reais** — use variáveis de ambiente ou um arquivo de configuração local ignorado pelo Git).
3. Compile e execute (`F5`).

> ⚠️ O arquivo `appsettings.local.json` (ou equivalente) contendo credenciais é ignorado via `.gitignore` — configure o seu localmente antes de rodar.

---

## 👥 Níveis de acesso

| Nível | Acesso |
|---|---|
| **Admin** | Acesso completo ao sistema |
| **Analista** | Fluxo completo de recebimento e análise |
| **Analista Júnior** | Acesso restrito ao modo de análise por parâmetro |
| **Consultor** | Acesso a relatórios e consultas |

---

## 📁 Estrutura do projeto

```
MakeCotton/
├── Data/               # Conexões e helpers de banco de dados
├── Forms/              # Telas do sistema (WinForms)
├── Repository/         # Camada de acesso a dados
├── Services/           # Regras de negócio e utilitários
└── Resources/          # Ícones, imagens e assets visuais
```

---

## 🗺️ Roadmap

- [ ] Auto-atualização do sistema via rede
- [ ] Exportação avançada de relatórios
- [ ] Painel de usuários conectados em tempo real
- [ ] Testes automatizados na camada de repositório

---

## 📄 Licença

Projeto privado — uso interno. Todos os direitos reservados ao autor.

---

## ✍️ Autor

Desenvolvido por **Bruno Correia**.
