using Comanda.Dominio.Adicionais.Comandos;
using Comanda.Dominio.Adicionais.Entidades;
using Comanda.Dominio.Adicionais.Repositorios.Filtros;
using Comanda.Dominio.Adicionais.Repositorios.Interfaces;
using Comanda.Dominio.Adicionais.Servicos;
using Comanda.Dominio.GrupoAdicionais.Comandos;
using Comanda.Dominio.GrupoAdicionais.Entidades;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.Enumeradores;
using Comanda.Dominio.Utils.Filtros.Enumeradores;
using FizzWare.NBuilder;
using FluentAssertions;
using NSubstitute;

namespace Comanda.Dominio.Testes.Adicionais.Servicos
{
    public class AdicionaisServicoTestes
    {
        private readonly AdicionalServico sut;
        private readonly AdicionalComando adicionalComando;
        private readonly IAdicionalRepositorio adicionalRepositorioMock;
        public AdicionaisServicoTestes()
        {
            adicionalRepositorioMock = Substitute.For<IAdicionalRepositorio>();
            sut = new AdicionalServico(adicionalRepositorioMock);
            adicionalComando = Builder<AdicionalComando>.CreateNew()
                .With(x => x.GrupoAdicionalId = 1)
                .With(x => x.Nome = "Adicional Teste")
                .With(x => x.Valor = 10.0m)
                .With(x => x.Status = StatusEnum.Ativo)
                .With(x => x.DataCadastro = DateTime.UtcNow)
                .With(x => x.DataAlteracao = DateTime.UtcNow)
                .Build();
        }

        [Fact]
        public async Task Quando_InserirAsyncForChamado_Espero_AdicionarAdicionais()
        {
            // Arrange
            var comando = new List<AdicionalComando>
            {
                new AdicionalComando
                {
                    GrupoAdicionalId = 1,
                    Nome = "Adicional Teste 1",
                    Valor = 10.0m,
                    Status = StatusEnum.Ativo,
                    DataCadastro = DateTime.UtcNow,
                    DataAlteracao = DateTime.UtcNow
                },
                new AdicionalComando
                {
                    GrupoAdicionalId = 2,
                    Nome = "Adicional Teste 2",
                    Valor = 20.0m,
                    Status = StatusEnum.Ativo,
                    DataCadastro = DateTime.UtcNow,
                    DataAlteracao = DateTime.UtcNow
                }
            };

            // Lista de adicionais que será retornada pelo mock do repositório
            var adicionaisRetorno = comando.Select(x => new Adicional(x)).ToList();

            // Mock do repositório para retornar os adicionais inseridos
            adicionalRepositorioMock.InserirAsync(Arg.Any<List<AdicionalComando>>(), Arg.Any<CancellationToken>())
                .Returns(adicionaisRetorno);

            // Act
            var resultado = await sut.InserirAsync(comando, CancellationToken.None);

            // Assert
            resultado.Should().NotBeNull();

            // Verifica se o método InserirAsync do repositório foi chamado com os parâmetros corretos
            await adicionalRepositorioMock.Received(1).InserirAsync(Arg.Any<List<AdicionalComando>>(), Arg.Any<CancellationToken>());
        }

