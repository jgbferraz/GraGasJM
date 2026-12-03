# Referência rápida

## Ciclo de uma feature

1. Definir o problema e o comportamento esperado.
2. Escrever `spec.md`.
3. Revisar regras contra [a constituição](CONSTITUTION_TEMPLATE.md).
4. Gerar `plan.md`.
5. Dividir o plano em `tasks.md`.
6. Implementar em ordem:
   - domínio;
   - aplicação;
   - infraestrutura;
   - interface;
   - testes.
7. Validar requisitos e executar testes focados.
8. Registrar o resultado no Git.

## Comandos

As palavras de comando podem variar conforme a versão instalada. Confirme com:

```powershell
specify --help
specify --version
```

Exemplos de fluxo:

```text
specify init .
specify /speckit.specify "Descrição da feature"
specify /speckit.plan --feature specs/feature-NNN
specify /speckit.implement --feature specs/feature-NNN
specify /speckit.check
```

Não use um comando inexistente apenas por aparecer em documentação antiga.

## Antes de implementar

Confirme:

- nomes reais dos projetos;
- namespace e diretórios existentes;
- regras já implementadas;
- regras que precisam mudar;
- impacto em estoque e transações;
- testes necessários.

## Estrutura da especificação

```text
# Nome da feature

## Objetivo
## Escopo
## Requisitos funcionais
## Regras de negócio
## Casos e critérios de aceitação
## Impacto técnico
## Plano de testes
## Fora do escopo
```

## Estrutura do plano técnico

```text
# Plano de implementação

## Arquivos afetados
## Dependências
## Sequência de implementação
## Estrutura de dados
## Validações
## Transações
## Testes
## Riscos
```

## Arquivos importantes

| Arquivo | Responsabilidade |
| --- | --- |
| `GRAGAZApplication/Vendas/CriarVendaUseCase.cs` | Regras de criação de venda |
| `GRAGAZApplication/Compras/CriarCompraUseCase.cs` | Regras de criação de compra |
| `GRAGAZApplication/Produtos/SalvarProdutoUseCase.cs` | Cadastro e alteração de produto |
| `GRAGAZApplication/Vendas/VendaPricingPolicy.cs` | Desconto de P13 |
| `GRAGAZInfrastructure/Data/ApplicationDbContext.cs` | Mapeamento EF Core |
| `GRAGAZInfrastructure/Repositories/UnitOfWork.cs` | Transações |

## Comandos de validação

Rode o projeto:

```powershell
dotnet run --project GRAGAZBlazor/GraGasJM.csproj
```

Rode testes do projeto:

```powershell
dotnet test tests/GraGasJM.Application.Tests/GraGasJM.Application.Tests.csproj
```

Se o projeto de testes tiver nome ou estrutura diferente, confirme o caminho
antes de executar o comando.

## Problemas comuns

| Problema | Verificação |
| --- | --- |
| Comando não encontrado | Confirme instalação de `uv` e `specify-cli` |
| Versão de comando diferente | Consulte `specify --help` |
| Arquivo menciona outro projeto | Substitua pelo contexto real de GraGasJM |
| Plano aponta para arquitetura inexistente | Atualize o plano usando `PROJECT_CONTEXT.md` |
| Estoque fica inconsistente | Verifique o caso de uso e o Unit of Work |
