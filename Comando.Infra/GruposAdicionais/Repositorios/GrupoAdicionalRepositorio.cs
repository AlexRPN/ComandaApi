using Comanda.Dominio.GrupoAdicionais.Entidades;
using Comanda.Dominio.GrupoAdicionais.Repositorios.Filtros;
using Comanda.Dominio.GrupoAdicionais.Repositorios.Interfaces;
using Comanda.Infra.Data;
using Comanda.Infra.Genericos;
using Microsoft.EntityFrameworkCore;

namespace Comanda.Infra.GruposAdicionais.Repositorios
{
    public class GrupoAdicionalRepositorio : GenericoRepositorio<GrupoAdicional>, IGrupoAdicionalRepositorio
    {
        public GrupoAdicionalRepositorio(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public Task<IQueryable<GrupoAdicional>> FiltrarAsync(GrupoAdicionalListarFiltro filtro, CancellationToken cancellationToken)
        {
            IQueryable<GrupoAdicional> query = appDbContext.GruposAdicionais
                .AsNoTracking()
                .Include(a => a.Adicionais);

            if (filtro.Id.HasValue)
            {
                query = query.Where(g => g.Id == filtro.Id.Value);
            }

            if (filtro.EmpresaId.HasValue)
            {
                query = query.Where(g => g.EmpresaId == filtro.EmpresaId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filtro.Nome))
            {
                var nome = filtro.Nome.Trim();
                query = query.Where(g => g.Nome.Contains(nome));
            }

            return Task.FromResult(query);
        }

        public async Task<List<GrupoAdicional>> InserirAsync(List<GrupoAdicional> gruposAdicionais, CancellationToken cancellationToken)
        {
            await appDbContext.GruposAdicionais.AddRangeAsync(gruposAdicionais, cancellationToken);

            return gruposAdicionais;
        }
    }
}
