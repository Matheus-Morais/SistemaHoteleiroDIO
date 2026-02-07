using HotelDIO;

// Suíte Premium: capacidade 2, R$ 120,00/dia
var suite = new Suite("Premium", capacidade: 2, valorDiaria: 120m);

var hospedes = new List<Pessoa>
{
    new("João", "Silva"),
    new("Maria", "Silva")
};

// Reserva: 12 dias (≥ 10 dias → desconto de 10%)
var reserva = new Reserva(hospedes, suite, new DateTime(2025, 2, 10), new DateTime(2025, 2, 22));

Console.WriteLine("=== Sistema de Reserva - Hotel ===\n");
Console.WriteLine($"Suíte: {reserva.Suite.TipoSuite} | Capacidade: {reserva.Suite.Capacidade} | Diária: R$ {reserva.Suite.ValorDiaria:N2}");
Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
foreach (var h in reserva.Hospedes)
    Console.WriteLine($"  - {h.NomeCompleto}");
Console.WriteLine($"Período: {reserva.CheckIn:dd/MM/yyyy} a {reserva.CheckOut:dd/MM/yyyy} ({reserva.ObterQuantidadeDias()} dias)");
Console.WriteLine($"Valor (CalcularValorDiaria): R$ {reserva.CalcularValorDiaria():N2}");
if (reserva.ObterQuantidadeDias() >= 10)
    Console.WriteLine("(Desconto de 10% aplicado - reserva igual ou superior a 10 dias)");

// Demonstração da regra de capacidade: 3 hóspedes em suíte para 2
Console.WriteLine("\n--- Validação de capacidade ---");
try
{
    var suite2 = new Suite("Standard", capacidade: 2, valorDiaria: 90m);
    var muitosHospedes = new List<Pessoa> { new("A", "1"), new("B", "2"), new("C", "3") };
    _ = new Reserva(muitosHospedes, suite2, DateTime.Today, DateTime.Today.AddDays(5));
}
catch (CapacidadeExcedidaException ex)
{
    Console.WriteLine($"Exception esperada: {ex.Message}");
}

Console.WriteLine("\nPressione qualquer tecla para sair.");
Console.ReadKey();
