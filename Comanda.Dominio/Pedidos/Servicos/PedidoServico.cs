
using Comanda.Dominio.Adicionais.Servicos.Interfaces;
using Comanda.Dominio.Clientes.Entidades;
using Comanda.Dominio.Clientes.Servicos.Interfaces;
using Comanda.Dominio.Empresas.Servicos.Interfaces;
using Comanda.Dominio.Mesas.Servicos.Interfaces;
using Comanda.Dominio.Pedidos.Comandos;
using Comanda.Dominio.Pedidos.Entidades;
using Comanda.Dominio.Pedidos.Repositorios.Filtros;
using Comanda.Dominio.Pedidos.Repositorios.Interfaces;
using Comanda.Dominio.Pedidos.Servicos.Interfaces;
using Comanda.Dominio.PedidosItens.Comandos;
using Comanda.Dominio.Produtos.Entidades;
using Comanda.Dominio.Produtos.Servicos.Interfaces;
using Comanda.Dominio.Usuarios.Servicos.Interfaces;
using Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.Enumeradores;
using Comanda.Dominio.Utils.Filtros.Enumeradores;

namespace Comanda.Dominio.Pedidos.Servicos
{
    public class PedidoServico : IPedidoServico
    {
        private readonly IPedidoRepositorio pedidoRepositorio;
        private readonly IEmpresaServico empresaServico;
        private readonly IClienteServico clienteServico;
        private readonly IMesaServico mesaServico;
        private readonly IUsuarioServico usuarioServico;
        private readonly IProdutoServico produtoServico;
        private readonly IAdicionalServico adicionalServico;
        private readonly IUsuarioLogado usuarioLogado;
        public PedidoServico(IPedidoRepositorio pedidoRepositorio,
                             IEmpresaServico empresaServico,
                             IClienteServico clienteServico,
                             IMesaServico mesaServico,
                             IUsuarioServico usuarioServico,
                             IProdutoServico produtoServico,
                             IAdicionalServico adicionalServico,
                             IUsuarioLogado usuarioLogado)
        {
            this.pedidoRepositorio = pedidoRepositorio;
            this.empresaServico = empresaServico;
            this.clienteServico = clienteServico;
            this.mesaServico = mesaServico;
            this.usuarioServico = usuarioServico;
            this.produtoServico = produtoServico;
            this.adicionalServico = adicionalServico;
            this.usuarioLogado = usuarioLogado;
        }

        public async Task<Pedido> InserirAsync(PedidoComando comando, CancellationToken cancellationToken)
        {
            var empresa = await empresaServico.ValidarAsync(comando.EmpresaId, cancellationToken);

            if (comando.UsuarioId.HasValue)
            {
                await usuarioServico.ValidarAsync(comando.UsuarioId.Value, cancellationToken);
            }

            var cliente = await clienteServico.RecuperarPorTelefoneAsync(comando.TelefoneCliente,
                                                                         empresa.Id,
                                                                         cancellationToken);

            ValidarCliente(cliente);

            comando.ClienteId = cliente.Id;
            comando.Cliente = cliente;

            await ValidarMesaAsync(comando, empresa.Id, cancellationToken);

            await ValidarItensECalcularValoresAsync(comando, empresa.Id, cancellationToken);

            comando.Situacao = SituacaoPedidoEnum.Preparando;

            comando.DataPedido = DateTime.Now;

            var pedido = new Pedido(comando);

            return await pedidoRepositorio.InserirAsync(pedido, cancellationToken);
        }

        public async Task<Pedido> RecuperarPedidoCompletoAsync(int pedidoId, int empresaId, CancellationToken cancellationToken)
        {
            var pedido = await pedidoRepositorio.RecuperarPedidoCompletoAsync(pedidoId, empresaId, cancellationToken);

            if (pedido is null)
            {
                throw new ArgumentException("Pedido não encontrado.");
            }

            return pedido;
        }

        public async Task<Pedido> RecuperarAsync(int idPedido, CancellationToken cancellationToken)
        {
            var empresaId = usuarioLogado.EmpresaId;
            var pedido = await pedidoRepositorio.RecuperarAsync(x => x.Id == idPedido &&
                                                                     x.EmpresaId == empresaId,
                                                                     cancellationToken);

            if (pedido is null)
            {
                throw new ArgumentException("Pedido não encontrado!");
            }

            return pedido;
        }

        public async Task<IQueryable<Pedido>> FiltrarAsync(PedidoListarFiltro filtro, CancellationToken cancellationToken)
        {
            return await pedidoRepositorio.FiltrarAsync(filtro, cancellationToken);
        }

