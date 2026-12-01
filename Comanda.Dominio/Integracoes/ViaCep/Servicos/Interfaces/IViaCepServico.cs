
using Comanda.Dominio.Integracoes.ViaCep.Comandos;

namespace Comanda.Dominio.Integracoes.ViaCep.Servicos.Interfaces
{
    public interface IViaCepServico
    {
        Task<ViaCepComando> BuscarEnderecoPorCepAsync(string cep, CancellationToken cancellationToken);
    }
}
