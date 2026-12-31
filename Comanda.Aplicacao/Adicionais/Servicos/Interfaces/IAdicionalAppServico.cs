
using Comanda.DataTransfer.Adicionais.Request;
using Comanda.DataTransfer.Adicionais.Response;
using Comanda.Dominio.Adicionais.Entidades;
using Comanda.Dominio.Utils.Consultas;

namespace Comanda.Aplicacao.Adicionais.Servicos.Interfaces
{
    public interface IAdicionalAppServico
    {
        Task<PaginacaoConsulta<AdicionalResponse>> ListarPaginadoAsync(AdicionalListarRequest request, 
                                                                       CancellationToken cancellationToken);
    }
}
