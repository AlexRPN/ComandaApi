
using Comanda.Dominio.Utils.Filtros;
using Comanda.Dominio.Utils.Filtros.Enumeradores;
using System.ComponentModel.DataAnnotations;

namespace Comanda.DataTransfer.RegioesEntregas.Request
{
    public class RegiaoEntregaListarRequest : PaginacaoFiltro
    {
        public RegiaoEntregaListarRequest() : base(cpOrd: "Bairro", tpOrd: TipoOrdenacaoEnum.Asc)
        {
        }

        public int? Id { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Uf { get; set; }
    }
}
