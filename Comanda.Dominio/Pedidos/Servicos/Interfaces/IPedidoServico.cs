
using Comanda.Dominio.Pedidos.Comandos;
using Comanda.Dominio.Pedidos.Entidades;
using Comanda.Dominio.Pedidos.Repositorios.Filtros;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.Filtros.Enumeradores;

namespace Comanda.Dominio.Pedidos.Servicos.Interfaces
{
    public interface IPedidoServico
    {
        Task<Pedido> InserirAsync(PedidoComando comando, CancellationToken cancellationToken);
        Task<Pedido> RecuperarPedidoCompletoAsync(int pedidoId, int empresaId, CancellationToken cancellationToken);
        Task<Pedido> RecuperarAsync(int idPedido, CancellationToken cancellationToken);
        Task<IQueryable<Pedido>> FiltrarAsync(PedidoListarFiltro filtro, CancellationToken cancellationToken);
        Task<PaginacaoConsulta<Pedido>> ListarPaginadoAsync(IQueryable<Pedido> query, int qt, int pg, string cpOrd,
                                                                               TipoOrdenacaoEnum tpOrd,
                                                                               CancellationToken cancellationToken);
    }
}
