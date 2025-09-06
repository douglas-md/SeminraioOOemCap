using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Iniciando a demonstração da classe ReservaSala...\n");

        DemonstrarCenario1();
        DemonstrarCenario2();
        DemonstrarCenario3();
        DemonstrarCenario4();

        Console.WriteLine("Demonstração concluída.");
    }

    static void DemonstrarCenario1()
    {
        Console.WriteLine("--- Cenário 1: Reserva Válida (OK) ---");
        try
        {
            var reserva = new ReservaSala(
                salaId: 101,
                solicitante: "Maria Silva",
                inicio: DateTime.Now.AddDays(1),
                termino: DateTime.Now.AddDays(1).AddHours(2)
            );
            Console.WriteLine($"✅ Sucesso! Reserva criada para a sala {reserva.SalaId}.");
            Console.WriteLine($"   Solicitante: {reserva.Solicitante}");
            Console.WriteLine($"   Período: {reserva.Inicio} a {reserva.Termino}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erro inesperado: {ex.Message}");
        }
        Console.WriteLine();
    }

    static void DemonstrarCenario2()
    {
        Console.WriteLine("--- Cenário 2: Outra Reserva Válida (OK) ---");
        try
        {
            var reserva = new ReservaSala(
                salaId: 205,
                solicitante: "João Pereira",
                inicio: DateTime.Now.AddHours(5),
                termino: DateTime.Now.AddHours(6).AddMinutes(30)
            );
            Console.WriteLine($"✅ Sucesso! Reserva criada para a sala {reserva.SalaId}.");
            Console.WriteLine($"   Solicitante: {reserva.Solicitante}");
            Console.WriteLine($"   Período: {reserva.Inicio} a {reserva.Termino}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erro inesperado: {ex.Message}");
        }
        Console.WriteLine();
    }

    static void DemonstrarCenario3()
    {
        Console.WriteLine("--- Cenário 3: ERRO - Data de início no passado ---");
        try
        {
            var reservaInvalida = new ReservaSala(
                salaId: 303,
                solicitante: "Ana Paula",
                inicio: DateTime.Now.AddDays(-2),
                termino: DateTime.Now.AddDays(-1)
            );
            Console.WriteLine("❌ Erro: O código não deveria ter chegado aqui.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"✅ Erro esperado! Não foi possível criar a reserva.");
            Console.WriteLine($"   Motivo: {ex.Message}");
        }
        Console.WriteLine();
    }

    static void DemonstrarCenario4()
    {
        Console.WriteLine("--- Cenário 4: ERRO - Solicitante nulo ou vazio ---");
        try
        {
            var reservaInvalida = new ReservaSala(
                salaId: 404,
                solicitante: "",
                inicio: DateTime.Now.AddHours(1),
                termino: DateTime.Now.AddHours(2)
            );
            Console.WriteLine("❌ Erro: O código não deveria ter chegado aqui.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"✅ Erro esperado! Não foi possível criar a reserva.");
            Console.WriteLine($"   Motivo: {ex.Message}");
        }
        Console.WriteLine();
    }
}