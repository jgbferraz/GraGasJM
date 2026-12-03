# Guia de instalação do Spec Kit

Este guia prepara o Spec Kit para o repositório GraGasJM no Windows.

Antes de configurar ou implementar, leia
[AGENTS.md](../../AGENTS.md). Ele centraliza a arquitetura, as regras de
negócio e o fluxo de trabalho esperado por agentes e desenvolvedores.

## Pré-requisitos

- Git instalado e configurado;
- .NET 10 SDK instalado;
- Python 3.11 ou superior;
- `uv` instalado;
- VS Code ou outro ambiente compatível;
- acesso à linha de comando PowerShell.

Confirme o ambiente:

```powershell
git --version
dotnet --version
python --version
uv --version
```

Se `uv` não estiver disponível, consulte o método oficial de instalação do
projeto Spec Kit antes de continuar.

## Instalar o Spec Kit

Instale a ferramenta:

```powershell
uv tool install specify-cli
specify --version
```

Se o comando `specify` não estiver no `PATH`, reinicie o terminal e confirme o
diretório de instalação do `uv`.

## Inicializar na raiz do projeto

Abra o terminal na raiz do repositório:

```powershell
cd C:\Users\jgbfe\source\repos\GraGasJM
specify init .
```

Se a versão instalada não aceitar `.` como argumento, execute `specify init`
diretamente na raiz e siga o assistente.

O inicializador pode criar arquivos e diretórios próprios da versão instalada,
como templates ou scripts. Não aceite uma constituição genérica sem revisar o
conteúdo.

## Configurar a constituição

Use [CONSTITUTION_TEMPLATE.md](CONSTITUTION_TEMPLATE.md) como fonte para criar
ou atualizar o arquivo de constituição gerado pelo Spec Kit.

A constituição deve registrar:

- arquitetura em camadas;
- separação de casos de uso;
- regras de estoque;
- política de preço;
- padrão de testes;
- padrão de persistência;
- formato de especificação.

Não copie os nomes de outro projeto. Todos os exemplos desta pasta usam
GraGasJM, seus projetos `GRAGAZ*` e o namespace `GraGasJM`.

## Criar a primeira especificação

Comece pela venda com vários itens:

```text
specify /speckit.specify "Criar registro de venda com múltiplos itens,
validar estoque, aplicar o desconto P13 em dinheiro ou PIX e registrar tudo
em uma única transação"
```

Use [EXAMPLE_FIRST_SPEC.md](EXAMPLE_FIRST_SPEC.md) para revisar o resultado.
Complete requisitos e critérios de aceitação antes da implementação.

## Gerar o plano

Quando a especificação estiver aprovada, peça o plano:

```text
specify /speckit.plan --feature specs/feature-001
```

O plano deve citar os arquivos reais:

- `GRAGAZApplication/Vendas/CriarVendaUseCase.cs`;
- `GRAGAZApplication/Vendas/CriarVendaCommand.cs`;
- `GRAGAZApplication/Vendas/VendaPricingPolicy.cs`;
- `GRAGAZInfrastructure/Data/ApplicationDbContext.cs`;
- `GRAGAZInfrastructure/Repositories/UnitOfWork.cs`;
- `GRAGAZBlazor/Pages/VendaForm.razor`;
- `tests/GraGasJM.Application.Tests`.

## Implementar

Peça a implementação somente depois de aprovar:

1. especificação;
2. regras de negócio;
3. plano técnico;
4. plano de testes.

Depois da implementação, execute o menor teste que cobre a mudança. Para uma
mudança apenas documental, não execute testes de código.

## Estrutura recomendada

```text
.spec/InstacaoSetupSDD/       Documentação de adoção e contexto
.specify/memory/             Constituição reconhecida pelo Spec Kit
specs/<feature>/             Especificação de cada feature
  spec.md
  plan.md
  research.md
  tasks.md
```

As pastas `.specify` e `specs` devem ficar no repositório. A pasta
`.spec/InstacaoSetupSDD` documenta o processo e fornece contexto ao projeto.

## Verificação

Use os comandos disponíveis na versão instalada. Exemplos comuns:

```powershell
specify --help
specify --version
```

Não presumir que todos os comandos antigos funcionam. Versões diferentes podem
usar nomes de prompts ou parâmetros distintos.

## Checklist final

- [ ] Python, uv e Spec Kit estão instalados.
- [ ] O terminal está na raiz de GraGasJM.
- [ ] O Spec Kit foi inicializado no repositório.
- [ ] A constituição usa as regras deste projeto.
- [ ] A primeira especificação usa nomes reais.
- [ ] Os planos apontam para os projetos reais.
- [ ] Os testes cobrem regras positivas e negativas.
