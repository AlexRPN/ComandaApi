using Comanda.Dominio.Empresas.Entidades;
using Comanda.Dominio.Empresas.Servicos.Interfaces;
using Comanda.Dominio.HorariosFuncionamento.Comando;
using Comanda.Dominio.HorariosFuncionamento.Entidades;
using Comanda.Dominio.HorariosFuncionamento.Repositorios.Interfaces;
using Comanda.Dominio.HorariosFuncionamento.Servicos.Interfaces;
using Comanda.Dominio.Utils.AutenticacoesJwt.Servicos.Interfaces;
using Comanda.Dominio.Utils.Enumeradores;

namespace Comanda.Dominio.HorariosFuncionamento.Servicos
{
    public class HorarioFuncionamentoServico : IHorarioFuncionamentoServico
    {
        private readonly IHorarioFuncionamentoRepositorio horarioFuncionamentoRepositorio;
        private readonly IEmpresaServico empresaServico;
        private readonly IUsuarioLogado usuarioLogado;
        public HorarioFuncionamentoServico(IHorarioFuncionamentoRepositorio horarioFuncionamentoRepositorio,
                                           IEmpresaServico empresaServico,
                                           IUsuarioLogado usuarioLogado)
        {
            this.horarioFuncionamentoRepositorio = horarioFuncionamentoRepositorio;
            this.empresaServico = empresaServico;
            this.usuarioLogado = usuarioLogado;
        }

        public async Task<IEnumerable<HorarioFuncionamento>> InserirAsync(IEnumerable<HorarioFuncionamentoComando> comando, CancellationToken cancellationToken)
        {
            var comandos = comando.ToList();
            if (comandos.Count == 0)
            {
                throw new ArgumentException("Nenhum horário informado.");
            }

            var horariosFuncionamentosComando = new List<HorarioFuncionamentoComando>();
            var empresaId = usuarioLogado.EmpresaId;

            var empresaValida = await empresaServico.RecuperarAsync(empresaId, cancellationToken);

            if (empresaValida is null)
            {
                throw new ArgumentException("Empresa não encontrada!");
            }

            var diasDuplicados = comandos.GroupBy(x => x.DiaSemana)
                                        .Any(x => x.Count() > 1);

            if (diasDuplicados)
            {
                throw new ArgumentException("Não é permitido inserir horários de funcionamento duplicados para o mesmo dia da semana!");
            }

            foreach (var item in comandos)
            {
                var horarioExistente = await horarioFuncionamentoRepositorio.RecuperarAsync(x => x.EmpresaId == empresaId &&
                                                                                            x.DiaSemana == item.DiaSemana,
                                                                                            cancellationToken);

                if (horarioExistente is not null)
                {
                    throw new ArgumentException(
                        $"Já existe horário cadastrado para {item.DiaSemana}.");
                }

                horariosFuncionamentosComando.Add(new HorarioFuncionamentoComando
                {
                    EmpresaId = empresaId,
                    DiaSemana = item.DiaSemana,
                    HoraAbertura = item.HoraAbertura,
                    HoraFechamento = item.HoraFechamento,
                    Status = StatusEnum.Ativo 
                });
            }

            var horarioFuncionamento = await horarioFuncionamentoRepositorio.InserirAsync(horariosFuncionamentosComando, 
                                                                                          cancellationToken);
            return horarioFuncionamento;
        }

        public async Task<IEnumerable<HorarioFuncionamento>> EditarAsync(IEnumerable<HorarioFuncionamentoEditarComando> comando,
                                                                         CancellationToken cancellationToken)
        {
            var listaComando = comando.ToList();

            if (listaComando.Count == 0)
            {
                throw new ArgumentException("Nenhum horário informado.");
            }

            var empresaId = usuarioLogado.EmpresaId;
            var horariosExistentes = (await RecuperarAsync(cancellationToken)).ToList();

            foreach (var item in listaComando)
            {
                var horarioExistente = horariosExistentes.FirstOrDefault(x => x.DiaSemana == item.DiaSemana);

                if (horarioExistente is null)
                {
                    IEnumerable<HorarioFuncionamentoComando> novoHorario =new List<HorarioFuncionamentoComando>
                    {
                        new HorarioFuncionamentoComando
                        {
                            EmpresaId = empresaId,
                            DiaSemana = item.DiaSemana,
                            HoraAbertura = item.HoraAbertura,
                            HoraFechamento = item.HoraFechamento,
                            Status = StatusEnum.Ativo
                        }
                    };

                    var horariosInseridos = await InserirAsync(novoHorario, cancellationToken);

                    horariosExistentes.AddRange(horariosInseridos);
                }
                else
                {
                    horarioExistente.SetHoraAbertura(item.HoraAbertura);
                    horarioExistente.SetHoraFechamento(item.HoraFechamento);

                    await horarioFuncionamentoRepositorio.EditarAsync(horarioExistente, cancellationToken);
                }
            }

            return horariosExistentes;
        }

        public async Task<IEnumerable<HorarioFuncionamento>> RecuperarAsync(CancellationToken cancellationToken)
        {
            var empresaId = usuarioLogado.EmpresaId;
            var horarios = (await horarioFuncionamentoRepositorio.ListarAsync(x => x.EmpresaId == empresaId,
                                                                              cancellationToken));

            return horarios;
        }
    }
}
