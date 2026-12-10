# Data Model: FrontEnd visual moderno

## UI Domain Objects (sem alteração de persistência)

### ScreenSection

- **Descrição**: Bloco visual de uma página (cabeçalho, resumo, conteúdo,
  ações).
- **Campos-chave**:
  - título
  - subtítulo opcional
  - prioridade visual (alta/média/baixa)
  - estado (normal, vazio, carregando, erro)

### SummaryCard

- **Descrição**: Cartão de resumo exibido no dashboard e/ou topo de listagens.
- **Campos-chave**:
  - rótulo
  - valor principal
  - descrição curta
  - estilo semântico (informativo, positivo, alerta)

### ActionGroup

- **Descrição**: Conjunto padronizado de ações de página ou linha.
- **Campos-chave**:
  - ação primária
  - ações secundárias
  - ordem de exibição
  - estado habilitado/desabilitado

## Relationships

- Uma `ScreenSection` pode conter zero ou muitos `SummaryCard`.
- Uma `ScreenSection` pode conter um `ActionGroup`.
- `ActionGroup` padroniza comportamento visual em telas e tabelas.

## Validation rules

- Toda tela principal deve conter seção de cabeçalho e ação primária explícita.
- Toda lista deve exibir estado vazio padronizado quando não houver dados.
- Todo estado de erro deve ser visível e legível sem ocultar ações de retorno.
