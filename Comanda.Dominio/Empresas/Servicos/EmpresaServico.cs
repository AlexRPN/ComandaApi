using Comanda.Dominio.Empresas.Comandos;
using Comanda.Dominio.Empresas.Entidades;
using Comanda.Dominio.Empresas.Repositorios.Filtros;
using Comanda.Dominio.Empresas.Repositorios.Interfaces;
using Comanda.Dominio.Empresas.Servicos.Interfaces;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.Enumeradores;
using Comanda.Dominio.Utils.Filtros.Enumeradores;

namespace Comanda.Dominio.Empresas.Servicos
{
    public class EmpresaServico : IEmpresaServico
    {
        private readonly IEmpresaRepositorio empresaRepositorio;
        public EmpresaServico(IEmpresaRepositorio empresaRepositorio)
        {
            this.empresaRepositorio = empresaRepositorio;
        }

        public async Task<EmpresaComando> InserirAsync(EmpresaInserirComando comando, CancellationToken cancellationToken)
        {
            var empresa = new EmpresaComando
            {
                NomeFantasia = comando.NomeFantasia,
                RazaoSocial = comando.RazaoSocial,
                Cnpj = comando.Cnpj,
                InscricaoEstadual = comando.InscricaoEstadual,
                Telefone = comando.Telefone,
                Email = comando.Email,
                Logo = comando.Logo,
                BannerPrincipal = comando.BannerPrincipal,
                Slug = SlugHelper.GerarSlug(comando.NomeFantasia),
                Status = StatusEnum.Ativo,
                DataCadastro = DateTime.UtcNow
            };

            return await empresaRepositorio.InserirAsync(empresa, cancellationToken);
        }

        public async Task<IQueryable<Empresa>> FiltrarAsync(EmpresaListarFiltro comando, CancellationToken cancellationToken)
        {
            return await empresaRepositorio.FiltrarAsync(comando, cancellationToken);
        }

        public async Task<Empresa> ValidarAsync(int id, CancellationToken cancellationToken)
        {
            var empresa = await empresaRepositorio.RecuperarAsync(x => x.Id == id, cancellationToken);

            if (empresa.Status == StatusEnum.Inativo || empresa.Status == StatusEnum.Bloqueado)
            {
                throw new ArgumentException("Empresa não está ativa.");
            }

            return empresa;
        }

        public async Task<Empresa> RecuperarAsync(int id, CancellationToken cancellationToken)
        {
            var empresaValida = await empresaRepositorio.RecuperarAsync(x => x.Id == id, cancellationToken);

            if (empresaValida is null)
            {
                throw new ArgumentException("A Empresa informada não foi encontrada!");
            }

            return empresaValida;
        }

        public async Task<PaginacaoConsulta<Empresa>> ListarAsync(IQueryable<Empresa> query, int qt, int pg, string cpOrd,
                                                            TipoOrdenacaoEnum tpOrd,
                                                            CancellationToken cancellationToken)
        {
            return await empresaRepositorio.ListarAsync(query, qt, pg, cpOrd, tpOrd, cancellationToken);
        }

        public async Task<Empresa> EditarAsync(EmpresaEditarComando comando, CancellationToken cancellationToken)
        {
            Empresa empresa = await ValidarAsync(comando.Id, cancellationToken);

            empresa.SetNomeFantasia(comando.NomeFantasia);
            empresa.SetRazaoSocial(comando.RazaoSocial);
            empresa.SetCnpj(comando.Cnpj);
            empresa.SetTelefone(comando.Telefone);
            empresa.SetEmail(comando.Email);
            empresa.SetLogo(comando.Logo);
            empresa.SetBannerPrincipal(comando.BannerPrincipal);
            empresa.SetDataAlteracao(DateTime.UtcNow);

            await empresaRepositorio.EditarAsync(empresa, cancellationToken);

            return empresa;
        }

        public async Task<Empresa> RecuperarPorSlugAsync(string slugEmpresa, CancellationToken cancellationToken)
        {
            var empresa = await empresaRepositorio.RecuperarAsync(x => x.Slug == slugEmpresa, cancellationToken);

            if(empresa is null)
            {
                throw new ArgumentException("Empresa não encontrada com o slug informado!");
            }

            return empresa;
        }
    }
}
