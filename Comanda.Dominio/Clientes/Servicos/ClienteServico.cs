using Comanda.Dominio.Clientes.Comandos;
using Comanda.Dominio.Clientes.Entidades;
using Comanda.Dominio.Clientes.Repositorios.Filtros;
using Comanda.Dominio.Clientes.Repositorios.Interfaces;
using Comanda.Dominio.Clientes.Servicos.Interfaces;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.Enumeradores;
using Comanda.Dominio.Utils.Filtros.Enumeradores;

namespace Comanda.Dominio.Clientes.Servicos
{
    public class ClienteServico : IClienteServico
    {
        private readonly IClienteRepositorio clienteRepositorio;
        public ClienteServico(IClienteRepositorio clienteRepositorio)
        {
            this.clienteRepositorio = clienteRepositorio;
        }

        public async Task<Cliente> InserirAsync(ClienteComando comando, CancellationToken cancellationToken)
        {
            
            await ValidarTelefoneDuplicadoAsync(comando.Telefone, comando.EmpresaId, cancellationToken);

            var cliente = new ClienteComando
            {
                EmpresaId = comando.EmpresaId,
                Nome = comando.Nome,
                Telefone = comando.Telefone,
                PontosFidelidade = comando.PontosFidelidade,
                DataCadastro = DateTime.UtcNow,
                Status = StatusEnum.Ativo
            };

            return await clienteRepositorio.InserirAsync(cliente, cancellationToken);
        }

        public async Task ValidarTelefoneDuplicadoAsync(string telefone, int empresaId, CancellationToken cancellationToken)
        {
            var cliente = await clienteRepositorio.RecuperarAsync(x => x.EmpresaId == empresaId &&
                                                                       x.Telefone == telefone, cancellationToken);

            if (cliente != null)
            {
                throw new Exception("Já existe um cliente cadastrado com esse telefone.");
            }
        }

        public async Task<Cliente> RecuperarAsync(int id, int empresaId, CancellationToken cancellationToken)
        {
            
            var cliente = await clienteRepositorio.RecuperarAsync(x => x.Id == id && x.EmpresaId == empresaId, cancellationToken);

            if (cliente == null)
            {
                throw new Exception("Cliente não encontrado.");
            }

            return cliente;
        }

        public async Task<PaginacaoConsulta<Cliente>> ListarPaginadoAsync(IQueryable<Cliente> query, int qt, int pg, string cpOrd, TipoOrdenacaoEnum tpOrd, CancellationToken cancellationToken)
        {
            return await clienteRepositorio.ListarPaginadoAsync(query, qt, pg, cpOrd, tpOrd, cancellationToken);
        }

        public async Task<IQueryable<Cliente>> FiltrarAsync(ClienteListarFiltro filtro, CancellationToken cancellationToken)
        {
            return await clienteRepositorio.FiltrarAsync(filtro, cancellationToken);
        }

        public async Task<Cliente> EditarAsync(ClienteEditarComando comando, CancellationToken cancellationToken)
        {
            Cliente? cliente = await clienteRepositorio.RecuperarAsync(x => x.EmpresaId == comando.EmpresaId &&
                                                                            x.Id == comando.Id, cancellationToken);

            if (cliente is null)
            {
                throw new Exception("Cliente não encontrado!");
            }

            cliente.SetEmpresaId(comando.EmpresaId);
            cliente.SetNome(comando.Nome);
            cliente.SetTelefone(comando.Telefone);
            cliente.SetDataAlteracao(DateTime.Now);

            await clienteRepositorio.EditarAsync(cliente, cancellationToken);

            return cliente;
        }

        public async Task<Cliente> AlterarStatusAsync(int id, StatusEnum status, int empresaId, CancellationToken cancellationToken)
        {
            
            Cliente? cliente = await clienteRepositorio.RecuperarAsync(x => x.Id == id && x.EmpresaId == empresaId, cancellationToken);

            if (cliente is null)
            {
                throw new Exception("Cliente não encontrado!");
            }

            cliente.SetStatus(status);

            await clienteRepositorio.EditarAsync(cliente, cancellationToken);

            return cliente;
        }

        public async Task<Cliente> RecuperarPorTelefoneAsync(string telefone, int empresaId, CancellationToken cancellationToken)
        {
            var clienteValido = await clienteRepositorio.RecuperarPorTelefoneAsync(telefone, empresaId, cancellationToken);

            if (clienteValido is null)
            {
                throw new ArgumentException("O Cliente não está cadastrado na empresa informada!");
            }

            return clienteValido;
        }
    }
}
