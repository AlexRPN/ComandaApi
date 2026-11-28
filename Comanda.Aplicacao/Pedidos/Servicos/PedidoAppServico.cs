
using Comanda.Aplicacao.Pedidos.Servicos.Interfaces;
using Comanda.Aplicacao.Transacoes.Interfaces;
using Comanda.DataTransfer.Adicionais.Response;
using Comanda.DataTransfer.Clientes.Response;
using Comanda.DataTransfer.Pedidos.Request;
using Comanda.DataTransfer.Pedidos.Response;
using Comanda.DataTransfer.PedidosItens.Response;
using Comanda.DataTransfer.PedidosItensAdicionais.Response;
using Comanda.DataTransfer.Produtos.Response;
using Comanda.DataTransfer.ProdutosVariacoes.Response;
using Comanda.Dominio.Adicionais.Servicos.Interfaces;
using Comanda.Dominio.Clientes.Servicos.Interfaces;
using Comanda.Dominio.Pedidos.Comandos;
using Comanda.Dominio.Pedidos.Entidades;
using Comanda.Dominio.Pedidos.Servicos.Interfaces;
using Comanda.Dominio.PedidosItens.Comandos;
using Comanda.Dominio.PedidosItens.Servicos.Interfaces;
using Comanda.Dominio.PedidosItensAdicionais.Comandos;
using Comanda.Dominio.PedidosItensAdicionais.Entidades;
using Comanda.Dominio.PedidosItensAdicionais.Servicos.Interfaces;
using Comanda.Dominio.Produtos.Servicos.Interfaces;
using Comanda.Dominio.ProdutosGruposAdicionais.Comandos;
using Comanda.Dominio.ProdutosGruposAdicionais.Servicos.Interfaces;
using Mapster;
using Microsoft.Extensions.Logging;

namespace Comanda.Aplicacao.Pedidos.Servicos
{
    public class PedidoAppServico : IPedidoAppServico
    {
        private readonly IPedidoServico pedidoServico;
        private readonly IPedidoItemServico pedidoItemServico;
        private readonly IPedidoItemAdicionalServico pedidoItemAdicionalServico;
        private readonly IProdutoGrupoAdicionalServico produtoGrupoAdicionalServico;
        private readonly IClienteServico clienteServico;
        private readonly IProdutoServico produtoServico;
        private readonly IAdicionalServico adicionalServico;
        private readonly ILogger<PedidoAppServico> logger;
        private readonly IUnitOfWork unitOfWork;
        public PedidoAppServico(IPedidoServico pedidoServico,
                                IPedidoItemServico pedidoItemServico,
                                IPedidoItemAdicionalServico pedidoItemAdicionalServico,
                                IProdutoGrupoAdicionalServico produtoGrupoAdicionalServico,
                                IClienteServico clienteServico,
                                IProdutoServico produtoServico,
                                IAdicionalServico adicionalServico,
                                ILogger<PedidoAppServico> logger,
                                IUnitOfWork unitOfWork)
        {
            this.pedidoServico = pedidoServico;
            this.pedidoItemServico = pedidoItemServico;
            this.pedidoItemAdicionalServico = pedidoItemAdicionalServico;
            this.produtoGrupoAdicionalServico = produtoGrupoAdicionalServico;
            this.clienteServico = clienteServico;
            this.produtoServico = produtoServico;
            this.adicionalServico = adicionalServico;
            this.logger = logger;
            this.unitOfWork = unitOfWork;
        }

        public async Task<PedidoResponse> InserirAsync(PedidoRequest request, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);
                logger.LogInformation("Iniciando criação do pedido!");

                var pedidoComando = request.Adapt<PedidoComando>();

                // Inserção Pedido
                var pedido = await pedidoServico.InserirAsync(pedidoComando, cancellationToken);

                if (pedido is null)
                {
                    logger.LogError("Erro ao criar pedido.");
                    throw new ArgumentException("Erro ao criar pedido!");
                }

                await unitOfWork.CommitAsync(cancellationToken);

                // Inserção dos itens no pedido
                var itensPedido = pedidoComando.ItensPedido;

                foreach (var itemComando in itensPedido)
                {
                    itemComando.PedidoId = pedido.Id;
                    itemComando.EmpresaId = request.EmpresaId;
                }

                var itensPedidos = (await pedidoItemServico.InserirAsync(itensPedido,cancellationToken)).ToList();

                if (itensPedidos.Count == 0 || itensPedidos.Count != itensPedido.Count)
                {
                    logger.LogError("A quantidade de itens inseridos não corresponde ao pedido {PedidoId}.", pedido.Id);
                    throw new ArgumentException("Erro ao inserir os itens do pedido!");
                }

