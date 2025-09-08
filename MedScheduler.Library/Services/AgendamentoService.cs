using MedScheduler.Library.Enums;
using MedScheduler.Library.Models;

namespace MedScheduler.Library.Services;

public class AgendamentoService : IAgendamentoService
{
    private readonly List<Consulta> _consultas = new();

    public Medico CriarMedico(string nome, DateTime nascimento, Especialidade esp, string crm)
    {
        var m = new Medico(nome, nascimento, esp, crm);
        Log.Info($"Médico cadastrado: {m.ObterResumo()}");
        return m;
    }

    public Paciente CriarPaciente(string nome, DateTime nascimento, string documento)
    {
        var p = new Paciente(nome, nascimento, documento);
        Log.Info($"Paciente cadastrado: {p.ObterResumo()}");
        return p;
    }

    public Consulta Agendar(DateTime dataHora, Medico medico, Paciente paciente, string rua, string cidade, string uf)
    {
        var c = new Consulta(dataHora, medico, paciente, rua, cidade, uf);
        _consultas.Add(c);
        Log.Info($"Consulta agendada: {c}");
        return c;
    }

    public IReadOnlyList<Consulta> Listar() => _consultas;
}

file static class Log
{
    internal static void Info(string msg) => Console.WriteLine("[INFO] " + msg);
}
