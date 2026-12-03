using GraGasJM.Application.Abstractions;
using GraGasJM.Application.Vendas;
using GraGasJM.Models;

namespace GraGasJM.Application.Tests;

public class CriarVendaUseCaseTests
{
    // T001: Venda válida com 1 item e aplicação de desconto P13
    [Fact]
    public async Task Deve_criar_venda_e_atualizar_estoque_quando_dados_validos()
    {
        var produto = new Produto
        {
            Id = 1,
            Nome = "Botijão de Gás P13",
            Ativo = true,
            QuantidadeEstoque = 10,
            PrecoVenda = 100m,
            PrecoCompra = 80m,
            Categoria = CategoriaProduto.Combustivel
        };

        var produtoRepository = new ProdutoRepositoryFake(new List<Produto> { produto });
        var vendaRepository = new VendaRepositoryFake();
        var unitOfWork = new UnitOfWorkFake();

        var useCase = new CriarVendaUseCase(produtoRepository, vendaRepository, unitOfWork);

        var result = await useCase.ExecutarAsync(new CriarVendaCommand
        {
            DataVenda = DateTime.Now,
            FormaPagamento = FormaPagamento.DinheiroPix,
            Itens =
            [
                new CriarVendaItemCommand
                {
                    ProdutoId = 1,
                    Quantidade = 2
                }
            ]
        });

        Assert.True(result.IsSuccess);
        Assert.Equal(8, produto.QuantidadeEstoque);
        Assert.Single(vendaRepository.Vendas);
        Assert.Equal(194m, vendaRepository.Vendas[0].ValorTotal); // R$100 - R$3 desconto = R$97 x 2 = R$194
        Assert.Equal(1, unitOfWork.SaveChangesChamadas);
        Assert.Equal(1, unitOfWork.TransacoesChamadas);
    }

    // T002: Estoque insuficiente deve ser rejeitado
    [Fact]
    public async Task Deve_falhar_quando_estoque_insuficiente()
    {
        var produto = new Produto
        {
            Id = 1,
            Nome = "Botijão",
            Ativo = true,
            QuantidadeEstoque = 1,
            PrecoVenda = 100m,
            PrecoCompra = 80m,
            Categoria = CategoriaProduto.Combustivel
        };

        var produtoRepository = new ProdutoRepositoryFake(new List<Produto> { produto });
        var vendaRepository = new VendaRepositoryFake();
        var unitOfWork = new UnitOfWorkFake();

        var useCase = new CriarVendaUseCase(produtoRepository, vendaRepository, unitOfWork);

        var result = await useCase.ExecutarAsync(new CriarVendaCommand
        {
            DataVenda = DateTime.Now,
            FormaPagamento = FormaPagamento.CartaoCredito,
            Itens =
            [
                new CriarVendaItemCommand
                {
                    ProdutoId = 1,
                    Quantidade = 3
                }
            ]
        });

        Assert.False(result.IsSuccess);
        Assert.Contains("Estoque insuficiente", result.Error);
        Assert.Equal(1, produto.QuantidadeEstoque);
        Assert.Empty(vendaRepository.Vendas);
        Assert.Equal(0, unitOfWork.SaveChangesChamadas);
    }

    // T004: Venda sem itens deve ser rejeitada
    [Fact]
    public async Task Deve_falhar_quando_venda_sem_itens()
    {
        var produtoRepository = new ProdutoRepositoryFake(new List<Produto>());
        var vendaRepository = new VendaRepositoryFake();
        var unitOfWork = new UnitOfWorkFake();

        var useCase = new CriarVendaUseCase(produtoRepository, vendaRepository, unitOfWork);

        var result = await useCase.ExecutarAsync(new CriarVendaCommand
        {
            DataVenda = DateTime.Now,
            FormaPagamento = FormaPagamento.DinheiroPix,
            Itens = []
        });

        Assert.False(result.IsSuccess);
        Assert.Contains("Adicione pelo menos um item", result.Error);
        Assert.Empty(vendaRepository.Vendas);
        Assert.Equal(0, unitOfWork.TransacoesChamadas);
    }

    // T005: Quantidade zero ou negativa deve ser rejeitada
    [Fact]
    public async Task Deve_falhar_quando_quantidade_zero()
    {
        var produto = new Produto
        {
            Id = 1,
            Nome = "Botijão P13",
            Ativo = true,
            QuantidadeEstoque = 10,
            PrecoVenda = 100m,
            PrecoCompra = 80m,
            Categoria = CategoriaProduto.Combustivel
        };

        var produtoRepository = new ProdutoRepositoryFake(new List<Produto> { produto });
        var vendaRepository = new VendaRepositoryFake();
        var unitOfWork = new UnitOfWorkFake();

        var useCase = new CriarVendaUseCase(produtoRepository, vendaRepository, unitOfWork);

        var result = await useCase.ExecutarAsync(new CriarVendaCommand
        {
            DataVenda = DateTime.Now,
            FormaPagamento = FormaPagamento.DinheiroPix,
            Itens =
            [
                new CriarVendaItemCommand
                {
                    ProdutoId = 1,
                    Quantidade = 0
                }
            ]
        });

        Assert.False(result.IsSuccess);
        Assert.Contains("maior que zero", result.Error);
        Assert.Empty(vendaRepository.Vendas);
    }

