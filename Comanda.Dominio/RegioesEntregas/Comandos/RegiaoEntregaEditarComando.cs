
namespace Comanda.Dominio.RegioesEntregas.Comandos
{
    public class RegiaoEntregaEditarComando
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public int TempoEntregaMinutos { get; set; }
        public decimal TaxaEntrega { get; set; }
    }
}
