
using Comanda.DataTransfer.Pedidos.Request;
using Comanda.DataTransfer.Pedidos.Response;

namespace Comanda.Aplicacao.Pedidos.Servicos.Interfaces
{
    public interface IPedidoAppServico
    {
        Task<PedidoResponse> InserirAsync(PedidoRequest request, CancellationToken cancellationToken);
    }
}
