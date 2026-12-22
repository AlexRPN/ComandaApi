namespace Comanda.Dominio.Testes.Utils.SlugHelpers
{
    public class SlugHelperTestes
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Quando_TextoForNuloOuEmBranco_Espero_ArgumentException(string texto)
        {
            var exception = Assert.Throws<ArgumentException>(() => SlugHelper.GerarSlug(texto));

            Assert.Equal("Texto inválido para geração do slug.", exception.Message);
        }

        [Fact]
        public void Quando_TextoForValido_Espero_GerarSlugNormalizado()
        {
            var slug = SlugHelper.GerarSlug("  Café da Manhã  ");

            Assert.Equal("cafe-da-manha", slug);
        }
    }
}
