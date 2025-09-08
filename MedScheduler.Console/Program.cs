using MedScheduler.Library.Enums;
using MedScheduler.Library.Models;
using MedScheduler.Library.Services;

namespace MedScheduler.ConsoleApp;

class Program
{
    private static IAgendamentoService _svc = new AgendamentoService();

    static void Main(string[] args)
    {
        Cabecalho();
        DemonstrarRequisitos();
        Menu();
    }

    static void Cabecalho()
    {
        System.Console.WriteLine("==================================");
        System.Console.WriteLine("   SISTEMA DE AGENDAMENTO MÉDICO  ");
        System.Console.WriteLine("   Demonstração de OOP em C#      ");
        System.Console.WriteLine("==================================\n");
    }

    static void DemonstrarRequisitos()
    {
        System.Console.WriteLine("🧪 Demonstrando requisitos:\n");
        System.Console.WriteLine("✔ 7 níveis de acesso (public, private, protected, internal, protected internal, private protected, file)");
        System.Console.WriteLine("✔ Classe abstrata (Pessoa)");
        System.Console.WriteLine("✔ Polimorfismo com override (ObterResumo em Medico/Paciente)\n");

        var med = _svc.CriarMedico("Carla Santos", new DateTime(1981, 5, 14), Especialidade.Dermatologia, "CRM 12345");
        var pac = _svc.CriarPaciente("João Pereira", new DateTime(2002, 8, 2), "123.456.789-00");
        pac.AdicionarAnotacao("Alergia a penicilina");

        _svc.Agendar(DateTime.Today.AddDays(1).AddHours(10), med, pac, "Rua das Flores, 100", "São Paulo", "SP");

        var pessoas = new List<Pessoa> { med, pac };
        System.Console.WriteLine("Polimorfismo (ObterResumo):");
        foreach (var p in pessoas)
            System.Console.WriteLine(" - " + p.ObterResumo());

        System.Console.WriteLine();
    }

    static void Menu()
    {
        while (true)
        {
            System.Console.WriteLine("1) Listar consultas");
            System.Console.WriteLine("2) Agendar consulta rápida (mock)");
            System.Console.WriteLine("0) Sair");
            System.Console.Write("> ");

            var op = System.Console.ReadLine();
            if (op == "0") break;

            switch (op)
            {
                case "1":
                    var lista = _svc.Listar();
                    if (lista.Count == 0) System.Console.WriteLine("Sem consultas.\n");
                    else
                    {
                        foreach (var c in lista) System.Console.WriteLine(c);
                        System.Console.WriteLine();
                    }
                    break;

                case "2":
                    var m = _svc.CriarMedico("Ana Lima", new DateTime(1979, 11, 1), Especialidade.ClinicoGeral, "CRM 67890");
                    var p = _svc.CriarPaciente("Marina Costa", new DateTime(1995, 3, 12), "987.654.321-00");
                    _svc.Agendar(DateTime.Today.AddDays(2).AddHours(14), m, p, "Av. Central, 200", "São Paulo", "SP");
                    System.Console.WriteLine("Consulta criada!\n");
                    break;

                default:
                    System.Console.WriteLine("Opção inválida.\n");
                    break;
            }
        }
    }
}
