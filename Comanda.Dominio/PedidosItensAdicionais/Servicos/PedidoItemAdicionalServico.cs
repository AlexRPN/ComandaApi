
using Comanda.Dominio.Adicionais.Servicos.Interfaces;
using Comanda.Dominio.PedidosItensAdicionais.Comandos;
using Comanda.Dominio.PedidosItensAdicionais.Entidades;
using Comanda.Dominio.PedidosItensAdicionais.Repositorios.Interfaces;
using Comanda.Dominio.PedidosItensAdicionais.Servicos.Interfaces;
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.Dominio.PedidosItensAdicionais.Servicos
{
    public class PedidoItemAdicionalServico : IPedidoItemAdicionalServico
    {
        private readonly IPedidoItemAdicionalRepositorio pedidoItemAdicionalRepositorio;
        private readonly IAdicionalServico adicionalServico;
        public PedidoItemAdicionalServico(IPedidoItemAdicionalRepositorio pedidoItemAdicionalRepositorio,
                                          IAdicionalServico adicionalServico)
        {
            this.pedidoItemAdicionalRepositorio = pedidoItemAdicionalRepositorio;
            this.adicionalServico = adicionalServico;
        }

        public async Task<IEnumerable<PedidoItemAdicional>> InserirAsync(List<PedidoItemAdicionalComando> comando,
                                                                   CancellationToken cancellationToken)
        {
            var pedidoItensAdicionais = new List<PedidoItemAdicional>();

            foreach (var itens in comando)
            {
                var adicionalValido = await adicionalServico.RecuperarAsync(itens.AdicionalId, cancellationToken);

                if(adicionalValido.Status != StatusEnum.Ativo)
                {
                    throw new ArgumentException($"Não é possível gerar venda para o adicional {itens.AdicionalId}. " +
                                                " Verifique o status do adicional informado para prosseguir!");
                }

                if (itens.Quantidade < 0)
                {
                    throw new ArgumentException("A quantidade do adicional não pode ser negativa.");
                }

                var pedidoItemAdicionalComando = new PedidoItemAdicionalComando
                {
                    PedidoItemId = itens.PedidoItemId,
                    AdicionalId = adicionalValido.Id,
                    Quantidade = itens.Quantidade,
                    Valor = adicionalValido.Valor
                };

                var pedidoItemAdicional = new PedidoItemAdicional(pedidoItemAdicionalComando);

                pedidoItensAdicionais.Add(pedidoItemAdicional);
            }

            return await pedidoItemAdicionalRepositorio.InserirAsync(pedidoItensAdicionais, cancellationToken);
        }
    }
}
