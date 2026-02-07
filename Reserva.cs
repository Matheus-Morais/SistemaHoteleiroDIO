namespace HotelDIO;

/// <summary>
/// Representa uma reserva: relaciona hóspedes e suíte, calcula valor da diária.
/// Não permite mais hóspedes que a capacidade da suíte. Desconto de 10% para período ≥ 10 dias.
/// </summary>
public class Reserva
{
    private const int DiasMinimosParaDesconto = 10;
    private const decimal PercentualDesconto = 0.10m;

    private List<Pessoa> _hospedes = new();
    private Suite _suite = new();

    public List<Pessoa> Hospedes
    {
        get => _hospedes;
        set
        {
            _hospedes = value ?? new List<Pessoa>();
            ValidarCapacidade();
        }
    }

    public Suite Suite
    {
        get => _suite;
        set
        {
            _suite = value ?? new Suite();
            ValidarCapacidade();
        }
    }

    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }

    public Reserva() { }

    public Reserva(List<Pessoa> hospedes, Suite suite, DateTime checkIn, DateTime checkOut)
    {
        _hospedes = hospedes ?? new List<Pessoa>();
        _suite = suite ?? new Suite();
        CheckIn = checkIn;
        CheckOut = checkOut;
        ValidarPeriodo();
        ValidarCapacidade();
    }

    private void ValidarPeriodo()
    {
        if (CheckOut <= CheckIn)
            throw new ArgumentException("Check-out deve ser posterior ao check-in.", nameof(CheckOut));
    }

    private void ValidarCapacidade()
    {
        if (_suite.Capacidade > 0 && _hospedes.Count > _suite.Capacidade)
            throw new CapacidadeExcedidaException(_suite.Capacidade, _hospedes.Count, _suite.TipoSuite);
    }

    /// <summary>
    /// Retorna a quantidade total de hóspedes da reserva.
    /// </summary>
    public int ObterQuantidadeHospedes() => _hospedes.Count;

    /// <summary>
    /// Retorna a quantidade de dias da reserva.
    /// </summary>
    public int ObterQuantidadeDias() => (CheckOut - CheckIn).Days;

    /// <summary>
    /// Calcula o valor da diária: (dias × valor diária), com 10% de desconto se período ≥ 10 dias.
    /// </summary>
    public decimal CalcularValorDiaria()
    {
        int dias = (CheckOut - CheckIn).Days;
        decimal multiplicador = dias >= DiasMinimosParaDesconto ? (1m - PercentualDesconto) : 1m;
        return dias * _suite.ValorDiaria * multiplicador;
    }
}