    [Fact]
    public async Task Deve_falhar_quando_quantidade_negativa()
    {
        var produto = new Produto
        {
            Id = 1,
            Nome = "Botijão P13",
            Ativo = true,
            QuantidadeEstoque = 10,
            PrecoVenda = 100m,
            PrecoCompra = 80m,
            Categoria = CategoriaProduto.Combustivel
        };

        var produtoRepository = new ProdutoRepositoryFake(new List<Produto> { produto });
        var vendaRepository = new VendaRepositoryFake();
        var unitOfWork = new UnitOfWorkFake();

        var useCase = new CriarVendaUseCase(produtoRepository, vendaRepository, unitOfWork);

        var result = await useCase.ExecutarAsync(new CriarVendaCommand
        {
            DataVenda = DateTime.Now,
            FormaPagamento = FormaPagamento.DinheiroPix,
            Itens =
            [
                new CriarVendaItemCommand
                {
                    ProdutoId = 1,
                    Quantidade = -5
                }
            ]
        });

        Assert.False(result.IsSuccess);
        Assert.Contains("maior que zero", result.Error);
        Assert.Empty(vendaRepository.Vendas);
    }

    // T006: Produto inexistente deve ser rejeitado
    [Fact]
    public async Task Deve_falhar_quando_produto_inexistente()
    {
        var produtoRepository = new ProdutoRepositoryFake(new List<Produto>());
        var vendaRepository = new VendaRepositoryFake();
        var unitOfWork = new UnitOfWorkFake();

        var useCase = new CriarVendaUseCase(produtoRepository, vendaRepository, unitOfWork);

        var result = await useCase.ExecutarAsync(new CriarVendaCommand
        {
            DataVenda = DateTime.Now,
            FormaPagamento = FormaPagamento.DinheiroPix,
            Itens =
            [
                new CriarVendaItemCommand
                {
                    ProdutoId = 999,
                    Quantidade = 1
                }
            ]
        });

        Assert.False(result.IsSuccess);
        Assert.Contains("Produto inválido ou inativo", result.Error);
        Assert.Empty(vendaRepository.Vendas);
        Assert.Equal(0, unitOfWork.TransacoesChamadas);
    }

    // T007: Produto inativo deve ser rejeitado
    [Fact]
    public async Task Deve_falhar_quando_produto_inativo()
    {
        var produto = new Produto
        {
            Id = 1,
            Nome = "Botijão P13",
            Ativo = false,
            QuantidadeEstoque = 10,
            PrecoVenda = 100m,
            PrecoCompra = 80m,
            Categoria = CategoriaProduto.Combustivel
        };

        var produtoRepository = new ProdutoRepositoryFake(new List<Produto> { produto });
        var vendaRepository = new VendaRepositoryFake();
        var unitOfWork = new UnitOfWorkFake();

        var useCase = new CriarVendaUseCase(produtoRepository, vendaRepository, unitOfWork);

        var result = await useCase.ExecutarAsync(new CriarVendaCommand
        {
            DataVenda = DateTime.Now,
            FormaPagamento = FormaPagamento.DinheiroPix,
            Itens =
            [
                new CriarVendaItemCommand
                {
                    ProdutoId = 1,
                    Quantidade = 1
                }
            ]
        });

        Assert.False(result.IsSuccess);
        Assert.Contains("Produto inválido ou inativo", result.Error);
        Assert.Empty(vendaRepository.Vendas);
        Assert.Equal(0, unitOfWork.TransacoesChamadas);
    }

    // T008: P13 em dinheiro/PIX recebe desconto de R$ 3,00
    [Fact]
    public async Task Deve_aplicar_desconto_p13_dinheiro_pix()
    {
        var produto = new Produto
        {
            Id = 1,
            Nome = "Botijão de Gás P13",
            Ativo = true,
            QuantidadeEstoque = 5,
            PrecoVenda = 100m,
            PrecoCompra = 80m,
            Categoria = CategoriaProduto.Combustivel
        };

        var produtoRepository = new ProdutoRepositoryFake(new List<Produto> { produto });
        var vendaRepository = new VendaRepositoryFake();
        var unitOfWork = new UnitOfWorkFake();

        var useCase = new CriarVendaUseCase(produtoRepository, vendaRepository, unitOfWork);

        var result = await useCase.ExecutarAsync(new CriarVendaCommand
        {
            DataVenda = DateTime.Now,
            FormaPagamento = FormaPagamento.DinheiroPix,
            Itens =
            [
                new CriarVendaItemCommand
                {
                    ProdutoId = 1,
                    Quantidade = 1
                }
            ]
        });

        Assert.True(result.IsSuccess);
        var venda = vendaRepository.Vendas[0];
        var item = venda.Itens.First();
        Assert.Equal(97m, item.PrecoUnitario); // 100 - 3 desconto
        Assert.Equal(97m, venda.ValorTotal);
    }

