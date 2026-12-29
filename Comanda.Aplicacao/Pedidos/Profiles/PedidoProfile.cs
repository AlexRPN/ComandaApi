using Comanda.DataTransfer.Adicionais.Response;
using Comanda.DataTransfer.Clientes.Response;
using Comanda.DataTransfer.EnderecoClientes.Response;
using Comanda.DataTransfer.Pedidos.Request;
using Comanda.DataTransfer.Pedidos.Response;
using Comanda.DataTransfer.PedidosItens.Request;
using Comanda.DataTransfer.PedidosItens.Response;
using Comanda.DataTransfer.PedidosItensAdicionais.Request;
using Comanda.DataTransfer.PedidosItensAdicionais.Response;
using Comanda.DataTransfer.Produtos.Response;
using Comanda.DataTransfer.ProdutosVariacoes.Response;
using Comanda.Dominio.Adicionais.Entidades;
using Comanda.Dominio.Clientes.Entidades;
using Comanda.Dominio.EnderecoClientes.Entidades;
using Comanda.Dominio.Pedidos.Comandos;
using Comanda.Dominio.Pedidos.Entidades;
using Comanda.Dominio.Pedidos.Repositorios.Filtros;
using Comanda.Dominio.PedidosItens.Comandos;
using Comanda.Dominio.PedidosItens.Entidades;
using Comanda.Dominio.PedidosItensAdicionais.Comandos;
using Comanda.Dominio.PedidosItensAdicionais.Entidades;
using Comanda.Dominio.Produtos.Entidades;
using Comanda.Dominio.ProdutosVariacoes.Entidades;
using Mapster;

public class PedidoProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        // Request -> Comando
        config.NewConfig<PedidoRequest, PedidoComando>()
            .Map(dest => dest.ItensPedido, src => src.ItensPedido);

        config.NewConfig<PedidoItemRequest, PedidoItemComando>()
            .Map(dest => dest.Adicionais, src => src.Adicionais);

        config.NewConfig<PedidoItemAdicionalRequest, PedidoItemAdicionalComando>();


        // Pedido -> Response
        config.NewConfig<Pedido, PedidoResponse>()
            .Map(dest => dest.Cliente, src => src.Cliente)
            .Map(dest => dest.ItensPedido, src => src.PedidoItem);

        config.NewConfig<Pedido, PedidoListarResponse>()
            .Map(dest => dest.Cliente, src => src.Cliente)
            .Map(dest => dest.ItensPedido, src => src.PedidoItem);


        // PedidoItem -> Response
        config.NewConfig<PedidoItem, PedidoItemResponse>()
            .Map(dest => dest.Produto, src => src.Produto)
            .Map(dest => dest.Adicionais, src => src.Adicionais);


        // Adicionais
        config.NewConfig<PedidoItemAdicional, PedidoItemAdicionalResponse>()
            .Map(dest => dest.Adicional, src => src.Adicional);


        // Cliente
        config.NewConfig<Cliente, ClienteResponse>()
            .Map(dest => dest.Endereco, src => src.EnderecoCliente);


        config.NewConfig<EnderecoCliente, EnderecoClienteResponse>();


        // Produto
        config.NewConfig<Produto, ProdutoResponse>()
            .Map(dest => dest.ProdutoVariacao, src => src.ProdutoVariacao)
            .Map(dest => dest.ImagensProdutos, src => src.ImagemProduto);


        config.NewConfig<ProdutoVariacao, ProdutoVariacaoResponse>();


        config.NewConfig<Adicional, AdicionalResponse>();

        config.NewConfig<PedidoListarRequest, PedidoListarFiltro>();
    }
}