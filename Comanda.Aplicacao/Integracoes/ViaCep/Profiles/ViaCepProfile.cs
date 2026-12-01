
using Comanda.DataTransfer.Integracoes.ViaCep.Response;
using Comanda.Dominio.Integracoes.ViaCep.Comandos;
using Mapster;

namespace Comanda.Aplicacao.Integracoes.ViaCep.Profiles
{
    public class ViaCepProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<ViaCepComando, ViaCepResponse>();
        }
    }
}
