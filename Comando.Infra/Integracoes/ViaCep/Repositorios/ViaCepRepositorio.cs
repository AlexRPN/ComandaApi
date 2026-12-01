
using Comanda.Dominio.Integracoes.ViaCep.Comandos;
using Comanda.Dominio.Integracoes.ViaCep.Repositorios.Interfaces;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Comanda.Infra.Integracoes.ViaCep.Repositorios
{
    public class ViaCepRepositorio : IViaCepRepositorio
    {
        private readonly HttpClient httpClient;
        private readonly ILogger<ViaCepRepositorio> logger;
        public ViaCepRepositorio(HttpClient httpClient, 
                                 ILogger<ViaCepRepositorio> logger)
        {
            this.httpClient = httpClient;
            this.logger = logger;
        }

        public async Task<ViaCepComando> BuscarEnderecoPorCepAsync(string cep, CancellationToken cancellationToken)
        {
            logger.LogInformation("Buscando endereço para o CEP: {Cep}", cep);

            using var response = await httpClient.GetAsync($"https://viacep.com.br/ws/{cep}/json/", cancellationToken);
            response.EnsureSuccessStatusCode(); // Verificar se a resposta HTTP foi bem-sucedida.
            logger.LogInformation("Resposta HTTP recebida para o CEP: {Cep}, StatusCode: {StatusCode}", cep, response.StatusCode);

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var dadosCep = JsonConvert.DeserializeObject<ViaCepComando>(json);
            logger.LogInformation("Dados do CEP {Cep} desserializados: {@DadosCep}", cep, dadosCep);

            if (dadosCep is null || dadosCep.Erro == true)
            {
                logger.LogError("CEP {Cep} não encontrado ou ocorreu um erro na resposta. Erro: {Erro}", cep, dadosCep?.Erro);
                throw new ArgumentException($"CEP {cep} não encontrado.", nameof(cep));
            }

            return new ViaCepComando
            {
                Uf = dadosCep.Uf,
                Cidade = dadosCep.Cidade,
                Bairro = dadosCep.Bairro
            };
        }
    }
}
