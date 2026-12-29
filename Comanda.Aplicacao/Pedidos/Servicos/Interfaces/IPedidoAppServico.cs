
using Comanda.DataTransfer.Pedidos.Request;
using Comanda.DataTransfer.Pedidos.Response;
using Comanda.Dominio.Utils.Consultas;

namespace Comanda.Aplicacao.Pedidos.Servicos.Interfaces
{
    public interface IPedidoAppServico
    {
        Task<PedidoResponse> InserirAsync(PedidoRequest request, CancellationToken cancellationToken);
        Task<PaginacaoConsulta<PedidoListarResponse>> ListarPaginadoAsync(PedidoListarRequest request,
                                                                          CancellationToken cancellationToken);
    }
}
