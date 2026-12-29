
using Comanda.Dominio.Empresas.Entidades;
using Comanda.Dominio.Pedidos.Entidades;
using Comanda.Dominio.Pedidos.Repositorios.Filtros;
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

        public Task<IQueryable<Pedido>> FiltrarAsync(PedidoListarFiltro filtro, CancellationToken cancellationToken)
        {
            IQueryable<Pedido> query = appDbContext.Pedidos
                .AsNoTracking()
                .AsSplitQuery()
                .Include(p => p.Cliente)
                .Include(p => p.Cliente.EnderecoCliente)
                .Include(p => p.PedidoItem)
                    .ThenInclude(pi => pi.Produto)
                    .ThenInclude(pv => pv.ProdutoVariacao)
                .Include(p => p.PedidoItem)
                    .ThenInclude(pi => pi.Adicionais)
                        .ThenInclude(pia => pia.Adicional)
                        .ThenInclude(ga => ga.GrupoAdicional);

            if (filtro.Id.HasValue)
            {
                query = query.Where(p => p.Id == filtro.Id.Value);
            }

            if (filtro.EmpresaId.HasValue)
            {
                query = query.Where(p => p.EmpresaId == filtro.EmpresaId.Value);
            }

            if (filtro.ClienteId.HasValue)
            {
                query = query.Where(p => p.ClienteId == filtro.ClienteId.Value);
            }

            if (filtro.OrigemPedido.HasValue)
            {
                query = query.Where(p => p.OrigemPedido == filtro.OrigemPedido.Value);
            }

            if (filtro.SituacaoPedido.HasValue)
            {
                query = query.Where(p => p.Situacao == filtro.SituacaoPedido.Value);
            }

            if (filtro.DataPedido.HasValue)
            {
                var dataInicio = filtro.DataPedido.Value.Date;
                var dataFim = dataInicio.AddDays(1);
                query = query.Where(p => p.DataPedido >= dataInicio && p.DataPedido < dataFim);
            }

            return Task.FromResult(query);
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
