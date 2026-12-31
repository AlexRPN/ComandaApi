using Comanda.Aplicacao.Adicionais.Servicos;
using Comanda.Aplicacao.Adicionais.Servicos.Interfaces;
using Comanda.Aplicacao.Categorias.Servicos;
using Comanda.Aplicacao.Categorias.Servicos.Interfaces;
using Comanda.Aplicacao.Clientes.Servicos;
using Comanda.Aplicacao.Clientes.Servicos.Interfaces;
using Comanda.Aplicacao.Empresas.Servicos;
using Comanda.Aplicacao.Empresas.Servicos.Interfaces;
using Comanda.Aplicacao.GruposAdicionais.Servicos;
using Comanda.Aplicacao.GruposAdicionais.Servicos.Interfaces;
using Comanda.Aplicacao.HorariosFuncionamento.Servicos;
using Comanda.Aplicacao.HorariosFuncionamento.Servicos.Interfaces;
using Comanda.Aplicacao.Integracoes.ViaCep.Servicos;
using Comanda.Aplicacao.Integracoes.ViaCep.Servicos.Interfaces;
using Comanda.Aplicacao.Mesas.Servicos;
using Comanda.Aplicacao.Mesas.Servicos.Interfaces;
using Comanda.Aplicacao.Pedidos.Servicos;
using Comanda.Aplicacao.Pedidos.Servicos.Interfaces;
using Comanda.Aplicacao.Produtos.Servicos;
using Comanda.Aplicacao.Produtos.Servicos.Interfaces;
using Comanda.Aplicacao.RegioesEntregas.Servicos;
using Comanda.Aplicacao.RegioesEntregas.Servicos.Interfaces;
using Comanda.Aplicacao.Transacoes.Interfaces;
using Comanda.Aplicacao.Usuarios.Servicos;
using Comanda.Aplicacao.Usuarios.Servicos.Interfaces;
using Comanda.Aplicacao.UsuariosCredenciais.Servicos;
using Comanda.Aplicacao.UsuariosCredenciais.Servicos.Interfaces;
using Comanda.Dominio.Adicionais.Repositorios.Interfaces;
using Comanda.Dominio.Adicionais.Servicos;
using Comanda.Dominio.Adicionais.Servicos.Interfaces;
using Comanda.Dominio.Categorias.Repositorios.Interfaces;
using Comanda.Dominio.Categorias.Servicos;
using Comanda.Dominio.Categorias.Servicos.Interfaces;
using Comanda.Dominio.Clientes.Repositorios.Interfaces;
using Comanda.Dominio.Clientes.Servicos;
using Comanda.Dominio.Clientes.Servicos.Interfaces;
using Comanda.Dominio.Empresas.Repositorios.Interfaces;
using Comanda.Dominio.Empresas.Servicos;
using Comanda.Dominio.Empresas.Servicos.Interfaces;
using Comanda.Dominio.EnderecoClientes.Repositorios.Interfaces;
using Comanda.Dominio.EnderecoClientes.Servicos;
using Comanda.Dominio.EnderecoClientes.Servicos.Interfaces;
using Comanda.Dominio.EnderecosEmpresas.Repositorios.Interfaces;
using Comanda.Dominio.EnderecosEmpresas.Servicos;
using Comanda.Dominio.EnderecosEmpresas.Servicos.Interfaces;
using Comanda.Dominio.GrupoAdicionais.Repositorios.Interfaces;
using Comanda.Dominio.GrupoAdicionais.Servicos;
using Comanda.Dominio.GrupoAdicionais.Servicos.Interfaces;
using Comanda.Dominio.HorariosFuncionamento.Repositorios.Interfaces;
using Comanda.Dominio.HorariosFuncionamento.Servicos;
using Comanda.Dominio.HorariosFuncionamento.Servicos.Interfaces;
using Comanda.Dominio.ImagensProdutos.Repositorios.Interfaces;
using Comanda.Dominio.ImagensProdutos.Servicos;
using Comanda.Dominio.ImagensProdutos.Servicos.Interfaces;
using Comanda.Dominio.Integracoes.ViaCep.Repositorios.Interfaces;
using Comanda.Dominio.Integracoes.ViaCep.Servicos;
using Comanda.Dominio.Integracoes.ViaCep.Servicos.Interfaces;
using Comanda.Dominio.Mesas.Repositorios.Interfaces;
using Comanda.Dominio.Mesas.Servicos;
using Comanda.Dominio.Mesas.Servicos.Interfaces;
using Comanda.Dominio.Pedidos.Repositorios.Interfaces;
using Comanda.Dominio.Pedidos.Servicos;
using Comanda.Dominio.Pedidos.Servicos.Interfaces;
using Comanda.Dominio.PedidosItens.Repositorios.Interfaces;
using Comanda.Dominio.PedidosItens.Servicos;
using Comanda.Dominio.PedidosItens.Servicos.Interfaces;
using Comanda.Dominio.PedidosItensAdicionais.Repositorios.Interfaces;
using Comanda.Dominio.PedidosItensAdicionais.Servicos;
using Comanda.Dominio.PedidosItensAdicionais.Servicos.Interfaces;
using Comanda.Dominio.Produtos.Repositorios.Interfaces;
using Comanda.Dominio.Produtos.Servicos;
using Comanda.Dominio.Produtos.Servicos.Interfaces;
using Comanda.Dominio.ProdutosGruposAdicionais.Repositorios.Interfaces;
using Comanda.Dominio.ProdutosGruposAdicionais.Servicos;
using Comanda.Dominio.ProdutosGruposAdicionais.Servicos.Interfaces;
using Comanda.Dominio.ProdutosVariacoes.Repositorios.Interfaces;
using Comanda.Dominio.ProdutosVariacoes.Services;
using Comanda.Dominio.ProdutosVariacoes.Services.Interfaces;
using Comanda.Dominio.RegioesEntregas.Repositorios.Interfaces;
using Comanda.Dominio.RegioesEntregas.Servicos;
using Comanda.Dominio.RegioesEntregas.Servicos.Interfaces;
using Comanda.Dominio.Usuarios.Repositorios.Interfaces;
using Comanda.Dominio.Usuarios.Servicos;
using Comanda.Dominio.Usuarios.Servicos.Interfaces;
using Comanda.Dominio.UsuariosCredenciais.Repositorios.Interfaces;
using Comanda.Dominio.UsuariosCredenciais.Servicos;
using Comanda.Dominio.UsuariosCredenciais.Servicos.Interfaces;
using Comanda.Dominio.Utils.Autenticacoes.Servicos;
using Comanda.Dominio.Utils.Autenticacoes.Servicos.Interfaces;
using Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces;
using Comanda.Dominio.Utils.UsuariosLogados.Servicos;
using Comanda.Infra.Adicionais.Repositorios;
using Comanda.Infra.Categorias.Repositorios;
using Comanda.Infra.Clientes.Repositorios;
using Comanda.Infra.ConnectionFactory;
using Comanda.Infra.ConnectionFactory.Interfaces;
using Comanda.Infra.Data;
using Comanda.Infra.Empresas.Repositorios;
using Comanda.Infra.EnderecoClientes.Repositorios;
using Comanda.Infra.EnderecosEmpresas.Repositorios;
using Comanda.Infra.GruposAdicionais.Repositorios;
using Comanda.Infra.HorariosFuncionamento.Repositorios;
using Comanda.Infra.ImagensProdutos.Repositorios;
using Comanda.Infra.Integracoes.ViaCep.Repositorios;
using Comanda.Infra.Mesas.Repositorio;
using Comanda.Infra.Pedidos.Repositorios;
using Comanda.Infra.PedidosItens.Repositorios;
using Comanda.Infra.PedidosItensAdicionais.Repositorios;
using Comanda.Infra.Produtos.Repositorios;
using Comanda.Infra.ProdutosGruposAdicionais.Repositorios;
using Comanda.Infra.ProdutosVariacoes.Repositorios;
using Comanda.Infra.RegioesEntregas.Repositorios;
using Comanda.Infra.Usuarios;
using Comanda.Infra.UsuariosCredenciais.Repositorios;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Comanda.Ioc.InjecoesDependenciaConfig
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfraestrutura(
        this IServiceCollection services,
        IConfiguration configuration)
        {
            TypeAdapterConfig.GlobalSettings.Scan(typeof(PedidoAppServico).Assembly);

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));

            // IOC
            services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();

            services.AddScoped<IUsuarioLogado, UsuarioLogado>();

            // Repositorio
            services.AddScoped<IEmpresaRepositorio, EmpresaRepositorio>();
            services.AddScoped<IEnderecoEmpresaRepositorio, EnderecoEmpresaRepositorio>();
            services.AddScoped<IHorarioFuncionamentoRepositorio, HorarioFuncionamentoRepositorio>();
            services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
            services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
            services.AddScoped<IEnderecoClienteRepositorio, EnderecoClienteRepositorio>();
            services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
            services.AddScoped<IProdutoRepositorio, ProdutoRepositorio>();
            services.AddScoped<IProdutoDapperRepositorio, ProdutoDapperRepositorio>();
            services.AddScoped<IGrupoAdicionalRepositorio, GrupoAdicionalRepositorio>();
            services.AddScoped<IProdutoVariacaoRepositorio, ProdutoVariacaoRepositorio>();
            services.AddScoped<IImagemProdutoRepositorio, ImagemProdutoRepositorio>();
            services.AddScoped<IAdicionalRepositorio, AdicionalRepositorio>();
            services.AddScoped<IProdutoGrupoAdicionalRepositorio, ProdutoGrupoAdicionalRepositorio>();
            services.AddScoped<IUsuarioCredencialRepositorio, UsuarioCredencialRepositorio>();
            services.AddScoped<IMesaRepositorio, MesaRepositorio>();
            services.AddScoped<IPedidoRepositorio, PedidoRepositorio>();
            services.AddScoped<IPedidoItemRepositorio, PedidoItemRepositorio>();
            services.AddScoped<IPedidoItemAdicionalRepositorio, PedidoItemAdicionalRepositorio>();
            services.AddScoped<IRegiaoEntregaRepositorio, RegiaoEntregaRepositorio>();
            services.AddHttpClient<IViaCepRepositorio, ViaCepRepositorio>();

            // Serviços
            services.AddScoped<IAutenticacaoServico, AutenticacaoServico>();
            services.AddScoped<IEmpresaServico, EmpresaServico>();
            services.AddScoped<IEnderecoEmpresaServico, EnderecoEmpresaServico>();
            services.AddScoped<IHorarioFuncionamentoServico, HorarioFuncionamentoServico>();
            services.AddScoped<IUsuarioServico, UsuarioServico>();
            services.AddScoped<IClienteServico, ClienteServico>();
            services.AddScoped<IEnderecoClienteServico, EnderecoClienteServico>();
            services.AddScoped<ICategoriaServico, CategoriaServico>();
            services.AddScoped<IProdutoServico, ProdutoServico>();
            services.AddScoped<IGrupoAdicionalServico, GrupoAdicionalServico>();
            services.AddScoped<IProdutoVariacaoServico, ProdutoVariacaoServico>();
            services.AddScoped<IImagemProdutoServico, ImagemProdutoServico>();
            services.AddScoped<IAdicionalServico, AdicionalServico>();
            services.AddScoped<IProdutoGrupoAdicionalServico, ProdutoGrupoAdicionalServico>();
            services.AddScoped<IUsuarioCredencialServico, UsuarioCredencialServico>();
            services.AddScoped<IMesaServico, MesaServico>();
            services.AddScoped<IPedidoServico, PedidoServico>();
            services.AddScoped<IPedidoItemServico, PedidoItemServico>();
            services.AddScoped<IPedidoItemAdicionalServico, PedidoItemAdicionalServico>();
            services.AddScoped<IRegiaoEntregaServico, RegiaoEntregaServico>();
            services.AddScoped<IViaCepServico, ViaCepServico>();

            // Aplicação
            services.AddScoped<IEmpresaAppServico, EmpresaAppServico>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IUsuarioAppServico, UsuarioAppServico>();
            services.AddScoped<IClienteAppServico, ClienteAppServico>();
            services.AddScoped<ICategoriaAppServico, CategoriaAppServico>();
            services.AddScoped<IProdutoAppServico, ProdutoAppServico>();
            services.AddScoped<IGrupoAdicionalAppServico, GrupoAdicionalAppServico>();
            services.AddScoped<IHorarioFuncionamentoAppServico, HorarioFuncionamentoAppServico>();
            services.AddScoped<IUsuarioCredencialAppServico, UsuarioCredencialAppServico>();
            services.AddScoped<IMesaAppServico, MesaAppServico>();
            services.AddScoped<IPedidoAppServico, PedidoAppServico>();
            services.AddScoped<IRegiaoEntregaAppServico, RegiaoEntregaAppServico>();
            services.AddScoped<IViaCepAppServico, ViaCepAppServico>();
            services.AddScoped<IAdicionalAppServico, AdicionalAppServico>();

            return services;
        }
    }
}
