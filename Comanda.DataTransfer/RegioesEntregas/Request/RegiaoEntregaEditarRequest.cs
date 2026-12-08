
namespace Comanda.DataTransfer.RegioesEntregas.Request
{
    public class RegiaoEntregaEditarRequest
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public int TempoEntregaMinutos { get; set; }
        public decimal TaxaEntrega { get; set; }
    }
}
