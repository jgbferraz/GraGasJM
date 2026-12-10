# Research: FrontEnd visual moderno

## Decision

Adotar um padrão visual unificado com foco em dashboard, cartões de resumo,
hierarquia clara de conteúdo e consistência de ações entre telas.

## Rationale

A aplicação já é funcional, mas o usuário percebe inconsistência entre páginas.
Padronização visual melhora confiança, reduz erro operacional por confusão de
interface e aumenta percepção profissional sem risco de alterar regras de
negócio.

## Alternatives considered

### Reestilizar apenas uma tela

Rejeitada. Melhoraria parcialmente, mas manteria inconsistência entre fluxos.

### Redesenhar totalmente navegação e componentes

Rejeitada na fase atual. Maior risco e maior impacto para um projeto em
evolução inicial.

### Melhorar visual por etapas com padrão comum

Aprovada. Entrega de baixo risco, reversível, com ganho claro de UX e sem
dependência de mudança de domínio.

## Practical direction

- Criar padrão visual compartilhado.
- Aplicar primeiro em Dashboard, Vendas, Compras e Produtos.
- Melhorar estados de interface (carregamento, vazio, erro).
- Garantir responsividade adequada para uso operacional diário.
