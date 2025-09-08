using MedScheduler.Library.Enums;

namespace MedScheduler.Library.Models;

public sealed class Medico : Pessoa
{
    public Especialidade Especialidade { get; }
    internal string CRM { get; }
    protected internal string Observacoes { get; set; } = "";

    public Medico(string nome, DateTime nascimento, Especialidade esp, string crm)
        : base(nome, nascimento)
    {
        Especialidade = esp;
        CRM = crm;
        MarcarAlteracao();
    }

    public override string ObterResumo()
        => $"Dr(a). {base.ObterResumo()} - {Especialidade} | CRM: {CRM}";
}
