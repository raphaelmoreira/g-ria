namespace G_ria.Xodó.Basicão;

/// <summary>
/// Toda <see cref="Joça"/> precisa ser um <see cref="Fulano"/> pra ser, sacou?
/// </summary>
public class Fulano
{
    public Fulano(string nome, string valor, string tipo)
    {
        Nome = nome;
        Valor = valor;
        Tipo = tipo;
    }

    public string Nome { get; }

    public string Valor { get; }

    public string Tipo { get; }
}