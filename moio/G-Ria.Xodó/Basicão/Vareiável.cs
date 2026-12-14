namespace G_ria.Xodó.Basicão;

/// <summary>
/// Passa a fita do que cada <see cref="TipoAssim"/> poderá fazer no rolê. 
/// </summary>
/// <remarks>https://www.codemag.com/article/1607081/How-to-Write-Your-Own-Programming-Language-in-C</remarks>
public class Vareiável
{
    private string? _mimimi;
    private long? _pingado;
    private bool? _sérião;
    
    /// <summary>
    /// O camarada mais flow da turma. Vai segurando tudo que passam prele. Porém, quando fica pistola,
    /// é pior que briga de foice no escuro. Nessa hora, a Mãe-mória, p*ta dos cornos, aparece dando sacolada de lixo
    /// na cabeça.
    /// </summary>
    public string? Mimimi
    {
        get => _mimimi;
        set
        {
            _mimimi = value;
            _pingado = null;
            _sérião = null;
            TipoAssim = TipoAssim.Mimimi;
        }
    }

    public long? Pingado
    {
        get => _pingado;
        set
        {
            _mimimi = null;
            _pingado = value;
            _sérião = null;
            TipoAssim = TipoAssim.Pingado;
        }
    }

    public bool? Sérião
    {
        get => _sérião;
        set
        {
            _mimimi = null;
            _pingado = null;
            _sérião = value;
            TipoAssim = TipoAssim.Sérião;
        }
    }
    
    /// <summary>
    /// Sabe?
    /// </summary>
    public TipoAssim TipoAssim { get; private set; }

    /// <summary>
    /// Cria uma vareiável.
    /// </summary>
    public Vareiável()
    {
        DevolveOsHominho();
    }

    /// <summary>
    /// Se não sabe brincar...
    /// </summary>
    private void DevolveOsHominho()
    {
        Mimimi = null;
        TipoAssim = TipoAssim.Nem;
    }
}