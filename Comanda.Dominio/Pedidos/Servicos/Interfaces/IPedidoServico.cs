
using Comanda.Dominio.Pedidos.Comandos;
using Comanda.Dominio.Pedidos.Entidades;

namespace Comanda.Dominio.Pedidos.Servicos.Interfaces
{
    public interface IPedidoServico
    {
        Task<Pedido> InserirAsync(PedidoComando comando, CancellationToken cancellationToken);
        Task<Pedido> RecuperarPedidoCompletoAsync(int pedidoId, int empresaId, CancellationToken cancellationToken);
        Task<Pedido> RecuperarAsync(int idPedido, CancellationToken cancellationToken);
    }
}
