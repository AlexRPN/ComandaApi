
using Comanda.DataTransfer.Adicionais.Response;

namespace Comanda.DataTransfer.GruposAdicionais.Response
{
    public class GrupoAdicionalListarResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public List<AdicionalResponse> Adicionais { get; set; }
    }
}
