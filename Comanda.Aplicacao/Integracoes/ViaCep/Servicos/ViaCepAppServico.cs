
using Comanda.Aplicacao.Integracoes.ViaCep.Servicos.Interfaces;
using Comanda.DataTransfer.Integracoes.ViaCep.Response;
using Comanda.Dominio.Integracoes.ViaCep.Servicos.Interfaces;
using Mapster;
using Microsoft.Extensions.Logging;

namespace Comanda.Aplicacao.Integracoes.ViaCep.Servicos
{
    public class ViaCepAppServico : IViaCepAppServico
    {
        private readonly IViaCepServico viaCepServico;
        private readonly ILogger<ViaCepAppServico> logger;
        public ViaCepAppServico(IViaCepServico viaCepServico, 
                                ILogger<ViaCepAppServico> logger)
        {
            this.viaCepServico = viaCepServico;
            this.logger = logger;
        }
        public async Task<ViaCepResponse> BuscarEnderecoPorCepAsync(string cep, CancellationToken cancellationToken)
        {
            logger.LogInformation("Iniciando busca de endereço para o CEP: {Cep}", cep);
            var endereco = await viaCepServico.BuscarEnderecoPorCepAsync(cep, cancellationToken);
            logger.LogInformation("Busca de endereço concluída para o CEP: {Cep}", cep);

            return endereco.Adapt<ViaCepResponse>();
        }
    }
}
