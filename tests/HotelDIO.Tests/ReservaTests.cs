using HotelDIO;

public class ReservaTests
{
    private static Suite SuiteDoisHospedes(decimal valorDiaria = 120m) =>
        new("Premium", capacidade: 2, valorDiaria);

    private static List<Pessoa> DoisHospedes() =>
        new List<Pessoa> { new("João", "Silva"), new("Maria", "Silva") };

    [Fact]
    public void ObterQuantidadeHospedes_RetornaQuantidadeCorreta()
    {
        var suite = SuiteDoisHospedes();
        var hospedes = DoisHospedes();
        var reserva = new Reserva(hospedes, suite, new DateTime(2025, 2, 10), new DateTime(2025, 2, 15));

        Assert.Equal(2, reserva.ObterQuantidadeHospedes());
    }

    [Fact]
    public void ObterQuantidadeDias_RetornaDiasCorretos()
    {
        var reserva = new Reserva(
            DoisHospedes(), SuiteDoisHospedes(),
            new DateTime(2025, 2, 10), new DateTime(2025, 2, 22));

        Assert.Equal(12, reserva.ObterQuantidadeDias());
    }

    [Fact]
    public void CalcularValorDiaria_SemDesconto_RetornaDiasVezesValorDiaria()
    {
        var suite = SuiteDoisHospedes(100m);
        var reserva = new Reserva(DoisHospedes(), suite,
            new DateTime(2025, 2, 1), new DateTime(2025, 2, 6)); // 5 dias

        decimal valor = reserva.CalcularValorDiaria();

        Assert.Equal(500m, valor); // 5 * 100
    }

    [Fact]
    public void CalcularValorDiaria_ComDesconto10Porcento_RetornaValorComDesconto()
    {
        var suite = SuiteDoisHospedes(100m);
        var reserva = new Reserva(DoisHospedes(), suite,
            new DateTime(2025, 2, 1), new DateTime(2025, 2, 12)); // 11 dias >= 10

        decimal valor = reserva.CalcularValorDiaria();

        Assert.Equal(990m, valor); // 11 * 100 * 0,90
    }

    [Fact]
    public void CalcularValorDiaria_Exatamente10Dias_AplicaDesconto()
    {
        var suite = SuiteDoisHospedes(100m);
        var reserva = new Reserva(DoisHospedes(), suite,
            new DateTime(2025, 2, 1), new DateTime(2025, 2, 11)); // 10 dias

        decimal valor = reserva.CalcularValorDiaria();

        Assert.Equal(900m, valor); // 10 * 100 * 0,90
    }

    [Fact]
    public void Construtor_HospedesMaiorQueCapacidade_LancaCapacidadeExcedidaException()
    {
        var suite = SuiteDoisHospedes();
        var tresHospedes = new List<Pessoa>
        {
            new("A", "1"), new("B", "2"), new("C", "3")
        };

        var ex = Assert.Throws<CapacidadeExcedidaException>(() =>
            new Reserva(tresHospedes, suite, DateTime.Today, DateTime.Today.AddDays(5)));

        Assert.Equal(2, ex.Capacidade);
        Assert.Equal(3, ex.QuantidadeHospedes);
    }

    [Fact]
    public void Construtor_CheckOutAntesDeCheckIn_LancaArgumentException()
    {
        var suite = SuiteDoisHospedes();
        var checkIn = new DateTime(2025, 2, 15);
        var checkOut = new DateTime(2025, 2, 10);

        var ex = Assert.Throws<ArgumentException>(() =>
            new Reserva(DoisHospedes(), suite, checkIn, checkOut));

        Assert.Equal("CheckOut", ex.ParamName);
    }

    [Fact]
    public void Suite_CapacidadeNegativa_LancaArgumentOutOfRangeException()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Suite("Test", capacidade: -1, valorDiaria: 100m));

        Assert.Equal("capacidade", ex.ParamName);
    }

    [Fact]
    public void Suite_ValorDiariaNegativo_LancaArgumentOutOfRangeException()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Suite("Test", capacidade: 2, valorDiaria: -50m));

        Assert.Equal("valorDiaria", ex.ParamName);
    }
}
