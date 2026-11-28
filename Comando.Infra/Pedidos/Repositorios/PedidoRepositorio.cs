
using Comanda.Dominio.Pedidos.Entidades;
using Comanda.Dominio.Pedidos.Repositorios.Interfaces;
using Comanda.Infra.Data;
using Comanda.Infra.Genericos;

namespace Comanda.Infra.Pedidos.Repositorios
{
    public class PedidoRepositorio : GenericoRepositorio<Pedido>, IPedidoRepositorio
    {
        public PedidoRepositorio(AppDbContext appDbContext) : base(appDbContext)
        {
        }
    }
}
