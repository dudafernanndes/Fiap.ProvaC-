namespace MedScheduler.Library.Models;

internal class Endereco
{
    public string Rua { get; set; } = "";
    public string Cidade { get; set; } = "";
    public string UF { get; set; } = "";
    public override string ToString() => $"{Rua} - {Cidade}/{UF}";
}
