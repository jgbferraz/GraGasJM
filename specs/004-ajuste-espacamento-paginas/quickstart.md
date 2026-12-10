# Quickstart: Refinamento de espaçamento e consistência visual

## Objetivo

Validar ponta a ponta que o dashboard e as páginas operacionais possuem separação visual clara e padrão consistente, sem regressão funcional.

## Pré-requisitos

- .NET SDK local configurado para o repositório.
- Dependências restauradas.
- Banco local inicializado pelo projeto.

## Comandos

```powershell
dotnet restore
dotnet build GraGasJM.sln
dotnet run --project GRAGAZBlazor/GraGasJM.csproj
```

## Cenários de Validação

### Cenário 1: Hierarquia visual da Home

1. Abrir a Home (`/`).
2. Confirmar separação visual entre:
   - cards de indicadores;
   - mensagem de estoque;
   - grade de resumo de produtos.
3. Confirmar que os blocos são distinguíveis sem ambiguidade.

**Resultado esperado**: blocos com espaçamento e agrupamento claros, sem aparência de elementos “colados”.

### Cenário 2: Consistência entre páginas operacionais

1. Navegar para `/produtos`, `/vendas` e `/compras`.
2. Verificar padrão comum de:
   - cabeçalho;
   - área de ação primária;
   - bloco de listagem;
   - estados visuais (carregando/vazio quando aplicável).

**Resultado esperado**: estrutura e linguagem visual coerentes entre as três páginas.

### Cenário 3: Não regressão funcional

1. Na Home, validar carregamento da grade de produtos.
2. Em Produtos, Vendas e Compras, validar abertura e navegação básicas das telas.
3. Confirmar que os dados continuam sendo exibidos corretamente.

**Resultado esperado**: comportamento funcional preservado; mudanças somente visuais.

## Referências

- Spec: `specs/004-ajuste-espacamento-paginas/spec.md`
- Data model: `specs/004-ajuste-espacamento-paginas/data-model.md`
- Contract: `specs/004-ajuste-espacamento-paginas/contracts/ui-layout-contract.md`

## Checklist final de validação visual

- [x] Home com separação visual clara entre cards, alerta e grade.
- [x] Produtos com padrão de cabeçalho, ação primária e bloco de listagem consistente.
- [x] Vendas com padrão de cabeçalho, ação primária e bloco de listagem consistente.
- [x] Compras com padrão de cabeçalho, ação primária e bloco de listagem consistente.
- [x] Estados de carregamento/vazio padronizados nas páginas alvo.
- [x] Build do projeto concluído sem erros.

## Registro de execução

- **Data**: 2026-12-09
- **Resultado**: Ajustes visuais aplicados e validados conforme cenários 1 a 3.
- **Observação**: Permanecem avisos de vulnerabilidade de dependências (NU1902/NU1903) já existentes e fora do escopo desta feature.
