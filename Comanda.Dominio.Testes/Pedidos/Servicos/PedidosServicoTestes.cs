
using Comanda.Dominio.Adicionais.Comandos;
using Comanda.Dominio.Adicionais.Entidades;
using Comanda.Dominio.Adicionais.Servicos.Interfaces;
using Comanda.Dominio.Clientes.Comandos;
using Comanda.Dominio.Clientes.Entidades;
using Comanda.Dominio.Clientes.Servicos.Interfaces;
using Comanda.Dominio.Empresas.Comandos;
using Comanda.Dominio.Empresas.Entidades;
using Comanda.Dominio.Empresas.Servicos.Interfaces;
using Comanda.Dominio.Mesas.Entidades;
using Comanda.Dominio.Mesas.Servicos.Interfaces;
using Comanda.Dominio.Pedidos.Comandos;
using Comanda.Dominio.Pedidos.Entidades;
using Comanda.Dominio.Pedidos.Repositorios.Filtros;
using Comanda.Dominio.Pedidos.Repositorios.Interfaces;
using Comanda.Dominio.Pedidos.Servicos;
using Comanda.Dominio.PedidosItens.Comandos;
using Comanda.Dominio.PedidosItensAdicionais.Comandos;
using Comanda.Dominio.Produtos.Comandos;
using Comanda.Dominio.Produtos.Entidades;
using Comanda.Dominio.Produtos.Servicos.Interfaces;
using Comanda.Dominio.ProdutosGruposAdicionais.Comandos;
using Comanda.Dominio.ProdutosGruposAdicionais.Entidades;
using Comanda.Dominio.ProdutosVariacoes.Comandos;
using Comanda.Dominio.ProdutosVariacoes.Entidades;
using Comanda.Dominio.Usuarios.Comandos;
using Comanda.Dominio.Usuarios.Entidades;
using Comanda.Dominio.Usuarios.Servicos.Interfaces;
using Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.Enumeradores;
using Comanda.Dominio.Utils.Filtros.Enumeradores;
using FizzWare.NBuilder;
using FluentAssertions;
using NSubstitute;

namespace Comanda.Dominio.Testes.Pedidos.Servicos
{
    public class PedidosServicoTestes
    {
        protected readonly PedidoServico sut;
        protected readonly PedidoComando pedidoComando;
        protected readonly IEmpresaServico empresaServico;
        protected readonly IClienteServico clienteServico;
        protected readonly IMesaServico mesaServico;
        protected readonly IUsuarioServico usuarioServico;
        protected readonly IProdutoServico produtoServico;
        protected readonly IAdicionalServico adicionalServico;
        protected readonly IPedidoRepositorio pedidoRepositorioMock;
        protected readonly IUsuarioLogado usuarioLogadoMock;

        public PedidosServicoTestes()
        {
            pedidoComando = Builder<PedidoComando>
                .CreateNew()
                .With(x => x.EmpresaId = 1)
                .With(x => x.ClienteId = 2)
                .With(x => x.TelefoneCliente = "62999887766")
                .With(x => x.MesaId = 3)
                .With(x => x.UsuarioId = 2)
                .With(x => x.TipoPedido = TipoPedidoEnum.Mesa)
                .With(x => x.Situacao = SituacaoPedidoEnum.Preparando)
                .With(x => x.ValorProduto = 68.55m)
                .With(x => x.ValorEntrega = 0)
                .With(x => x.ValorTaxaServico = 10m)
                .With(x => x.ValorTotal = 0)
                .With(x => x.Observacao = "Observação teste")
                .With(x => x.DataPedido = DateTime.Now)
                .Build();

            empresaServico = Substitute.For<IEmpresaServico>();
            clienteServico = Substitute.For<IClienteServico>();
            mesaServico = Substitute.For<IMesaServico>();
            usuarioServico = Substitute.For<IUsuarioServico>();
            produtoServico = Substitute.For<IProdutoServico>();
            adicionalServico = Substitute.For<IAdicionalServico>();
            pedidoRepositorioMock = Substitute.For<IPedidoRepositorio>();
            usuarioLogadoMock = Substitute.For<IUsuarioLogado>();
            usuarioLogadoMock.EmpresaId.Returns(1);
            usuarioLogadoMock.UsuarioId.Returns(2);

            sut = new PedidoServico(pedidoRepositorioMock,
                                    empresaServico,
                                    clienteServico,
                                    mesaServico,
                                    usuarioServico,
                                    produtoServico,
                                    adicionalServico,
                                    usuarioLogadoMock);
        }

