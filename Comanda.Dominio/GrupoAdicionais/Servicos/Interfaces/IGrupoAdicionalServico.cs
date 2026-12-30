using Comanda.Dominio.GrupoAdicionais.Comandos;
using Comanda.Dominio.GrupoAdicionais.Entidades;
using Comanda.Dominio.GrupoAdicionais.Repositorios.Filtros;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.Filtros.Enumeradores;

namespace Comanda.Dominio.GrupoAdicionais.Servicos.Interfaces
{
    public interface IGrupoAdicionalServico
    {
        Task<List<GrupoAdicional>> InserirAsync(List<GrupoAdicionalComando> comandos, CancellationToken cancellationToken);
        Task<GrupoAdicional> RecuperarAsync(int grupoAdicionalId, int empresaId, CancellationToken cancellationToken);
        Task<IQueryable<GrupoAdicional>> FiltrarAsync(GrupoAdicionalListarFiltro filtro, CancellationToken cancellationToken);
        Task<PaginacaoConsulta<GrupoAdicional>> ListarPaginadoAsync(IQueryable<GrupoAdicional> query,
                                                                    int qt,
                                                                    int pg,
                                                                    string cpOrd,
                                                                    TipoOrdenacaoEnum tpOrd,
                                                                    CancellationToken cancellationToken);
    }
}
