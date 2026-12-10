
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.DataTransfer.RegioesEntregas.Request
{
    public class RegiaoEntregaAlterarStatusRequest
    {
        public int Id { get; set; }
        public StatusEnum Status { get; set; }
    }
}
