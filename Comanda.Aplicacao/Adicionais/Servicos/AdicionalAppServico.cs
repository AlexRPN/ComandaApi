
using Comanda.Aplicacao.Adicionais.Servicos.Interfaces;
using Comanda.DataTransfer.Adicionais.Request;
using Comanda.DataTransfer.Adicionais.Response;
using Comanda.Dominio.Adicionais.Entidades;
using Comanda.Dominio.Adicionais.Repositorios.Filtros;
using Comanda.Dominio.Adicionais.Servicos.Interfaces;
using Comanda.Dominio.Utils.Consultas;
using Comanda.Dominio.Utils.UsuariosLogados.Servicos;
using Mapster;

namespace Comanda.Aplicacao.Adicionais.Servicos
{
    public class AdicionalAppServico : IAdicionalAppServico
    {
        private readonly IAdicionalServico adicionalServico;
        public AdicionalAppServico(IAdicionalServico adicionalServico)
        {
            this.adicionalServico = adicionalServico;
        }

        public async Task<PaginacaoConsulta<AdicionalResponse>> ListarPaginadoAsync(AdicionalListarRequest request,
                                                                                    CancellationToken cancellationToken)
        {
            AdicionalListarFiltro filtro = request.Adapt<AdicionalListarFiltro>();

            //filtro.EmpresaId = usuarioLogado.EmpresaId;
            IQueryable<Adicional> query = await adicionalServico.FiltrarAsync(filtro, cancellationToken);

            PaginacaoConsulta<Adicional> pedidos = await adicionalServico.ListarPaginadoAsync(query,
                                                                                              request.Qt,
                                                                                              request.Pg,
                                                                                              request.CpOrd,
                                                                                              request.TpOrd,
                                                                                              cancellationToken);

            PaginacaoConsulta<AdicionalResponse> response = pedidos.Adapt<PaginacaoConsulta<AdicionalResponse>>();

            return response;
        }
    }
}
