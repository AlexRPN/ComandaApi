using Comanda.Dominio.GrupoAdicionais.Comandos;
using Comanda.Dominio.GrupoAdicionais.Entidades;
using Comanda.Dominio.GrupoAdicionais.Repositorios.Interfaces;
using Comanda.Dominio.GrupoAdicionais.Servicos.Interfaces;
using Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces;

namespace Comanda.Dominio.GrupoAdicionais.Servicos
{
    public class GrupoAdicionalServico : IGrupoAdicionalServico
    {
        private readonly IGrupoAdicionalRepositorio grupoAdicionalRepositorio;
        private readonly IUsuarioLogado usuarioLogado;
        public GrupoAdicionalServico(IGrupoAdicionalRepositorio grupoAdicionalRepositorio, IUsuarioLogado usuarioLogado)
        {
            this.grupoAdicionalRepositorio = grupoAdicionalRepositorio;
            this.usuarioLogado = usuarioLogado;
        }

        public async Task<List<GrupoAdicional>> InserirAsync(List<GrupoAdicionalComando> comandos, CancellationToken cancellationToken)
        {
            var empresaId = usuarioLogado.EmpresaId;
            var gruposAdicionais = new List<GrupoAdicional>();

            foreach (var comando in comandos)
            {
                comando.EmpresaId = empresaId;
                var grupoAdicional = new GrupoAdicional(comando);

                gruposAdicionais.Add(grupoAdicional);
            }

            return await grupoAdicionalRepositorio.InserirAsync(gruposAdicionais, cancellationToken);
        }

        public async Task<GrupoAdicional> RecuperarAsync(int grupoAdicionalId, CancellationToken cancellationToken)
        {
            var empresaId = usuarioLogado.EmpresaId;
            var grupoAdicional = await grupoAdicionalRepositorio.RecuperarAsync(x => x.EmpresaId == empresaId && x.Id == grupoAdicionalId, cancellationToken);

            if (grupoAdicional is null)
            {
                throw new Exception($"Grupo adicional {grupoAdicionalId} não encontrado para esta empresa!");
            }

            return grupoAdicional;
        }
    }
}