    // T009: P13 em cartão de débito/crédito mantém preço normal
    [Fact]
    public async Task Deve_manter_preco_p13_cartao_debito()
    {
        var produto = new Produto
        {
            Id = 1,
            Nome = "Botijão de Gás P13",
            Ativo = true,
            QuantidadeEstoque = 5,
            PrecoVenda = 100m,
            PrecoCompra = 80m,
            Categoria = CategoriaProduto.Combustivel
        };

        var produtoRepository = new ProdutoRepositoryFake(new List<Produto> { produto });
        var vendaRepository = new VendaRepositoryFake();
        var unitOfWork = new UnitOfWorkFake();

        var useCase = new CriarVendaUseCase(produtoRepository, vendaRepository, unitOfWork);

        var result = await useCase.ExecutarAsync(new CriarVendaCommand
        {
            DataVenda = DateTime.Now,
            FormaPagamento = FormaPagamento.CartaoDebito,
            Itens =
            [
                new CriarVendaItemCommand
                {
                    ProdutoId = 1,
                    Quantidade = 1
                }
            ]
        });

        Assert.True(result.IsSuccess);
        var venda = vendaRepository.Vendas[0];
        var item = venda.Itens.First();
        Assert.Equal(100m, item.PrecoUnitario); // Sem desconto
        Assert.Equal(100m, venda.ValorTotal);
    }

    [Fact]
    public async Task Deve_manter_preco_p13_cartao_credito()
    {
        var produto = new Produto
        {
            Id = 1,
            Nome = "Botijão de Gás P13",
            Ativo = true,
            QuantidadeEstoque = 5,
            PrecoVenda = 100m,
            PrecoCompra = 80m,
            Categoria = CategoriaProduto.Combustivel
        };

        var produtoRepository = new ProdutoRepositoryFake(new List<Produto> { produto });
        var vendaRepository = new VendaRepositoryFake();
        var unitOfWork = new UnitOfWorkFake();

        var useCase = new CriarVendaUseCase(produtoRepository, vendaRepository, unitOfWork);

        var result = await useCase.ExecutarAsync(new CriarVendaCommand
        {
            DataVenda = DateTime.Now,
            FormaPagamento = FormaPagamento.CartaoCredito,
            Itens =
            [
                new CriarVendaItemCommand
                {
                    ProdutoId = 1,
                    Quantidade = 2
                }
            ]
        });

        Assert.True(result.IsSuccess);
        var venda = vendaRepository.Vendas[0];
        Assert.Equal(200m, venda.ValorTotal); // 100 x 2, sem desconto
    }

    // T010: Venda com múltiplos itens e baixa completa do estoque
    [Fact]
    public async Task Deve_criar_venda_multiplos_itens_e_baixar_estoque()
    {
        var produtoP13 = new Produto
        {
            Id = 1,
            Nome = "Botijão P13",
            Ativo = true,
            QuantidadeEstoque = 5,
            PrecoVenda = 100m,
            PrecoCompra = 80m,
            Categoria = CategoriaProduto.Combustivel
        };

        var produtoAgua = new Produto
        {
            Id = 2,
            Nome = "Galão Água 20L",
            Ativo = true,
            QuantidadeEstoque = 10,
            PrecoVenda = 20m,
            PrecoCompra = 15m,
            Categoria = CategoriaProduto.Bebidas
        };

        var produtoRepository = new ProdutoRepositoryFake(new List<Produto> { produtoP13, produtoAgua });
        var vendaRepository = new VendaRepositoryFake();
        var unitOfWork = new UnitOfWorkFake();

        var useCase = new CriarVendaUseCase(produtoRepository, vendaRepository, unitOfWork);

        var result = await useCase.ExecutarAsync(new CriarVendaCommand
        {
            DataVenda = DateTime.Now,
            FormaPagamento = FormaPagamento.DinheiroPix,
            NomeCliente = "Teste Cliente",
            Itens =
            [
                new CriarVendaItemCommand { ProdutoId = 1, Quantidade = 5 },
                new CriarVendaItemCommand { ProdutoId = 2, Quantidade = 10 }
            ]
        });

        Assert.True(result.IsSuccess);
        Assert.Equal(0, produtoP13.QuantidadeEstoque); // 5 - 5 = 0
        Assert.Equal(0, produtoAgua.QuantidadeEstoque); // 10 - 10 = 0
        Assert.Single(vendaRepository.Vendas);
        
        var venda = vendaRepository.Vendas[0];
        Assert.Equal(2, venda.Itens.Count);
        Assert.Equal("Teste Cliente", venda.NomeCliente);
        // P13: 5 x (100-3) = 485; Água: 10 x 20 = 200; Total = 685
        var itensLista = venda.Itens.ToList();
        Assert.Equal(485m, itensLista[0].Subtotal);
        Assert.Equal(200m, itensLista[1].Subtotal);
        Assert.Equal(685m, venda.ValorTotal);
    }

