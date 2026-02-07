namespace HotelDIO;

/// <summary>
/// Exceção lançada quando a quantidade de hóspedes excede a capacidade da suíte.
/// </summary>
public class CapacidadeExcedidaException : ArgumentException
{
    public int Capacidade { get; }
    public int QuantidadeHospedes { get; }

    public CapacidadeExcedidaException(int capacidade, int quantidadeHospedes, string? nomeSuite = null)
        : base(CriarMensagem(capacidade, quantidadeHospedes, nomeSuite))
    {
        Capacidade = capacidade;
        QuantidadeHospedes = quantidadeHospedes;
    }

    private static string CriarMensagem(int capacidade, int quantidadeHospedes, string? nomeSuite)
    {
        var suite = string.IsNullOrEmpty(nomeSuite) ? "A suíte" : $"A suíte {nomeSuite}";
        return $"{suite} tem capacidade para {capacidade} hóspede(s). Quantidade informada: {quantidadeHospedes}.";
    }
}
