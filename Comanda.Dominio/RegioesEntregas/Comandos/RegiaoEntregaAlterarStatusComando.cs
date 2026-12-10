
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.Dominio.RegioesEntregas.Comandos
{
    public class RegiaoEntregaAlterarStatusComando
    {
        public int Id { get; set; }
        public StatusEnum Status { get; set; }
    }
}
