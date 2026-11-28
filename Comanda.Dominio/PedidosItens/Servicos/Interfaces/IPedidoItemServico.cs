
using Comanda.Dominio.PedidosItens.Comandos;
using Comanda.Dominio.PedidosItens.Entidades;

namespace Comanda.Dominio.PedidosItens.Servicos.Interfaces
{
    public interface IPedidoItemServico
    {
        Task<IEnumerable<PedidoItem>> InserirAsync(List<PedidoItemComando> comando, CancellationToken cancellationToken);
    }
}
