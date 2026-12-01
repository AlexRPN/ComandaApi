
using Comanda.Dominio.Integracoes.ViaCep.Comandos;
using Comanda.Dominio.Integracoes.ViaCep.Repositorios.Interfaces;
using Comanda.Dominio.Integracoes.ViaCep.Servicos.Interfaces;

namespace Comanda.Dominio.Integracoes.ViaCep.Servicos
{
    public class ViaCepServico : IViaCepServico
    {
        private readonly IViaCepRepositorio viaCepRepositorio;
        public ViaCepServico(IViaCepRepositorio viaCepRepositorio)
        {
            this.viaCepRepositorio = viaCepRepositorio;
        }

        public Task<ViaCepComando> BuscarEnderecoPorCepAsync(string cep, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(cep))
            {
                throw new ArgumentException("O CEP deve ser informado.", nameof(cep));
            }

            cep = cep.Trim();
            if (cep.Length == 9 && cep[5] == '-')
            {
                cep = cep.Remove(5, 1);
            }

            if (cep.Length != 8 || !cep.All(char.IsDigit))
            {
                throw new ArgumentException("O CEP deve conter 8 dígitos.", nameof(cep));
            }

            return viaCepRepositorio.BuscarEnderecoPorCepAsync(cep, cancellationToken);
        }
    }
}
