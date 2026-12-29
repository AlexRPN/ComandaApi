
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.Dominio.Pedidos.Repositorios.Filtros
{
    public class PedidoListarFiltro
    {
        public int? Id { get; set; }
        public int? EmpresaId { get; set; }
        public int? ClienteId { get; set; }
        public OrigemPedidoEnum? OrigemPedido { get; set; }
        public SituacaoPedidoEnum? SituacaoPedido { get; set; }
        public DateTime? DataPedido { get; set; }
    }
}
