
using Comanda.Dominio.PedidosItens.Comandos;
using Comanda.Dominio.PedidosItens.Entidades;
using Comanda.Dominio.PedidosItens.Repositorios.Interfaces;
using Comanda.Dominio.PedidosItens.Servicos.Interfaces;
using Comanda.Dominio.Produtos.Servicos.Interfaces;
using Comanda.Dominio.ProdutosGruposAdicionais.Comandos;
using Comanda.Dominio.ProdutosGruposAdicionais.Servicos.Interfaces;
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.Dominio.PedidosItens.Servicos
{
    public class PedidoItemServico : IPedidoItemServico
    {
        private readonly IPedidoItemRepositorio pedidoItemRepositorio;
        private readonly IProdutoServico produtoServico;
        public PedidoItemServico(IPedidoItemRepositorio pedidoItemRepositorio, 
                                 IProdutoServico produtoServico)
        {
            this.pedidoItemRepositorio = pedidoItemRepositorio;
            this.produtoServico = produtoServico;
        }

        public async Task<IEnumerable<PedidoItem>> InserirAsync(List<PedidoItemComando> comando, CancellationToken cancellationToken)
        {
            var pedidoItens = new List<PedidoItem>();

            foreach (var item in comando)
            {
                var produtoValido = await produtoServico.RecuperarComVariacoesAsync(item.ProdutoId, 
                                                                                    item.EmpresaId,
                                                                                    cancellationToken);

                if (item.EmpresaId > 0 && produtoValido.EmpresaId != item.EmpresaId)
                {
                    throw new ArgumentException("Produto inválido para a empresa informada!");
                }

                if (produtoValido.Status != StatusEnum.Ativo ||
                    produtoValido.SituacaoProduto != SituacaoProdutoEnum.Disponivel)
                {
                    throw new ArgumentException(
                        $"Não é possível gerar venda para o produto {item.ProdutoId}. " +
                        "Verifique o status e a situação do produto para prosseguir!");
                }

                var produtoVariacao = produtoValido.ProdutoVariacao.FirstOrDefault(x => x.Id == item.ProdutoVariacaoId);

                if (produtoVariacao is null)
                {
                    throw new ArgumentException(
                        $"Variação informada não encontrada para o produto {item.ProdutoId}.");
                }

                var pedidoItemComando = new PedidoItemComando
                {
                    PedidoId = item.PedidoId,
                    ProdutoId = item.ProdutoId,
                    ProdutoVariacaoId = item.ProdutoVariacaoId,
                    Quantidade = item.Quantidade,
                    ValorUnitario = produtoVariacao.Preco,
                    ValorTotal = produtoVariacao.Preco * item.Quantidade,
                    Observacao = item.Observacao
                };

                var pedidoItem = new PedidoItem(pedidoItemComando);

                pedidoItens.Add(pedidoItem);
            }

            return await pedidoItemRepositorio.InserirAsync(pedidoItens, cancellationToken);
        }
    }
}
