using Comanda.Dominio.Adicionais.Comandos;
using Comanda.Dominio.Adicionais.Entidades;

namespace Comanda.Dominio.Adicionais.Servicos.Interfaces
{
    public interface IAdicionalServico
    {
        Task<List<Adicional>> InserirAsync(List<AdicionalComando> comando, CancellationToken cancellationToken);
        Task<Adicional> RecuperarAsync(int id, CancellationToken cancellationToken);
        Task<Adicional> RecuperarPorEmpresaAsync(int id, int empresaId, CancellationToken cancellationToken);
    }
}
