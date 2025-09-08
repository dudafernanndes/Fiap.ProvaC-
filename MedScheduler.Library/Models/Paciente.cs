namespace MedScheduler.Library.Models;

public class Paciente : Pessoa
{
    private readonly List<string> _historico = new();
    internal string Documento { get; }

    public Paciente(string nome, DateTime nascimento, string documento)
        : base(nome, nascimento)
    {
        Documento = documento;
        MarcarAlteracao();
    }

    public void AdicionarAnotacao(string nota)
    {
        _historico.Add(nota);
        MarcarAlteracao();
    }

    public override string ObterResumo()
        => $"Paciente {base.ObterResumo()} | Idade: {CalcularIdade()} anos";
}
