
using Comanda.DataTransfer.RegioesEntregas.Request;
using Comanda.DataTransfer.RegioesEntregas.Response;

namespace Comanda.Aplicacao.RegioesEntregas.Servicos.Interfaces
{
    public interface IRegiaoEntregaAppServico
    {
        Task<List<RegiaoEntregaResponse>> InserirAsync(List<RegiaoEntregaRequest> request, CancellationToken cancellationToken);
    }
}
