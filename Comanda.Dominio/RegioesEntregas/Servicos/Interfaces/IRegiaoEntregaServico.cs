
using Comanda.Dominio.RegioesEntregas.Comandos;
using Comanda.Dominio.RegioesEntregas.Entidades;

namespace Comanda.Dominio.RegioesEntregas.Servicos.Interfaces
{
    public interface IRegiaoEntregaServico
    {
        Task<List<RegiaoEntrega>> InserirAsync(List<RegiaoEntregaComando> comando, CancellationToken cancellationToken);
    }
}
