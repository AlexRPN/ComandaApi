using Comanda.DataTransfer.Adicionais.Response;

namespace Comanda.DataTransfer.PedidosItensAdicionais.Response
{
    public class PedidoItemAdicionalResponse
    {
        public int Id { get; set; }
        public int AdicionalId { get; set; }
        public int Quantidade { get; set; }
        public decimal Valor { get; set; }
        public AdicionalResponse Adicional { get; set; }
    }
}
