
using Comanda.Dominio.RegioesEntregas.Comandos;
using Comanda.Dominio.RegioesEntregas.Entidades;
using Comanda.Dominio.RegioesEntregas.Repositorios.Filtros;
using Comanda.Dominio.RegioesEntregas.Repositorios.Interfaces;
using Comanda.Dominio.RegioesEntregas.Servicos.Interfaces;
using Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.Enumeradores;
using Comanda.Dominio.Utils.Filtros.Enumeradores;

namespace Comanda.Dominio.RegioesEntregas.Servicos
{
    public class RegiaoEntregaServico : IRegiaoEntregaServico
    {
        private readonly IRegiaoEntregaRepositorio regiaoEntregaRepositorio;
        private readonly IUsuarioLogado usuarioLogado;
        public RegiaoEntregaServico(IRegiaoEntregaRepositorio regiaoEntregaRepositorio, 
                                    IUsuarioLogado usuarioLogado)
        {
            this.regiaoEntregaRepositorio = regiaoEntregaRepositorio;
            this.usuarioLogado = usuarioLogado;
        }

        public async Task<RegiaoEntrega> AlterarStatusAsync(RegiaoEntregaAlterarStatusComando comando, CancellationToken cancellationToken)
        {
            var empresaId = usuarioLogado.EmpresaId;

            var regiaoValida = await regiaoEntregaRepositorio.RecuperarAsync(x => x.Id == comando.Id &&
                                                                                  x.EmpresaId == empresaId, cancellationToken);

            if (regiaoValida is null)
            {
                throw new ArgumentException("Região de entrega inválida!");
            }

            regiaoValida.SetStatus(comando.Status);

            return await regiaoEntregaRepositorio.EditarAsync(regiaoValida, cancellationToken);
        }

        public async Task<RegiaoEntrega> EditarAsync(RegiaoEntregaEditarComando comando, CancellationToken cancellationToken)
        {
            var empresaId = usuarioLogado.EmpresaId;
            var regiaoEntrega = await regiaoEntregaRepositorio.RecuperarAsync(x => x.Id == comando.Id &&
                                                                               x.EmpresaId == empresaId,
                                                                               cancellationToken);

            if (regiaoEntrega == null)
            {
                throw new ArgumentException("Região de entrega não encontrada!");
            }

            regiaoEntrega.SetTaxaEntrega(comando.TaxaEntrega);
            regiaoEntrega.SetTempoEntregaMinutos(comando.TempoEntregaMinutos);

            var regiaoEntregaEditada = await regiaoEntregaRepositorio.EditarAsync(regiaoEntrega, cancellationToken);

            return regiaoEntregaEditada;
        }

        public async Task<IQueryable<RegiaoEntrega>> FiltrarAsync(RegiaoEntregaListarFiltro filtro, CancellationToken cancellationToken)
        {
            filtro.EmpresaId = usuarioLogado.EmpresaId;
            return await regiaoEntregaRepositorio.FiltrarAsync(filtro, cancellationToken);
        }

        public async Task<List<RegiaoEntrega>> InserirAsync(List<RegiaoEntregaComando> comando, CancellationToken cancellationToken)
        {
            var empresaId = usuarioLogado.EmpresaId;
            List<RegiaoEntrega> regioesEntregas = new List<RegiaoEntrega>();

            foreach (var itens in comando)
            {
                var uf = itens.Uf.Trim().ToUpper();
                var cidade = itens.Cidade.Trim().ToUpper();
                var bairro = itens.Bairro.Trim().ToUpper();

                var bairroValido = await regiaoEntregaRepositorio.ValidarAsync(x => x.EmpresaId == empresaId &&
                                                                               x.Uf == uf &&
                                                                               x.Cidade == cidade &&
                                                                               x.Bairro == bairro,
                                                                               cancellationToken);

                if (bairroValido)
                {
                    throw new ArgumentException($"O bairro {bairro} já está cadastrado para essa empresa!");
                }

                var regioesEntregasComando = new RegiaoEntregaComando
                {
                    EmpresaId = empresaId,
                    Uf = uf,
                    Bairro = bairro,
                    Cidade = cidade,
                    TempoEntregaMinutos = itens.TempoEntregaMinutos,
                    TaxaEntrega = itens.TaxaEntrega,
                    Status = StatusEnum.Ativo
                };

                RegiaoEntrega regioes = new RegiaoEntrega(regioesEntregasComando);

                regioesEntregas.Add(regioes);
            }

            var regioesCadastradas = (await regiaoEntregaRepositorio.InserirAsync(regioesEntregas, cancellationToken)).ToList();

            if(regioesCadastradas.Count == 0)
            {
                throw new ArgumentException("Erro ao cadastrar as regiões de entrega!");
            }

            return regioesCadastradas;
        }

        public async Task<PaginacaoConsulta<RegiaoEntrega>> ListarPaginadoAsync(IQueryable<RegiaoEntrega> query, 
                                                                                int qt, 
                                                                                int pg, 
                                                                                string cpOrd, 
                                                                                TipoOrdenacaoEnum tpOrd, 
                                                                                CancellationToken cancellationToken)
        {
            return await regiaoEntregaRepositorio.ListarPaginadoAsync(query, qt, pg, cpOrd, tpOrd, cancellationToken);
        }
    }
}
