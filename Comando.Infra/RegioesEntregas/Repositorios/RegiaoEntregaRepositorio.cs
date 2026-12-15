
using Comanda.Dominio.RegioesEntregas.Entidades;
using Comanda.Dominio.RegioesEntregas.Repositorios.Filtros;
using Comanda.Dominio.RegioesEntregas.Repositorios.Interfaces;
using Comanda.Infra.Data;
using Comanda.Infra.Genericos;
using Microsoft.EntityFrameworkCore;

namespace Comanda.Infra.RegioesEntregas.Repositorios
{
    public class RegiaoEntregaRepositorio : GenericoRepositorio<RegiaoEntrega>, IRegiaoEntregaRepositorio
    {
        public RegiaoEntregaRepositorio(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public async Task<IQueryable<RegiaoEntrega>> FiltrarAsync(RegiaoEntregaListarFiltro filtro, 
                                                                  CancellationToken cancellationToken)
        {
            IQueryable<RegiaoEntrega> query = appDbContext.RegioesEntregas
                .AsNoTracking()
                .Include(e => e.Empresa)
                .AsQueryable();

            if(filtro.Id > 0)
            {
                query = query.Where(e => e.Id == filtro.Id);
            }

            if (filtro.EmpresaId > 0)
            {
                query = query.Where(e => e.EmpresaId == filtro.EmpresaId);
            }

            if (!string.IsNullOrWhiteSpace(filtro.Bairro))
            {
                var bairro = filtro.Bairro.Trim().ToUpper();

                query = query.Where(e => e.Bairro == bairro);
            }

            if (!string.IsNullOrWhiteSpace(filtro.Cidade))
            {
                var cidade = filtro.Cidade.Trim().ToUpper();

                query = query.Where(e => e.Cidade == cidade);
            }

            return query;
        }
    }
}
