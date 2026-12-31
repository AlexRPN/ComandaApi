using Comanda.Dominio.Genericos;
using Comanda.Dominio.GrupoAdicionais.Entidades;
using Comanda.Dominio.GrupoAdicionais.Repositorios.Filtros;

namespace Comanda.Dominio.GrupoAdicionais.Repositorios.Interfaces
{
    public interface IGrupoAdicionalRepositorio : IGenericoRepositorio<GrupoAdicional>
    {
        Task<List<GrupoAdicional>> InserirAsync(List<GrupoAdicional> gruposAdicionais, CancellationToken cancellationToken);
        Task<IQueryable<GrupoAdicional>> FiltrarAsync(GrupoAdicionalListarFiltro filtro, CancellationToken cancellationToken);
    }
}
