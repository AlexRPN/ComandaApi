
using Comanda.Dominio.RegioesEntregas.Comandos;
using Comanda.Dominio.RegioesEntregas.Entidades;
using Comanda.Dominio.RegioesEntregas.Repositorios.Interfaces;
using Comanda.Dominio.RegioesEntregas.Servicos.Interfaces;
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.Dominio.RegioesEntregas.Servicos
{
    public class RegiaoEntregaServico : IRegiaoEntregaServico
    {
        private readonly IRegiaoEntregaRepositorio regiaoEntregaRepositorio;
        public RegiaoEntregaServico(IRegiaoEntregaRepositorio regiaoEntregaRepositorio)
        {
            this.regiaoEntregaRepositorio = regiaoEntregaRepositorio;
        }

        public async Task<List<RegiaoEntrega>> InserirAsync(List<RegiaoEntregaComando> comando, CancellationToken cancellationToken)
        {
            List<RegiaoEntrega> regioesEntregas = new List<RegiaoEntrega>();

            foreach (var itens in comando)
            {
                var uf = itens.Uf.Trim().ToUpper();
                var cidade = itens.Cidade.Trim().ToUpper();
                var bairro = itens.Bairro.Trim().ToUpper();

                var bairroValido = await regiaoEntregaRepositorio.ValidarAsync(x => x.EmpresaId == itens.EmpresaId &&
                                                                               x.Uf == uf &&
                                                                               x.Cidade == cidade &&
                                                                               x.Bairro == bairro,
                                                                               cancellationToken);

                if (bairroValido)
                {
                    throw new ArgumentException($"O bairro {bairro} já está cadastrado para essa empresa!");
                }

                var regioesEntregasComando = new RegiaoEntregaComando
                {
                    EmpresaId = itens.EmpresaId,
                    Uf = uf,
                    Bairro = bairro,
                    Cidade = cidade,
                    TempoEntregaMinutos = itens.TempoEntregaMinutos,
                    TaxaEntrega = itens.TaxaEntrega,
                    Status = StatusEnum.Ativo
                };

                RegiaoEntrega regioes = new RegiaoEntrega(regioesEntregasComando);

                regioesEntregas.Add(regioes);
            }

            var regioesCadastradas = (await regiaoEntregaRepositorio.InserirAsync(regioesEntregas, cancellationToken)).ToList();

            if(regioesCadastradas.Count == 0)
            {
                throw new ArgumentException("Erro ao cadastrar as regiões de entrega!");
            }

            return regioesCadastradas;
        }
    }
}
