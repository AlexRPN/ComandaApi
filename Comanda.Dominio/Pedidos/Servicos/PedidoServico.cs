
using Comanda.Dominio.Adicionais.Servicos.Interfaces;
using Comanda.Dominio.Clientes.Servicos.Interfaces;
using Comanda.Dominio.Empresas.Servicos.Interfaces;
using Comanda.Dominio.Mesas.Servicos.Interfaces;
using Comanda.Dominio.Pedidos.Comandos;
using Comanda.Dominio.Pedidos.Entidades;
using Comanda.Dominio.Pedidos.Repositorios.Interfaces;
using Comanda.Dominio.Pedidos.Servicos.Interfaces;
using Comanda.Dominio.Produtos.Servicos.Interfaces;
using Comanda.Dominio.Usuarios.Servicos.Interfaces;
using Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces;
using Comanda.Dominio.Utils.Enumeradores;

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
            comando.EmpresaId = usuarioLogado.EmpresaId;
            comando.UsuarioId = usuarioLogado.UsuarioId;
            var empresaValida = await empresaServico.ValidarAsync(comando.EmpresaId, cancellationToken);

            var cliente = await clienteServico.RecuperarPorTelefoneAsync(
                comando.TelefoneCliente, cancellationToken);

            comando.ClienteId = cliente.Id;
            comando.Cliente = cliente;

            if (cliente.Status == StatusEnum.Inativo || cliente.Status == StatusEnum.Bloqueado)
            {
                throw new ArgumentException("Cliente não está ativo para geração da venda!");
            }

            if (comando.TipoPedido == TipoPedidoEnum.Mesa)
            {
                if (comando.MesaId is null)
                {
                    throw new ArgumentException("A mesa deve ser informada para pedidos do tipo Mesa.");
                }

                await mesaServico.ValidarAsync(comando.MesaId.Value, cancellationToken);
            }

            if (comando.UsuarioId.HasValue)
            {
                await usuarioServico.ValidarAsync(comando.UsuarioId.Value, cancellationToken);
            }

            if (comando.ItensPedido is null || comando.ItensPedido.Count == 0)
            {
                throw new ArgumentException("O pedido deve conter ao menos um item.");
            }

            decimal valorProdutos = 0;

            foreach (var item in comando.ItensPedido)
            {
                var produto = await produtoServico.RecuperarComVariacoesAsync(item.ProdutoId, cancellationToken);

                if (produto.EmpresaId != empresaValida.Id)
                {
                    throw new ArgumentException("Produto inválido para a empresa informada!");
                }

                if (produto.Status != StatusEnum.Ativo || produto.SituacaoProduto != SituacaoProdutoEnum.Disponivel)
                {
                    throw new ArgumentException($"Não é possível gerar venda para o produto {item.ProdutoId}. " +
                                                 "Verifique o status e a situação do produto para prosseguir!");
                }

                var variacao = produto.ProdutoVariacao.FirstOrDefault(x => x.Id == item.ProdutoVariacaoId);

                // Verificar regra para produtos que não tem variação!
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

                // Inicialmente somente produto x quantidade
                item.ValorTotal = item.ValorUnitario * item.Quantidade;

                if (item.Adicionais is not null)
                {
                    foreach (var adicionalComando in item.Adicionais)
                    {
                        var adicional = await adicionalServico.RecuperarPorEmpresaAsync(
                            adicionalComando.AdicionalId,
                            empresaValida.Id,
                            cancellationToken);

                        var adicionalPertenceAoProduto = produto.ProdutosGruposAdicionais
                            .Any(x => x.GrupoAdicionalId == adicional.GrupoAdicionalId);

                        if (!adicionalPertenceAoProduto)
                        {
                            throw new ArgumentException("Adicional inválido para o produto informado!");
                        }

                        if (adicional.Status != StatusEnum.Ativo)
                        {
                            throw new ArgumentException($"Não é possível gerar venda para o adicional " +
                                                        $"{adicionalComando.AdicionalId}. " +
                                                        "Verifique o status do adicional informado para prosseguir!");
                        }

                        if (adicionalComando.Quantidade <= 0)
                        {
                            throw new ArgumentException("A quantidade do adicional deve ser maior que zero.");
                        }

                        adicionalComando.Valor = adicional.Valor;

                        var valorTotalAdicional = adicional.Valor * adicionalComando.Quantidade;

                        // Adicional faz parte do total daquele PedidoItem
                        item.ValorTotal += valorTotalAdicional;
                    }
                }

                // O item já contém produto + adicionais
                valorProdutos += item.ValorTotal;
            }

            comando.ValorProduto = valorProdutos;

            comando.ValorTotal = valorProdutos + comando.ValorEntrega + (comando.ValorTaxaServico ?? 0m);

            comando.Situacao = SituacaoPedidoEnum.Confirmado;
            comando.DataPedido = DateTime.Now;

            var pedido = new Pedido(comando);

            return await pedidoRepositorio.InserirAsync(pedido, cancellationToken);
        }

        public async Task<Pedido> RecuperarAsync(int idPedido, CancellationToken cancellationToken)
        {
            var empresaId = usuarioLogado.EmpresaId;
            var pedido = await pedidoRepositorio.RecuperarAsync(
                x => x.Id == idPedido && x.EmpresaId == empresaId, cancellationToken);

            if(pedido is null)
            {
                throw new ArgumentException("Pedido não encontrado para o ID informado!");
            }

            return pedido;
        }
    }
}
