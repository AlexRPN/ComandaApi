
using Comanda.Dominio.PedidosItensAdicionais.Entidades;
using Comanda.Dominio.PedidosItensAdicionais.Repositorios.Interfaces;
using Comanda.Infra.Data;
using Comanda.Infra.Genericos;

namespace Comanda.Infra.PedidosItensAdicionais.Repositorios
{
    public class PedidoItemAdicionalRepositorio : GenericoRepositorio<PedidoItemAdicional>, 
                                                  IPedidoItemAdicionalRepositorio
    {
        public PedidoItemAdicionalRepositorio(AppDbContext appDbContext) : base(appDbContext)
        {
        }
    }
}
