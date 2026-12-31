
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.Dominio.Adicionais.Repositorios.Filtros
{
    public class AdicionalListarFiltro
    {
        public int? Id { get; set; }
        public string? Nome { get; set; }
        public StatusEnum? Status { get; set; }
    }
}
