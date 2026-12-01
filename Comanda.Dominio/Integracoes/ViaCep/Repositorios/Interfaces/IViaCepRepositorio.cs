
using Comanda.Dominio.Integracoes.ViaCep.Comandos;

namespace Comanda.Dominio.Integracoes.ViaCep.Repositorios.Interfaces
{
    public interface IViaCepRepositorio
    {
        Task<ViaCepComando> BuscarEnderecoPorCepAsync(string cep, CancellationToken cancellationToken);
    }
}
