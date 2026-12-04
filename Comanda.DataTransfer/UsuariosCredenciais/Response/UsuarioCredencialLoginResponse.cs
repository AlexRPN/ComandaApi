
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.DataTransfer.UsuariosCredenciais.Response
{
    public class UsuarioCredencialLoginResponse
    {
        public int UsuarioId { get; set; }
        public int EmpresaId { get; set; }
        public string NomeUsuario { get; set; }
        public PerfilEnum Perfil { get; set; }

        public string Token { get; set; }
        public DateTime DataAcesso { get; set; }
        public string Mensagem { get; set; }
    }
}
