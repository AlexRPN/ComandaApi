
using Comanda.Dominio.RegioesEntregas.Comandos;
using Comanda.Dominio.RegioesEntregas.Entidades;
using Comanda.Dominio.RegioesEntregas.Repositorios.Interfaces;
using Comanda.Dominio.RegioesEntregas.Servicos;
using Comanda.Dominio.Utils.Enumeradores;
using FizzWare.NBuilder;
using NSubstitute;

namespace Comanda.Dominio.Testes.RegioesEntregas.Servicos
{
    public class RegioesEntregasServicoTestes
    {
        private readonly RegiaoEntregaServico sut;
        private readonly RegiaoEntregaComando comando;
        private readonly IRegiaoEntregaRepositorio regiaoEntregaRepositorioMock;
        public RegioesEntregasServicoTestes()
        {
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
            sut = new RegiaoEntregaServico(regiaoEntregaRepositorioMock);
        }

        public class InserirAsync : RegioesEntregasServicoTestes
        {
            [Fact]
            public async Task Quando_RegioesForemValidas_Espero_RegioesInseridas()
            {
                var comandos = new List<RegiaoEntregaComando> { comando };

                regiaoEntregaRepositorioMock
                    .ValidarAsync(Arg.Any<System.Linq.Expressions.Expression<Func<RegiaoEntrega, bool>>>(),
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
                    .ValidarAsync(Arg.Any<System.Linq.Expressions.Expression<Func<RegiaoEntrega, bool>>>(),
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
                    .ValidarAsync(Arg.Any<System.Linq.Expressions.Expression<Func<RegiaoEntrega, bool>>>(),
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
                    .ValidarAsync(Arg.Any<System.Linq.Expressions.Expression<Func<RegiaoEntrega, bool>>>(),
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
    }
}