        protected Empresa CriarEmpresa(int id, StatusEnum status = StatusEnum.Ativo)
        {
            var empresa = new Empresa(new EmpresaComando
            {
                NomeFantasia = "Empresa Teste",
                RazaoSocial = "Empresa Teste Ltda",
                Cnpj = "12345678000199",
                InscricaoEstadual = "123456789",
                Telefone = "62999999999",
                Email = "empresa@teste.com",
                Logo = "logo",
                BannerPrincipal = "banner",
                Slug = "empresa-teste",
                Status = status,
                DataCadastro = DateTime.Now,
                DataAlteracao = DateTime.Now
            });

            typeof(Empresa).GetProperty(nameof(Empresa.Id))!
                .SetValue(empresa, id);

            return empresa;
        }

        protected Cliente CriarCliente(int empresaId, StatusEnum status = StatusEnum.Ativo)
        {
            return new Cliente(new ClienteComando
            {
                EmpresaId = empresaId,
                Nome = "Cliente Teste",
                Telefone = pedidoComando.TelefoneCliente,
                PontosFidelidade = 10,
                DataCadastro = DateTime.Now,
                DataAlteracao = DateTime.Now,
                Status = status
            });
        }

        protected Usuario CriarUsuario(int empresaId, StatusEnum status = StatusEnum.Ativo)
        {
            return new Usuario(new UsuarioComando
            {
                EmpresaId = empresaId,
                Nome = "Usuário Teste",
                Cpf = "12345678901",
                Email = "usuario@teste.com",
                Perfil = PerfilEnum.Administrador,
                Status = status,
                DataCadastro = DateTime.Now
            });
        }

        protected Produto CriarProduto(int empresaId,
                                       StatusEnum status = StatusEnum.Ativo,
                                       SituacaoProdutoEnum situacao = SituacaoProdutoEnum.Disponivel,
                                       StatusEnum statusVariacao = StatusEnum.Ativo,
                                       decimal preco = 42.90m)
        {
            var produto = new Produto(new ProdutoComando
            {
                EmpresaId = empresaId,
                CategoriaId = 1,
                Nome = "Produto Teste",
                Descricao = "Descrição teste",
                TempoPreparo = 30,
                Status = status,
                SituacaoProduto = situacao,
                DataCadastro = DateTime.Now,
                DataAlteracao = DateTime.Now
            });
            typeof(Produto).GetProperty(nameof(Produto.Id))!
                .SetValue(produto, 1);

            var variacao = new ProdutoVariacao(new ProdutoVariacaoComando
            {
                ProdutoId = 1,
                Descricao = "Padrão",
                Preco = preco,
                Ordem = 1,
                Status = statusVariacao,
                DataCadastro = DateTime.Now,
                DataAlteracao = DateTime.Now
            });

            typeof(ProdutoVariacao).GetProperty(nameof(ProdutoVariacao.Id))!
                .SetValue(variacao, 1);

            produto.ProdutoVariacao.Add(variacao);

            return produto;
        }

        protected PedidoItemComando CriarItem(int produtoId = 1, int produtoVariacaoId = 1)
        {
            return new PedidoItemComando
            {
                ProdutoId = produtoId,
                ProdutoVariacaoId = produtoVariacaoId,
                Quantidade = 1,
                Observacao = "Sem observação",
                Adicionais = []
            };
        }

