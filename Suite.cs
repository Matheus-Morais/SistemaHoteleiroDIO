namespace HotelDIO;

/// <summary>
/// Representa uma suíte do hotel (tipo, capacidade e valor da diária).
/// </summary>
public class Suite
{
    public string TipoSuite { get; set; } = string.Empty;
    public int Capacidade { get; set; }
    public decimal ValorDiaria { get; set; }

    public Suite() { }

    public Suite(string tipoSuite, int capacidade, decimal valorDiaria)
    {
        if (capacidade < 0)
            throw new ArgumentOutOfRangeException(nameof(capacidade), "Capacidade não pode ser negativa.");
        if (valorDiaria < 0)
            throw new ArgumentOutOfRangeException(nameof(valorDiaria), "Valor da diária não pode ser negativo.");
        TipoSuite = tipoSuite;
        Capacidade = capacidade;
        ValorDiaria = valorDiaria;
    }
}
