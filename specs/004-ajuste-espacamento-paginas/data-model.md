# Data Model: Refinamento de espaçamento e consistência visual

## Overview

Esta feature não introduz entidades de persistência. O modelo abaixo descreve apenas entidades de interface (view-model conceitual) para guiar consistência visual.

## Entities

### 1. ScreenSection

- **Description**: Bloco visual principal de uma página operacional.
- **Fields**:
  - `id` (string): identificador da seção (`header`, `kpi-cards`, `alert`, `grid`).
  - `title` (string): título exibido da seção.
  - `spacingTop` (enum: `none|xs|sm|md|lg`): espaçamento antes da seção.
  - `spacingBottom` (enum: `none|xs|sm|md|lg`): espaçamento após a seção.
  - `state` (enum: `default|loading|empty|warning|success`): estado visual da seção.
- **Validation Rules**:
  - Deve ter `id` único por página.
  - `state` deve mapear para uma linguagem visual consistente entre páginas.

### 2. AlertBlock

- **Description**: Componente de mensagem contextual (estoque mínimo ou confirmação).
- **Fields**:
  - `severity` (enum: `info|success|warning|error`)
  - `message` (string)
  - `relatedSection` (string): seção com a qual o alerta se relaciona.
  - `marginBefore` (enum: `sm|md|lg`)
  - `marginAfter` (enum: `sm|md|lg`)
- **Validation Rules**:
  - Deve haver separação vertical explícita antes e depois do alerta.
  - Mensagens devem permanecer em português claro.

### 3. PageVisualTemplate

- **Description**: Estrutura padrão compartilhada para Home, Produtos, Vendas e Compras.
- **Fields**:
  - `pageName` (enum: `Home|Produtos|Vendas|Compras`)
  - `hasHeader` (boolean)
  - `hasPrimaryActionArea` (boolean)
  - `hasContentCard` (boolean)
  - `hasDataGrid` (boolean)
  - `supportsResponsiveLayout` (boolean)
- **Validation Rules**:
  - Todas as páginas alvo devem cumprir os campos obrigatórios de template.
  - A ordem de apresentação deve manter previsibilidade para o usuário.

## Relationships

- `PageVisualTemplate` 1:N `ScreenSection`
- `ScreenSection` 1:0..1 `AlertBlock`

## State Transitions

- `ScreenSection.state`: `loading` → `default|empty`
- `AlertBlock.severity`: `warning` quando há estoque baixo; `success` quando não há pendências