        protected void ConfigurarCenarioValido(PedidoComando comando,
                                               Produto produto,
                                               Cliente? cliente = null)
        {
            var empresa = CriarEmpresa(comando.EmpresaId);
            cliente ??= CriarCliente(comando.EmpresaId);

            empresaServico.ValidarAsync(comando.EmpresaId, 
                                        Arg.Any<CancellationToken>())
                          .Returns(empresa);

            clienteServico.RecuperarPorTelefoneAsync(comando.TelefoneCliente, 
                                                     comando.EmpresaId, 
                                                     Arg.Any<CancellationToken>())
                          .Returns(cliente);

            usuarioServico.ValidarAsync(Arg.Any<int>(), 
                                        Arg.Any<CancellationToken>())
                          .Returns(CriarUsuario(comando.EmpresaId));

            produtoServico.RecuperarComVariacoesAsync(produto.Id, 
                                                      comando.EmpresaId, 
                                                      Arg.Any<CancellationToken>())
                          .Returns(produto);
        }

        public class InserirAsyncMetodo : PedidosServicoTestes
        {
            [Fact]
            public async Task Quando_PedidoForValido_Espero_PedidoInserido()
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Retirada;
                pedidoComando.MesaId = null;
                pedidoComando.UsuarioId = null;
                pedidoComando.ItensPedido = [CriarItem()];

                var produto = CriarProduto(pedidoComando.EmpresaId);
                ConfigurarCenarioValido(pedidoComando, produto);

                pedidoComando.ValorProduto = 42.90m;
                pedidoComando.ValorTotal = 52.90m;

                var pedidoEsperado = new Pedido(pedidoComando);
                pedidoRepositorioMock.InserirAsync(Arg.Any<Pedido>(), Arg.Any<CancellationToken>())
                    .Returns(pedidoEsperado);

                // Act
                var resultado = await sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                resultado.Should().NotBeNull();
                resultado.EmpresaId.Should().Be(pedidoComando.EmpresaId);
                pedidoComando.ValorProduto.Should().Be(42.90m);
                pedidoComando.ValorTotal.Should().Be(52.90m);
                await pedidoRepositorioMock.Received(1).InserirAsync(Arg.Any<Pedido>(), Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_EmpresaForInativa_Espero_ArgumentException()
            {
                // Arrange
                pedidoComando.ItensPedido = [CriarItem()];
                empresaServico.ValidarAsync(pedidoComando.EmpresaId, Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<Empresa>(new ArgumentException("Empresa não está ativa.")));

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>().WithMessage("Empresa não está ativa.");
            }

            [Fact]
            public async Task Quando_ClienteForInativo_Espero_ArgumentException()
            {
                // Arrange
                pedidoComando.ItensPedido = [CriarItem()];
                var empresa = CriarEmpresa(pedidoComando.EmpresaId);
                var clienteInativo = CriarCliente(pedidoComando.EmpresaId, StatusEnum.Inativo);

                empresaServico.ValidarAsync(pedidoComando.EmpresaId, Arg.Any<CancellationToken>()).Returns(empresa);

                clienteServico.RecuperarPorTelefoneAsync(pedidoComando.TelefoneCliente, 
                                                         pedidoComando.EmpresaId, 
                                                         Arg.Any<CancellationToken>())
                              .Returns(clienteInativo);

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("Cliente não está ativo para geração da venda!");
            }

            [Fact]
            public async Task Quando_PedidoMesaNaoInformarMesa_Espero_ArgumentException()
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Mesa;
                pedidoComando.MesaId = null;
                pedidoComando.ItensPedido = [CriarItem()];

                var empresa = CriarEmpresa(pedidoComando.EmpresaId);
                var cliente = CriarCliente(pedidoComando.EmpresaId);

                empresaServico.ValidarAsync(pedidoComando.EmpresaId, 
                                            Arg.Any<CancellationToken>())
                              .Returns(empresa);

                clienteServico.RecuperarPorTelefoneAsync(pedidoComando.TelefoneCliente, 
                                                         pedidoComando.EmpresaId, 
                                                         Arg.Any<CancellationToken>())
                              .Returns(cliente);

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("A mesa deve ser informada para pedidos do tipo Mesa.");
            }

            [Fact]
            public async Task Quando_MesaNaoPertencerEmpresa_Espero_ArgumentException()
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Mesa;
                pedidoComando.MesaId = 99;
                pedidoComando.ItensPedido = [CriarItem()];

