
using Comanda.DataTransfer.RegioesEntregas.Request;
using Comanda.DataTransfer.RegioesEntregas.Response;
using Comanda.Dominio.RegioesEntregas.Comandos;
using Mapster;

namespace Comanda.Aplicacao.RegioesEntregas.Profile
{
    public class RegiaoEntregaProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<RegiaoEntregaRequest, RegiaoEntregaComando>();
            config.NewConfig<RegiaoEntregaComando, RegiaoEntregaResponse>();
        }
    }
}
