using Comanda.Aplicacao.RegioesEntregas.Servicos.Interfaces;
using Comanda.DataTransfer.RegioesEntregas.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComandaApi.Controllers.RegioesEntregas
{
    [ApiController]
    [Route("api/regioes-entregas")]
    public class RegiaoEntregaController : ControllerBase
    {
        private readonly IRegiaoEntregaAppServico regiaoEntregaAppServico;
        public RegiaoEntregaController(IRegiaoEntregaAppServico regiaoEntregaAppServico)
        {
            this.regiaoEntregaAppServico = regiaoEntregaAppServico;
        }

        /// <summary>
        /// Cadastra as regiões de entrega
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "Gerente, Administrador")]
        [Route("inserir")]
        public async Task<ActionResult> InserirAsync(List<RegiaoEntregaRequest> request, CancellationToken cancellationToken)
        {
            var response = await regiaoEntregaAppServico.InserirAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Edita as regiões de entrega
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut]
        [Authorize(Roles = "Gerente, Administrador")]
        [Route("editar")]
        public async Task<ActionResult> EditarAsync(RegiaoEntregaEditarRequest request, CancellationToken cancellationToken)
        {
            var response = await regiaoEntregaAppServico.EditarAsync(request, cancellationToken);
            return Ok(response);
        }

        [HttpGet]
        [Authorize]
        [Route("listar")]
        public async Task<ActionResult> ListarAsync([FromQuery] RegiaoEntregaListarRequest request, 
                                                               CancellationToken cancellationToken)
        {
            var response = await regiaoEntregaAppServico.ListarAsync(request, cancellationToken);
            return Ok(response);
        }

        /// <summary>
        /// Altera o status da região de entrega
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPatch]
        [Authorize(Roles = "Gerente, Administrador")]
        [Route("alterar-status")]
        public async Task<ActionResult> AlterarStatusAsync(RegiaoEntregaAlterarStatusRequest request, CancellationToken cancellationToken)
        {
            var response = await regiaoEntregaAppServico.AlterarStatusAsync(request, cancellationToken);
            return Ok(response);
        }
    }
}
