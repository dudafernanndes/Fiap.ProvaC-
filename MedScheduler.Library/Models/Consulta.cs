namespace MedScheduler.Library.Models;

public class Consulta
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public DateTime DataHora { get; set; }
    public Medico Medico { get; }
    public Paciente Paciente { get; }
    internal Endereco Local { get; }

    public Consulta(DateTime dataHora, Medico medico, Paciente paciente, string rua, string cidade, string uf)
    {
        DataHora = dataHora;
        Medico = medico;
        Paciente = paciente;
        Local = new Endereco { Rua = rua, Cidade = cidade, UF = uf };
    }

    public override string ToString()
        => $"{DataHora:dd/MM/yyyy HH:mm} • {Medico.ObterResumo()} • {Paciente.ObterResumo()} • Local: {Local}";
}
