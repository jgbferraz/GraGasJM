# Research: Refinamento de espaçamento e consistência visual

## Decisão 1: Aplicar escala de espaçamento previsível entre blocos do dashboard

- **Decision**: Usar uma escala consistente de espaçamentos verticais entre cards, alertas e grade para eliminar sensação de elementos “colados”.
- **Rationale**: O problema principal reportado é hierarquia visual; espaçamento consistente resolve leitura sem alterar comportamento.
- **Alternatives considered**:
  - Ajustes pontuais por página com valores arbitrários (rejeitado por aumentar inconsistência futura).
  - Reestruturação completa da UI (rejeitado por risco e escopo maior que a necessidade imediata).

## Decisão 2: Reforçar componentes Syncfusion com classes de estilo compartilhadas

- **Decision**: Manter Syncfusion para cards, mensagens e grids, aplicando classes comuns para aparência profissional e uniforme.
- **Rationale**: Reaproveita componentes já adotados no projeto, reduz regressão funcional e acelera convergência visual.
- **Alternatives considered**:
  - Substituir componentes existentes por outros widgets (rejeitado por custo alto e risco funcional).
  - Estilização isolada em cada página (rejeitado por manutenção difícil).

## Decisão 3: Usar Bootstrap utilitário como apoio de layout, sem depender de estilos inline

- **Decision**: Padronizar pequenos ajustes estruturais com utilitários Bootstrap (espaçamento/alinhamento) combinados com CSS central.
- **Rationale**: Simplifica markup, melhora legibilidade do Razor e evita duplicação de CSS local.
- **Alternatives considered**:
  - CSS inline e estilos por componente (rejeitado por baixa escalabilidade e difícil revisão).
  - Novo framework visual adicional (rejeitado por complexidade desnecessária).

## Decisão 4: Preservar camada de negócio e foco exclusivo em UX visual

- **Decision**: Limitar mudanças a `GRAGAZBlazor` (páginas e estilos), sem alterações em domínio, casos de uso e persistência.
- **Rationale**: Atende o objetivo de baixo risco com melhoria perceptível da interface.
- **Alternatives considered**:
  - Aproveitar para refatorar regras de aplicação em paralelo (rejeitado por ampliar escopo e risco).
