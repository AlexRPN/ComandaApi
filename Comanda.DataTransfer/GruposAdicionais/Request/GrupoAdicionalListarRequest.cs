
using Comanda.Dominio.Utils.Filtros;
using Comanda.Dominio.Utils.Filtros.Enumeradores;

namespace Comanda.DataTransfer.GruposAdicionais.Request
{
    public class GrupoAdicionalListarRequest : PaginacaoFiltro
    {
        public GrupoAdicionalListarRequest() : base(cpOrd: "Nome", tpOrd: TipoOrdenacaoEnum.Asc)
        {
        }

        public int? Id { get; set; }
        public int? EmpresaId { get; set; }
        public string? Nome { get; set; }
    }
}
