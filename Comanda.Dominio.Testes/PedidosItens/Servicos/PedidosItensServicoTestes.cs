
using Comanda.Dominio.PedidosItens.Comandos;
using Comanda.Dominio.PedidosItens.Entidades;
using Comanda.Dominio.PedidosItens.Repositorios.Interfaces;
using Comanda.Dominio.PedidosItens.Servicos;
using Comanda.Dominio.Produtos.Comandos;
using Comanda.Dominio.Produtos.Entidades;
using Comanda.Dominio.Produtos.Servicos.Interfaces;
using Comanda.Dominio.ProdutosVariacoes.Comandos;
using Comanda.Dominio.ProdutosVariacoes.Entidades;
using Comanda.Dominio.Utils.Enumeradores;
using FluentAssertions;
using NSubstitute;

namespace Comanda.Dominio.Testes.PedidosItens.Servicos
{
    public class PedidosItensServicoTestes
    {
        private readonly PedidoItemServico sut;
        private readonly IPedidoItemRepositorio pedidoItemRepositorioMock;
        private readonly IProdutoServico produtoServicoMock;

        public PedidosItensServicoTestes()
        {
            pedidoItemRepositorioMock = Substitute.For<IPedidoItemRepositorio>();
            produtoServicoMock = Substitute.For<IProdutoServico>();
            sut = new PedidoItemServico(pedidoItemRepositorioMock, produtoServicoMock);
        }

        private static PedidoItemComando CriarComando(int empresaId = 1,
                                                       int produtoId = 1,
                                                       int variacaoId = 1,
                                                       int quantidade = 2)
        {
            return new PedidoItemComando
            {
                PedidoId = 10,
                EmpresaId = empresaId,
                ProdutoId = produtoId,
                ProdutoVariacaoId = variacaoId,
                Quantidade = quantidade,
                Observacao = "Observação teste"
            };
        }

        private static Produto CriarProduto(int empresaId,
                                            StatusEnum status = StatusEnum.Ativo,
                                            SituacaoProdutoEnum situacao = SituacaoProdutoEnum.Disponivel,
                                            decimal preco = 42.90m,
                                            int variacaoId = 1,
                                            StatusEnum statusVariacao = StatusEnum.Ativo)
        {
            var produto = new Produto(new ProdutoComando
            {
                EmpresaId = empresaId,
                CategoriaId = 1,
                Nome = "Produto teste",
                Descricao = "Descrição teste",
                TempoPreparo = 30,
                Status = status,
                SituacaoProduto = situacao,
                DataCadastro = DateTime.Now,
                DataAlteracao = DateTime.Now
            });

            var variacao = new ProdutoVariacao(new ProdutoVariacaoComando
            {
                ProdutoId = 1,
                Descricao = "Pequena",
                Preco = preco,
                Ordem = 1,
                Status = statusVariacao,
                DataCadastro = DateTime.Now,
                DataAlteracao = DateTime.Now
            });

            typeof(ProdutoVariacao).GetProperty(nameof(ProdutoVariacao.Id))!
                .SetValue(variacao, variacaoId);

            produto.ProdutoVariacao.Add(variacao);

            return produto;
        }

