using Comanda.Dominio.GrupoAdicionais.Comandos;
using Comanda.Dominio.GrupoAdicionais.Entidades;
using Comanda.Dominio.GrupoAdicionais.Repositorios.Filtros;
using Comanda.Dominio.GrupoAdicionais.Repositorios.Interfaces;
using Comanda.Dominio.GrupoAdicionais.Servicos.Interfaces;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.Filtros.Enumeradores;

namespace Comanda.Dominio.GrupoAdicionais.Servicos
{
    public class GrupoAdicionalServico : IGrupoAdicionalServico
    {
        private readonly IGrupoAdicionalRepositorio grupoAdicionalRepositorio;
        public GrupoAdicionalServico(IGrupoAdicionalRepositorio grupoAdicionalRepositorio)
        {
            this.grupoAdicionalRepositorio = grupoAdicionalRepositorio;
        }

        public async Task<List<GrupoAdicional>> InserirAsync(List<GrupoAdicionalComando> comandos, CancellationToken cancellationToken)
        {
            var gruposAdicionais = new List<GrupoAdicional>();

            foreach (var comando in comandos)
            {
                var grupoAdicional = new GrupoAdicional(comando);

                gruposAdicionais.Add(grupoAdicional);
            }

            return await grupoAdicionalRepositorio.InserirAsync(gruposAdicionais, cancellationToken);
        }

        public async Task<GrupoAdicional> RecuperarAsync(int grupoAdicionalId, int empresaId, CancellationToken cancellationToken)
        {
            var grupoAdicional = await grupoAdicionalRepositorio.RecuperarAsync(x => x.EmpresaId == empresaId && x.Id == grupoAdicionalId, cancellationToken);

            if (grupoAdicional is null)
            {
                throw new Exception($"Grupo adicional {grupoAdicionalId} não encontrado para esta empresa!");
            }

            return grupoAdicional;
        }

        public async Task<IQueryable<GrupoAdicional>> FiltrarAsync(GrupoAdicionalListarFiltro filtro, CancellationToken cancellationToken)
        {
            return await grupoAdicionalRepositorio.FiltrarAsync(filtro, cancellationToken);
        }

        public async Task<PaginacaoConsulta<GrupoAdicional>> ListarPaginadoAsync(IQueryable<GrupoAdicional> query,
                                                                                 int qt,
                                                                                 int pg,
                                                                                 string cpOrd,
                                                                                 TipoOrdenacaoEnum tpOrd,
                                                                                 CancellationToken cancellationToken)
        {
            return await grupoAdicionalRepositorio.ListarPaginadoAsync(query, qt, pg, cpOrd, tpOrd, cancellationToken);
        }
    }
}