        public class RecuperarAsyncMetodo : AdicionaisServicoTestes
        {
            [Fact]
            public async Task Quando_AdicionalExistir_Espero_RetornarAdicional()
            {
                // Arrange
                const int adicionalId = 1;
                var adicionalEsperado = new Adicional(adicionalComando);

                adicionalRepositorioMock
                    .RecuperarAsync(adicionalId, Arg.Any<CancellationToken>())
                    .Returns(adicionalEsperado);

                // Act
                var resultado = await sut.RecuperarAsync(adicionalId, CancellationToken.None);

                // Assert
                resultado.Should().BeSameAs(adicionalEsperado);
                await adicionalRepositorioMock.Received(1)
                    .RecuperarAsync(adicionalId, Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_AdicionalNaoExistir_Espero_ArgumentException()
            {
                // Arrange
                const int adicionalId = 99;

                adicionalRepositorioMock
                    .RecuperarAsync(adicionalId, Arg.Any<CancellationToken>())
                    .Returns((Adicional?)null);

                // Act
                Func<Task> act = () => sut.RecuperarAsync(adicionalId, CancellationToken.None);

                // Assert
                await act.Should()
                    .ThrowAsync<ArgumentException>()
                    .WithMessage("Adicional não encontrado!");
            }
        }

        public class RecuperarPorEmpresaAsyncMetodo : AdicionaisServicoTestes
        {
            private static Adicional CriarAdicionalComGrupo(int empresaId)
            {
                var adicional = new Adicional(new AdicionalComando
                {
                    GrupoAdicionalId = 1,
                    Nome = "Adicional teste",
                    Valor = 10m,
                    Status = StatusEnum.Ativo,
                    DataCadastro = DateTime.UtcNow,
                    DataAlteracao = DateTime.UtcNow
                });

                var grupo = new GrupoAdicional(new GrupoAdicionalComando
                {
                    EmpresaId = empresaId,
                    Nome = "Grupo teste"
                });

                typeof(Adicional).GetProperty(nameof(Adicional.GrupoAdicional))!
                    .SetValue(adicional, grupo);

                return adicional;
            }

            [Fact]
            public async Task Quando_AdicionalPertencerEmpresa_Espero_RetornarAdicional()
            {
                // Arrange
                const int adicionalId = 1;
                const int empresaId = 5;
                var adicionalEsperado = CriarAdicionalComGrupo(empresaId);

                adicionalRepositorioMock
                    .RecuperarComGrupoAsync(adicionalId, Arg.Any<CancellationToken>())
                    .Returns(adicionalEsperado);

                // Act
                var resultado = await sut.RecuperarPorEmpresaAsync(adicionalId, empresaId, CancellationToken.None);

                // Assert
                resultado.Should().BeSameAs(adicionalEsperado);
                await adicionalRepositorioMock.Received(1)
                    .RecuperarComGrupoAsync(adicionalId, Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_AdicionalNaoExistir_Espero_ArgumentException()
            {
                // Arrange
                const int adicionalId = 99;

                adicionalRepositorioMock
                    .RecuperarComGrupoAsync(adicionalId, Arg.Any<CancellationToken>())
                    .Returns((Adicional?)null);

                // Act
                Func<Task> act = () => sut.RecuperarPorEmpresaAsync(adicionalId, 5, CancellationToken.None);

                // Assert
                await act.Should()
                    .ThrowAsync<ArgumentException>()
                    .WithMessage("Adicional não encontrado!");
            }

            [Fact]
            public async Task Quando_GrupoAdicionalNaoEstiverCarregado_Espero_ArgumentException()
            {
                // Arrange
                const int adicionalId = 1;
                var adicionalSemGrupo = new Adicional(adicionalComando);

                adicionalRepositorioMock
                    .RecuperarComGrupoAsync(adicionalId, Arg.Any<CancellationToken>())
                    .Returns(adicionalSemGrupo);

                // Act
                Func<Task> act = () => sut.RecuperarPorEmpresaAsync(adicionalId, 5, CancellationToken.None);

                // Assert
                await act.Should()
                    .ThrowAsync<ArgumentException>()
                    .WithMessage("Adicional inválido para a empresa informada!");
            }

            [Fact]
            public async Task Quando_AdicionalPertencerOutraEmpresa_Espero_ArgumentException()
            {
                // Arrange
                const int adicionalId = 1;
                var adicionalDeOutraEmpresa = CriarAdicionalComGrupo(empresaId: 7);

                adicionalRepositorioMock
                    .RecuperarComGrupoAsync(adicionalId, Arg.Any<CancellationToken>())
                    .Returns(adicionalDeOutraEmpresa);

                // Act
                Func<Task> act = () => sut.RecuperarPorEmpresaAsync(adicionalId, empresaId: 5, CancellationToken.None);

                // Assert
                await act.Should()
                    .ThrowAsync<ArgumentException>()
                    .WithMessage("Adicional inválido para a empresa informada!");
            }
        }

        public class FiltrarAsyncMetodo : AdicionaisServicoTestes
        {
            [Fact]
            public async Task Quando_FiltrarAsync_Espero_RetornarConsultaDoRepositorio()
            {
                // Arrange
                var filtro = new AdicionalListarFiltro
                {
                    Id = 1,
                    Nome = "Adicional teste",
                    Status = StatusEnum.Ativo
                };
                IQueryable<Adicional> consultaEsperada = new List<Adicional>().AsQueryable();
                adicionalRepositorioMock.FiltrarAsync(filtro, CancellationToken.None)
                    .Returns(Task.FromResult(consultaEsperada));

                // Act
                var resultado = await sut.FiltrarAsync(filtro, CancellationToken.None);

                // Assert
                resultado.Should().BeSameAs(consultaEsperada);
                await adicionalRepositorioMock.Received(1)
                    .FiltrarAsync(filtro, CancellationToken.None);
            }
        }

        public class ListarPaginadoAsyncMetodo : AdicionaisServicoTestes
        {
            [Fact]
            public async Task Quando_ListarPaginadoAsync_Espero_RetornarPaginacaoDoRepositorio()
            {
                // Arrange
                IQueryable<Adicional> consulta = new List<Adicional>().AsQueryable();
                var paginacaoEsperada = new PaginacaoConsulta<Adicional>
                {
                    Total = 0,
                    Registros = consulta.ToList()
                };
                const int quantidade = 10;
                const int pagina = 2;
                const string campoOrdenacao = "Nome";
                const TipoOrdenacaoEnum tipoOrdenacao = TipoOrdenacaoEnum.Desc;

                adicionalRepositorioMock.ListarPaginadoAsync(consulta,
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
                await adicionalRepositorioMock.Received(1)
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
