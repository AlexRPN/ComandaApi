
using Comanda.Dominio.RegioesEntregas.Comandos;
using Comanda.Dominio.RegioesEntregas.Entidades;
using Comanda.Dominio.Utils.Enumeradores;
using FizzWare.NBuilder;

namespace Comanda.Dominio.Testes.RegioesEntregas.Entidades
{
    public class RegioesEntregasTestes
    {
        private readonly RegiaoEntrega sut;
        public RegioesEntregasTestes()
        {
            sut = Builder<RegiaoEntrega>.CreateNew().Build();
        }

        public class Construtor
        {
            [Fact]
            public void Quando_ConstrutorForChamado_Espero_PropriedadesInicializadas()
            {
                var comando = new RegiaoEntregaComando
                {
                    EmpresaId = 1,
                    Uf = "GO",
                    Cidade = "Aparecida de Goiânia",
                    Bairro = "Residencial Alvaluz",
                    TempoEntregaMinutos = 15,
                    TaxaEntrega = 7.00m,
                    Status = StatusEnum.Ativo
                };

                var regiaoEntrega = new RegiaoEntrega(comando);

                Assert.Equal(comando.EmpresaId, regiaoEntrega.EmpresaId);
                Assert.Equal(comando.Uf, regiaoEntrega.Uf);
                Assert.Equal(comando.Cidade, regiaoEntrega.Cidade);
                Assert.Equal(comando.Bairro, regiaoEntrega.Bairro);
                Assert.Equal(comando.TempoEntregaMinutos, regiaoEntrega.TempoEntregaMinutos);
                Assert.Equal(comando.TaxaEntrega, regiaoEntrega.TaxaEntrega);
                Assert.Equal(comando.Status, regiaoEntrega.Status);
            }
        }

        public class SetEmpresaId : RegioesEntregasTestes
        {
            [Fact]
            public void Quando_EmpresaIdForValida_Espero_PropriedadeAtualizada()
            {
                int empresaId = 1;

                sut.SetEmpresaId(empresaId);

                Assert.Equal(empresaId, sut.EmpresaId);
            }
        }

        public class SetUf : RegioesEntregasTestes
        {
            [Fact]
            public void Quando_UfForValida_Espero_PropriedadeAtualizada()
            {
                string uf = "GO";

                sut.SetUf(uf);

                Assert.Equal(uf, sut.Uf);
            }

            [Fact]
            public void Quando_UfForNula_Espero_ArgumentException()
            {
                string uf = null;

                var exception = Assert.Throws<ArgumentException>(() => sut.SetUf(uf));
                Assert.Equal("UF deve ser informada!", exception.Message);
            }

            [Fact]
            public void Quando_UfForVazia_Espero_ArgumentException()
            {
                string uf = "";

                var exception = Assert.Throws<ArgumentException>(() => sut.SetUf(uf));
                Assert.Equal("UF deve ser informada!", exception.Message);
            }

            [Fact]
            public void Quando_UfPossuirUmCaractere_Espero_ArgumentException()
            {
                string uf = "G";

                var exception = Assert.Throws<ArgumentException>(() => sut.SetUf(uf));
                Assert.Equal("UF deve possuir 2 caracteres!", exception.Message);
            }

            [Fact]
            public void Quando_UfPossuirMaisDeDoisCaracteres_Espero_ArgumentException()
            {
                string uf = "GOO";

                var exception = Assert.Throws<ArgumentException>(() => sut.SetUf(uf));
                Assert.Equal("UF deve possuir 2 caracteres!", exception.Message);
            }
        }

        public class SetCidade : RegioesEntregasTestes
        {
            [Fact]
            public void Quando_CidadeForValida_Espero_PropriedadeAtualizada()
            {
                string cidade = "Aparecida de Goiânia";

                sut.SetCidade(cidade);

                Assert.Equal(cidade, sut.Cidade);
            }

            [Fact]
            public void Quando_CidadeForNula_Espero_ArgumentException()
            {
                string cidade = null;

                var exception = Assert.Throws<ArgumentException>(() => sut.SetCidade(cidade));
                Assert.Equal("A cidade não pode ser nula ou vazia!", exception.Message);
            }

            [Fact]
            public void Quando_CidadeForVazia_Espero_ArgumentException()
            {
                string cidade = "";

                var exception = Assert.Throws<ArgumentException>(() => sut.SetCidade(cidade));
                Assert.Equal("A cidade não pode ser nula ou vazia!", exception.Message);
            }
        }

        public class SetBairro : RegioesEntregasTestes
        {
            [Fact]
            public void Quando_BairroForValida_Espero_PropriedadeAtualizada()
            {
                string bairro = "Residencial Alvaluz";

                sut.SetBairro(bairro);

                Assert.Equal(bairro, sut.Bairro);
            }

            [Fact]
            public void Quando_BairroForNula_Espero_ArgumentException()
            {
                string bairro = null;

                var exception = Assert.Throws<ArgumentException>(() => sut.SetBairro(bairro));
                Assert.Equal("O bairro não pode ser nulo ou vazio!", exception.Message);
            }

            [Fact]
            public void Quando_BairroForVazia_Espero_ArgumentException()
            {
                string bairro = "";

                var exception = Assert.Throws<ArgumentException>(() => sut.SetBairro(bairro));
                Assert.Equal("O bairro não pode ser nulo ou vazio!", exception.Message);
            }
        }

        public class SetTempoEntregaMinutos : RegioesEntregasTestes
        {
            [Fact]
            public void Quando_TempoEntregaForValida_Espero_PropriedadeAtualizada()
            {
                int tempoEntrega = 10;

                sut.SetTempoEntregaMinutos(tempoEntrega);

                Assert.Equal(tempoEntrega, sut.TempoEntregaMinutos);
            }

            [Fact]
            public void Quando_TempoEntregaForNegativo_Espero_ArgumentException()
            {
                int tempoEntrega = -10;

                var exception = Assert.Throws<ArgumentException>(() => sut.SetTempoEntregaMinutos(tempoEntrega));
                Assert.Equal("O tempo de entrega deve ser maior que zero!", exception.Message);
            }

            [Fact]
            public void Quando_TempoEntregaForZero_Espero_ArgumentException()
            {
                int tempoEntrega = 0;

                var exception = Assert.Throws<ArgumentException>(() => sut.SetTempoEntregaMinutos(tempoEntrega));
                Assert.Equal("O tempo de entrega deve ser maior que zero!", exception.Message);
            }
        }

        public class SetTaxaEntrega : RegioesEntregasTestes
        {
            [Fact]
            public void Quando_TaxaEntregaForValida_Espero_PropriedadeAtualizada()
            {
                decimal taxa = 5.59m;

                sut.SetTaxaEntrega(taxa);

                Assert.Equal(taxa, sut.TaxaEntrega);
            }

            [Fact]
            public void Quando_TaxaEntregaForNegativa_Espero_ArgumentException()
            {
                decimal taxa = -5.59m;

                var exception = Assert.Throws<ArgumentException>(() => sut.SetTaxaEntrega(taxa));
                Assert.Equal("A taxa de entrega não pode ser menor que zero!", exception.Message);
            }
        }

        public class SetStatus : RegioesEntregasTestes
        {
            [Fact]
            public void Quando_TaxaEntregaForValida_Espero_PropriedadeAtualizada()
            {
                var status = StatusEnum.Ativo;

                sut.SetStatus(status);

                Assert.Equal(status, sut.Status);
            }
        }
    }
}
