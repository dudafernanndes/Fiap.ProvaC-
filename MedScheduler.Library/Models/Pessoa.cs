namespace MedScheduler.Library.Models;

public abstract class Pessoa
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    protected string Nome { get; set; }
    private DateTime _ultimaAlteracao = DateTime.UtcNow;
    protected internal DateTime DataNascimento { get; set; }
    private protected void MarcarAlteracao() => _ultimaAlteracao = DateTime.UtcNow;

    protected Pessoa(string nome, DateTime dataNascimento)
    {
        Nome = nome;
        DataNascimento = dataNascimento;
    }

    public virtual string ObterResumo() =>
        $"{Nome} (nasc. {DataNascimento:dd/MM/yyyy})";

    protected int CalcularIdade()
    {
        var hoje = DateTime.Today;
        var idade = hoje.Year - DataNascimento.Year;
        if (DataNascimento.Date > hoje.AddYears(-idade)) idade--;
        return idade;
    }
}
