# 🏗️ Sistema de Medição de Obras Civis (ConTech 2026)

![.NET 8](https://img.shields.io)
![Architecture](https://img.shields.io)
![License](https://img.shields.io)

O **Sistema de Medição de Obras** é uma plataforma de alta precisão projetada para o ecossistema da construção civil moderna. Focado em engenheiros de campo e gestores de custos, o software automatiza o controle de saldo contratual e o avanço físico-financeiro de canteiros de obras.

## 🚀 Visão Geral
Este projeto utiliza **Clean Architecture** para garantir que a lógica de engenharia seja independente de tecnologias de banco de dados ou interfaces visuais. Estamos em **Janeiro de 2026**, utilizando as últimas atualizações do ecossistema .NET.

### 🛠️ Stack Tecnológica
- **Backend:** C# 13 e .NET 8 LTS.
- **Arquitetura:** Clean Architecture (Domain, Application, Infrastructure, API).
- **Banco de Dados:** SQLite (v3.x) para suporte offline em canteiros de obras.
- **Padrões de Código:** Repository Pattern, Injeção de Dependência e File-scoped Namespaces.

## 📁 Estrutura do Projeto
A solução está dividida em 4 camadas fundamentais:
*   **`SistemaMedicao.Domain`**: Onde residem as entidades (`Obra`, `ItemServico`), enums de unidades de medida e os contratos de repositório.
*   **`SistemaMedicao.Application`**: Contém os serviços de negócio e orquestração de medições.
*   **`SistemaMedicao.Infrastructure`**: Implementação do Entity Framework Core e persistência de dados.
*   **`SistemaMedicao.API`**: Endpoint de entrada para integração com dispositivos móveis e dashboards.

## 🤝 Como Colaborar
Contribuições são muito bem-vindas! Este é um projeto de código aberto focado na digitalização da engenharia civil.

1.  Faça um **Fork** do repositório.
2.  Crie sua feature branch: `git checkout -b feature/NovaFuncionalidade`.
3.  **Atenção ao Estilo:** O projeto utiliza um arquivo `.editorconfig` rigoroso. Certifique-se de usar *File-scoped Namespaces* e indentação de 4 espaços.
4.  Submeta um **Pull Request** detalhando as alterações.

### ✅ Regras de Ouro para Colaboradores
- Toda regra de validação de saldo deve estar dentro da entidade no **Domain**.
- Não utilize bibliotecas externas na camada de Domínio.
- Métodos de cálculo financeiro devem ser acompanhados de documentação técnica.

---
*Desenvolvido para transformar o canteiro de obras em um ambiente data-driven.*
