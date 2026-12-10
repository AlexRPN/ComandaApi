
using Comanda.Dominio.RegioesEntregas.Comandos;
using Comanda.Dominio.RegioesEntregas.Entidades;
using Comanda.Dominio.RegioesEntregas.Repositorios.Filtros;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.Filtros.Enumeradores;

namespace Comanda.Dominio.RegioesEntregas.Servicos.Interfaces
{
    public interface IRegiaoEntregaServico
    {
        Task<List<RegiaoEntrega>> InserirAsync(List<RegiaoEntregaComando> comando, CancellationToken cancellationToken);
        Task<RegiaoEntrega> EditarAsync(RegiaoEntregaEditarComando comando, CancellationToken cancellationToken);
        Task<RegiaoEntrega> AlterarStatusAsync(RegiaoEntregaAlterarStatusComando comando, CancellationToken cancellationToken);
        Task<PaginacaoConsulta<RegiaoEntrega>> ListarPaginadoAsync(IQueryable<RegiaoEntrega> query, 
                                                                   int qt, 
                                                                   int pg, 
                                                                   string cpOrd, 
                                                                   TipoOrdenacaoEnum tpOrd, 
                                                                   CancellationToken cancellationToken);
        Task<IQueryable<RegiaoEntrega>> FiltrarAsync(RegiaoEntregaListarFiltro filtro, CancellationToken cancellationToken);
    }
}
