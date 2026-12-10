
using Comanda.DataTransfer.RegioesEntregas.Request;
using Comanda.DataTransfer.RegioesEntregas.Response;
using Comanda.Dominio.Utils.Consultas;

namespace Comanda.Aplicacao.RegioesEntregas.Servicos.Interfaces
{
    public interface IRegiaoEntregaAppServico
    {
        Task<List<RegiaoEntregaResponse>> InserirAsync(List<RegiaoEntregaRequest> request, CancellationToken cancellationToken);
        Task<RegiaoEntregaResponse> EditarAsync(RegiaoEntregaEditarRequest request, CancellationToken cancellationToken);
        Task<RegiaoEntregaResponse> AlterarStatusAsync(RegiaoEntregaAlterarStatusRequest request, CancellationToken cancellationToken);
        Task<PaginacaoConsulta<RegiaoEntregaResponse>> ListarAsync(RegiaoEntregaListarRequest request, 
                                                                   CancellationToken cancellationToken);
    }
}
