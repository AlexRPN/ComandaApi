using Comanda.DataTransfer.GruposAdicionais.Request;
using Comanda.DataTransfer.GruposAdicionais.Response;
using Comanda.Dominio.Utils.Consultas;

namespace Comanda.Aplicacao.GruposAdicionais.Servicos.Interfaces
{
    public interface IGrupoAdicionalAppServico
    {
        Task<List<GrupoAdicionalResponse>> InserirAsync(List<GrupoAdicionalRequest> requests, 
                                                        CancellationToken cancellationToken);
        Task<PaginacaoConsulta<GrupoAdicionalListarResponse>> ListarPaginadoAsync(GrupoAdicionalListarRequest request,
                                                                                  CancellationToken cancellationToken);
    }
}
