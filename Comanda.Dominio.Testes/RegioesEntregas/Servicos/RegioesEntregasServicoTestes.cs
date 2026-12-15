
using Comanda.Dominio.RegioesEntregas.Comandos;
using Comanda.Dominio.RegioesEntregas.Entidades;
using Comanda.Dominio.RegioesEntregas.Repositorios.Filtros;
using Comanda.Dominio.RegioesEntregas.Repositorios.Interfaces;
using Comanda.Dominio.RegioesEntregas.Servicos;
using Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.Enumeradores;
using Comanda.Dominio.Utils.Filtros.Enumeradores;
using FizzWare.NBuilder;
using FluentAssertions;
using NSubstitute;
using System.Linq.Expressions;

namespace Comanda.Dominio.Testes.RegioesEntregas.Servicos
{
    public class RegioesEntregasServicoTestes
    {
        private readonly RegiaoEntregaServico sut;
        private readonly RegiaoEntregaComando comando;
        private readonly IRegiaoEntregaRepositorio regiaoEntregaRepositorioMock;
        private readonly IUsuarioLogado usuarioLogadoMock;
        public RegioesEntregasServicoTestes()
        {
            usuarioLogadoMock = Substitute.For<IUsuarioLogado>();
            usuarioLogadoMock.EmpresaId.Returns(1);
            comando = Builder<RegiaoEntregaComando>
                .CreateNew()
                .With(x => x.EmpresaId = 1)
                .With(x => x.Uf = "GO")
                .With(x => x.Cidade = "Aparecida de Goiânia")
                .With(x => x.Bairro = "Residencial Alvaluz")
                .With(x => x.TempoEntregaMinutos = 10)
                .With(x => x.TaxaEntrega = 10.59m)
                .With(x => x.Status = StatusEnum.Ativo)
                .Build();
            regiaoEntregaRepositorioMock = Substitute.For<IRegiaoEntregaRepositorio>();
            sut = new RegiaoEntregaServico(regiaoEntregaRepositorioMock, usuarioLogadoMock);
        }

