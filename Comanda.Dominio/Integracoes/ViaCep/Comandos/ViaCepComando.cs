
using Newtonsoft.Json;

namespace Comanda.Dominio.Integracoes.ViaCep.Comandos
{
    public class ViaCepComando
    {
        public string Uf { get; set; }

        [JsonProperty("localidade")]
        public string Cidade { get; set; }

        public string Bairro { get; set; }

        [JsonProperty("erro")]
        public bool? Erro { get; set; }
    }
}
