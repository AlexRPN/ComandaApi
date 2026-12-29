
using Comanda.Dominio.Genericos;
using Comanda.Dominio.Pedidos.Entidades;
using Comanda.Dominio.Pedidos.Repositorios.Filtros;

namespace Comanda.Dominio.Pedidos.Repositorios.Interfaces
{
    public interface IPedidoRepositorio : IGenericoRepositorio<Pedido>
    {
        Task<Pedido?> RecuperarPedidoCompletoAsync(int pedidoId, int empresaId, CancellationToken cancellationToken);
        Task<IQueryable<Pedido>> FiltrarAsync(PedidoListarFiltro filtro, CancellationToken cancellationToken);
    }
}
