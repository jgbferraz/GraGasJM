# Data Model: Correção das migrações EF Core

## Product Seed

Os registros iniciais existentes não mudam de identidade ou atributos.

| Id | Nome | Categoria | Preço venda | Preço compra | Estoque | Estoque mínimo |
|---|---|---|---:|---:|---:|---:|
| 1 | Botijão de Gás P13 | Combustível | 115.00 | 90.00 | 20 | 5 |
| 2 | Galão de Água Mineral 20L | Bebidas | 18.00 | 12.00 | 30 | 10 |
| 3 | Saco de Carvão | Carvão | 25.00 | 16.00 | 15 | 5 |

## DataCadastro determinístico

Para preservar a migration inicial:

- Produto 1: `2026-06-08 15:01:36.1598555`
- Produto 2: `2026-06-08 15:01:36.1598561`
- Produto 3: `2026-06-08 15:01:36.1598565`

Os valores serão escritos como construções estáticas de `DateTime` em
`OnModelCreating`, não como chamadas ao relógio da máquina.

## Relacionamentos

Não há alteração planejada em relações, entidades, precisão monetária,
delete behavior ou índices.
