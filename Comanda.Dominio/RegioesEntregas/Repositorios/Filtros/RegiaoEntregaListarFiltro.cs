
namespace Comanda.Dominio.RegioesEntregas.Repositorios.Filtros
{
    public class RegiaoEntregaListarFiltro
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Uf { get; set; }
    }
}
