
using Comanda.Dominio.RegioesEntregas.Entidades;
using Comanda.Dominio.RegioesEntregas.Repositorios.Interfaces;
using Comanda.Infra.Data;
using Comanda.Infra.Genericos;

namespace Comanda.Infra.RegioesEntregas.Repositorios
{
    public class RegiaoEntregaRepositorio : GenericoRepositorio<RegiaoEntrega>, IRegiaoEntregaRepositorio
    {
        public RegiaoEntregaRepositorio(AppDbContext appDbContext) : base(appDbContext)
        {
        }
    }
}
