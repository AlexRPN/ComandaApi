
using Comanda.DataTransfer.PedidosItens.Request;
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.DataTransfer.Pedidos.Request
{
    public class PedidoRequest
    {
        public int EmpresaId { get; set; }
        public string TelefoneCliente { get; set; }
        public int? MesaId { get; set; }
        public int? UsuarioId { get; set; }
        public TipoPedidoEnum TipoPedido { get; set; }
        public decimal ValorEntrega { get; set; }
        public decimal? ValorTaxaServico { get; set; }
        public string? Observacao { get; set; }
        public List<PedidoItemRequest> ItensPedido { get; set; } = [];
    }
}
