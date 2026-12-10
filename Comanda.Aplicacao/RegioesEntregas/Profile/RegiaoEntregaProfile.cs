
using Comanda.DataTransfer.RegioesEntregas.Request;
using Comanda.DataTransfer.RegioesEntregas.Response;
using Comanda.Dominio.RegioesEntregas.Comandos;
using Comanda.Dominio.RegioesEntregas.Entidades;
using Comanda.Dominio.RegioesEntregas.Repositorios.Filtros;
using Mapster;

namespace Comanda.Aplicacao.RegioesEntregas.Profile
{
    public class RegiaoEntregaProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<RegiaoEntregaRequest, RegiaoEntregaComando>();
            config.NewConfig<RegiaoEntregaComando, RegiaoEntregaResponse>();
            config.NewConfig<RegiaoEntregaListarRequest, RegiaoEntregaListarFiltro>();
            config.NewConfig<RegiaoEntrega, RegiaoEntregaResponse>();
            config.NewConfig<RegiaoEntregaEditarRequest, RegiaoEntregaEditarComando>();
            config.NewConfig<RegiaoEntregaAlterarStatusRequest, RegiaoEntregaAlterarStatusComando>();
        }
    }
}