        public class InserirAsync : RegioesEntregasServicoTestes
        {
            [Fact]
            public async Task Quando_RegioesForemValidas_Espero_RegioesInseridas()
            {
                var comandos = new List<RegiaoEntregaComando> { comando };

                regiaoEntregaRepositorioMock
                    .ValidarAsync(Arg.Any<Expression<Func<RegiaoEntrega, bool>>>(),
                                  Arg.Any<CancellationToken>())
                    .Returns(false);

                regiaoEntregaRepositorioMock
                    .InserirAsync(Arg.Any<List<RegiaoEntrega>>(), Arg.Any<CancellationToken>())
                    .Returns(callInfo => callInfo.Arg<List<RegiaoEntrega>>());

                var resultado = await sut.InserirAsync(comandos, CancellationToken.None);

                Assert.Single(resultado);
                var regiaoInserida = resultado[0];
                Assert.Equal(comando.EmpresaId, regiaoInserida.EmpresaId);
                Assert.Equal(comando.Uf, regiaoInserida.Uf);
                Assert.Equal(comando.Cidade.ToUpper(), regiaoInserida.Cidade);
                Assert.Equal(comando.Bairro.ToUpper(), regiaoInserida.Bairro);
                Assert.Equal(comando.TempoEntregaMinutos, regiaoInserida.TempoEntregaMinutos);
                Assert.Equal(comando.TaxaEntrega, regiaoInserida.TaxaEntrega);
                Assert.Equal(StatusEnum.Ativo, regiaoInserida.Status);

                await regiaoEntregaRepositorioMock.Received(1)
                    .ValidarAsync(Arg.Any<System.Linq.Expressions.Expression<Func<RegiaoEntrega, bool>>>(),
                                  Arg.Any<CancellationToken>());
                await regiaoEntregaRepositorioMock.Received(1)
                    .InserirAsync(Arg.Any<List<RegiaoEntrega>>(), Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_BairroJaEstiverCadastrado_Espero_ArgumentException()
            {
                regiaoEntregaRepositorioMock
                    .ValidarAsync(Arg.Any<Expression<Func<RegiaoEntrega, bool>>>(),
                                  Arg.Any<CancellationToken>())
                    .Returns(true);

                var excecao = await Assert.ThrowsAsync<ArgumentException>(
                    () => sut.InserirAsync([comando], CancellationToken.None));

                Assert.Equal("O bairro RESIDENCIAL ALVALUZ já está cadastrado para essa empresa!", excecao.Message);
                await regiaoEntregaRepositorioMock.DidNotReceive()
                    .InserirAsync(Arg.Any<List<RegiaoEntrega>>(), Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_TempoEntregaForInvalido_Espero_ArgumentException()
            {
                comando.TempoEntregaMinutos = 0;
                regiaoEntregaRepositorioMock
                    .ValidarAsync(Arg.Any<Expression<Func<RegiaoEntrega, bool>>>(),
                                  Arg.Any<CancellationToken>())
                    .Returns(false);

                var excecao = await Assert.ThrowsAsync<ArgumentException>(
                    () => sut.InserirAsync([comando], CancellationToken.None));

                Assert.Equal("O tempo de entrega deve ser maior que zero!", excecao.Message);
                await regiaoEntregaRepositorioMock.DidNotReceive()
                    .InserirAsync(Arg.Any<List<RegiaoEntrega>>(), Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task QuandoRepositorioNaoInserirRegioes_Espero_ArgumentException()
            {
                regiaoEntregaRepositorioMock
                    .ValidarAsync(Arg.Any<Expression<Func<RegiaoEntrega, bool>>>(),
                                  Arg.Any<CancellationToken>())
                    .Returns(false);
                regiaoEntregaRepositorioMock
                    .InserirAsync(Arg.Any<List<RegiaoEntrega>>(), Arg.Any<CancellationToken>())
                    .Returns(Task.FromResult<IEnumerable<RegiaoEntrega>>(Array.Empty<RegiaoEntrega>()));

                var excecao = await Assert.ThrowsAsync<ArgumentException>(
                    () => sut.InserirAsync([comando], CancellationToken.None));

                Assert.Equal("Erro ao cadastrar as regiões de entrega!", excecao.Message);
                await regiaoEntregaRepositorioMock.Received(1)
                    .InserirAsync(Arg.Any<List<RegiaoEntrega>>(), Arg.Any<CancellationToken>());
            }
        }

        public class FiltrarAsyncMetodo : RegioesEntregasServicoTestes
        {
            [Fact]
            public async Task Quando_RegioesExistirem_Espero_RetornarRegioesFiltradas()
            {
                // Arrange
                var filtro = new RegiaoEntregaListarFiltro
                {
                    EmpresaId = comando.EmpresaId,
                    Uf = comando.Uf,
                    Cidade = comando.Cidade,
                    Bairro = comando.Bairro
                };

                var regioes = new List<RegiaoEntrega>
                {
                    new RegiaoEntrega(comando)
                }.AsQueryable();

                regiaoEntregaRepositorioMock
                    .FiltrarAsync(filtro, Arg.Any<CancellationToken>())
                    .Returns(regioes);

                // Act
                var resultado = await sut.FiltrarAsync(filtro, CancellationToken.None);

                // Assert
                resultado.Should().BeSameAs(regioes);
                resultado.Should().ContainSingle();
                await regiaoEntregaRepositorioMock.Received(1)
                    .FiltrarAsync(filtro, Arg.Any<CancellationToken>());
            }
        }

        public class ListarPaginadoAsyncMetodo : RegioesEntregasServicoTestes
        {
            [Fact]
            public async Task Quando_RegioesExistirem_Espero_RetornarRegioesPaginadas()
            {
                // Arrange
                var regioes = new List<RegiaoEntrega>
                {
                    new RegiaoEntrega(comando)
                }.AsQueryable();

                var paginacaoEsperada = new PaginacaoConsulta<RegiaoEntrega>
                {
                    Total = 1,
                    Registros = regioes.ToList()
                };

                regiaoEntregaRepositorioMock
                    .ListarPaginadoAsync(regioes,
                                         10,
                                         1,
                                         "Bairro",
                                         TipoOrdenacaoEnum.Asc,
                                         Arg.Any<CancellationToken>())
                    .Returns(paginacaoEsperada);

                // Act
                var resultado = await sut.ListarPaginadoAsync(regioes,
                                                               10,
                                                               1,
                                                               "Bairro",
                                                               TipoOrdenacaoEnum.Asc,
                                                               CancellationToken.None);

                // Assert
                resultado.Should().BeSameAs(paginacaoEsperada);
                resultado.Total.Should().Be(1);
                resultado.Registros.Should().ContainSingle();
                await regiaoEntregaRepositorioMock.Received(1)
                    .ListarPaginadoAsync(regioes,
                                         10,
                                         1,
                                         "Bairro",
                                         TipoOrdenacaoEnum.Asc,
                                         Arg.Any<CancellationToken>());
            }
        }

        public class EditarAsyncMetodo : RegioesEntregasServicoTestes
        {
            [Fact]
            public async Task Quando_RegiaoExistir_Espero_RetornarRegiaoEditada()
            {
                var regiaoExistente = new RegiaoEntrega(comando);
                var comandoEdicao = new RegiaoEntregaEditarComando
                {
                    Id = 1,
                    EmpresaId = comando.EmpresaId,
                    TempoEntregaMinutos = 25,
                    TaxaEntrega = 12.50m
                };
                regiaoEntregaRepositorioMock
                    .RecuperarAsync(Arg.Any<Expression<Func<RegiaoEntrega, bool>>>(),
                                    Arg.Any<CancellationToken>())
                    .Returns(regiaoExistente);
                regiaoEntregaRepositorioMock
                    .EditarAsync(regiaoExistente, Arg.Any<CancellationToken>())
                    .Returns(regiaoExistente);

                var resultado = await sut.EditarAsync(comandoEdicao, CancellationToken.None);

                resultado.Should().BeSameAs(regiaoExistente);
                resultado.TempoEntregaMinutos.Should().Be(comandoEdicao.TempoEntregaMinutos);
                resultado.TaxaEntrega.Should().Be(comandoEdicao.TaxaEntrega);
                await regiaoEntregaRepositorioMock.Received(1)
                    .RecuperarAsync(Arg.Any<Expression<Func<RegiaoEntrega, bool>>>(),
                                    Arg.Any<CancellationToken>());
                await regiaoEntregaRepositorioMock.Received(1)
                    .EditarAsync(regiaoExistente, Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_RegiaoNaoExistir_Espero_ArgumentException()
            {
                var comandoEdicao = new RegiaoEntregaEditarComando
                {
                    Id = 1,
                    EmpresaId = comando.EmpresaId,
                    TempoEntregaMinutos = 25,
                    TaxaEntrega = 12.50m
                };
                regiaoEntregaRepositorioMock
                    .RecuperarAsync(Arg.Any<Expression<Func<RegiaoEntrega, bool>>>(),
                                    Arg.Any<CancellationToken>())
                    .Returns(Task.FromResult<RegiaoEntrega?>(null));

                var excecao = await Assert.ThrowsAsync<ArgumentException>(
                    () => sut.EditarAsync(comandoEdicao, CancellationToken.None));

                excecao.Message.Should().Be("Região de entrega não encontrada!");
                await regiaoEntregaRepositorioMock.DidNotReceive()
                    .EditarAsync(Arg.Any<RegiaoEntrega>(), Arg.Any<CancellationToken>());
            }

            [Theory]
            [InlineData(0)]
            [InlineData(-1)]
            public async Task Quando_TempoEntregaForInvalido_Espero_ArgumentException(int tempoEntregaMinutos)
            {
                var regiaoExistente = new RegiaoEntrega(comando);
                var comandoEdicao = new RegiaoEntregaEditarComando
                {
                    Id = 1,
                    EmpresaId = comando.EmpresaId,
                    TempoEntregaMinutos = tempoEntregaMinutos,
                    TaxaEntrega = 12.50m
                };
                regiaoEntregaRepositorioMock
                    .RecuperarAsync(Arg.Any<Expression<Func<RegiaoEntrega, bool>>>(),
                                    Arg.Any<CancellationToken>())
                    .Returns(regiaoExistente);

                var excecao = await Assert.ThrowsAsync<ArgumentException>(
                    () => sut.EditarAsync(comandoEdicao, CancellationToken.None));

                excecao.Message.Should().Be("O tempo de entrega deve ser maior que zero!");
                await regiaoEntregaRepositorioMock.DidNotReceive()
                    .EditarAsync(Arg.Any<RegiaoEntrega>(), Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_TaxaEntregaForNegativa_Espero_ArgumentException()
            {
                var regiaoExistente = new RegiaoEntrega(comando);
                var comandoEdicao = new RegiaoEntregaEditarComando
                {
                    Id = 1,
                    EmpresaId = comando.EmpresaId,
                    TempoEntregaMinutos = 25,
                    TaxaEntrega = -0.01m
                };
                regiaoEntregaRepositorioMock
                    .RecuperarAsync(Arg.Any<Expression<Func<RegiaoEntrega, bool>>>(),
                                    Arg.Any<CancellationToken>())
                    .Returns(regiaoExistente);

                var excecao = await Assert.ThrowsAsync<ArgumentException>(
                    () => sut.EditarAsync(comandoEdicao, CancellationToken.None));

                excecao.Message.Should().Be("A taxa de entrega não pode ser menor que zero!");
                await regiaoEntregaRepositorioMock.DidNotReceive()
                    .EditarAsync(Arg.Any<RegiaoEntrega>(), Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_TaxaEntregaForZero_Espero_RegiaoEditada()
            {
                var regiaoExistente = new RegiaoEntrega(comando);
                var comandoEdicao = new RegiaoEntregaEditarComando
                {
                    Id = 1,
                    EmpresaId = comando.EmpresaId,
                    TempoEntregaMinutos = 25,
                    TaxaEntrega = 0m
                };
                regiaoEntregaRepositorioMock
                    .RecuperarAsync(Arg.Any<Expression<Func<RegiaoEntrega, bool>>>(),
                                    Arg.Any<CancellationToken>())
                    .Returns(regiaoExistente);
                regiaoEntregaRepositorioMock
                    .EditarAsync(regiaoExistente, Arg.Any<CancellationToken>())
                    .Returns(regiaoExistente);

                var resultado = await sut.EditarAsync(comandoEdicao, CancellationToken.None);

                resultado.TaxaEntrega.Should().Be(0m);
                await regiaoEntregaRepositorioMock.Received(1)
                    .EditarAsync(regiaoExistente, Arg.Any<CancellationToken>());
            }
        }

        public class AlterarStatusAsyncMetodo : RegioesEntregasServicoTestes
        {
            [Fact]
            public async Task Quando_RegiaoExistir_Espero_RetornarRegiaoComStatusAlterado()
            {
                var regiaoExistente = new RegiaoEntrega(comando);
                var comandoAlterarStatus = new RegiaoEntregaAlterarStatusComando
                {
                    Id = 1,
                    Status = StatusEnum.Inativo
                };
                usuarioLogadoMock.EmpresaId.Returns(comando.EmpresaId);
                regiaoEntregaRepositorioMock
                    .RecuperarAsync(Arg.Any<Expression<Func<RegiaoEntrega, bool>>>(),
                                    Arg.Any<CancellationToken>())
                    .Returns(regiaoExistente);

                regiaoEntregaRepositorioMock.EditarAsync(regiaoExistente, Arg.Any<CancellationToken>()).Returns(regiaoExistente);

                var resultado = await sut.AlterarStatusAsync(comandoAlterarStatus, CancellationToken.None);
                resultado.Should().BeSameAs(regiaoExistente);
                resultado.Status.Should().Be(comandoAlterarStatus.Status);

                await regiaoEntregaRepositorioMock.Received(1).RecuperarAsync(Arg.Any<Expression<Func<RegiaoEntrega, bool>>>(),Arg.Any<CancellationToken>());

                await regiaoEntregaRepositorioMock.Received(1).EditarAsync(regiaoExistente, Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_RegiaoNaoExistir_Espero_ArgumentException()
            {
                var comandoAlterarStatus = new RegiaoEntregaAlterarStatusComando
                {
                    Id = 1,
                    Status = StatusEnum.Inativo
                };
                usuarioLogadoMock.EmpresaId.Returns(comando.EmpresaId);

                regiaoEntregaRepositorioMock
                    .RecuperarAsync(Arg.Any<Expression<Func<RegiaoEntrega, bool>>>(),
                                    Arg.Any<CancellationToken>())
                    .Returns(Task.FromResult<RegiaoEntrega?>(null));

                var excecao = await Assert.ThrowsAsync<ArgumentException>(() => sut.AlterarStatusAsync(comandoAlterarStatus, CancellationToken.None));

                excecao.Message.Should().Be("Região de entrega inválida!");

                await regiaoEntregaRepositorioMock.DidNotReceive()
                    .EditarAsync(Arg.Any<RegiaoEntrega>(), Arg.Any<CancellationToken>());
            }
        }
    }
}
