using MedScheduler.Library.Enums;
using MedScheduler.Library.Models;

namespace MedScheduler.Library.Services;

public interface IAgendamentoService
{
    Medico CriarMedico(string nome, DateTime nascimento, Especialidade esp, string crm);
    Paciente CriarPaciente(string nome, DateTime nascimento, string documento);
    Consulta Agendar(DateTime dataHora, Medico medico, Paciente paciente, string rua, string cidade, string uf);
    IReadOnlyList<Consulta> Listar();
}