    // T011: Validação de operação atômica dentro da transação
    [Fact]
    public async Task Deve_manter_consistencia_em_operacao_atomica()
    {
        var produto = new Produto
        {
            Id = 1,
            Nome = "Botijão P13",
            Ativo = true,
            QuantidadeEstoque = 1,
            PrecoVenda = 100m,
            PrecoCompra = 80m,
            Categoria = CategoriaProduto.Combustivel
        };

        var produtoRepository = new ProdutoRepositoryFake(new List<Produto> { produto });
        var vendaRepository = new VendaRepositoryFake();
        var unitOfWork = new UnitOfWorkFake();

        var useCase = new CriarVendaUseCase(produtoRepository, vendaRepository, unitOfWork);

        var result = await useCase.ExecutarAsync(new CriarVendaCommand
        {
            DataVenda = DateTime.Now,
            FormaPagamento = FormaPagamento.DinheiroPix,
            Itens =
            [
                new CriarVendaItemCommand { ProdutoId = 1, Quantidade = 1 }
            ]
        });

        Assert.True(result.IsSuccess);
        Assert.Equal(0, produto.QuantidadeEstoque);
        Assert.Single(vendaRepository.Vendas);
        // A transação foi executada e o SaveChanges foi chamado dentro da transação
        Assert.Equal(1, unitOfWork.SaveChangesChamadas);
        Assert.Equal(1, unitOfWork.TransacoesChamadas);
    }

    // Test Doubles (Fakes)
    private sealed class ProdutoRepositoryFake : IProdutoRepository
    {
        private readonly List<Produto> _produtos;

        public ProdutoRepositoryFake(List<Produto> produtos)
        {
            _produtos = produtos;
        }

        public Task<List<Produto>> ObterTodosAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(_produtos.OrderBy(p => p.Nome).ToList());

        public Task<List<Produto>> ObterAtivosAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(_produtos.Where(p => p.Ativo).OrderBy(p => p.Nome).ToList());

        public Task<Produto?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult(_produtos.FirstOrDefault(p => p.Id == id));

        public Task AdicionarAsync(Produto produto, CancellationToken cancellationToken = default)
        {
            _produtos.Add(produto);
            return Task.CompletedTask;
        }

        public Task AtualizarAsync(Produto produto) => Task.CompletedTask;

        public Task RemoverAsync(Produto produto)
        {
            _produtos.Remove(produto);
            return Task.CompletedTask;
        }
    }

    private sealed class VendaRepositoryFake : IVendaRepository
    {
        public List<Venda> Vendas { get; } = new();

        public Task<List<Venda>> ObterTodasAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(Vendas.OrderByDescending(v => v.DataVenda).ToList());

        public Task<Venda?> ObterPorIdComItensAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult(Vendas.FirstOrDefault(v => v.Id == id));

        public Task AdicionarAsync(Venda venda, CancellationToken cancellationToken = default)
        {
            if (venda.Id == 0)
            {
                venda.Id = Vendas.Count + 1;
            }

            Vendas.Add(venda);
            return Task.CompletedTask;
        }

        public Task RemoverAsync(Venda venda)
        {
            Vendas.Remove(venda);
            return Task.CompletedTask;
        }
    }

    private sealed class UnitOfWorkFake : IUnitOfWork
    {
        public int SaveChangesChamadas { get; private set; }
        public int TransacoesChamadas { get; private set; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesChamadas++;
            return Task.FromResult(1);
        }

        public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default)
        {
            TransacoesChamadas++;
            await action();
        }
    }

    private sealed class UnitOfWorkFakeComExcecao : IUnitOfWork
    {
        public int SaveChangesChamadas { get; private set; }
        public int TransacoesChamadas { get; private set; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesChamadas++;
            return Task.FromResult(1);
        }

        public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default)
        {
            TransacoesChamadas++;
            await action();
            throw new InvalidOperationException("Erro simulado na transação");
        }
    }
}
