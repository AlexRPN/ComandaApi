
namespace Comanda.DataTransfer.RegioesEntregas.Request
{
    public class RegiaoEntregaRequest
    {
        public int EmpresaId { get; set; }
        public string Uf { get; set; }
        public string Cidade { get; set; }
        public string Bairro { get; set; }
        public int TempoEntregaMinutos { get; set; }
        public decimal TaxaEntrega { get; set; }
    }
}
