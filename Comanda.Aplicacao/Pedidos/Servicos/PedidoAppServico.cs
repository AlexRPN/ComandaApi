
using Comanda.Aplicacao.Pedidos.Servicos.Interfaces;
using Comanda.Aplicacao.Transacoes.Interfaces;
using Comanda.DataTransfer.Clientes.Response;
using Comanda.DataTransfer.Pedidos.Request;
using Comanda.DataTransfer.Pedidos.Response;
using Comanda.Dominio.Empresas.Servicos.Interfaces;
using Comanda.Dominio.Pedidos.Comandos;
using Comanda.Dominio.Pedidos.Entidades;
using Comanda.Dominio.Pedidos.Repositorios.Filtros;
using Comanda.Dominio.Pedidos.Servicos.Interfaces;
using Comanda.Dominio.PedidosItens.Comandos;
using Comanda.Dominio.PedidosItens.Entidades;
using Comanda.Dominio.PedidosItens.Servicos.Interfaces;
using Comanda.Dominio.PedidosItensAdicionais.Comandos;
using Comanda.Dominio.PedidosItensAdicionais.Servicos.Interfaces;
using Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.Enumeradores;
using Mapster;
using Microsoft.Extensions.Logging;

namespace Comanda.Aplicacao.Pedidos.Servicos
{
    public class PedidoAppServico : IPedidoAppServico
    {
        private readonly IPedidoServico pedidoServico;
        private readonly IPedidoItemServico pedidoItemServico;
        private readonly IPedidoItemAdicionalServico pedidoItemAdicionalServico;
        private readonly IUsuarioLogado usuarioLogado;
        private readonly IEmpresaServico empresaServico;
        private readonly ILogger<PedidoAppServico> logger;
        private readonly IUnitOfWork unitOfWork;
        public PedidoAppServico(IPedidoServico pedidoServico,
                                IPedidoItemServico pedidoItemServico,
                                IPedidoItemAdicionalServico pedidoItemAdicionalServico,
                                IUsuarioLogado usuarioLogado,
                                IEmpresaServico empresaServico,
                                ILogger<PedidoAppServico> logger,
                                IUnitOfWork unitOfWork)
        {
            this.pedidoServico = pedidoServico;
            this.pedidoItemServico = pedidoItemServico;
            this.pedidoItemAdicionalServico = pedidoItemAdicionalServico;
            this.usuarioLogado = usuarioLogado;
            this.empresaServico = empresaServico;
            this.logger = logger;
            this.unitOfWork = unitOfWork;
        }

        public async Task<PedidoResponse> InserirAsync(PedidoRequest request, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                logger.LogInformation("Iniciando criação do pedido.");

                var comando = request.Adapt<PedidoComando>();

                await DefinirContextoPedidoAsync(comando, cancellationToken);

                // Pedido
                var pedido = await pedidoServico.InserirAsync(comando, cancellationToken);

                if (pedido is null)
                {
                    throw new ArgumentException("Erro ao criar pedido.");
                }

                await unitOfWork.CommitAsync(cancellationToken);

                // Itens
                var itensInseridos = await InserirItensAsync(pedido, comando.ItensPedido, cancellationToken);

                await unitOfWork.CommitAsync(cancellationToken);

                // Adicionais
                await InserirAdicionaisAsync(comando.ItensPedido, itensInseridos, cancellationToken);

                await unitOfWork.CommitAsync(cancellationToken);

                // Finaliza a transação
                await unitOfWork.CommitTransactionAsync(cancellationToken);

                // Busca tudo pronto para response
                var pedidoCompleto = await pedidoServico.RecuperarPedidoCompletoAsync(pedido.Id,
                                                                                      pedido.EmpresaId,
                                                                                      cancellationToken);

                if (pedidoCompleto is null)
                {
                    throw new ArgumentException("Pedido criado, porém não foi possível recuperar seus dados.");
                }

                var response = pedidoCompleto.Adapt<PedidoResponse>();
                response.Cliente = pedidoCompleto.Cliente.Adapt<ClienteResponse>();

                response.Mensagem = $"Pedido #{pedido.Id} criado com sucesso.";

                logger.LogInformation("Pedido {PedidoId} criado com sucesso.", pedido.Id);

                return response;
            }
            catch (Exception ex)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);

