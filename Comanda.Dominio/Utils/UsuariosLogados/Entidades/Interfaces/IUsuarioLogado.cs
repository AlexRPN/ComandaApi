
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces
{
    public interface IUsuarioLogado
    {
        int UsuarioId { get; }
        int EmpresaId { get; }
        string Perfil { get; }
    }
}
