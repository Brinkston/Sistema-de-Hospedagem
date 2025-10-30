using SistemaHospedagem.Models;

Console.WriteLine("=== Sistema de Hospedagem ===\n");

// Criando hóspedes
var hospedes = new List<Pessoa>
{
    new Pessoa("João", "Silva"),
    new Pessoa("Maria", "Santos")
};

// Criando uma suíte
var suite = new Suite("Premium", 3, 150.00m);

// Criando uma reserva para 5 dias
var reserva1 = new Reserva(5);
reserva1.CadastrarSuite(suite);
reserva1.CadastrarHospedes(hospedes);

Console.WriteLine("=== Reserva 1 (5 dias) ===");
Console.WriteLine($"Quantidade de hóspedes: {reserva1.ObterQuantidadeHospedes()}");
Console.WriteLine($"Valor total da diária: R$ {reserva1.CalcularValorDiaria():F2}");
Console.WriteLine($"Hóspedes:");
foreach (var hospede in reserva1.Hospedes)
{
    Console.WriteLine($"- {hospede.NomeCompleto}");
}

Console.WriteLine("\n=== Reserva 2 (15 dias - com desconto) ===");

// Criando uma reserva para 15 dias (com desconto)
var reserva2 = new Reserva(15);
reserva2.CadastrarSuite(suite);
reserva2.CadastrarHospedes(hospedes);

Console.WriteLine($"Quantidade de hóspedes: {reserva2.ObterQuantidadeHospedes()}");
Console.WriteLine($"Valor total da diária: R$ {reserva2.CalcularValorDiaria():F2}");
Console.WriteLine($"Valor sem desconto seria: R$ {15 * suite.ValorDiaria:F2}");
Console.WriteLine($"Desconto aplicado: 10% (reserva > 10 dias)");

Console.WriteLine("\n=== Teste de Capacidade Excedida ===");
try
{
    var muitosHospedes = new List<Pessoa>
    {
        new Pessoa("Ana", "Costa"),
        new Pessoa("Pedro", "Lima"),
        new Pessoa("Carlos", "Oliveira"),
        new Pessoa("Lucia", "Ferreira") // 4 pessoas para suíte de capacidade 3
    };

    var reserva3 = new Reserva(7);
    reserva3.CadastrarSuite(suite);
    reserva3.CadastrarHospedes(muitosHospedes);
}
catch (Exception ex)
{
    Console.WriteLine($"Erro: {ex.Message}");
}
