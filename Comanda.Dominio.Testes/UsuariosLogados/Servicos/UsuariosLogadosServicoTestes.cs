
using System.Security.Claims;
using Comanda.Dominio.Utils.UsuariosLogados.Servicos;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using NSubstitute;

namespace Comanda.Dominio.Testes.UsuariosLogados.Servicos
{
    public class UsuariosLogadosServicoTestes
    {
        [Fact]
        public void Quando_ClaimsForemValidas_Espero_RetornarDadosDoUsuarioLogado()
        {
            var usuarioLogado = CriarUsuarioLogado(
                new Claim("UsuarioId", "42"),
                new Claim("EmpresaId", "7"),
                new Claim(ClaimTypes.Role, "Administrador"));

            usuarioLogado.UsuarioId.Should().Be(42);
            usuarioLogado.EmpresaId.Should().Be(7);
            usuarioLogado.Perfil.Should().Be("Administrador");
        }

        [Theory]
        [InlineData("UsuarioId")]
        [InlineData("EmpresaId")]
        [InlineData(ClaimTypes.Role)]
        public void Quando_ClaimNaoExistir_Espero_UnauthorizedAccessException(string claimAusente)
        {
            var claims = new[]
            {
                new Claim("UsuarioId", "42"),
                new Claim("EmpresaId", "7"),
                new Claim(ClaimTypes.Role, "Administrador")
            }.Where(claim => claim.Type != claimAusente).ToArray();
            var usuarioLogado = CriarUsuarioLogado(claims);

            Action act = () => ObterPropriedade(usuarioLogado, claimAusente);

            act.Should().Throw<UnauthorizedAccessException>();
        }

        [Theory]
        [InlineData("UsuarioId")]
        [InlineData("EmpresaId")]
        [InlineData(ClaimTypes.Role)]
        public void Quando_HttpContextNaoExistir_Espero_UnauthorizedAccessException(string claim)
        {
            var accessor = Substitute.For<IHttpContextAccessor>();
            accessor.HttpContext.Returns((HttpContext?)null);
            var usuarioLogado = new UsuarioLogado(accessor);

            Action act = () => ObterPropriedade(usuarioLogado, claim);

            act.Should().Throw<UnauthorizedAccessException>();
        }

        [Theory]
        [InlineData("UsuarioId")]
        [InlineData("EmpresaId")]
        public void Quando_IdNaoForNumerico_Espero_FormatException(string claim)
        {
            var claims = claim == "UsuarioId"
                ? new[] { new Claim("UsuarioId", "invalido"), new Claim("EmpresaId", "7") }
                : new[] { new Claim("UsuarioId", "42"), new Claim("EmpresaId", "invalido") };
            var usuarioLogado = CriarUsuarioLogado(claims);

            Action act = () => ObterPropriedade(usuarioLogado, claim);

            act.Should().Throw<FormatException>();
        }

        [Theory]
        [InlineData("UsuarioId")]
        [InlineData("EmpresaId")]
        public void Quando_IdExcederLimiteDeInt_Espero_OverflowException(string claim)
        {
            var valorForaDoLimite = long.MaxValue.ToString();
            var claims = claim == "UsuarioId"
                ? new[] { new Claim("UsuarioId", valorForaDoLimite), new Claim("EmpresaId", "7") }
                : new[] { new Claim("UsuarioId", "42"), new Claim("EmpresaId", valorForaDoLimite) };
            var usuarioLogado = CriarUsuarioLogado(claims);

            Action act = () => ObterPropriedade(usuarioLogado, claim);

            act.Should().Throw<OverflowException>();
        }

        private static UsuarioLogado CriarUsuarioLogado(params Claim[] claims)
        {
            var accessor = Substitute.For<IHttpContextAccessor>();
            var httpContext = Substitute.For<HttpContext>();
            httpContext.User.Returns(new ClaimsPrincipal(new ClaimsIdentity(claims, "test")));
            accessor.HttpContext.Returns(httpContext);

            return new UsuarioLogado(accessor);
        }

        private static object ObterPropriedade(UsuarioLogado usuarioLogado, string claim) => claim switch
        {
            "UsuarioId" => usuarioLogado.UsuarioId,
            "EmpresaId" => usuarioLogado.EmpresaId,
            ClaimTypes.Role => usuarioLogado.Perfil,
            _ => throw new ArgumentOutOfRangeException(nameof(claim))
        };
    }
}
