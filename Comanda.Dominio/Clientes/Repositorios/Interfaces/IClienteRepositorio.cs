using Comanda.Dominio.Clientes.Comandos;
using Comanda.Dominio.Clientes.Entidades;
using Comanda.Dominio.Clientes.Repositorios.Filtros;
using Comanda.Dominio.Genericos;
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.Dominio.Clientes.Repositorios.Interfaces
{
    public interface IClienteRepositorio : IGenericoRepositorio<Cliente>
    {
        Task<Cliente> InserirAsync(ClienteComando comando, CancellationToken cancellationToken);
        Task<IQueryable<Cliente>> FiltrarAsync(ClienteListarFiltro filtro, CancellationToken cancellationToken);
        Task<Cliente> RecuperarPorIdAsync(int id, CancellationToken cancellationToken);
        Task<Cliente> RecuperarPorTelefoneAsync(string telefone, int empresaId, CancellationToken cancellationToken);
    }
}