                await unitOfWork.CommitAsync(cancellationToken);

                // Inserção dos Adicionais
                var adicionaisComando = new List<PedidoItemAdicionalComando>();

                for (var i = 0; i < itensPedido.Count; i++)
                {
                    var pedidoItem = itensPedidos[i];
                    var itemComando = itensPedido[i];

                    if (itemComando.Adicionais is null)
                    {
                        continue;
                    }

                    foreach (var adicionalComando in itemComando.Adicionais)
                    {
                        adicionaisComando.Add(
                            new PedidoItemAdicionalComando
                            {
                                PedidoItemId = pedidoItem.Id,
                                AdicionalId = adicionalComando.AdicionalId,
                                Quantidade = adicionalComando.Quantidade,
                                Valor = adicionalComando.Valor
                            });
                    }
                }

                var adicionaisInseridos = new List<PedidoItemAdicional>();
                var produtoGrupoAdicionalComando = new List<ProdutoGrupoAdicionalComando>();

                if (adicionaisComando.Count > 0)
                {
                    adicionaisInseridos = (await pedidoItemAdicionalServico.InserirAsync(adicionaisComando, 
                                                                                         cancellationToken)).ToList();

                    foreach (var itens in adicionaisInseridos)
                    {
                        var comandoProdutoGrupoAdicional = new ProdutoGrupoAdicionalComando
                        {
                            ProdutoId = itens.PedidoItem.ProdutoId,
                            GrupoAdicionalId = itens.Adicional.GrupoAdicionalId
                        };

                        produtoGrupoAdicionalComando.Add(comandoProdutoGrupoAdicional);
                    }

                    await produtoGrupoAdicionalServico.InserirAsync(produtoGrupoAdicionalComando, cancellationToken);

                    if (adicionaisInseridos.Count != adicionaisComando.Count)
                    {
                        logger.LogError("A quantidade de adicionais inseridos não corresponde ao pedido {PedidoId}.", pedido.Id);
                        throw new ArgumentException("Erro ao inserir os adicionais do pedido!");
                    }

                    await unitOfWork.CommitAsync(cancellationToken);
                }

                // Mapeamento para o response
                var pedidoResponse = pedido.Adapt<PedidoResponse>();

                pedidoResponse.Cliente = pedido.Cliente.Adapt<ClienteResponse>();

                pedidoResponse.ItensPedido = [];

                for (var i = 0; i < itensPedidos.Count; i++)
                {
                    var pedidoItem = itensPedidos[i];
                    var itemRequest = request.ItensPedido[i];

                    var produto = await produtoServico.RecuperarComVariacoesAsync(itemRequest.ProdutoId, cancellationToken);

                    var produtoVariacao = produto.ProdutoVariacao.FirstOrDefault(x => x.Id == itemRequest.ProdutoVariacaoId);

                    if (produtoVariacao is null)
                    {
                        throw new ArgumentException($"Variação {itemRequest.ProdutoVariacaoId} " +
                                                    $"não encontrada para o produto {itemRequest.ProdutoId}.");
                    }

                    var itemResponse = pedidoItem.Adapt<PedidoItemResponse>();
                    itemResponse.Produto = produto.Adapt<ProdutoResponse>();
                    itemResponse.ProdutoVariacaoId = produtoVariacao.Id;
                    itemResponse.ProdutoVariacao = produtoVariacao.Adapt<ProdutoVariacaoResponse>();
                    itemResponse.Adicionais = [];

                    var adicionaisDoItem = adicionaisInseridos.Where(x => x.PedidoItemId == pedidoItem.Id).ToList();

                    foreach (var adicionalInserido in adicionaisDoItem)
                    {
                        var adicional = await adicionalServico.RecuperarAsync(adicionalInserido.AdicionalId, cancellationToken);

                        var adicionalResponse = adicionalInserido.Adapt<PedidoItemAdicionalResponse>();

                        adicionalResponse.Adicional = adicional.Adapt<AdicionalResponse>();

                        itemResponse.Adicionais.Add(adicionalResponse);
                    }

                    pedidoResponse.ItensPedido.Add(itemResponse);
                }

                // Finalização da criação do pedido
                await unitOfWork.CommitTransactionAsync(cancellationToken);

                logger.LogInformation("Pedido {PedidoId} criado com sucesso.", pedido.Id);
                pedidoResponse.Mensagem = $"Pedido # {pedido.Id} criado com sucesso";

                return pedidoResponse;
            }
            catch (Exception ex)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);

                logger.LogError(ex, "Erro durante a criação do pedido!.");
                throw new ArgumentException($"Erro ao gerar o pedido!", ex);
            }
        }
    }
}
