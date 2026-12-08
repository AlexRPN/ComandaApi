
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.DataTransfer.RegioesEntregas.Response
{
    public class RegiaoEntregaResponse
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public string Uf { get; set; }
        public string Cidade { get; set; }
        public string Bairro { get; set; }
        public int TempoEntregaMinutos { get; set; }
        public decimal TaxaEntrega { get; set; }
        public StatusEnum Status { get; set; }
        public string Mensagem { get; set; }
    }
}
