using Comanda.Aplicacao.Adicionais.Servicos.Interfaces;
using Comanda.DataTransfer.Adicionais.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComandaApi.Controllers.Adicionais
{
    [ApiController]
    [Route("api/adicionais")]
    public class AdicionalController : ControllerBase
    {
        private readonly IAdicionalAppServico adicionalAppServico;
        public AdicionalController(IAdicionalAppServico adicionalAppServico)
        {
            this.adicionalAppServico = adicionalAppServico;
        }

        /// <summary>
        /// Lista os Adicionais
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize]
        [Route("listar")]
        public async Task<IActionResult> ListarPaginadoAsync([FromQuery] AdicionalListarRequest request,
                                                                         CancellationToken cancellationToken)
        {
            var produtos = await adicionalAppServico.ListarPaginadoAsync(request, cancellationToken);
            return Ok(produtos);
        }
    }
}
