# ML3 Peças Automotivas — E-commerce Platform

> Projeto Integrador III · UNIVESP · 2026

Evolução de uma plataforma web de e-commerce para o setor de autopeças, com foco em acessibilidade digital, integração contínua e análise de dados.

[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://learn.microsoft.com/en-us/aspnet/core/)
[![C#](https://img.shields.io/badge/C%23-512BD4?style=flat-square&logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=flat-square&logo=mysql&logoColor=white)](https://www.mysql.com/)
[![Azure](https://img.shields.io/badge/Microsoft_Azure-0089D6?style=flat-square&logo=microsoft-azure&logoColor=white)](https://azure.microsoft.com/)
[![GitHub Actions](https://img.shields.io/badge/GitHub_Actions-2088FF?style=flat-square&logo=github-actions&logoColor=white)](https://github.com/features/actions)
[![WCAG](https://img.shields.io/badge/WCAG_2.1-005A9C?style=flat-square&logo=w3c&logoColor=white)](https://www.w3.org/WAI/WCAG21/quickref/)

---

## 📋 Sobre o projeto

Este repositório contém o código-fonte da aplicação desenvolvida no **Projeto Integrador III** da UNIVESP. A plataforma é uma evolução do e-commerce iniciado no PI anterior, agora aprimorada com recursos avançados de engenharia de software voltados à autonomia digital de pequenos negócios no setor de autopeças.

O sistema foi construído para eliminar a dependência de marketplaces de terceiros, reduzir custos operacionais e oferecer ao gestor ferramentas de análise de dados e controle estratégico.

🎥 **Vídeo de apresentação:** [youtu.be/NlbbKr6fOvM](https://youtu.be/NlbbKr6fOvM)

---

## ✨ Funcionalidades

- **Dashboard administrativo** com KPIs em tempo real: faturamento, volume de pedidos, total de clientes e alertas de estoque baixo
- **Gerenciamento de produtos e estoque** com marcadores visuais de nível crítico
- **Cadastro e monitoramento de clientes** com histórico de compras
- **Painel de acessibilidade** com alto contraste, redimensionamento de fonte e realce de links (WCAG/eMAG)
- **Tradutor de Libras** integrado para usuários surdos ou com deficiência auditiva
- **Fluxo de checkout** otimizado e seguro
- **Integração contínua (CI)** via GitHub Actions com validação automática de código

---

## 🛠️ Tecnologias

| Camada | Tecnologia |
|:---|:---|
| Back-end | C#, ASP.NET Core (MVC) |
| Front-end | HTML5, CSS3, JavaScript |
| Banco de dados | MySQL hospedado no Microsoft Azure |
| Cloud | Microsoft Azure (hospedagem e escalabilidade) |
| CI/CD | GitHub Actions |
| Acessibilidade | WCAG 2.1 / eMAG |

---

## 🚀 Como executar

### Pré-requisitos

- [.NET SDK 8+](https://dotnet.microsoft.com/download)
- [MySQL](https://www.mysql.com/) ou acesso a uma instância no Azure
- [Git](https://git-scm.com/)

### Passos

```bash
# Clone o repositório
git clone https://github.com/beatrisAS/univesp-pi-3.git
cd univesp-pi-3

# Configure a string de conexão com o banco de dados
# Edite o arquivo appsettings.json com suas credenciais

# Restaure as dependências
dotnet restore

# Execute as migrations
dotnet ef database update

# Rode a aplicação
dotnet run
```

Acesse em: `http://localhost:5000`

---

## 👥 Equipe

| Nome |
|:---|
| Antonio Marcos Lopes da Silva |
| Beatris Antunes Silva |
| Caio Cerqueira da Silva |
| Henrique Gomes da Silva |
| Josue Dantas Martins |
| Leonardo Nicolas Gomes Ribeiro |
| Marcio Santana Portela |
| Thamiris Honorato Sampaio da Silva |

**Tutora:** Rafaela Ferraz De Camargo

**Polos:** Butantã · Jardim Paulistano · Lajeado · Parque Veredas · Rosas da China · UniCeu Paz · Vila Atlântica

---

## 📄 Licença

Este projeto foi desenvolvido para fins acadêmicos no âmbito do Projeto Integrador III da UNIVESP · 2026.
