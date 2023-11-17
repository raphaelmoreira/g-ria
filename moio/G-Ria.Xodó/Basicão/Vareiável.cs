namespace G_ria.Xodó.Basicão;

/// <summary>
/// Passa a fita do que cada <see cref="TipoAssim"/> poderá fazer no rolê. 
/// </summary>
/// <remarks>https://www.codemag.com/article/1607081/How-to-Write-Your-Own-Programming-Language-in-C</remarks>
public class Vareiável
{
    private string? _mimimi;
    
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
            TipoAssim = TipoAssim.Mimimi;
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