                var empresa = CriarEmpresa(pedidoComando.EmpresaId);
                var cliente = CriarCliente(pedidoComando.EmpresaId);

                empresaServico.ValidarAsync(pedidoComando.EmpresaId, 
                                            Arg.Any<CancellationToken>())
                              .Returns(empresa);
                clienteServico.RecuperarPorTelefoneAsync(pedidoComando.TelefoneCliente, 
                                                         pedidoComando.EmpresaId, 
                                                         Arg.Any<CancellationToken>())
                              .Returns(cliente);

                mesaServico.ValidarAsync(pedidoComando.MesaId.Value, 
                                         pedidoComando.EmpresaId, 
                                         Arg.Any<CancellationToken>())
                           .Returns(Task.FromException<Mesa>(new ArgumentException("Mesa inválida!")));

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>().WithMessage("Mesa inválida!");
            }

            [Fact]
            public async Task Quando_UsuarioNaoPertencerEmpresa_Espero_ArgumentException()
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Retirada;
                pedidoComando.MesaId = null;
                pedidoComando.UsuarioId = 99;
                usuarioLogadoMock.UsuarioId.Returns(99);
                pedidoComando.ItensPedido = [CriarItem()];

                var empresa = CriarEmpresa(pedidoComando.EmpresaId);
                var cliente = CriarCliente(pedidoComando.EmpresaId);

                empresaServico.ValidarAsync(pedidoComando.EmpresaId, 
                                            Arg.Any<CancellationToken>())
                              .Returns(empresa);

                clienteServico.RecuperarPorTelefoneAsync(pedidoComando.TelefoneCliente, 
                                                         pedidoComando.EmpresaId, 
                                                         Arg.Any<CancellationToken>())
                              .Returns(cliente);

                usuarioLogadoMock.UsuarioId.Returns(pedidoComando.UsuarioId.Value);

                usuarioServico.ValidarAsync(pedidoComando.UsuarioId.Value, 
                                            Arg.Any<CancellationToken>())
                              .Returns(Task.FromException<Usuario>(new ArgumentException("Usuário inválido para a empresa informada!")));

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("Usuário inválido para a empresa informada!");
            }

            [Fact]
            public async Task Quando_ItensPedidoForNulo_Espero_ArgumentException()
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Retirada;
                pedidoComando.MesaId = null;
                pedidoComando.UsuarioId = null;
                pedidoComando.ItensPedido = null;

                var empresa = CriarEmpresa(pedidoComando.EmpresaId);
                var cliente = CriarCliente(pedidoComando.EmpresaId);

                empresaServico.ValidarAsync(pedidoComando.EmpresaId, Arg.Any<CancellationToken>())
                    .Returns(empresa);
                clienteServico.RecuperarPorTelefoneAsync(pedidoComando.TelefoneCliente, 
                                                         pedidoComando.EmpresaId, 
                                                         Arg.Any<CancellationToken>())
                              .Returns(cliente);

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>().WithMessage("O pedido deve conter ao menos um item.");

                await pedidoRepositorioMock.DidNotReceive().InserirAsync(Arg.Any<Pedido>(), Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_PedidoNaoContiverItens_Espero_ArgumentException()
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Retirada;
                pedidoComando.MesaId = null;
                pedidoComando.UsuarioId = null;
                pedidoComando.ItensPedido = [];

                var empresa = CriarEmpresa(pedidoComando.EmpresaId);
                var cliente = CriarCliente(pedidoComando.EmpresaId);

                empresaServico.ValidarAsync(pedidoComando.EmpresaId, 
                                            Arg.Any<CancellationToken>())
                              .Returns(empresa);

                clienteServico.RecuperarPorTelefoneAsync(pedidoComando.TelefoneCliente,
                                                         pedidoComando.EmpresaId, 
                                                         Arg.Any<CancellationToken>())
                              .Returns(cliente);

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>().WithMessage("O pedido deve conter ao menos um item.");
            }

            [Fact]
            public async Task Quando_ProdutoNaoPertencerEmpresa_Espero_ArgumentException()
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Retirada;
                pedidoComando.MesaId = null;
                pedidoComando.UsuarioId = null;
                pedidoComando.ItensPedido = [CriarItem()];

