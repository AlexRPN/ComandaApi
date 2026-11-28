
using Comanda.Dominio.ProdutosGruposAdicionais.Comandos;
using Comanda.Dominio.ProdutosGruposAdicionais.Entidades;
using Comanda.Dominio.ProdutosGruposAdicionais.Repositorios.Interfaces;
using Comanda.Dominio.ProdutosGruposAdicionais.Servicos;
using FizzWare.NBuilder;
using FluentAssertions;
using NSubstitute;

namespace Comanda.Dominio.Testes.ProdutosGruposAdicionais.Servicos
{
    public class ProdutosGruposAdicionaisServicoTestes
    {
        private readonly ProdutoGrupoAdicionalServico sut;
        private readonly ProdutoGrupoAdicionalComando comando;
        private readonly IProdutoGrupoAdicionalRepositorio produtoGrupoAdicionalRepositorioMock;
        public ProdutosGruposAdicionaisServicoTestes()
        {
            comando = Builder<ProdutoGrupoAdicionalComando>
                .CreateNew()
                .With(x => x.ProdutoId = 1)
                .With(x => x.GrupoAdicionalId = 1)
                .Build();
            produtoGrupoAdicionalRepositorioMock = Substitute.For<IProdutoGrupoAdicionalRepositorio>();
            sut = new ProdutoGrupoAdicionalServico(produtoGrupoAdicionalRepositorioMock);
        }

        public class InserirAsyncMetodo : ProdutosGruposAdicionaisServicoTestes
        {
            [Fact]
            public async Task Quando_ProdutoGrupoAdicionalValido_Espero_ProdutoGrupoAdicionalInserido()
            {
                // Arrange
                var comandos = new List<ProdutoGrupoAdicionalComando> { comando };
                var entidadesEsperadas = comandos
                    .Select(item => new ProdutoGrupoAdicional(item))
                    .ToList();

                produtoGrupoAdicionalRepositorioMock
                    .InserirAsync(Arg.Any<List<ProdutoGrupoAdicional>>(), Arg.Any<CancellationToken>())
                    .Returns(entidadesEsperadas);

                // Act
                var resultado = await sut.InserirAsync(comandos, CancellationToken.None);

                // Assert
                resultado.Should().NotBeNull();
                resultado.Should().ContainSingle();

                var produtoGrupoAdicional = resultado.Single();
                produtoGrupoAdicional.ProdutoId.Should().Be(comando.ProdutoId);
                produtoGrupoAdicional.GrupoAdicionalId.Should().Be(comando.GrupoAdicionalId);
            }
        }
    }
}
