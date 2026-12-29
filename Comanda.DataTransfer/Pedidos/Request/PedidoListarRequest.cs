
using Comanda.Dominio.Utils.Enumeradores;
using Comanda.Dominio.Utils.Filtros;
using Comanda.Dominio.Utils.Filtros.Enumeradores;

namespace Comanda.DataTransfer.Pedidos.Request
{
    public class PedidoListarRequest : PaginacaoFiltro
    {
        public PedidoListarRequest() : base(cpOrd: "DataPedido", tpOrd: TipoOrdenacaoEnum.Asc)
        {
        }

        public int? Id { get; set; }
        public int? EmpresaId { get; set; }
        public int? ClienteId { get; set; }
        public OrigemPedidoEnum? OrigemPedido { get; set; }
        public SituacaoPedidoEnum? SituacaoPedido { get; set; }
        public DateTime? DataPedido { get; set; }
    }
}
