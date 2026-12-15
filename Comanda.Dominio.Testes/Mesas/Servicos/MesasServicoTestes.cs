
using Comanda.Dominio.Empresas.Servicos.Interfaces;
using Comanda.Dominio.Mesas.Comandos;
using Comanda.Dominio.Mesas.Entidades;
using Comanda.Dominio.Mesas.Repositorios.Interfaces;
using Comanda.Dominio.Mesas.Servicos;
using Comanda.Dominio.Usuarios.Entidades;
using Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces;
using Comanda.Dominio.Utils.Enumeradores;
using FizzWare.NBuilder;
using FluentAssertions;
using NSubstitute;
using System.Linq.Expressions;

namespace Comanda.Dominio.Testes.Mesas.Servicos
{
    public class MesasServicoTestes
    {
        private readonly MesaServico sut;
        private readonly MesaComando mesaComando;
        private readonly IEmpresaServico empresaServicoMock;
        private readonly IMesaRepositorio mesaRepositorioMock;
        private readonly IUsuarioLogado usuarioLogadoMock;
        public MesasServicoTestes()
        {
            mesaRepositorioMock = Substitute.For<IMesaRepositorio>();
            empresaServicoMock = Substitute.For<IEmpresaServico>();
            usuarioLogadoMock = Substitute.For<IUsuarioLogado>();
            usuarioLogadoMock.EmpresaId.Returns(1);
            mesaComando = Builder<MesaComando>
                .CreateNew()
                .With(x => x.EmpresaId = 1)
                .With(x => x.Numero = 1)
                .With(x => x.Capacidade = 4)
                .With(x => x.DataCadastro = DateTime.Now.Date)
                .With(x => x.DataAlteracao = DateTime.Now.Date)
                .With(x => x.Situacao = SituacaoMesaEnum.Livre)
                .With(x => x.Status = StatusEnum.Ativo)
                .Build();
            sut = new(mesaRepositorioMock, empresaServicoMock, usuarioLogadoMock);
        }

        public class InserirAsync : MesasServicoTestes
        {
            [Fact]
            public async Task Quando_MesaForValida_Espero_MesaInserida()
            {
                var comando = mesaComando;

                var mesaInserida = new Mesa(new MesaComando
                {
                    EmpresaId = comando.EmpresaId,
                    Numero = comando.Numero,
                    Capacidade = comando.Capacidade,
                    DataCadastro = comando.DataCadastro,
                    DataAlteracao = comando.DataAlteracao,
                    Situacao = comando.Situacao,
                    Status = comando.Status
                });

                mesaRepositorioMock.InserirAsync(Arg.Any<Mesa>(), Arg.Any<CancellationToken>()).Returns(mesaInserida);

                var resultado = await sut.InserirAsync(comando, CancellationToken.None);

                resultado.Should().NotBeNull();
                resultado.EmpresaId.Should().Be(comando.EmpresaId);
                resultado.Numero.Should().Be(comando.Numero);
                resultado.Capacidade.Should().Be(comando.Capacidade);
                resultado.DataCadastro.Should().Be(comando.DataCadastro);
                resultado.DataAlteracao.Should().Be(comando.DataAlteracao);
                resultado.Situacao.Should().Be(comando.Situacao);
                resultado.Status.Should().Be(comando.Status);
            }

            [Fact]
            public async Task Quando_MesaJaExistente_Espero_ArgumentExceptionAsync()
            {
                var mesaInserida = new MesaComando
                {
                    EmpresaId = mesaComando.EmpresaId,
                    Numero = mesaComando.Numero,
                    Capacidade = mesaComando.Capacidade,
                    DataCadastro = mesaComando.DataCadastro,
                    DataAlteracao = mesaComando.DataAlteracao,
                    Situacao = mesaComando.Situacao,
                    Status = mesaComando.Status
                };

                var mesaExistente = new Mesa(mesaComando);

                mesaRepositorioMock.RecuperarAsync(Arg.Any<Expression<Func<Mesa, bool>>>(),
                                                   Arg.Any<CancellationToken>())
                                   .Returns(Task.FromResult<Mesa?>(mesaExistente));

                Func<Task> act = async () => await sut.InserirAsync(mesaInserida, CancellationToken.None);

                await act.Should()
                         .ThrowAsync<ArgumentException>()
                         .WithMessage("Já existe uma mesa com o mesmo número para esta empresa.");
            }

