
using Comanda.Dominio.Genericos;
using Comanda.Dominio.RegioesEntregas.Entidades;
using Comanda.Dominio.RegioesEntregas.Repositorios.Filtros;

namespace Comanda.Dominio.RegioesEntregas.Repositorios.Interfaces
{
    public interface IRegiaoEntregaRepositorio : IGenericoRepositorio<RegiaoEntrega>
    {
        Task<IQueryable<RegiaoEntrega>> FiltrarAsync(RegiaoEntregaListarFiltro filtro, CancellationToken cancellationToken);
    }
}
