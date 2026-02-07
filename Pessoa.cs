namespace HotelDIO;

/// <summary>
/// Representa o hóspede do hotel.
/// </summary>
public class Pessoa
{
    public string Nome { get; set; } = string.Empty;
    public string Sobrenome { get; set; } = string.Empty;

    public Pessoa() { }

    public Pessoa(string nome, string sobrenome)
    {
        Nome = nome;
        Sobrenome = sobrenome;
    }

    public string NomeCompleto => $"{Nome} {Sobrenome}".Trim();
}
