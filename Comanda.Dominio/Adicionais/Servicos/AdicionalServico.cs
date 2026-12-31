using Comanda.Dominio.Adicionais.Comandos;
using Comanda.Dominio.Adicionais.Entidades;
using Comanda.Dominio.Adicionais.Repositorios.Filtros;
using Comanda.Dominio.Adicionais.Repositorios.Interfaces;
using Comanda.Dominio.Adicionais.Servicos.Interfaces;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.Enumeradores;
using Comanda.Dominio.Utils.Filtros.Enumeradores;

namespace Comanda.Dominio.Adicionais.Servicos
{
    public class AdicionalServico : IAdicionalServico
    {
        private readonly IAdicionalRepositorio adicionalRepositorio;
        public AdicionalServico(IAdicionalRepositorio adicionalRepositorio)
        {
            this.adicionalRepositorio = adicionalRepositorio;
        }

        public Task<List<Adicional>> InserirAsync(List<AdicionalComando> comando, CancellationToken cancellationToken)
        {
            var adicionais = new List<AdicionalComando>();

            foreach (var item in comando)
            {
                adicionais.Add(new AdicionalComando
                {
                    GrupoAdicionalId = item.GrupoAdicionalId,
                    Nome = item.Nome,
                    Valor = item.Valor,
                    Status = StatusEnum.Ativo,
                    DataCadastro = DateTime.UtcNow,
                    DataAlteracao = DateTime.UtcNow
                });
            }

            return adicionalRepositorio.InserirAsync(adicionais, cancellationToken);
        }

        public Task<IQueryable<Adicional>> FiltrarAsync(AdicionalListarFiltro filtro, CancellationToken cancellationToken)
        {
            return adicionalRepositorio.FiltrarAsync(filtro, cancellationToken);
        }

        public async Task<PaginacaoConsulta<Adicional>> ListarPaginadoAsync(IQueryable<Adicional> query,
                                                                            int qt, 
                                                                            int pg, 
                                                                            string cpOrd, 
                                                                            TipoOrdenacaoEnum tpOrd, 
                                                                            CancellationToken cancellationToken)
        {
            return await adicionalRepositorio.ListarPaginadoAsync(query, qt, pg, cpOrd, tpOrd, cancellationToken);
        }

        public async Task<Adicional> RecuperarAsync(int id, CancellationToken cancellationToken)
        {
            var adicional = await adicionalRepositorio.RecuperarAsync(id, cancellationToken);

            if (adicional is null)
            {
                throw new ArgumentException("Adicional não encontrado!");
            }

            return adicional;
        }

        public async Task<Adicional> RecuperarPorEmpresaAsync(int id, int empresaId, CancellationToken cancellationToken)
        {
            var adicional = await adicionalRepositorio.RecuperarComGrupoAsync(id, cancellationToken);

            if (adicional is null)
            {
                throw new ArgumentException("Adicional não encontrado!");
            }

            if (adicional.GrupoAdicional is null || adicional.GrupoAdicional.EmpresaId != empresaId)
            {
                throw new ArgumentException("Adicional inválido para a empresa informada!");
            }

            return adicional;
        }
    }
}
