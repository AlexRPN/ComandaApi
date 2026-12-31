using Comanda.Dominio.Adicionais.Comandos;
using Comanda.Dominio.Adicionais.Entidades;
using Comanda.Dominio.Adicionais.Repositorios.Filtros;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.Filtros.Enumeradores;

namespace Comanda.Dominio.Adicionais.Servicos.Interfaces
{
    public interface IAdicionalServico
    {
        Task<List<Adicional>> InserirAsync(List<AdicionalComando> comando, CancellationToken cancellationToken);
        Task<Adicional> RecuperarAsync(int id, CancellationToken cancellationToken);
        Task<Adicional> RecuperarPorEmpresaAsync(int id, int empresaId, CancellationToken cancellationToken);
        Task<IQueryable<Adicional>> FiltrarAsync(AdicionalListarFiltro filtro, CancellationToken cancellationToken);
        Task<PaginacaoConsulta<Adicional>> ListarPaginadoAsync(IQueryable<Adicional> query,
                                                               int qt,
                                                               int pg,
                                                               string cpOrd,
                                                               TipoOrdenacaoEnum tpOrd,
                                                               CancellationToken cancellationToken);
    }
}
