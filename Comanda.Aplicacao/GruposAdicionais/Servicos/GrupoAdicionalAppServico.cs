using Comanda.Aplicacao.GruposAdicionais.Servicos.Interfaces;
using Comanda.Aplicacao.Transacoes.Interfaces;
using Comanda.DataTransfer.GruposAdicionais.Request;
using Comanda.DataTransfer.GruposAdicionais.Response;
using Comanda.DataTransfer.Pedidos.Response;
using Comanda.Dominio.Adicionais.Comandos;
using Comanda.Dominio.Adicionais.Servicos.Interfaces;
using Comanda.Dominio.GrupoAdicionais.Comandos;
using Comanda.Dominio.GrupoAdicionais.Entidades;
using Comanda.Dominio.GrupoAdicionais.Repositorios.Filtros;
using Comanda.Dominio.GrupoAdicionais.Servicos.Interfaces;
using Comanda.Dominio.Pedidos.Entidades;
using Comanda.Dominio.Pedidos.Repositorios.Filtros;
using Comanda.Dominio.Pedidos.Servicos;
using Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces;
using Comanda.Dominio.Utils.Consultas;
using Mapster;
using Microsoft.Extensions.Logging;

namespace Comanda.Aplicacao.GruposAdicionais.Servicos
{
    public class GrupoAdicionalAppServico : IGrupoAdicionalAppServico
    {
        private readonly IGrupoAdicionalServico grupoAdicionalServico;
        private readonly IUsuarioLogado usuarioLogado;
        private readonly IAdicionalServico adicionalServico;
        private readonly ILogger<GrupoAdicionalAppServico> logger;
        private readonly IUnitOfWork unitOfWork;
        public GrupoAdicionalAppServico(IGrupoAdicionalServico grupoAdicionalServico,
                                        IUsuarioLogado usuarioLogado,
                                        IAdicionalServico adicionalServico,
                                        ILogger<GrupoAdicionalAppServico> logger,
                                        IUnitOfWork unitOfWork)
        {
            this.grupoAdicionalServico = grupoAdicionalServico;
            this.usuarioLogado = usuarioLogado;
            this.adicionalServico = adicionalServico;
            this.logger = logger;
            this.unitOfWork = unitOfWork;
        }

        public async Task<List<GrupoAdicionalResponse>> InserirAsync(List<GrupoAdicionalRequest> requests, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);
                logger.LogInformation("Iniciando inserção de {Quantidade} grupos adicionais.", requests.Count);

                int empresaId;
                List<GrupoAdicionalComando> gruposComandos = requests.Adapt<List<GrupoAdicionalComando>>();

                foreach (var grupos in gruposComandos)
                {
                    grupos.EmpresaId = usuarioLogado.EmpresaId;
                }

                var gruposInseridos = await grupoAdicionalServico.InserirAsync(gruposComandos, cancellationToken);

                await unitOfWork.CommitAsync(cancellationToken);

                for (int i = 0; i < gruposInseridos.Count; i++)
                {
                    var grupoInserido = gruposInseridos[i];
                    var grupoRequest = requests[i];

                    if (grupoRequest.Adicionais is null || !grupoRequest.Adicionais.Any())
                    {
                        continue;
                    }

                    List<AdicionalComando> adicionais = grupoRequest.Adicionais .Adapt<List<AdicionalComando>>();

                    foreach (var adicional in adicionais)
                    {
                        adicional.GrupoAdicionalId = grupoInserido.Id;
                    }

                    await adicionalServico.InserirAsync( adicionais, cancellationToken);
                }

                await unitOfWork.CommitAsync(cancellationToken);
                await unitOfWork.CommitTransactionAsync(cancellationToken);

                logger.LogInformation("Inserção dos grupos adicionais concluída com sucesso!");

                List<GrupoAdicionalResponse> response = gruposInseridos.Adapt<List<GrupoAdicionalResponse>>();

                return response;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao inserir grupos adicionais.");
                await unitOfWork.RollbackTransactionAsync(cancellationToken);

                throw new Exception( $"Erro ao inserir grupos adicionais: {ex.Message}", ex);
            }
        }

        public async Task<PaginacaoConsulta<GrupoAdicionalListarResponse>> ListarPaginadoAsync(GrupoAdicionalListarRequest request, 
                                                                                       CancellationToken cancellationToken)
        {
            GrupoAdicionalListarFiltro filtro = request.Adapt<GrupoAdicionalListarFiltro>();

            filtro.EmpresaId = usuarioLogado.EmpresaId;
            IQueryable<GrupoAdicional> query = await grupoAdicionalServico.FiltrarAsync(filtro, cancellationToken);

            PaginacaoConsulta<GrupoAdicional> pedidos = await grupoAdicionalServico.ListarPaginadoAsync(query,
                                                                                                        request.Qt,
                                                                                                        request.Pg,
                                                                                                        request.CpOrd,
                                                                                                        request.TpOrd,
                                                                                                        cancellationToken);

            PaginacaoConsulta<GrupoAdicionalListarResponse> response = pedidos.Adapt<PaginacaoConsulta<GrupoAdicionalListarResponse>>();

            return response;
        }
    }
}
