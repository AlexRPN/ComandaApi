using Comanda.Dominio.ProdutosGruposAdicionais.Comandos;
using Comanda.Dominio.ProdutosGruposAdicionais.Entidades;
using Comanda.Dominio.ProdutosGruposAdicionais.Repositorios.Interfaces;
using Comanda.Dominio.ProdutosGruposAdicionais.Servicos.Interfaces;

namespace Comanda.Dominio.ProdutosGruposAdicionais.Servicos
{
    public class ProdutoGrupoAdicionalServico : IProdutoGrupoAdicionalServico
    {
        private readonly IProdutoGrupoAdicionalRepositorio produtoGrupoAdicionalRepositorio;
        public ProdutoGrupoAdicionalServico(IProdutoGrupoAdicionalRepositorio produtoGrupoAdicionalRepositorio)
        {
            this.produtoGrupoAdicionalRepositorio = produtoGrupoAdicionalRepositorio;
        }

        public async Task<IEnumerable<ProdutoGrupoAdicional>> InserirAsync(List<ProdutoGrupoAdicionalComando> comandos,
                                                                           CancellationToken cancellationToken)
        {
            var entidades = comandos.Select(comando => new ProdutoGrupoAdicional(comando)).ToList();

            return await produtoGrupoAdicionalRepositorio.InserirAsync(entidades, cancellationToken);
        }
    }
}
