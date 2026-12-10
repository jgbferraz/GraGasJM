# Feature Specification: Correção das migrações EF Core

**Feature Branch**: `002-correcao-migracoes-efcore`

**Created**: 2026-12-07

**Status**: Draft

**Input**: User description: "Corrigir a exceção do EF Core relacionada a PendingModelChangesWarning e permitir que as migrações sejam mapeadas e aplicadas corretamente na camada de infraestrutura."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Inicialização segura do aplicativo (Priority: P1)

Como operador da revenda, quero iniciar o sistema sem exceções de migração, para
que o catálogo, as compras e as vendas fiquem disponíveis normalmente.

**Why this priority**: Sem inicialização bem-sucedida, nenhum fluxo do sistema
pode ser usado.

**Independent Test**: Iniciar o aplicativo com o banco SQLite existente e
confirmar que a tela inicial é carregada sem uma exceção de modelo pendente.

**Acceptance Scenarios**:

1. **Given** um banco SQLite com a migração inicial registrada, **When** o
   aplicativo inicia, **Then** as migrações pendentes são aplicadas ou
   confirmadas sem lançar `PendingModelChangesWarning`.
2. **Given** um banco já atualizado, **When** o aplicativo inicia novamente,
   **Then** não ocorre alteração redundante, duplicação ou remoção de dados.

---

### User Story 2 - Dados iniciais estáveis (Priority: P2)

Como responsável pelos dados do sistema, quero que os produtos iniciais tenham
informações estáveis, para que o modelo não seja interpretado como diferente a
cada inicialização.

**Why this priority**: O modelo atual usa valores de cadastro dinâmicos durante
a definição dos dados iniciais, fazendo o EF Core gerar um modelo variável.

**Independent Test**: Reconstruir o modelo várias vezes e comparar o resultado
dos dados iniciais dos produtos P13, galão de água e carvão.

**Acceptance Scenarios**:

1. **Given** o produto P13 na seed inicial, **When** o modelo é construído em
   duas execuções diferentes, **Then** todos os atributos de seed permanecem
   iguais.
2. **Given** os três produtos iniciais, **When** o modelo é reconstruído,
   **Then** nenhum atributo de seed recebe um horário ou identificador novo.

---

### User Story 3 - Migração revisável e persistente (Priority: P3)

Como desenvolvedor responsável pela infraestrutura, quero que uma nova migração
seja gerada e revisada na pasta de migrations, para que alterações de modelo
sejam rastreáveis e aplicáveis.

**Why this priority**: A migração precisa ser explicitamente registrada no
projeto e preservada no snapshot do modelo.

**Independent Test**: Gerar a migração na infraestrutura e revisar a operação
produzida, a seed afetada e o snapshot resultante.

**Acceptance Scenarios**:

1. **Given** o modelo corrigido, **When** a migração é gerada, **Then** uma nova
   migration é criada na infraestrutura e registra as diferenças relevantes.
2. **Given** uma migração recém-gerada, **When** o desenvolvedor a revisa,
   **Then** não há alteração acidental de regras de domínio, estoque ou relações
   fora do objetivo.

---

### Edge Cases

- Quando o banco já contém os três produtos iniciais, a correção não deve
  criar uma segunda cópia deles.
- Quando uma migration foi aplicada parcialmente, o processo não deve exigir
  exclusão manual do banco principal.
- Quando o modelo e a snapshot não estiverem sincronizados, a aplicação deve
  indicar a divergência para correção em vez de silenciosamente suprimir o
  aviso.
- Quando os dados iniciais forem alterados no futuro, os novos valores devem
  continuar determinísticos.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: O sistema MUST remover toda variação temporal da definição dos
  dados iniciais dos produtos.
- **FR-002**: Os dados iniciais dos produtos MUST conservar IDs, nomes,
  categorias, descrições, preços, estoque, estoque mínimo e estado ativo.
- **FR-003**: Os dados iniciais dos produtos MUST receber uma representação
  estável que não dependa do horário da máquina.
- **FR-004**: A infraestrutura MUST registrar a nova migration no histórico
  EF Core e atualizar o snapshot do modelo.
- **FR-005**: A migration gerada MUST conter somente alterações necessárias
  para corrigir o modelo e os dados iniciais.
- **FR-006**: A inicialização MUST aplicar ou validar migrações pendentes sem
  lançar `PendingModelChangesWarning`.
- **FR-007**: Bancos já existentes MUST permanecer utilizáveis sem duplicar os
  produtos iniciais.
- **FR-008**: A correção MUST NOT alterar regras de compra, venda, preço ou
  estoque fora da atualização necessária do modelo.
- **FR-009**: A solução MUST NOT suprimir o aviso de modelo pendente; ela deve
  corrigir a causa determinística do aviso.

### Key Entities *(include if feature involves data)*

- **Produto seed**: Registro inicial de P13, galão de água mineral de 20 litros
  ou saco de carvão. Possui identidade, atributos comerciais e estoque inicial.
- **Snapshot do modelo**: Representação persistida pelo EF Core do modelo
  conhecido na última migration.
- **Migração**: Registro histórico de mudanças aplicáveis ao banco SQLite.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A inicialização de 10 execuções consecutivas no mesmo banco não
  produz nenhuma exceção `PendingModelChangesWarning`.
- **SC-002**: Os três produtos iniciais continuam com os mesmos IDs em uma
  instalação já existente e não são duplicados após reiniciar.
- **SC-003**: Nenhuma regra de compra ou venda é alterada por esta correção,
  validada por teste focado da solução.
- **SC-004**: Uma nova migração é registrada e o processo de build conclui sem
  erros.
- **SC-005**: O primeiro operador consegue iniciar o aplicativo e acessar a
  tela inicial após a migration, sem intervenção técnica adicional.

## Assumptions

- O banco SQLite principal é `GRAGAZBlazor/App_Data/gragas.db`.
- A migração inicial já existe e representa o schema atual.
- Os dados seed dos três produtos devem continuar presentes em instalações
  novas e existentes.
- Uma data fixa e sem dependência do relógio da máquina é suficiente para
  estabilizar o atributo de cadastro dos produtos seed.
- O contexto EF Core ativo pertence à camada de infraestrutura.
- A correção não cria novas entidades nem altera relações existentes.
