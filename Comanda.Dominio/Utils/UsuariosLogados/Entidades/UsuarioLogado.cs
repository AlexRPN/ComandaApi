
using Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Comanda.Dominio.Utils.UsuariosLogados.Servicos
{
    public class UsuarioLogado : IUsuarioLogado
    {
        private readonly IHttpContextAccessor httpContextAccessor;

        public UsuarioLogado(IHttpContextAccessor httpContextAccessor)
        {
            this.httpContextAccessor = httpContextAccessor;
        }

        public int UsuarioId =>
            int.Parse(
                httpContextAccessor.HttpContext?
                    .User
                    .FindFirst("UsuarioId")?
                    .Value
                ?? throw new UnauthorizedAccessException());

        public int EmpresaId =>
            int.Parse(
                httpContextAccessor.HttpContext?
                    .User
                    .FindFirst("EmpresaId")?
                    .Value
                ?? throw new UnauthorizedAccessException());

        public string Perfil =>
            httpContextAccessor.HttpContext?
                .User
                .FindFirst(ClaimTypes.Role)?
                .Value
            ?? throw new UnauthorizedAccessException();
    }
}
