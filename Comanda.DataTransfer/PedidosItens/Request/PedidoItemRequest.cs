
using Comanda.DataTransfer.PedidosItensAdicionais.Request;

namespace Comanda.DataTransfer.PedidosItens.Request
{
    public class PedidoItemRequest
    {
        public int ProdutoId { get; set; }
        public int ProdutoVariacaoId { get; set; }
        public int Quantidade { get; set; }
        public string? Observacao { get; set; }
        public List<PedidoItemAdicionalRequest> Adicionais { get; set; } = [];
    }
}
