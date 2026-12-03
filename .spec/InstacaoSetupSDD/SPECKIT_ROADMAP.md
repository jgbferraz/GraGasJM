# Roteiro de adoção

## Fase 1: contexto

Objetivo: alinhar a documentação ao projeto.

1. Validar `PROJECT_CONTEXT.md`.
2. Validar `CONSTITUTION_TEMPLATE.md`.
3. Corrigir nomes de projetos e caminhos.
4. Confirmar regras reais no código.

Resultado: base documental confiável.

## Fase 2: configuração

Objetivo: preparar o Spec Kit no repositório.

1. Instalar Python, uv e `specify-cli`.
2. Inicializar o Spec Kit na raiz.
3. Criar `.specify/memory/constitution.md`.
4. Conferir a instalação com `specify --help`.

Resultado: ferramenta pronta sem misturar documentação pessoal e do projeto.

## Fase 3: piloto

Objetivo: aplicar SDD a uma feature real.

1. Criar especificação da venda com múltiplos itens.
2. Aprovar requisitos e regras.
3. Gerar plano técnico.
4. Criar tarefas.
5. Implementar em pequenas etapas.
6. Executar testes focados.

Resultado: aprendizado com baixo risco.

## Fase 4: consolidação

Objetivo: repetir o processo em outras features.

Próximas candidates:

- alerta de estoque mínimo;
- edição de compra;
- cancelamento de venda;
- relatório de vendas;
- dashboard financeiro;
- filtros e buscas.

Antes de iniciar, aproxime a especificação das regras já implementadas.

## Fase 5: melhoria contínua

Objetivo: manter a documentação útil.

- revisar a constituição a cada mudança arquitetural;
- remover especificações obsoletas;
- registrar decisões que afetam várias features;
- manter exemplos com nomes reais;
- usar uma versão estável do Spec Kit no projeto.
