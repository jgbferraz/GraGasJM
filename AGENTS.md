# AGENTS.md

Este arquivo é o ponto de entrada para agentes de IA e desenvolvedores que
trabalham neste repositório. Leia este arquivo antes de analisar, planejar,
modificar ou revisar código.

## Objetivo do projeto

GraGasJM é um sistema de gerenciamento de uma revenda familiar. O sistema
gerencia produtos, compras, vendas e estoque para:

- botijões de gás P13;
- galões de água mineral de 20 litros;
- sacos de carvão.

A aplicação usa .NET 10, Blazor Server, Entity Framework Core, SQLite e
Syncfusion Blazor.

## Ordem de leitura obrigatória

Antes de alterar o projeto, leia:

1. Este arquivo.
2. [Contexto técnico do projeto](.spec/InstacaoSetupSDD/PROJECT_CONTEXT.md).
3. [Constituição efetiva](.specify/memory/constitution.md).
4. [Template completo da constituição](.spec/InstacaoSetupSDD/CONSTITUTION_TEMPLATE.md).
5. A especificação da feature em `specs/<feature>/spec.md`, quando existir.

Use [o índice SDD](.spec/InstacaoSetupSDD/SPECKIT_INDEX.md) para encontrar
procedimentos, modelos e exemplos adicionais.

## Arquitetura

O repositório está organizado em camadas:

- `GRAGAZBlazor`: páginas Razor, interface e composição de dependências.
- `GRAGAZApplication`: casos de uso, comandos, políticas e interfaces.
- `GRAGAZDomain`: entidades e enums do domínio.
- `GRAGAZInfrastructure`: DbContext, EF Core, SQLite e repositórios.
- `tests/GraGasJM.Application.Tests`: testes da aplicação.

Regras obrigatórias:

- Blazor não acessa diretamente `ApplicationDbContext`.
- Regras de negócio pertencem aos casos de uso, políticas ou entidades.
- Casos de uso recebem comandos e retornam `OperationResult<T>`.
- Repositórios encapsulam acesso a entidades.
- `IUnitOfWork` coordena gravação e transações.
- `IUnitOfWork.ExecuteInTransactionAsync` protege operações que combinam
  registros e alteração de estoque.

## Regras de domínio

- Compra aumenta o estoque.
- Venda diminui o estoque.
- Uma venda não pode exceder o estoque disponível.
- Venda e compra devem ter pelo menos um item.
- Quantidades devem ser maiores que zero.
- Preços e estoque não podem assumir valores negativos fora das regras
  existentes.
- Produtos indisponíveis ou inativos não podem ser usados em venda ou compra.
- Valores monetários usam `decimal` e precisão `18,2`.
- P13 vendido em dinheiro ou PIX recebe R$ 3,00 de desconto por unidade.
- P13 vendido em cartão mantém o preço de venda normal.

Não invente uma regra de negócio sem especificação aprovada ou evidência clara
no código.

## Persistência

O banco principal é SQLite:

```text
GRAGAZBlazor/App_Data/gragas.db
```

O contexto EF Core está em
`GRAGAZInfrastructure/Data/ApplicationDbContext.cs`.

A criação e atualização de compra ou venda não devem deixar o estoque
inconsistente. Todas as alterações relacionadas devem ocorrer em uma transação.

## Desenvolvimento orientado por especificação

Use SDD para toda feature nova ou mudança relevante de comportamento:

1. Leia a constituição e o contexto.
2. Escreva ou atualize `specs/<feature>/spec.md`.
3. Defina requisitos, regras de negócio, casos negativos e critérios de
   aceitação.
4. Gere ou revise `specs/<feature>/plan.md`.
5. Divida o trabalho em `specs/<feature>/tasks.md`.
6. Implemente seguindo a arquitetura existente.
7. Execute testes focados.
8. Confirme que os critérios da especificação foram atendidos.

Não comece a implementar uma feature ambígua apenas por inferência.

O piloto atual está em
`specs/001-registro-venda-multiplos-itens/spec.md`.

## Como implementar

Antes de editar:

- localize a implementação e a interface diretamente relacionadas;
- identifique todos os arquivos que precisam mudar;
- preserve padrões existentes;
- faça a menor alteração segura;
- não corrija problemas não relacionados.

Ao implementar:

- use português nas mensagens exibidas ao usuário;
- mantenha nomes e namespace existentes;
- não use `float` ou `double` para valores monetários;
- não acesse EF Core diretamente em páginas Blazor;
- não duplique regras de negócio entre páginas e casos de uso;
- adicione ou ajuste testes para regras novas.

Ao finalizar:

- explique o que mudou;
- explique por que a decisão foi tomada;
- liste os arquivos alterados;
- liste os testes executados;
- destaque regras ou decisões não implementadas.

## Testes e validação

Restaure e compile a solução:

```powershell
dotnet restore
dotnet build GraGasJM.sln
```

Execute o projeto:

```powershell
dotnet run --project GRAGAZBlazor/GraGasJM.csproj
```

Execute os testes existentes:

```powershell
dotnet test tests/GraGasJM.Application.Tests/GraGasJM.Application.Tests.csproj
```

Use primeiro o teste mais focado na alteração. Execute suites maiores somente
quando necessário para verificar integrações.

Não execute comandos destrutivos como `git reset --hard`, `git clean` ou
eliminação recursiva sem solicitação explícita.

## Estado atual do trabalho

- O repositório pode conter alterações não relacionadas.
- Não reverta ou sobrescreva trabalho existente sem confirmação.
- Examine `git --no-pager status --short` antes de começar.
- Preserve mudanças específicas do usuário.
- Faça commits somente quando explicitamente solicitado.

## Arquivos importantes

- `README.md`: visão geral do sistema e execução.
- `GRAGAZApplication/DependencyInjection.cs`: registro dos casos de uso.
- `GRAGAZInfrastructure/DependencyInjection.cs`: banco e repositórios.
- `GRAGAZInfrastructure/Data/ApplicationDbContext.cs`: mapeamento EF Core.
- `GRAGAZApplication/Vendas/CriarVendaUseCase.cs`: criação de venda.
- `GRAGAZApplication/Vendas/VendaPricingPolicy.cs`: regra de preço da P13.
- `GRAGAZApplication/Compras/CriarCompraUseCase.cs`: criação de compra.
- `GRAGAZApplication/Produtos/SalvarProdutoUseCase.cs`: cadastro de produto.
- `GRAGAZBlazor/Program.cs`: inicialização e migração do banco.

## Documentação humana

Desenvolvedores podem seguir este mesmo caminho:

1. Leia este arquivo.
2. Leia o contexto técnico.
3. Leia a constituição.
4. Consulte a especificação da feature.
5. Siga o plano e as tarefas.
6. Execute o menor conjunto de testes relevante.

Detalhes de instalação do Spec Kit estão em
[SPECKIT_SETUP_GUIDE.md](.spec/InstacaoSetupSDD/SPECKIT_SETUP_GUIDE.md).
