using Comanda.Aplicacao.Integracoes.ViaCep.Servicos;
using Comanda.Aplicacao.Integracoes.ViaCep.Servicos.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComandaApi.Controllers.Integracoes.ViaCep
{
    [ApiController]
    [Route("api/integracoes/viacep")]
    public class ViaCepController : ControllerBase
    {
        private readonly IViaCepAppServico viaCepAppServico;
        public ViaCepController(IViaCepAppServico viaCepAppServico)
        {
            this.viaCepAppServico = viaCepAppServico;
        }

        /// <summary>
        /// Busca endereço pelo cep
        /// </summary>
        /// <param name="cep"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize]
        [Route("buscar-endereco-por-cep/{cep}")]
        public async Task<IActionResult> BuscarEnderecoPorCepAsync(string cep, CancellationToken cancellationToken)
        {
            var endereco = await viaCepAppServico.BuscarEnderecoPorCepAsync(cep, cancellationToken);
            return Ok(endereco);
        }
    }
}
