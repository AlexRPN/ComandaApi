using Comanda.DataTransfer.Clientes.Request;
using Comanda.DataTransfer.Clientes.Response;
using Comanda.DataTransfer.EnderecoClientes.Response;
using Comanda.Dominio.Clientes.Comandos;
using Comanda.Dominio.Clientes.Entidades;
using Comanda.Dominio.Clientes.Repositorios.Filtros;
using Comanda.Dominio.EnderecoClientes.Entidades;
using Mapster;

namespace Comanda.Aplicacao.Clientes.Profiles
{
    public class ClienteProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<ClienteRequest, ClienteComando>();
            config.NewConfig<ClienteListarRequest, ClienteListarFiltro>();
            config.NewConfig<Cliente, ClienteResponse>()
                .Map(dest => dest.Endereco, src => src.EnderecoCliente);
            config.NewConfig<EnderecoCliente, EnderecoClienteResponse>();
            config.NewConfig<ClienteEditarRequest, ClienteEditarComando>();
        }
    }
}
