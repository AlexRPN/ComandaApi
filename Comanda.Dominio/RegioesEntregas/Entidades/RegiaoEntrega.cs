
using Comanda.Dominio.Empresas.Entidades;
using Comanda.Dominio.RegioesEntregas.Comandos;
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.Dominio.RegioesEntregas.Entidades
{
    public class RegiaoEntrega
    {
        #region
        // Relacionamento 1:N com Empresa
        public int EmpresaId { get; private set; }
        public Empresa Empresa { get; private set; }
        #endregion

        public int Id { get; private set; }
        public string Uf { get; private set; }
        public string Cidade { get; private set; }
        public string Bairro { get; private set; }
        public int TempoEntregaMinutos { get; private set; }
        public decimal TaxaEntrega { get; private set; }
        public StatusEnum Status { get; private set; }

        private RegiaoEntrega() { }

        public RegiaoEntrega(RegiaoEntregaComando comando)
        {
            SetEmpresaId(comando.EmpresaId);
            SetUf(comando.Uf);
            SetCidade(comando.Cidade);
            SetBairro(comando.Bairro);
            SetTempoEntregaMinutos(comando.TempoEntregaMinutos);
            SetTaxaEntrega(comando.TaxaEntrega);
            SetStatus(comando.Status);
        }

        public void SetEmpresaId(int empresaId)
        {
            EmpresaId = empresaId;
        }

        public void SetUf(string uf)
        {
            if (string.IsNullOrWhiteSpace(uf))
            {
                throw new ArgumentException("UF deve ser informada!");
            }

            uf = uf.Trim().ToUpper();

            if (uf.Length != 2)
            {
                throw new ArgumentException("UF deve possuir 2 caracteres!");
            }

            Uf = uf;
        }

        public void SetCidade(string cidade)
        {
            if (string.IsNullOrWhiteSpace(cidade))
            {
                throw new ArgumentException("A cidade não pode ser nula ou vazia!");
            }

            Cidade = cidade;
        }

        public void SetBairro(string bairro)
        {
            if (string.IsNullOrWhiteSpace(bairro))
            {
                throw new ArgumentException("O bairro não pode ser nulo ou vazio!");
            }

            Bairro = bairro;
        }

        public void SetTempoEntregaMinutos(int tempoEntregaMinutos)
        {
            if (tempoEntregaMinutos <= 0)
            {
                throw new ArgumentException("O tempo de entrega deve ser maior que zero!");
            }

            TempoEntregaMinutos = tempoEntregaMinutos;
        }

        public void SetTaxaEntrega(decimal taxaEntrega)
        {
            if(taxaEntrega < 0)
            {
                throw new ArgumentException("A taxa de entrega não pode ser menor que zero!");
            }

            TaxaEntrega = taxaEntrega;
        }

        public void SetStatus(StatusEnum status)
        {
            Status = status;
        }
    }
}
