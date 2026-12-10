# Sistema de Gerenciamento de Revenda - GraGasJM

Sistema de gerenciamento de vendas e compras para revenda familiar desenvolvido em Blazor Server com .NET 10.

## 🚀 Tecnologias

- **Blazor Server** - Framework web para construção de aplicações interativas
- **.NET 10** - Plataforma de desenvolvimento
- **Entity Framework Core** - ORM para acesso a dados
- **SQLite** - Banco de dados leve e eficiente

## 📦 Produtos Gerenciados

- Botijão de Gás P13
- Galão de Água Mineral 20L
- Saco de Carvão

## 🎯 Funcionalidades

- ✅ Gerenciamento de produtos (CRUD completo)
- ✅ Controle de estoque
- ✅ Registro de vendas
- ✅ Registro de compras
- ✅ Alertas de estoque baixo
- ✅ Cálculo automático de totais
- ✅ Múltiplas formas de pagamento
- ✅ Dashboard de vendas mensais por classificação de produto

## Dashboard de Vendas Mensais

A página inicial apresenta três cards com as quantidades vendidas no mês
corrente:

- Botijões P13: gás P13 e vasilhames P13;
- Água mineral: galões e vasilhames de água;
- Carvão: sacos pequenos e grandes.

Os totais são consultados por um caso de uso da camada Application e não
reutilizam cache ou dados da sessão. Produtos podem ser classificados ao serem
cadastrados ou editados na tela de produtos.

## 🏗️ Estrutura do Projeto

```
GraGasJM/
├── GRAGAZDomain/                  # Entidades e enums do domínio
├── GRAGAZApplication/             # Casos de uso e políticas
├── GRAGAZInfrastructure/          # EF Core, SQLite e repositórios
├── GRAGAZBlazor/                  # Interface Blazor Server
├── tests/                         # Testes automatizados
├── .spec/                         # Documentação de adoção do SDD
├── .specify/                      # Constituição do Spec Kit
└── specs/                         # Especificações das features
```

## 🚀 Como Executar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) instalado

### Passos

1. **Clone ou navegue até o diretório do projeto**

2. **Restaure as dependências**
   ```bash
   dotnet restore
   ```

3. **Execute o projeto**
   ```bash
   dotnet run --project GRAGAZBlazor/GraGasJM.csproj
   ```

4. **Acesse no navegador**
   - A aplicação estará disponível em: `https://localhost:5001` ou `http://localhost:5000`
   - O banco de dados SQLite será criado automaticamente na primeira execução

## 💾 Banco de Dados

O banco de dados SQLite fica em `GRAGAZBlazor/App_Data/gragas.db`.
Ele já vem pré-populado com os três produtos principais:

- Botijão de Gás P13 - R$ 115,00
- Galão de Água Mineral 20L - R$ 18,00
- Saco de Carvão - R$ 25,00

## 📐 Desenvolvimento orientado por especificações

Antes de criar ou alterar uma feature, leia
[AGENTS.md](AGENTS.md). Esse arquivo é o ponto de entrada para agentes e
desenvolvedores humanos.

Também consulte:

- [`.spec/InstacaoSetupSDD/00_START_HERE.md`](.spec/InstacaoSetupSDD/00_START_HERE.md)
- [`.spec/InstacaoSetupSDD/PROJECT_CONTEXT.md`](.spec/InstacaoSetupSDD/PROJECT_CONTEXT.md)
- [`.spec/InstacaoSetupSDD/CONSTITUTION_TEMPLATE.md`](.spec/InstacaoSetupSDD/CONSTITUTION_TEMPLATE.md)
- [`.specify/memory/constitution.md`](.specify/memory/constitution.md)

## 📊 Funcionalidades Detalhadas

### Gerenciamento de Produtos
- Cadastro de novos produtos
- Edição de produtos existentes
- Controle de preços de venda e compra
- Definição de estoque mínimo
- Ativação/desativação de produtos

### Controle de Vendas
- Registro de vendas com múltiplos itens
- Atualização automática do estoque
- Suporte a diferentes formas de pagamento
- Registro de cliente (opcional)

### Controle de Compras
- Registro de compras de fornecedores
- Entrada automática no estoque
- Controle de custos
- Diferentes formas de pagamento

### Dashboard
- Visão geral dos produtos, vendas e compras
- Alertas de produtos com estoque baixo
- Estatísticas rápidas

## 🔧 Configurações

As configurações do banco de dados podem ser alteradas no arquivo `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=gragas.db"
  }
}
```

## 📝 Notas

- Este é um sistema para uso interno de uma revenda familiar
- O banco de dados SQLite é ideal para operações de pequena escala
- Todos os valores monetários são formatados em Real (R$)
- O sistema mantém o histórico completo de vendas e compras

## 🤝 Suporte

Para dúvidas ou problemas, entre em contato com o desenvolvedor.

---

**GraGasJM** - Sistema de Gerenciamento de Revenda © 2026