                logger.LogError(ex, "Erro durante a criação do pedido.");
                throw;
            }
        }

        public async Task<PaginacaoConsulta<PedidoListarResponse>> ListarPaginadoAsync(PedidoListarRequest request, 
                                                                                 CancellationToken cancellationToken)
        {
            PedidoListarFiltro filtro = request.Adapt<PedidoListarFiltro>();

            filtro.EmpresaId = usuarioLogado.EmpresaId;
            IQueryable<Pedido> query = await pedidoServico.FiltrarAsync(filtro, cancellationToken);

            PaginacaoConsulta<Pedido> pedidos = await pedidoServico.ListarPaginadoAsync(query,
                                                                                        request.Qt,
                                                                                        request.Pg,
                                                                                        request.CpOrd,
                                                                                        request.TpOrd,
                                                                                        cancellationToken);

            PaginacaoConsulta<PedidoListarResponse> response = pedidos.Adapt<PaginacaoConsulta<PedidoListarResponse>>();

            return response;
        }

        private async Task DefinirContextoPedidoAsync(PedidoComando comando, CancellationToken cancellationToken)
        {
            if (comando.OrigemPedido == OrigemPedidoEnum.Balcao)
            {
                comando.EmpresaId = usuarioLogado.EmpresaId;
                comando.UsuarioId = usuarioLogado.UsuarioId;

                return;
            }

            if (comando.OrigemPedido == OrigemPedidoEnum.Site)
            {
                if (string.IsNullOrWhiteSpace(comando.SlugEmpresa))
                {
                    throw new ArgumentException("A empresa deve ser informada para pedidos realizados pelo site.");
                }

                var empresa = await empresaServico.RecuperarPorSlugAsync(comando.SlugEmpresa, cancellationToken);

                comando.EmpresaId = empresa.Id;
                comando.UsuarioId = null;

                return;
            }

            throw new ArgumentException("Origem do pedido inválida.");
        }

        private async Task<List<PedidoItem>> InserirItensAsync(Pedido pedido, 
                                                               List<PedidoItemComando> itensPedido, 
                                                               CancellationToken cancellationToken)
        {
            foreach (var item in itensPedido)
            {
                item.PedidoId = pedido.Id;
                item.EmpresaId = pedido.EmpresaId;
            }

            var itensInseridos = (await pedidoItemServico.InserirAsync(itensPedido, cancellationToken)).ToList();

            if (itensInseridos.Count == 0 || itensInseridos.Count != itensPedido.Count)
            {
                logger.LogError("A quantidade de itens inseridos não corresponde ao pedido {PedidoId}.", pedido.Id);

                throw new ArgumentException("Erro ao inserir os itens do pedido.");
            }

            return itensInseridos;
        }

        private async Task InserirAdicionaisAsync(List<PedidoItemComando> itensComando,
                                                  List<PedidoItem> itensInseridos,
                                                  CancellationToken cancellationToken)
        {
            var adicionaisComando = new List<PedidoItemAdicionalComando>();

            for (var i = 0; i < itensComando.Count; i++)
            {
                var itemComando = itensComando[i];
                var itemInserido = itensInseridos[i];

                if (itemComando.Adicionais is null || itemComando.Adicionais.Count == 0)
                {
                    continue;
                }

                foreach (var adicional in itemComando.Adicionais)
                {
                    adicionaisComando.Add(
                        new PedidoItemAdicionalComando
                        {
                            PedidoItemId = itemInserido.Id,
                            AdicionalId = adicional.AdicionalId,
                            Quantidade = adicional.Quantidade,
                            Valor = adicional.Valor
                        });
                }
            }

            if (adicionaisComando.Count == 0)
            {
                return;
            }

            var adicionaisInseridos = (await pedidoItemAdicionalServico.InserirAsync(adicionaisComando,
                                                                                     cancellationToken)).ToList();

            if (adicionaisInseridos.Count != adicionaisComando.Count)
            {
                throw new ArgumentException("Erro ao inserir os adicionais do pedido.");
            }
        }
    }
}
