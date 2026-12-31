
using Comanda.Dominio.GrupoAdicionais.Comandos;
using Comanda.Dominio.GrupoAdicionais.Entidades;
using Comanda.Dominio.GrupoAdicionais.Repositorios.Filtros;
using Comanda.Dominio.GrupoAdicionais.Repositorios.Interfaces;
using Comanda.Dominio.GrupoAdicionais.Servicos;
using Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.Filtros.Enumeradores;
using FluentAssertions;
using NSubstitute;
using System.Linq.Expressions;

namespace Comanda.Dominio.Testes.GruposAdicionais.Servicos
{
    public class GruposAdicionaisServicoTestes
    {
        private readonly GrupoAdicionalServico sut;
        private readonly IGrupoAdicionalRepositorio grupoAdicionalRepositorioMock;
        public GruposAdicionaisServicoTestes()
        {
            grupoAdicionalRepositorioMock = Substitute.For<IGrupoAdicionalRepositorio>();
            sut = new GrupoAdicionalServico(grupoAdicionalRepositorioMock);
        }

        public class InserirAsyncMetodo : GruposAdicionaisServicoTestes
        {
            [Fact]
            public async Task Quando_InserirAsyncForChamado_Espero_GrupoAdicionalCriado()
            {
                // Arrange
                var comando = new List<GrupoAdicionalComando>
                {
                    new GrupoAdicionalComando
                    {
                        EmpresaId = 1,
                        Nome = "Adicional teste 1"
                    },
                    new GrupoAdicionalComando
                    {
                        EmpresaId = 1,
                        Nome = "Adicional teste 2"
                    }

                };

                // Lista de grupos adicionais que será retornada pelo mock do repositório
                var gruposAdicionaisRetorno = comando.Select(x => new GrupoAdicional(x)).ToList();

                // Mock do repositório para retornar os grupos adicionais inseridos
                grupoAdicionalRepositorioMock.InserirAsync(Arg.Any<List<GrupoAdicional>>(), Arg.Any<CancellationToken>()).Returns(gruposAdicionaisRetorno);

                // Act
                var resultado = await sut.InserirAsync(comando, CancellationToken.None);

                // Assert
                resultado.Should().NotBeNull();
            }
        }

        public class RecuperarAsyncMetodo : GruposAdicionaisServicoTestes
        {
            [Fact]
            public async Task Quando_GrupoAdicionalValido_Espero_GrupoAdicionalRecuperado()
            {
                var grupoAdicionalId = 1;

                var grupoAdicionalEsperado = new GrupoAdicional(new GrupoAdicionalComando
                {
                    Id = 1,
                    EmpresaId = 1,
                    Nome = "Grupo adicional teste"
                });

                grupoAdicionalRepositorioMock.RecuperarAsync(Arg.Any<Expression<Func<GrupoAdicional, bool>>>(), CancellationToken.None)
                    .Returns(grupoAdicionalEsperado);

                var resultado = await sut.RecuperarAsync(grupoAdicionalId, 
                                                         grupoAdicionalEsperado.EmpresaId, 
                                                         CancellationToken.None);

                Assert.NotNull(resultado);
            }

            [Fact]
            public async Task Quando_GrupoAdicionalForNulo_Espero_Exception()
            {
                // Arrange
                var grupoAdicionalId = 1;
                var empresaId = 1;

                grupoAdicionalRepositorioMock.RecuperarAsync(Arg.Any<Expression<Func<GrupoAdicional, bool>>>(),
                                                             Arg.Any<CancellationToken>())
                                             .Returns((GrupoAdicional?)null);

                // Act
                Func<Task> act = () => sut.RecuperarAsync(grupoAdicionalId, empresaId, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<Exception>()
                                  .WithMessage($"Grupo adicional {grupoAdicionalId} não encontrado para esta empresa!");

                await grupoAdicionalRepositorioMock.Received(1).RecuperarAsync(Arg.Any<Expression<Func<GrupoAdicional, bool>>>(),
                                                                               Arg.Any<CancellationToken>());
            }
        }

        public class FiltrarAsyncMetodo : GruposAdicionaisServicoTestes
        {
            [Fact]
            public async Task Quando_FiltrarAsync_Espero_UsarEmpresaLogadaERetornarGrupos()
            {
                // Arrange
                var filtro = new GrupoAdicionalListarFiltro
                {
                    EmpresaId = 999,
                    Nome = "Molhos"
                };
                IQueryable<GrupoAdicional> gruposEsperados = new List<GrupoAdicional>().AsQueryable();
                grupoAdicionalRepositorioMock.FiltrarAsync(filtro, CancellationToken.None)
                    .Returns(Task.FromResult(gruposEsperados));

                // Act
                var resultado = await sut.FiltrarAsync(filtro, CancellationToken.None);

                // Assert
                resultado.Should().BeSameAs(gruposEsperados);
                filtro.EmpresaId.Should().Be(999);

                await grupoAdicionalRepositorioMock.Received(1)
                    .FiltrarAsync(filtro, CancellationToken.None);
            }
        }

        public class ListarPaginadoAsyncMetodo : GruposAdicionaisServicoTestes
        {
            [Fact]
            public async Task Quando_ListarPaginadoAsync_Espero_RetornarPaginacaoDoRepositorio()
            {
                // Arrange
                IQueryable<GrupoAdicional> consulta = new List<GrupoAdicional>().AsQueryable();
                var paginacaoEsperada = new PaginacaoConsulta<GrupoAdicional>
                {
                    Total = 0,
                    Registros = consulta.ToList()
                };
                const int quantidade = 10;
                const int pagina = 2;
                const string campoOrdenacao = "Nome";
                const TipoOrdenacaoEnum tipoOrdenacao = TipoOrdenacaoEnum.Desc;

                grupoAdicionalRepositorioMock.ListarPaginadoAsync(consulta,
                                                                  quantidade,
                                                                  pagina,
                                                                  campoOrdenacao,
                                                                  tipoOrdenacao,
                                                                  CancellationToken.None)
                    .Returns(Task.FromResult(paginacaoEsperada));

                // Act
                var resultado = await sut.ListarPaginadoAsync(consulta,
                                                              quantidade,
                                                              pagina,
                                                              campoOrdenacao,
                                                              tipoOrdenacao,
                                                              CancellationToken.None);

                // Assert
                resultado.Should().BeSameAs(paginacaoEsperada);
                await grupoAdicionalRepositorioMock.Received(1)
                    .ListarPaginadoAsync(consulta,
                                         quantidade,
                                         pagina,
                                         campoOrdenacao,
                                         tipoOrdenacao,
                                         CancellationToken.None);
            }
        }
    }
}
