
using Comanda.Dominio.PedidosItensAdicionais.Comandos;
using Comanda.Dominio.PedidosItensAdicionais.Entidades;

namespace Comanda.Dominio.PedidosItensAdicionais.Servicos.Interfaces
{
    public interface IPedidoItemAdicionalServico
    {
        Task<IEnumerable<PedidoItemAdicional>> InserirAsync(List<PedidoItemAdicionalComando> comando, 
                                                            CancellationToken cancellationToken);
    }
}