            [Fact]
            public async Task Quando_MesaNaoForInserido_Espero_ArgumentExceptionAsync()
            {
                var mesaInserida = new MesaComando
                {
                    EmpresaId = mesaComando.EmpresaId,
                    Numero = mesaComando.Numero,
                    Capacidade = mesaComando.Capacidade,
                    DataCadastro = mesaComando.DataCadastro,
                    DataAlteracao = mesaComando.DataAlteracao,
                    Situacao = mesaComando.Situacao,
                    Status = mesaComando.Status
                };

                var mesaExistente = new Mesa(mesaComando);

                mesaRepositorioMock.InserirAsync(Arg.Any<Mesa>(), Arg.Any<CancellationToken>())
                                   .Returns(Task.FromResult<Mesa?>(null));

                Func<Task> act = async () => await sut.InserirAsync(mesaInserida, CancellationToken.None);

                await act.Should()
                         .ThrowAsync<ArgumentException>()
                         .WithMessage("Não foi possível inserir a mesa.");
            }
        }

        public class ValidarAsync : MesasServicoTestes
        {
            [Fact]
            public async Task Quando_MesaPertencerEmpresaEEstiverLivre_Espero_RetornarMesa()
            {
                // Arrange
                const int mesaId = 1;
                const int empresaId = 1;
                var mesa = new Mesa(new MesaComando
                {
                    EmpresaId = empresaId,
                    Numero = 1,
                    Capacidade = 4,
                    DataCadastro = DateTime.Now.Date,
                    DataAlteracao = DateTime.Now.Date,
                    Situacao = SituacaoMesaEnum.Livre,
                    Status = StatusEnum.Ativo
                });
                typeof(Mesa).GetProperty(nameof(Mesa.Id))!.SetValue(mesa, mesaId);

                mesaRepositorioMock
                    .RecuperarAsync(Arg.Any<Expression<Func<Mesa, bool>>>(), Arg.Any<CancellationToken>())
                    .Returns(callInfo =>
                    {
                        var filtro = callInfo.ArgAt<Expression<Func<Mesa, bool>>>(0);
                        return Task.FromResult(filtro.Compile()(mesa) ? mesa : null);
                    });

                // Act
                var resultado = await sut.ValidarAsync(mesaId, CancellationToken.None);

                // Assert
                resultado.Should().BeSameAs(mesa);
                await mesaRepositorioMock.Received(1)
                    .RecuperarAsync(Arg.Any<Expression<Func<Mesa, bool>>>(), Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_MesaNaoPertencerEmpresa_Espero_ArgumentException()
            {
                // Arrange
                const int mesaId = 1;
                const int empresaId = 1;
                var mesaDeOutraEmpresa = new Mesa(new MesaComando
                {
                    EmpresaId = empresaId + 1,
                    Numero = 1,
                    Capacidade = 4,
                    DataCadastro = DateTime.Now.Date,
                    DataAlteracao = DateTime.Now.Date,
                    Situacao = SituacaoMesaEnum.Livre,
                    Status = StatusEnum.Ativo
                });
                typeof(Mesa).GetProperty(nameof(Mesa.Id))!.SetValue(mesaDeOutraEmpresa, mesaId);

                mesaRepositorioMock
                    .RecuperarAsync(Arg.Any<Expression<Func<Mesa, bool>>>(), Arg.Any<CancellationToken>())
                    .Returns(callInfo =>
                    {
                        var filtro = callInfo.ArgAt<Expression<Func<Mesa, bool>>>(0);
                        return Task.FromResult(filtro.Compile()(mesaDeOutraEmpresa) ? mesaDeOutraEmpresa : null);
                    });

                // Act
                Func<Task> act = () => sut.ValidarAsync(mesaId, CancellationToken.None);

                // Assert
                await act.Should()
                    .ThrowAsync<ArgumentException>()
                    .WithMessage("Mesa inválida!");
            }

            [Theory]
            [InlineData(SituacaoMesaEnum.Ocupada)]
            [InlineData(SituacaoMesaEnum.Reservada)]
            public async Task Quando_MesaNaoEstiverLivre_Espero_ArgumentException(SituacaoMesaEnum situacao)
            {
                // Arrange
                const int mesaId = 1;
                const int empresaId = 1;
                var mesaIndisponivel = new Mesa(new MesaComando
                {
                    EmpresaId = empresaId,
                    Numero = 1,
                    Capacidade = 4,
                    DataCadastro = DateTime.Now.Date,
                    DataAlteracao = DateTime.Now.Date,
                    Situacao = situacao,
                    Status = StatusEnum.Ativo
                });

                mesaRepositorioMock
                    .RecuperarAsync(Arg.Any<Expression<Func<Mesa, bool>>>(), Arg.Any<CancellationToken>())
                    .Returns(mesaIndisponivel);

                // Act
                Func<Task> act = () => sut.ValidarAsync(mesaId, CancellationToken.None);

                // Assert
                await act.Should()
                    .ThrowAsync<ArgumentException>()
                    .WithMessage("Mesa inválida!");
            }
        }

        public class EditarAsync : MesasServicoTestes
        {
            [Fact]
            public async Task Quando_MesaForValida_Espero_MesaEditada()
            {
                var comando = new MesaEditarComando
                {
                    Id = 1,
                    EmpresaId = 1,
                    Capacidade = 6,
                    Situacao = SituacaoMesaEnum.Livre
                };
                var mesa = new Mesa(mesaComando);

                mesaRepositorioMock.RecuperarAsync(Arg.Any<Expression<Func<Mesa, bool>>>(),
                                                   Arg.Any<CancellationToken>())
                                   .Returns(mesa);
                mesaRepositorioMock.EditarAsync(Arg.Any<Mesa>(), Arg.Any<CancellationToken>())
                                   .Returns(mesa);

                var resultado = await sut.EditarAsync(comando, CancellationToken.None);

                resultado.Should().BeSameAs(mesa);
                resultado.EmpresaId.Should().Be(comando.EmpresaId);
                resultado.Capacidade.Should().Be(comando.Capacidade);
                resultado.Situacao.Should().Be(comando.Situacao);
                resultado.DataAlteracao.Should().Be(DateTime.Now.Date);
                await mesaRepositorioMock.Received(1).EditarAsync(mesa, Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_MesaNaoEncontrada_Espero_ArgumentException()
            {
                var comando = new MesaEditarComando
                {
                    Id = 1,
                    EmpresaId = 1,
                    Capacidade = 4,
                    Situacao = SituacaoMesaEnum.Livre
                };
                mesaRepositorioMock.RecuperarAsync(Arg.Any<Expression<Func<Mesa, bool>>>(),
                                                   Arg.Any<CancellationToken>())
                                   .Returns(Task.FromResult<Mesa?>(null));

                Func<Task> act = async () => await sut.EditarAsync(comando, CancellationToken.None);

                await act.Should()
                         .ThrowAsync<ArgumentException>()
                         .WithMessage("Mesa inválida para a empresa informada!");
                await mesaRepositorioMock.DidNotReceive().EditarAsync(Arg.Any<Mesa>(), Arg.Any<CancellationToken>());
            }

            [Theory]
            [InlineData(0)]
            [InlineData(-1)]
            public async Task Quando_CapacidadeForInvalida_Espero_ArgumentException(int capacidade)
            {
                var comando = new MesaEditarComando
                {
                    Id = 1,
                    EmpresaId = 1,
                    Capacidade = capacidade,
                    Situacao = SituacaoMesaEnum.Livre
                };
                var mesa = new Mesa(mesaComando);
                mesaRepositorioMock.RecuperarAsync(Arg.Any<Expression<Func<Mesa, bool>>>(),
                                                   Arg.Any<CancellationToken>())
                                   .Returns(mesa);

                Func<Task> act = async () => await sut.EditarAsync(comando, CancellationToken.None);

                await act.Should()
                         .ThrowAsync<ArgumentException>()
                         .WithMessage("A capacidade da mesa deve ser maior que zero.");
                await mesaRepositorioMock.DidNotReceive().EditarAsync(Arg.Any<Mesa>(), Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task QuandoRepositorioNaoEditarMesa_Espero_ArgumentException()
            {
                var comando = new MesaEditarComando
                {
                    Id = 1,
                    EmpresaId = 1,
                    Capacidade = 4,
                    Situacao = SituacaoMesaEnum.Livre
                };
                var mesa = new Mesa(mesaComando);
                mesaRepositorioMock.RecuperarAsync(Arg.Any<Expression<Func<Mesa, bool>>>(),
                                                   Arg.Any<CancellationToken>())
                                   .Returns(mesa);
                mesaRepositorioMock.EditarAsync(Arg.Any<Mesa>(), Arg.Any<CancellationToken>())
                                   .Returns(Task.FromResult<Mesa>(null!));

                Func<Task> act = async () => await sut.EditarAsync(comando, CancellationToken.None);

                await act.Should()
                         .ThrowAsync<ArgumentException>()
                         .WithMessage("Erro ao editar mesa!");
            }
        }
    }
}
