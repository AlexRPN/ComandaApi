
using Comanda.Dominio.Pedidos.Entidades;
using Comanda.Dominio.Pedidos.Repositorios.Interfaces;
using Comanda.Infra.Data;
using Comanda.Infra.Genericos;
using Microsoft.EntityFrameworkCore;

namespace Comanda.Infra.Pedidos.Repositorios
{
    public class PedidoRepositorio : GenericoRepositorio<Pedido>, IPedidoRepositorio
    {
        public PedidoRepositorio(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public async Task<Pedido?> RecuperarPedidoCompletoAsync(int pedidoId, int empresaId, CancellationToken cancellationToken)
        {
            return await appDbContext.Pedidos.AsNoTracking()
                                             .AsSplitQuery()
                                             .Include(p => p.Cliente)
                                             .Include(p => p.PedidoItem)
                                                .ThenInclude(pi => pi.Produto)
                                             .Include(p => p.PedidoItem)
                                                .ThenInclude(pi => pi.Adicionais)
                                                    .ThenInclude(pia => pia.Adicional)
                                             .FirstOrDefaultAsync(
                                                p => p.Id == pedidoId &&
                                                     p.EmpresaId == empresaId,
                                                cancellationToken);
        }
    }
}
