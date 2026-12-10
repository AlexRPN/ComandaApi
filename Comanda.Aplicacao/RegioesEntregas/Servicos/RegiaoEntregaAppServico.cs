
using Comanda.Aplicacao.RegioesEntregas.Servicos.Interfaces;
using Comanda.Aplicacao.Transacoes.Interfaces;
using Comanda.DataTransfer.RegioesEntregas.Request;
using Comanda.DataTransfer.RegioesEntregas.Response;
using Comanda.Dominio.Empresas.Servicos.Interfaces;
using Comanda.Dominio.RegioesEntregas.Comandos;
using Comanda.Dominio.RegioesEntregas.Entidades;
using Comanda.Dominio.RegioesEntregas.Repositorios.Filtros;
using Comanda.Dominio.RegioesEntregas.Servicos.Interfaces;
using Comanda.Dominio.Utils.Consultas;
using Mapster;
using Microsoft.Extensions.Logging;

namespace Comanda.Aplicacao.RegioesEntregas.Servicos
{
    public class RegiaoEntregaAppServico : IRegiaoEntregaAppServico
    {
        private readonly IRegiaoEntregaServico regiaoEntregaServico;
        private readonly IEmpresaServico empresaServico;
        private readonly ILogger<RegiaoEntregaAppServico> logger;
        private readonly IUnitOfWork unitOfWork;
        public RegiaoEntregaAppServico(IRegiaoEntregaServico regiaoEntregaServico,
                                       IEmpresaServico empresaServico,
                                       ILogger<RegiaoEntregaAppServico> logger,
                                       IUnitOfWork unitOfWork)
        {
            this.regiaoEntregaServico = regiaoEntregaServico;
            this.empresaServico = empresaServico;
            this.logger = logger;
            this.unitOfWork = unitOfWork;
        }

        public async Task<RegiaoEntregaResponse> AlterarStatusAsync(RegiaoEntregaAlterarStatusRequest request, 
                                                              CancellationToken cancellationToken)
        {
            try
            {
                logger.LogInformation("Iniciando alteração de status da região entrega!");
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                RegiaoEntregaAlterarStatusComando comando = request.Adapt<RegiaoEntregaAlterarStatusComando>();

                var regiaoStatusAlterado = await regiaoEntregaServico.AlterarStatusAsync(comando, cancellationToken);

                await unitOfWork.CommitAsync(cancellationToken);
                await unitOfWork.CommitTransactionAsync(cancellationToken);

                logger.LogInformation("Status alterado com sucesso!");

                RegiaoEntregaResponse response = regiaoStatusAlterado.Adapt<RegiaoEntregaResponse>();
                response.Mensagem = "Status alterado com sucesso!";

                return response;

            }
            catch (Exception ex)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                logger.LogError(ex, "Erro ao alterar status!");
                throw;
            }
        }

        public async Task<RegiaoEntregaResponse> EditarAsync(RegiaoEntregaEditarRequest request, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);
                logger.LogInformation("Iniciando edição da região de entrega!");

                if (request is null)
                {
                    throw new ArgumentException("Informe a região de entrega a ser editada!");
                }

                RegiaoEntregaEditarComando comando = request.Adapt<RegiaoEntregaEditarComando>();

                var regiaoEntrega = await regiaoEntregaServico.EditarAsync(comando, cancellationToken);

                logger.LogInformation("Região de entrega editada com sucesso!");
                await unitOfWork.CommitAsync(cancellationToken);
                await unitOfWork.CommitTransactionAsync(cancellationToken);

                RegiaoEntregaResponse response = regiaoEntrega.Adapt<RegiaoEntregaResponse>();
                response.Mensagem = "Região de entrega editada com sucesso!";

                return response;

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao editar a região de entrega!");
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        public async Task<List<RegiaoEntregaResponse>> InserirAsync(List<RegiaoEntregaRequest> request, CancellationToken cancellationToken)
        {
            try
            {
                if (request is null || request.Count == 0)
                {
                    throw new ArgumentException("Informe ao menos uma região de entrega.");
                }

                await unitOfWork.BeginTransactionAsync(cancellationToken);
                logger.LogInformation("Iniciando inserção das regiões de entrega!");

                int empresaId = request[0].EmpresaId;

                if (request.Any(x => x.EmpresaId != empresaId))
                {
                    throw new ArgumentException("Todas as regiões devem pertencer à mesma empresa.");
                }

                logger.LogInformation($"Validando empresa {empresaId}!");
                await empresaServico.RecuperarAsync(empresaId, cancellationToken);

                List<RegiaoEntregaComando> comando = request.Adapt<List<RegiaoEntregaComando>>();

                var regiaoEntrega = await regiaoEntregaServico.InserirAsync(comando, cancellationToken);
                logger.LogInformation("Regiões de entrega cadastradas com sucesso!");

                await unitOfWork.CommitAsync(cancellationToken);
                await unitOfWork.CommitTransactionAsync(cancellationToken);

                List<RegiaoEntregaResponse> response = regiaoEntrega.Adapt<List<RegiaoEntregaResponse>>();

                return response;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao cadastrar as regiões de entrega!");
                await unitOfWork.RollbackTransactionAsync(cancellationToken);

                throw new ArgumentException("Erro ao cadastrar as regiões de entrega!", ex);
            }
        }

        public async Task<PaginacaoConsulta<RegiaoEntregaResponse>> ListarAsync(RegiaoEntregaListarRequest request, CancellationToken cancellationToken)
        {
            RegiaoEntregaListarFiltro filtro = request.Adapt<RegiaoEntregaListarFiltro>();
            IQueryable<RegiaoEntrega> query = regiaoEntregaServico.FiltrarAsync(filtro, cancellationToken).Result;

            PaginacaoConsulta<RegiaoEntrega> regioesEntregas = await regiaoEntregaServico.ListarPaginadoAsync(query, 
                                                                                                              request.Qt, 
                                                                                                              request.Pg,           
                                                                                                              request.CpOrd, 
                                                                                                              request.TpOrd, 
                                                                                                              cancellationToken);

            PaginacaoConsulta<RegiaoEntregaResponse> response = regioesEntregas.Adapt<PaginacaoConsulta<RegiaoEntregaResponse>>();
            return response;
        }
    }
}
