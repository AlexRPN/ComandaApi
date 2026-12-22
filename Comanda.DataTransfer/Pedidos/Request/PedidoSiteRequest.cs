
using Comanda.DataTransfer.PedidosItens.Request;
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.DataTransfer.Pedidos.Request
{
    public class PedidoRequest
    {
        public string TelefoneCliente { get; set; }
        public TipoPedidoEnum TipoPedido { get; set; }
        public decimal ValorEntrega { get; set; }
        public string? Observacao { get; set; }
        public OrigemPedidoEnum OrigemPedido { get; set; }
        public List<PedidoItemRequest> ItensPedido { get; set; } = [];
    }
}