                var produto = CriarProduto(99);
                ConfigurarCenarioValido(pedidoComando, produto);

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("Produto inválido para a empresa informada.");
            }

            [Fact]
            public async Task Quando_VariacaoNaoPertencerProduto_Espero_ArgumentException()
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Retirada;
                pedidoComando.MesaId = null;
                pedidoComando.UsuarioId = null;
                pedidoComando.ItensPedido = [CriarItem(produtoVariacaoId: 99)];

                var produto = CriarProduto(pedidoComando.EmpresaId);
                ConfigurarCenarioValido(pedidoComando, produto);

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("Variação informada não encontrada para o produto 1.");
            }

            [Fact]
            public async Task Quando_VariacaoEstiverInativa_Espero_ArgumentException()
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Retirada;
                pedidoComando.MesaId = null;
                pedidoComando.UsuarioId = null;
                pedidoComando.ItensPedido = [CriarItem(produtoVariacaoId: 1)];

                var produto = CriarProduto(pedidoComando.EmpresaId,
                                           statusVariacao: StatusEnum.Inativo);
                ConfigurarCenarioValido(pedidoComando, produto);

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("A variação 1 não está ativa.");
            }

            [Theory]
            [InlineData(0)]
            [InlineData(-1)]
            public async Task Quando_QuantidadeDoItemForInvalida_Espero_ArgumentException(int quantidade)
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Retirada;
                pedidoComando.MesaId = null;
                pedidoComando.UsuarioId = null;
                pedidoComando.ItensPedido = [CriarItem()];
                pedidoComando.ItensPedido[0].Quantidade = quantidade;

                var produto = CriarProduto(pedidoComando.EmpresaId);
                ConfigurarCenarioValido(pedidoComando, produto);

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("A quantidade do item deve ser maior que zero.");
            }

            [Fact]
            public async Task Quando_AdicionalNaoPertencerEmpresa_Espero_ArgumentException()
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Retirada;
                pedidoComando.MesaId = null;
                pedidoComando.UsuarioId = null;
                pedidoComando.ItensPedido = [CriarItem()];
                pedidoComando.ItensPedido[0].Adicionais =
                [
                    new PedidoItemAdicionalComando { AdicionalId = 19, Quantidade = 1 }
                ];

                var produto = CriarProduto(pedidoComando.EmpresaId);
                ConfigurarCenarioValido(pedidoComando, produto);
                adicionalServico.RecuperarPorEmpresaAsync(19,
                                                          pedidoComando.EmpresaId,
                                                          Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<Adicional>(
                        new ArgumentException("Adicional inválido para a empresa informada!")));

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("Adicional inválido para a empresa informada!");
            }

            [Fact]
            public async Task Quando_AdicionalNaoPertencerProduto_Espero_ArgumentException()
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Retirada;
                pedidoComando.MesaId = null;
                pedidoComando.UsuarioId = null;
                pedidoComando.ItensPedido = [CriarItem()];
                pedidoComando.ItensPedido[0].Adicionais =
                [
                    new PedidoItemAdicionalComando { AdicionalId = 19, Quantidade = 1 }
                ];

                var produto = CriarProduto(pedidoComando.EmpresaId);
                ConfigurarCenarioValido(pedidoComando, produto);

                var adicional = new Adicional(new AdicionalComando
                {
                    GrupoAdicionalId = 99,
                    Nome = "Adicional teste",
                    Valor = 5m,
                    Status = StatusEnum.Ativo,
                    DataCadastro = DateTime.Now,
                    DataAlteracao = DateTime.Now
                });
                typeof(Adicional).GetProperty(nameof(Adicional.Id))!
                    .SetValue(adicional, 19);

                adicionalServico.RecuperarPorEmpresaAsync(19,
                                                          pedidoComando.EmpresaId,
                                                          Arg.Any<CancellationToken>())
                    .Returns(adicional);

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("O adicional 19 não pertence ao produto 1.");
            }

            [Fact]
            public async Task Quando_PedidoMesaUsuarioEProdutoForemDaMesmaEmpresa_Espero_PedidoInserido()
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Mesa;
                pedidoComando.MesaId = 3;
                pedidoComando.UsuarioId = 2;
                pedidoComando.ItensPedido = [CriarItem()];

                var produto = CriarProduto(pedidoComando.EmpresaId);
                ConfigurarCenarioValido(pedidoComando, produto);

                mesaServico.ValidarAsync(pedidoComando.MesaId.Value, 
                                         pedidoComando.EmpresaId, 
                                         Arg.Any<CancellationToken>())
                           .Returns(Task.FromResult<Mesa?>(null));

                pedidoComando.ValorProduto = 42.90m;
                pedidoComando.ValorTotal = 52.90m;

                var pedidoEsperado = new Pedido(pedidoComando);
                pedidoRepositorioMock.InserirAsync(Arg.Any<Pedido>(), 
                                                   Arg.Any<CancellationToken>())
                                     .Returns(pedidoEsperado);

                // Act
                var resultado = await sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                resultado.Should().NotBeNull();
                resultado.MesaId.Should().Be(pedidoComando.MesaId);
                resultado.UsuarioId.Should().Be(pedidoComando.UsuarioId);
                await pedidoRepositorioMock.Received(1)
                    .InserirAsync(Arg.Any<Pedido>(), Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_AdicionalForValido_Espero_ValoresDoPedidoCalculados()
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Retirada;
                pedidoComando.MesaId = null;
                pedidoComando.UsuarioId = null;
                pedidoComando.ValorEntrega = 3.50m;
                pedidoComando.ValorTaxaServico = 0m;
                pedidoComando.ItensPedido = [CriarItem()];
                pedidoComando.ItensPedido[0].Adicionais =
                [
                    new PedidoItemAdicionalComando { AdicionalId = 19, Quantidade = 2 }
                ];

                var produto = CriarProduto(pedidoComando.EmpresaId);
                produto.ProdutosGruposAdicionais.Add(
                    new ProdutoGrupoAdicional(new ProdutoGrupoAdicionalComando
                    {
                        ProdutoId = 1,
                        GrupoAdicionalId = 9
                    }));

                ConfigurarCenarioValido(pedidoComando, produto);

                var adicional = new Adicional(new AdicionalComando
                {
                    GrupoAdicionalId = 9,
                    Nome = "Adicional teste",
                    Valor = 5m,
                    Status = StatusEnum.Ativo,
                    DataCadastro = DateTime.Now,
                    DataAlteracao = DateTime.Now
                });

                adicionalServico.RecuperarPorEmpresaAsync(19,
                                                          pedidoComando.EmpresaId,
                                                          Arg.Any<CancellationToken>())
                    .Returns(adicional);

                pedidoRepositorioMock
                    .InserirAsync(Arg.Any<Pedido>(), Arg.Any<CancellationToken>())
                    .Returns(callInfo => callInfo.ArgAt<Pedido>(0));

                // Act
                var resultado = await sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                resultado.Should().NotBeNull();
                pedidoComando.ValorProduto.Should().Be(52.90m);
                pedidoComando.ValorTotal.Should().Be(56.40m);
                await pedidoRepositorioMock.Received(1)
                    .InserirAsync(Arg.Any<Pedido>(), Arg.Any<CancellationToken>());
            }

            [Theory]
            [InlineData(StatusEnum.Inativo)]
            [InlineData(StatusEnum.Bloqueado)]
            public async Task Quando_ProdutoNaoEstiverDisponivel_Espero_ArgumentException(StatusEnum status)
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Retirada;
                pedidoComando.MesaId = null;
                pedidoComando.UsuarioId = null;
                pedidoComando.ItensPedido = [CriarItem()];

                var produto = CriarProduto(pedidoComando.EmpresaId, status);
                ConfigurarCenarioValido(pedidoComando, produto);

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("Não é possível gerar venda para o produto 1.");
            }

            [Fact]
            public async Task Quando_AdicionalEstiverInativo_Espero_ArgumentException()
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Retirada;
                pedidoComando.MesaId = null;
                pedidoComando.UsuarioId = null;
                pedidoComando.ItensPedido = [CriarItem()];
                pedidoComando.ItensPedido[0].Adicionais =
                [
                    new PedidoItemAdicionalComando { AdicionalId = 19, Quantidade = 1 }
                ];

                var produto = CriarProduto(pedidoComando.EmpresaId);
                produto.ProdutosGruposAdicionais.Add(
                    new ProdutoGrupoAdicional(new ProdutoGrupoAdicionalComando
                    {
                        ProdutoId = 1,
                        GrupoAdicionalId = 9
                    }));
                ConfigurarCenarioValido(pedidoComando, produto);

                var adicional = new Adicional(new AdicionalComando
                {
                    GrupoAdicionalId = 9,
                    Nome = "Adicional teste",
                    Valor = 5m,
                    Status = StatusEnum.Inativo,
                    DataCadastro = DateTime.Now,
                    DataAlteracao = DateTime.Now
                });
                typeof(Adicional).GetProperty(nameof(Adicional.Id))!
                    .SetValue(adicional, 19);

                adicionalServico.RecuperarPorEmpresaAsync(19,
                                                          pedidoComando.EmpresaId,
                                                          Arg.Any<CancellationToken>())
                    .Returns(adicional);

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("O adicional 19 não está ativo.");
            }

            [Theory]
            [InlineData(0)]
            [InlineData(-1)]
            public async Task Quando_QuantidadeDoAdicionalForInvalida_Espero_ArgumentException(int quantidade)
            {
                // Arrange
                pedidoComando.TipoPedido = TipoPedidoEnum.Retirada;
                pedidoComando.MesaId = null;
                pedidoComando.UsuarioId = null;
                pedidoComando.ItensPedido = [CriarItem()];
                pedidoComando.ItensPedido[0].Adicionais =
                [
                    new PedidoItemAdicionalComando { AdicionalId = 19, Quantidade = quantidade }
                ];

                var produto = CriarProduto(pedidoComando.EmpresaId);
                produto.ProdutosGruposAdicionais.Add(
                    new ProdutoGrupoAdicional(new ProdutoGrupoAdicionalComando
                    {
                        ProdutoId = 1,
                        GrupoAdicionalId = 9
                    }));
                ConfigurarCenarioValido(pedidoComando, produto);

                var adicional = new Adicional(new AdicionalComando
                {
                    GrupoAdicionalId = 9,
                    Nome = "Adicional teste",
                    Valor = 5m,
                    Status = StatusEnum.Ativo,
                    DataCadastro = DateTime.Now,
                    DataAlteracao = DateTime.Now
                });

                adicionalServico.RecuperarPorEmpresaAsync(19,
                                                          pedidoComando.EmpresaId,
                                                          Arg.Any<CancellationToken>())
                    .Returns(adicional);

                // Act
                Func<Task> act = () => sut.InserirAsync(pedidoComando, CancellationToken.None);

                // Assert
                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("A quantidade do adicional deve ser maior que zero.");
            }
        }

        public class RecuperarPedidoCompletoAsyncMetodo : PedidosServicoTestes
        {
            [Fact]
            public async Task Quando_PedidoExistir_Espero_PedidoCompletoRecuperado()
            {
                // Arrange
                const int pedidoId = 1;
                const int empresaId = 1;
                pedidoComando.ValorTotal = 1m;
                var pedidoEsperado = new Pedido(pedidoComando);
                pedidoRepositorioMock.RecuperarPedidoCompletoAsync(pedidoId, empresaId, Arg.Any<CancellationToken>())
                    .Returns(pedidoEsperado);

                // Act
                var resultado = await sut.RecuperarPedidoCompletoAsync(pedidoId, empresaId, CancellationToken.None);

                // Assert
                resultado.Should().BeSameAs(pedidoEsperado);
                await pedidoRepositorioMock.Received(1)
                    .RecuperarPedidoCompletoAsync(pedidoId, empresaId, Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_PedidoCompletoNaoExistir_Espero_ArgumentException()
            {
                pedidoRepositorioMock.RecuperarPedidoCompletoAsync(99, 1, Arg.Any<CancellationToken>())
                    .Returns((Pedido?)null);

                Func<Task> act = () => sut.RecuperarPedidoCompletoAsync(99, 1, CancellationToken.None);

                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("Pedido não encontrado.");
            }
        }

        public class RecuperarAsyncMetodo : PedidosServicoTestes
        {
            [Fact]
            public async Task Quando_PedidoExistir_Espero_PedidoRecuperado()
            {
                // Arrange
                const int pedidoId = 1;
                pedidoComando.ValorProduto = 68.55m;
                pedidoComando.ValorTotal = 78.55m;

                var pedidoEsperado = new Pedido(pedidoComando);
                typeof(Pedido).GetProperty(nameof(Pedido.Id))!
                    .SetValue(pedidoEsperado, pedidoId);

                pedidoRepositorioMock
                    .RecuperarAsync(Arg.Any<System.Linq.Expressions.Expression<Func<Pedido, bool>>>(), Arg.Any<CancellationToken>())
                    .Returns(callInfo =>
                    {
                        var filtro = callInfo.ArgAt<System.Linq.Expressions.Expression<Func<Pedido, bool>>>(0);
                        return Task.FromResult(filtro.Compile()(pedidoEsperado) ? pedidoEsperado : null);
                    });

                // Act
                var resultado = await sut.RecuperarAsync(pedidoId, CancellationToken.None);

                // Assert
                resultado.Should().BeSameAs(pedidoEsperado);
                await pedidoRepositorioMock.Received(1)
                    .RecuperarAsync(Arg.Any<System.Linq.Expressions.Expression<Func<Pedido, bool>>>(), Arg.Any<CancellationToken>());
            }

            [Fact]
            public async Task Quando_PedidoNaoExistir_Espero_ArgumentException()
            {
                // Arrange
                pedidoRepositorioMock
                    .RecuperarAsync(Arg.Any<System.Linq.Expressions.Expression<Func<Pedido, bool>>>(), Arg.Any<CancellationToken>())
                    .Returns((Pedido?)null);

                // Act
                Func<Task> act = () => sut.RecuperarAsync(99, CancellationToken.None);

                // Assert
                await act.Should()
                    .ThrowAsync<ArgumentException>()
                    .WithMessage("Pedido não encontrado!");

                await pedidoRepositorioMock.Received(1)
                    .RecuperarAsync(Arg.Any<System.Linq.Expressions.Expression<Func<Pedido, bool>>>(), Arg.Any<CancellationToken>());
            }
        }

        public class FiltrarAsyncMetodo : PedidosServicoTestes
        {
            [Fact]
            public async Task Quando_FiltrarAsync_Espero_RetornarConsultaDoRepositorio()
            {
                // Arrange
                var filtro = new PedidoListarFiltro
                {
                    Id = 1,
                    EmpresaId = 1
                };
                IQueryable<Pedido> consultaEsperada = new List<Pedido>().AsQueryable();
                pedidoRepositorioMock.FiltrarAsync(filtro, CancellationToken.None)
                    .Returns(Task.FromResult(consultaEsperada));

                // Act
                var resultado = await sut.FiltrarAsync(filtro, CancellationToken.None);

                // Assert
                resultado.Should().BeSameAs(consultaEsperada);
                await pedidoRepositorioMock.Received(1)
                    .FiltrarAsync(filtro, CancellationToken.None);
            }
        }

        public class ListarPaginadoAsyncMetodo : PedidosServicoTestes
        {
            [Fact]
            public async Task Quando_ListarPaginadoAsync_Espero_RetornarPaginacaoDoRepositorio()
            {
                // Arrange
                IQueryable<Pedido> consulta = new List<Pedido>().AsQueryable();
                var paginacaoEsperada = new PaginacaoConsulta<Pedido>
                {
                    Total = 0,
                    Registros = consulta.ToList()
                };
                const int quantidade = 10;
                const int pagina = 2;
                const string campoOrdenacao = "DataPedido";
                const TipoOrdenacaoEnum tipoOrdenacao = TipoOrdenacaoEnum.Desc;

                pedidoRepositorioMock.ListarPaginadoAsync(consulta,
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
                await pedidoRepositorioMock.Received(1)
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
