
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.Dominio.RegioesEntregas.Comandos
{
    public class RegiaoEntregaComando
    {
        public int EmpresaId { get; set; }
        public string Uf { get; set; }
        public string Cidade { get; set; }
        public string Bairro { get; set; }
        public int TempoEntregaMinutos { get; set; }
        public decimal TaxaEntrega { get; set; }
        public StatusEnum Status { get; set; }
    }
}
