
using Comanda.Dominio.Empresas.Servicos.Interfaces;
using Comanda.Dominio.Mesas.Comandos;
using Comanda.Dominio.Mesas.Entidades;
using Comanda.Dominio.Mesas.Repositorios.Interfaces;
using Comanda.Dominio.Mesas.Servicos.Interfaces;
using Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces;
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.Dominio.Mesas.Servicos
{
    public class MesaServico : IMesaServico
    {
        private readonly IMesaRepositorio mesaRepositorio;
        private readonly IEmpresaServico empresaServico;
        private readonly IUsuarioLogado usuarioLogado;
        public MesaServico(IMesaRepositorio mesaRepositorio,
                           IEmpresaServico empresaServico,
                           IUsuarioLogado usuarioLogado)
        {
            this.mesaRepositorio = mesaRepositorio;
            this.empresaServico = empresaServico;
            this.usuarioLogado = usuarioLogado;
        }

        public async Task<Mesa> InserirAsync(MesaComando comando, CancellationToken cancellationToken)
        {
            var empresaId = usuarioLogado.EmpresaId;
            comando.EmpresaId = empresaId;
            await empresaServico.RecuperarAsync(empresaId, cancellationToken);

            comando.DataCadastro = DateTime.Now.Date;
            comando.DataAlteracao = DateTime.Now.Date;
            comando.Situacao = SituacaoMesaEnum.Livre;
            comando.Status = StatusEnum.Ativo;

            var mesaExistente = await mesaRepositorio.RecuperarAsync(x => x.Numero == comando.Numero &&
                                                                     x.EmpresaId == empresaId,
                                                                     cancellationToken);

            if (mesaExistente != null)
            {
                throw new ArgumentException("Já existe uma mesa com o mesmo número para esta empresa.");
            }

            Mesa mesa = new Mesa(comando);

            var mesaInserida = await mesaRepositorio.InserirAsync(mesa, cancellationToken);

            if (mesaInserida is null)
            {
                throw new ArgumentException("Não foi possível inserir a mesa.");
            }

            return mesaInserida;
        }

        public async Task<Mesa> EditarAsync(MesaEditarComando comando, CancellationToken cancellationToken)
        {
            var empresaId = usuarioLogado.EmpresaId;
            Mesa? mesa = await mesaRepositorio.RecuperarAsync(x => x.Id == comando.Id &&
                                                                   x.EmpresaId == empresaId,
                                                                   cancellationToken);

            if(mesa is null)
            {
                throw new ArgumentException("Mesa inválida para a empresa informada!");
            }

            mesa.SetCapacidade(comando.Capacidade);
            mesa.SetDataAlteracao(DateTime.Now.Date);
            mesa.SetSituacao(comando.Situacao);

            var mesaEditada = await mesaRepositorio.EditarAsync(mesa, cancellationToken);

            if(mesaEditada is null)
            {
                throw new ArgumentException("Erro ao editar mesa!");
            }

            return mesaEditada;
        }

        public async Task<Mesa> ValidarAsync(int idMesa, CancellationToken cancellationToken)
        {
            var empresaId = usuarioLogado.EmpresaId;
            var mesaValida = await mesaRepositorio.RecuperarAsync(x => x.Id == idMesa &&
                                                                   x.EmpresaId == empresaId,
                                                                  cancellationToken);

            if(mesaValida is null || mesaValida.Situacao != SituacaoMesaEnum.Livre)
            {
                throw new ArgumentException("Mesa inválida!");
            }

            return mesaValida;
        }
    }
}
