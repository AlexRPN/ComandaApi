using Comanda.Aplicacao.Pedidos.Servicos.Interfaces;
using Comanda.DataTransfer.Pedidos.Request;
using Comanda.DataTransfer.Pedidos.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComandaApi.Controllers.Pedidos
{
    [ApiController]
    [Route("api/pedidos")]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoAppServico pedidoAppServico;
        public PedidoController(IPedidoAppServico pedidoAppServico)
        {
            this.pedidoAppServico = pedidoAppServico;
        }

        /// <summary>
        /// Cria o pedido
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize]
        [Route("inserir")]
        public async Task<ActionResult<PedidoResponse>> InserirAsync(PedidoRequest request, CancellationToken cancellationToken)
        {
            var response = await pedidoAppServico.InserirAsync(request, cancellationToken);
            return Ok(response);
        }
    }
}
