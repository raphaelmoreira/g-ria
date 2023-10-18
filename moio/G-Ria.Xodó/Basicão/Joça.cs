namespace G_ria.Xodó.Basicão;

/// <summary>
/// Essa <see cref="Joça"/> é responsável por armazenar e validar cada joça que encontrar, a fim de auxiliar o
/// chão de fábrica, quando estiver catando mio.
/// </summary>
public abstract class Joça
{
    public int Linha { get; set; }

    protected Joça(string texto)
    {
        Texto = texto;
    }

    public string Texto { get; }
}