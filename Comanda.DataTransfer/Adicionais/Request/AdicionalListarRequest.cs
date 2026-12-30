
using Comanda.Dominio.Utils.Enumeradores;
using Comanda.Dominio.Utils.Filtros;
using Comanda.Dominio.Utils.Filtros.Enumeradores;

namespace Comanda.DataTransfer.Adicionais.Request
{
    public class AdicionalListarRequest : PaginacaoFiltro
    {
        public AdicionalListarRequest() : base(cpOrd: "Nome", tpOrd: TipoOrdenacaoEnum.Asc)
        {
        }

        public int? Id { get; set; }
        public string? Nome { get; set; }
        public StatusEnum? Status { get; set; }
    }
}
