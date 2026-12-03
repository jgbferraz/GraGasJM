# Resumo executivo

## Decisão

Adotar SDD no GraGasJM de forma incremental.

## Motivo

O projeto já possui regras de domínio distribuídas entre casos de uso,
políticas, entidades e interface. A especificação antes da implementação ajuda
a evitar divergências sobre estoque, preço e transações.

## Contexto adotado

- plataforma: .NET 10 e Blazor Server;
- persistência: SQLite e Entity Framework Core;
- arquitetura: interface, aplicação, domínio e infraestrutura;
- aplicação: revenda familiar;
- domínio inicial: produtos, compras e vendas;
- primeiro piloto: venda com múltiplos itens.

## Onde colocar cada conteúdo

| Tipo | Local |
| --- | --- |
| Contexto permanente do projeto | Repositório |
| Constituição | Repositório |
| Especificações de features | Repositório |
| Documentação de instalação | Repositório |
| Preferências pessoais | Configuração do usuário |

## Documentação criada

- ponto de entrada;
- contexto técnico;
- constituição;
- guia de instalação;
- referência rápida;
- exemplo de especificação;
- análise de viabilidade;
- roteiro;
- índice.

## Próxima ação

1. Revisar o contexto real.
2. Inicializar o Spec Kit no repositório.
3. Criar a constituição versionada.
4. Especificar o registro de venda com múltiplos itens.
5. Implementar e testar o piloto.