        public async Task<PaginacaoConsulta<Pedido>> ListarPaginadoAsync(IQueryable<Pedido> query, 
                                                                         int qt, 
                                                                         int pg, 
                                                                         string cpOrd, 
                                                                         TipoOrdenacaoEnum tpOrd, 
                                                                         CancellationToken cancellationToken)
        {
            return await pedidoRepositorio.ListarPaginadoAsync(query, qt, pg, cpOrd, tpOrd, cancellationToken);
        }

        private static void ValidarCliente( Cliente cliente)
        {
            if (cliente.Status is StatusEnum.Inativo or StatusEnum.Bloqueado)
            {
                throw new ArgumentException("Cliente não está ativo para geração da venda!");
            }
        }

        private async Task ValidarMesaAsync(PedidoComando comando, int empresaId, CancellationToken cancellationToken)
        {
            if (comando.TipoPedido != TipoPedidoEnum.Mesa)
            {
                return;
            }

            if (!comando.MesaId.HasValue)
            {
                throw new ArgumentException("A mesa deve ser informada para pedidos do tipo Mesa.");
            }

            await mesaServico.ValidarAsync( comando.MesaId.Value, empresaId, cancellationToken);
        }

        private async Task ValidarItensECalcularValoresAsync(PedidoComando comando, int empresaId, CancellationToken cancellationToken)
        {
            if (comando.ItensPedido is null || comando.ItensPedido.Count == 0)
            {
                throw new ArgumentException("O pedido deve conter ao menos um item.");
            }

            decimal valorProdutos = 0;

            foreach (var item in comando.ItensPedido)
            {
                var produto = await produtoServico.RecuperarComVariacoesAsync(item.ProdutoId, empresaId, cancellationToken);

                ValidarProduto(produto, empresaId);

                var variacao = produto.ProdutoVariacao.FirstOrDefault(x => x.Id == item.ProdutoVariacaoId);

                if (variacao is null)
                {
                    throw new ArgumentException($"Variação informada não encontrada para o produto {item.ProdutoId}.");
                }

                if (variacao.Status != StatusEnum.Ativo)
                {
                    throw new ArgumentException($"A variação {item.ProdutoVariacaoId} não está ativa.");
                }

                if (item.Quantidade <= 0)
                {
                    throw new ArgumentException("A quantidade do item deve ser maior que zero.");
                }

                item.ValorUnitario = variacao.Preco;

                item.ValorTotal =
                    variacao.Preco *
                    item.Quantidade;

                await ValidarAdicionaisAsync(item, produto, empresaId, cancellationToken);

                valorProdutos += item.ValorTotal;
            }

            comando.ValorProduto = valorProdutos;

            comando.ValorTotal = valorProdutos + comando.ValorEntrega + (comando.ValorTaxaServico ?? 0m);
        }

        private static void ValidarProduto( Produto produto, int empresaId)
        {
            if (produto.EmpresaId != empresaId)
            {
                throw new ArgumentException("Produto inválido para a empresa informada.");
            }

            if (produto.Status != StatusEnum.Ativo || produto.SituacaoProduto != SituacaoProdutoEnum.Disponivel)
            {
                throw new ArgumentException($"Não é possível gerar venda para o produto {produto.Id}.");
            }
        }

        private async Task ValidarAdicionaisAsync(PedidoItemComando item, Produto produto, int empresaId, CancellationToken cancellationToken)
        {
            if (item.Adicionais is null || item.Adicionais.Count == 0)
            {
                return;
            }

            foreach (var adicionalComando in item.Adicionais)
            {
                var adicional = await adicionalServico.RecuperarPorEmpresaAsync(adicionalComando.AdicionalId,
                                                                                empresaId,
                                                                                cancellationToken);

                var adicionalPertenceAoProduto = produto.ProdutosGruposAdicionais.Any(x => x.GrupoAdicionalId ==
                                                                                           adicional.GrupoAdicionalId);

                if (!adicionalPertenceAoProduto)
                {
                    throw new ArgumentException($"O adicional {adicional.Id} não pertence ao produto {produto.Id}.");
                }

                if (adicional.Status != StatusEnum.Ativo)
                {
                    throw new ArgumentException($"O adicional {adicional.Id} não está ativo.");
                }

                if (adicionalComando.Quantidade <= 0)
                {
                    throw new ArgumentException("A quantidade do adicional deve ser maior que zero.");
                }

                adicionalComando.Valor = adicional.Valor;

                var valorTotalAdicional = adicional.Valor * adicionalComando.Quantidade;

                item.ValorTotal += valorTotalAdicional;
            }
        }
    }
}
