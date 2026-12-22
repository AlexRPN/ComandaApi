
using Comanda.Dominio.Genericos;
using Comanda.Dominio.Pedidos.Entidades;

namespace Comanda.Dominio.Pedidos.Repositorios.Interfaces
{
    public interface IPedidoRepositorio : IGenericoRepositorio<Pedido>
    {
        Task<Pedido?> RecuperarPedidoCompletoAsync(int pedidoId, int empresaId, CancellationToken cancellationToken);
    }
}
