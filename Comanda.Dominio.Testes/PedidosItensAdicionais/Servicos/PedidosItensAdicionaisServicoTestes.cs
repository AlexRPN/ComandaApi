using Comanda.Dominio.Adicionais.Comandos;
using Comanda.Dominio.Adicionais.Entidades;
using Comanda.Dominio.Adicionais.Servicos.Interfaces;
using Comanda.Dominio.PedidosItensAdicionais.Comandos;
using Comanda.Dominio.PedidosItensAdicionais.Entidades;
using Comanda.Dominio.PedidosItensAdicionais.Repositorios.Interfaces;
using Comanda.Dominio.PedidosItensAdicionais.Servicos;
using Comanda.Dominio.Utils.Enumeradores;
using FluentAssertions;
using NSubstitute;

namespace Comanda.Dominio.Testes.PedidosItensAdicionais.Servicos
{
    public class PedidosItensAdicionaisServicoTestes
    {
        private readonly PedidoItemAdicionalServico sut;
        private readonly IPedidoItemAdicionalRepositorio pedidoItemAdicionalRepositorioMock;
        private readonly IAdicionalServico adicionalServicoMock;

        public PedidosItensAdicionaisServicoTestes()
        {
            pedidoItemAdicionalRepositorioMock = Substitute.For<IPedidoItemAdicionalRepositorio>();
            adicionalServicoMock = Substitute.For<IAdicionalServico>();
            sut = new PedidoItemAdicionalServico(pedidoItemAdicionalRepositorioMock,
                                                  adicionalServicoMock);
        }

        private static PedidoItemAdicionalComando CriarComando(int pedidoItemId = 10,
                                                                int adicionalId = 1,
                                                                int quantidade = 2)
        {
            return new PedidoItemAdicionalComando
            {
                PedidoItemId = pedidoItemId,
                AdicionalId = adicionalId,
                Quantidade = quantidade
            };
        }

        private static Adicional CriarAdicional(int id,
                                                decimal valor = 5m,
                                                StatusEnum status = StatusEnum.Ativo)
        {
            var adicional = new Adicional(new AdicionalComando
            {
                GrupoAdicionalId = 1,
                Nome = "Adicional teste",
                Valor = valor,
                Status = status,
                DataCadastro = DateTime.Now,
                DataAlteracao = DateTime.Now
            });

            typeof(Adicional).GetProperty(nameof(Adicional.Id))!
                .SetValue(adicional, id);

            return adicional;
        }

        public class InserirAsyncMetodo : PedidosItensAdicionaisServicoTestes
        {
            [Fact]
            public async Task Quando_AdicionaisForemValidos_Espero_AdicionaisInseridos()
            {
                var comando = CriarComando();
                var comandos = new List<PedidoItemAdicionalComando> { comando };
                var adicional = CriarAdicional(comando.AdicionalId, 5m);

                adicionalServicoMock
                    .RecuperarAsync(comando.AdicionalId, Arg.Any<CancellationToken>())
                    .Returns(adicional);

                pedidoItemAdicionalRepositorioMock
                    .InserirAsync(Arg.Any<List<PedidoItemAdicional>>(), Arg.Any<CancellationToken>())
                    .Returns(callInfo =>
                    {
                        var entidades = callInfo.ArgAt<List<PedidoItemAdicional>>(0);
                        return Task.FromResult<IEnumerable<PedidoItemAdicional>>(entidades);
                    });

                var resultado = await sut.InserirAsync(comandos, CancellationToken.None);

                var item = resultado.Should().ContainSingle().Subject;
                item.PedidoItemId.Should().Be(comando.PedidoItemId);
                item.AdicionalId.Should().Be(comando.AdicionalId);
                item.Quantidade.Should().Be(comando.Quantidade);
                item.Valor.Should().Be(adicional.Valor);

                await pedidoItemAdicionalRepositorioMock.Received(1)
                    .InserirAsync(Arg.Any<List<PedidoItemAdicional>>(), Arg.Any<CancellationToken>());
            }

            [Theory]
            [InlineData(StatusEnum.Inativo)]
            [InlineData(StatusEnum.Bloqueado)]
            public async Task Quando_AdicionalNaoEstiverAtivo_Espero_ArgumentException(StatusEnum status)
            {
                var comando = CriarComando();
                var adicional = CriarAdicional(comando.AdicionalId, status: status);

                adicionalServicoMock
                    .RecuperarAsync(comando.AdicionalId, Arg.Any<CancellationToken>())
                    .Returns(adicional);

                Func<Task> act = () => sut.InserirAsync([comando], CancellationToken.None);

                await act.Should()
                    .ThrowAsync<ArgumentException>()
                    .WithMessage("Não é possível gerar venda para o adicional 1.  Verifique o status do adicional informado para prosseguir!");

                await pedidoItemAdicionalRepositorioMock.DidNotReceive()
                    .InserirAsync(Arg.Any<List<PedidoItemAdicional>>(), Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_QuantidadeForNegativa_Espero_ArgumentException()
            {
                var comando = CriarComando(quantidade: -1);
                var adicional = CriarAdicional(comando.AdicionalId);

                adicionalServicoMock
                    .RecuperarAsync(comando.AdicionalId, Arg.Any<CancellationToken>())
                    .Returns(adicional);

                Func<Task> act = () => sut.InserirAsync([comando], CancellationToken.None);

                await act.Should()
                    .ThrowAsync<ArgumentException>()
                    .WithMessage("A quantidade do adicional não pode ser negativa.");

                await pedidoItemAdicionalRepositorioMock.DidNotReceive()
                    .InserirAsync(Arg.Any<List<PedidoItemAdicional>>(), Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_QuantidadeForZero_Espero_AdicionalInserido()
            {
                var comando = CriarComando(quantidade: 0);
                var adicional = CriarAdicional(comando.AdicionalId);

                adicionalServicoMock
                    .RecuperarAsync(comando.AdicionalId, Arg.Any<CancellationToken>())
                    .Returns(adicional);

                pedidoItemAdicionalRepositorioMock
                    .InserirAsync(Arg.Any<List<PedidoItemAdicional>>(), Arg.Any<CancellationToken>())
                    .Returns(callInfo =>
                    {
                        var entidades = callInfo.ArgAt<List<PedidoItemAdicional>>(0);
                        return Task.FromResult<IEnumerable<PedidoItemAdicional>>(entidades);
                    });

                var resultado = await sut.InserirAsync([comando], CancellationToken.None);

                var item = resultado.Should().ContainSingle().Subject;
                item.Quantidade.Should().Be(0);
            }

            [Fact]
            public async Task Quando_ListaEstiverVazia_Espero_ListaVazia()
            {
                var comandos = new List<PedidoItemAdicionalComando>();

                pedidoItemAdicionalRepositorioMock
                    .InserirAsync(Arg.Any<List<PedidoItemAdicional>>(), Arg.Any<CancellationToken>())
                    .Returns(callInfo =>
                    {
                        var entidades = callInfo.ArgAt<List<PedidoItemAdicional>>(0);
                        return Task.FromResult<IEnumerable<PedidoItemAdicional>>(entidades);
                    });

                var resultado = await sut.InserirAsync(comandos, CancellationToken.None);

                resultado.Should().BeEmpty();
                await pedidoItemAdicionalRepositorioMock.Received(1)
                    .InserirAsync(Arg.Any<List<PedidoItemAdicional>>(), Arg.Any<CancellationToken>());
            }
        }
    }
}
