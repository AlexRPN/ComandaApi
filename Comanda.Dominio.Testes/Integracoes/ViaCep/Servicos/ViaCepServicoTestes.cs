
using Comanda.Dominio.Integracoes.ViaCep.Comandos;
using Comanda.Dominio.Integracoes.ViaCep.Repositorios.Interfaces;
using Comanda.Dominio.Integracoes.ViaCep.Servicos;
using FizzWare.NBuilder;
using NSubstitute;

namespace Comanda.Dominio.Testes.Integracoes.ViaCep.Servicos
{
    public class ViaCepServicoTestes
    {
        private readonly ViaCepServico sut;
        private readonly ViaCepComando viaCepComando;
        private readonly IViaCepRepositorio viaCepRepositorioMock;
        public ViaCepServicoTestes()
        {
            viaCepComando = Builder<ViaCepComando>.CreateNew().Build();
            viaCepRepositorioMock = Substitute.For<IViaCepRepositorio>();
            sut = new ViaCepServico(viaCepRepositorioMock);
        }

        public class BuscarEnderecoPorCepAsync : ViaCepServicoTestes
        {
            [Fact]
            public async Task Quando_Cep_For_Valido_Deve_Retornar_Endereco()
            {
                // Arrange
                var cep = "12345678";
                viaCepRepositorioMock.BuscarEnderecoPorCepAsync(cep, Arg.Any<CancellationToken>())
                    .Returns(Task.FromResult(viaCepComando));
                // Act
                var resultado = await sut.BuscarEnderecoPorCepAsync(cep, CancellationToken.None);
                // Assert
                Assert.Equal(viaCepComando, resultado);
            }

            [Fact]
            public async Task Quando_Cep_For_Nulo_Deve_Lancar_ArgumentException()
            {
                // Arrange
                string cep = null;

                // Act & Assert
                var exception = await Assert.ThrowsAsync<ArgumentException>(
                    () => sut.BuscarEnderecoPorCepAsync(cep, CancellationToken.None));

                Assert.Equal("O CEP deve ser informado. (Parameter 'cep')", exception.Message);
                await viaCepRepositorioMock.DidNotReceive().BuscarEnderecoPorCepAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
            }

            [Theory]
            [InlineData("")]
            [InlineData("   ")]
            public async Task Quando_CepForVazioOuEspacos_Deve_LancarArgumentException(string cep)
            {
                var exception = await Assert.ThrowsAsync<ArgumentException>(
                    () => sut.BuscarEnderecoPorCepAsync(cep, CancellationToken.None));

                Assert.Equal("O CEP deve ser informado. (Parameter 'cep')", exception.Message);
                await viaCepRepositorioMock.DidNotReceive()
                    .BuscarEnderecoPorCepAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
            }

            [Theory]
            [InlineData("1234567")]
            [InlineData("123456789")]
            [InlineData("12345A78")]
            [InlineData("1234-6789")]
            public async Task Quando_Cep_Tiver_Formato_Invalido_Deve_Lancar_ArgumentException(string cep)
            {
                var exception = await Assert.ThrowsAsync<ArgumentException>(
                    () => sut.BuscarEnderecoPorCepAsync(cep, CancellationToken.None));

                Assert.Equal("O CEP deve conter 8 dígitos. (Parameter 'cep')", exception.Message);
                await viaCepRepositorioMock.DidNotReceive()
                    .BuscarEnderecoPorCepAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
            }

            [Theory]
            [InlineData("12345-678", "12345678")]
            [InlineData(" 12345678 ", "12345678")]
            public async Task Quando_Cep_Formatado_Ou_Com_Espacos_Deve_Normalizar_Antes_Da_Busca(
                string cep, string cepNormalizado)
            {
                viaCepRepositorioMock.BuscarEnderecoPorCepAsync(
                        cepNormalizado, Arg.Any<CancellationToken>())
                    .Returns(Task.FromResult(viaCepComando));

                var resultado = await sut.BuscarEnderecoPorCepAsync(cep, CancellationToken.None);

                Assert.Equal(viaCepComando, resultado);
                await viaCepRepositorioMock.Received(1)
                    .BuscarEnderecoPorCepAsync(cepNormalizado, Arg.Any<CancellationToken>());
            }
        }
    }
}
