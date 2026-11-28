using Comanda.Dominio.ProdutosGruposAdicionais.Comandos;
using Comanda.Dominio.ProdutosGruposAdicionais.Entidades;

namespace Comanda.Dominio.ProdutosGruposAdicionais.Servicos.Interfaces
{
    public interface IProdutoGrupoAdicionalServico
    {
        Task<IEnumerable<ProdutoGrupoAdicional>> InserirAsync(List<ProdutoGrupoAdicionalComando> comandos, 
                                                              CancellationToken cancellationToken);
    }
}
