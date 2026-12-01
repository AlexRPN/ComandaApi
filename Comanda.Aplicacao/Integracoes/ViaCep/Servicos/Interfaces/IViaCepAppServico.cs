
using Comanda.DataTransfer.Integracoes.ViaCep.Response;

namespace Comanda.Aplicacao.Integracoes.ViaCep.Servicos.Interfaces
{
    public interface IViaCepAppServico
    {
        Task<ViaCepResponse> BuscarEnderecoPorCepAsync(string cep, CancellationToken cancellationToken);
    }
}
