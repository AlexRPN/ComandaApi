using Comanda.Dominio.Produtos.Comandos;
using Comanda.Dominio.Produtos.Entidades;
using Comanda.Dominio.Produtos.Repositorios.Filtros;
using Comanda.Dominio.Produtos.Repositorios.Interfaces;
using Comanda.Dominio.Produtos.Servicos.Interfaces;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces;
using Comanda.Dominio.Utils.Enumeradores;
using Comanda.Dominio.Utils.Filtros.Enumeradores;

namespace Comanda.Dominio.Produtos.Servicos
{
    public class ProdutoServico : IProdutoServico
    {
        private readonly IProdutoRepositorio produtoRepositorio;
        private readonly IUsuarioLogado usuarioLogado;
        public ProdutoServico(IProdutoRepositorio produtoRepositorio, IUsuarioLogado usuarioLogado)
        {
            this.produtoRepositorio = produtoRepositorio;
            this.usuarioLogado = usuarioLogado;
        }

        public async Task<Produto> InserirAsync(ProdutoComando comando, CancellationToken cancellationToken)
        {
            var empresaId = usuarioLogado.EmpresaId;
            comando.EmpresaId = empresaId;
            bool produtoExistente = await produtoRepositorio.ValidarAsync(x => x.EmpresaId == empresaId &&
                                                                          x.CategoriaId == comando.CategoriaId &&
                                                                          x.Nome == comando.Nome, cancellationToken);

            if (produtoExistente)
            {
                throw new Exception("Produto já cadastrado para esta empresa e categoria.");
            }

            var produto = new ProdutoComando
            {
                EmpresaId = comando.EmpresaId,
                CategoriaId = comando.CategoriaId,
                Nome = comando.Nome,
                Descricao = comando.Descricao,
                TempoPreparo = comando.TempoPreparo,
                Status = StatusEnum.Ativo,
                SituacaoProduto = SituacaoProdutoEnum.Disponivel,
                DataCadastro = DateTime.Now.Date,
                DataAlteracao = DateTime.Now.Date
            };

            return await produtoRepositorio.InserirAsync(produto, cancellationToken);
        }

        public async Task<IQueryable<Produto>> FiltrarAsync(ProdutoListarFiltro filtro, CancellationToken cancellationToken)
        {
            filtro.EmpresaId = usuarioLogado.EmpresaId;
            return await produtoRepositorio.FiltrarAsync(filtro, cancellationToken);
        }

        public async Task<PaginacaoConsulta<Produto>> ListarPaginadoAsync(IQueryable<Produto> query, int qt, int pg, string cpOrd, TipoOrdenacaoEnum tpOrd, CancellationToken cancellationToken)
        {
            return await produtoRepositorio.ListarPaginadoAsync(query, qt, pg, cpOrd, tpOrd, cancellationToken);
        }

        public async Task<Produto> RecuperarAsync(int idProduto, CancellationToken cancellationToken)
        {
            var empresaId = usuarioLogado.EmpresaId;
            var produto = await produtoRepositorio.RecuperarAsync(
                x => x.Id == idProduto && x.EmpresaId == empresaId, cancellationToken);

            if(produto is null)
            {
                throw new ArgumentException("Produto não encontrado!");
            }

            return produto;
        }

        public async Task<Produto> RecuperarComVariacoesAsync(int idProduto, CancellationToken cancellationToken)
        {
            var empresaId = usuarioLogado.EmpresaId;
            var produto = await produtoRepositorio.RecuperarComVariacoesAsync(idProduto, cancellationToken);

            if (produto is null || produto.EmpresaId != empresaId)
            {
                throw new ArgumentException("Produto não encontrado!");
            }

            return produto;
        }
    }
}
