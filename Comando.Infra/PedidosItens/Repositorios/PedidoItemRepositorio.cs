
using Comanda.Dominio.PedidosItens.Entidades;
using Comanda.Dominio.PedidosItens.Repositorios.Interfaces;
using Comanda.Infra.Data;
using Comanda.Infra.Genericos;

namespace Comanda.Infra.PedidosItens.Repositorios
{
    public class PedidoItemRepositorio : GenericoRepositorio<PedidoItem>, IPedidoItemRepositorio
    {
        public PedidoItemRepositorio(AppDbContext appDbContext) : base(appDbContext)
        {
        }
    }
}
