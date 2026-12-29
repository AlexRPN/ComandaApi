using Comanda.Aplicacao.Pedidos.Servicos.Interfaces;
using Comanda.DataTransfer.Pedidos.Request;
using Comanda.DataTransfer.Pedidos.Response;
using Comanda.Dominio.Utils.Enumeradores;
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
        /// Cria pedidos pelo balcão, com autenticação do usuário
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost("balcao")]
        [Authorize]
        [Route("inserir-pedido-balcao")]
        public async Task<ActionResult<PedidoResponse>> InserirPedidoBalcaoAsync(PedidoRequest request, CancellationToken cancellationToken)
        {
            request.SlugEmpresa = null;
            request.OrigemPedido = OrigemPedidoEnum.Balcao;

            var response = await pedidoAppServico.InserirAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Cria pedidos pelo site que o cliente acessa, sem necessidade de autenticação
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost("{slug}")]
        [AllowAnonymous]
        public async Task<ActionResult<PedidoResponse>> InserirPedidoSiteAsync([FromRoute] string slug, 
                                                                               [FromBody] PedidoRequest request,  
                                                                               CancellationToken cancellationToken)
        {
            request.SlugEmpresa = slug;
            request.OrigemPedido = OrigemPedidoEnum.Site;

            var response = await pedidoAppServico.InserirAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Lista todos os pedidos
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize]
        [Route("listar")]
        public async Task<IActionResult> ListarPaginadoAsync([FromQuery] PedidoListarRequest request,
                                                                        CancellationToken cancellationToken)
        {
            var produtos = await pedidoAppServico.ListarPaginadoAsync(request, cancellationToken);
            return Ok(produtos);
        }
    }
}
