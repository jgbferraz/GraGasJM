# Spec Kit no GraGasJM

Este pacote configura o processo de Spec-Driven Development para o projeto
GraGasJM.

## Como usar

1. Leia [o contexto técnico](PROJECT_CONTEXT.md).
2. Leia [a constituição](CONSTITUTION_TEMPLATE.md).
3. Instale o Spec Kit seguindo [o guia de setup](SPECKIT_SETUP_GUIDE.md).
4. Use [a referência rápida](SPECKIT_QUICK_REFERENCE.md) no dia a dia.
5. Modele a primeira feature usando [o exemplo de venda](EXAMPLE_FIRST_SPEC.md).

## Fluxo

```text
Especificação aprovada
        ↓
Plano técnico
        ↓
Tarefas de implementação
        ↓
Código e testes
        ↓
Validação contra os requisitos
        ↓
Commit no repositório
```

## Primeira feature recomendada

Use o registro de venda com múltiplos itens:

- vários produtos por venda;
- validação de estoque;
- validação de preço e quantidade;
- aplicação de desconto P13;
- persistência transacional;
- testes positivos e negativos.

## Estrutura no repositório

- `.spec/InstacaoSetupSDD`: documentação, contexto e exemplos de adoção;
- `.specify/memory`: constituição reconhecida pelo Spec Kit;
- `specs`: especificações versionadas por feature;
- `GRAGAZ*`: código da aplicação;
- `tests`: testes focados.

## O que o SDD não substitui

SDD não substitui testes, arquitetura ou validação técnica. Ele organiza
decisões antes da implementação e mantém os requisitos visíveis junto ao
código.