        public class InserirAsyncMetodo : PedidosItensServicoTestes
        {
            [Fact]
            public async Task Quando_ItensForemValidos_Espero_ItemsInseridos()
            {
                var comando = CriarComando(empresaId: 1, quantidade: 2);
                var comandos = new List<PedidoItemComando> { comando };
                var produto = CriarProduto(empresaId: 1, preco: 42.90m);

                produtoServicoMock.RecuperarComVariacoesAsync(comando.ProdutoId, 
                                                              comando.EmpresaId, 
                                                              Arg.Any<CancellationToken>())
                                  .Returns(produto);

                pedidoItemRepositorioMock
                    .InserirAsync(Arg.Any<List<PedidoItem>>(), Arg.Any<CancellationToken>())
                    .Returns(callInfo =>
                    {
                        var entidades = callInfo.ArgAt<List<PedidoItem>>(0);
                        return Task.FromResult<IEnumerable<PedidoItem>>(entidades);
                    });

                var resultado = await sut.InserirAsync(comandos, CancellationToken.None);

                var item = resultado.Should().ContainSingle().Subject;
                item.PedidoId.Should().Be(comando.PedidoId);
                item.ProdutoId.Should().Be(comando.ProdutoId);
                item.Quantidade.Should().Be(comando.Quantidade);
                item.ValorUnitario.Should().Be(42.90m);
                item.ValorTotal.Should().Be(85.80m);
                item.Observacao.Should().Be(comando.Observacao);

                await pedidoItemRepositorioMock.Received(1)
                    .InserirAsync(Arg.Any<List<PedidoItem>>(), Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_ProdutoNaoPertencerEmpresa_Espero_ArgumentException()
            {
                var comando = CriarComando(empresaId: 1);
                var produto = CriarProduto(empresaId: 2);

                produtoServicoMock.RecuperarComVariacoesAsync(comando.ProdutoId, 
                                                              comando.EmpresaId, 
                                                              Arg.Any<CancellationToken>())
                                  .Returns(produto);

                Func<Task> act = () => sut.InserirAsync([comando], CancellationToken.None);

                await act.Should()
                    .ThrowAsync<ArgumentException>()
                    .WithMessage("Produto inválido para a empresa informada!");

                await pedidoItemRepositorioMock.DidNotReceive()
                    .InserirAsync(Arg.Any<List<PedidoItem>>(), Arg.Any<CancellationToken>());
            }

            [Theory]
            [InlineData(StatusEnum.Inativo)]
            [InlineData(StatusEnum.Bloqueado)]
            public async Task Quando_ProdutoNaoEstiverAtivo_Espero_ArgumentException(StatusEnum status)
            {
                var comando = CriarComando(empresaId: 1);
                var produto = CriarProduto(empresaId: 1, status: status);

                produtoServicoMock.RecuperarComVariacoesAsync(comando.ProdutoId, 
                                                              comando.EmpresaId, 
                                                              Arg.Any<CancellationToken>())
                                  .Returns(produto);

                Func<Task> act = () => sut.InserirAsync([comando], CancellationToken.None);

                await act.Should()
                    .ThrowAsync<ArgumentException>()
                    .WithMessage("Não é possível gerar venda para o produto 1. Verifique o status e a situação do produto para prosseguir!");
            }

            [Fact]
            public async Task Quando_ProdutoNaoEstiverDisponivel_Espero_ArgumentException()
            {
                var comando = CriarComando(empresaId: 1);
                var produto = CriarProduto(empresaId: 1,
                                           situacao: SituacaoProdutoEnum.Indisponivel);

                produtoServicoMock.RecuperarComVariacoesAsync(comando.ProdutoId, 
                                                              comando.EmpresaId, 
                                                              Arg.Any<CancellationToken>())
                                  .Returns(produto);

                Func<Task> act = () => sut.InserirAsync([comando], CancellationToken.None);

                await act.Should()
                    .ThrowAsync<ArgumentException>()
                    .WithMessage("Não é possível gerar venda para o produto 1. Verifique o status e a situação do produto para prosseguir!");
            }

            [Fact]
            public async Task Quando_VariacaoNaoPertencerProduto_Espero_ArgumentException()
            {
                var comando = CriarComando(empresaId: 1, variacaoId: 99);
                var produto = CriarProduto(empresaId: 1);

                produtoServicoMock.RecuperarComVariacoesAsync(comando.ProdutoId, 
                                                              comando.EmpresaId,
                                                              Arg.Any<CancellationToken>())
                                  .Returns(produto);

                Func<Task> act = () => sut.InserirAsync([comando], CancellationToken.None);

                await act.Should()
                    .ThrowAsync<ArgumentException>()
                    .WithMessage("Variação informada não encontrada para o produto 1.");
            }

            [Theory]
            [InlineData(0)]
            [InlineData(-1)]
            public async Task Quando_QuantidadeForInvalida_Espero_Exception(int quantidade)
            {
                var comando = CriarComando(empresaId: 1, quantidade: quantidade);
                var produto = CriarProduto(empresaId: 1);

                produtoServicoMock.RecuperarComVariacoesAsync(comando.ProdutoId, 
                                                              comando.EmpresaId,
                                                              Arg.Any<CancellationToken>())
                                  .Returns(produto);

                Func<Task> act = () => sut.InserirAsync([comando], CancellationToken.None);

                await act.Should()
                    .ThrowAsync<Exception>()
                    .WithMessage("A quantidade não pode ser negativa ou igual a zero!");
            }

            [Fact]
            public async Task Quando_EmpresaNaoForInformada_Espero_ItemInseridoSemValidacaoDeEmpresa()
            {
                var comando = CriarComando(empresaId: 0);
                var produto = CriarProduto(empresaId: 2);

                produtoServicoMock.RecuperarComVariacoesAsync(comando.ProdutoId, 
                                                              comando.EmpresaId, 
                                                              Arg.Any<CancellationToken>())
                                  .Returns(produto);

                pedidoItemRepositorioMock
                    .InserirAsync(Arg.Any<List<PedidoItem>>(), Arg.Any<CancellationToken>())
                    .Returns(callInfo =>
                    {
                        var entidades = callInfo.ArgAt<List<PedidoItem>>(0);
                        return Task.FromResult<IEnumerable<PedidoItem>>(entidades);
                    });

                var resultado = await sut.InserirAsync([comando], CancellationToken.None);

                resultado.Should().ContainSingle();
            }

            [Fact]
            public async Task Quando_ListaEstiverVazia_Espero_ListaVazia()
            {
                var comandos = new List<PedidoItemComando>();

                pedidoItemRepositorioMock
                    .InserirAsync(Arg.Any<List<PedidoItem>>(), Arg.Any<CancellationToken>())
                    .Returns(callInfo =>
                    {
                        var entidades = callInfo.ArgAt<List<PedidoItem>>(0);
                        return Task.FromResult<IEnumerable<PedidoItem>>(entidades);
                    });

                var resultado = await sut.InserirAsync(comandos, CancellationToken.None);

                resultado.Should().BeEmpty();
            }
        }
    }
}
