using Comanda.Dominio.Adicionais.Comandos;
using Comanda.Dominio.Adicionais.Entidades;
using Comanda.Dominio.Adicionais.Repositorios.Filtros;
using Comanda.Dominio.Adicionais.Repositorios.Interfaces;
using Comanda.Infra.Data;
using Comanda.Infra.Genericos;
using Microsoft.EntityFrameworkCore;

namespace Comanda.Infra.Adicionais.Repositorios
{
    public class AdicionalRepositorio : GenericoRepositorio<Adicional>, IAdicionalRepositorio
    {
        public AdicionalRepositorio(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public Task<IQueryable<Adicional>> FiltrarAsync(AdicionalListarFiltro filtro, CancellationToken cancellationToken)
        {
            IQueryable<Adicional> query = appDbContext.Adicionais.AsNoTracking();

            if (filtro.Id.HasValue)
            {
                query = query.Where(g => g.Id == filtro.Id.Value);
            }

            if (filtro.Status.HasValue)
            {
                query = query.Where(p => p.Status == filtro.Status.Value);
            }

            if (!string.IsNullOrWhiteSpace(filtro.Nome))
            {
                var nome = filtro.Nome.Trim();
                query = query.Where(g => g.Nome.Contains(nome));
            }

            return Task.FromResult(query);
        }

        public async Task<List<Adicional>> InserirAsync(List<AdicionalComando> comando, CancellationToken cancellationToken)
        {
            var adicionais = comando.Select(comando => new Adicional(comando)).ToList();

            await appDbContext.Adicionais.AddRangeAsync(adicionais, cancellationToken);
            return adicionais;
        }

        public async Task<Adicional?> RecuperarComGrupoAsync(int id, CancellationToken cancellationToken)
        {
            return await appDbContext.Adicionais.Include(x => x.GrupoAdicional)
                                                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }
    }
}
