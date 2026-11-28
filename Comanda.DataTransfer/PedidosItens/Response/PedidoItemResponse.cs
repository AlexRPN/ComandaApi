using Comanda.DataTransfer.PedidosItensAdicionais.Response;
using Comanda.DataTransfer.Produtos.Response;
using Comanda.DataTransfer.ProdutosVariacoes.Response;

namespace Comanda.DataTransfer.PedidosItens.Response
{
    public class PedidoItemResponse
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public int ProdutoVariacaoId { get; set; }
        public int Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal ValorTotal { get; set; }
        public string? Observacao { get; set; }
        public ProdutoResponse Produto { get; set; }
        public ProdutoVariacaoResponse ProdutoVariacao { get; set; }
        public List<PedidoItemAdicionalResponse> Adicionais { get; set; } = [];
    }
}
