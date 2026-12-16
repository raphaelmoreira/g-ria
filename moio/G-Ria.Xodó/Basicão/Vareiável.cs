namespace G_ria.Xodó.Basicão;

/// <summary>
/// Passa a fita do que cada <see cref="TipoAssim"/> poderá fazer no rolê. 
/// </summary>
/// <remarks>https://www.codemag.com/article/1607081/How-to-Write-Your-Own-Programming-Language-in-C</remarks>
public class Vareiável
{
    private string? _mimimi;
    private long? _pingado;
    private decimal? _trocado;
    private bool? _sérião;
    private IReadOnlyList<object>? _penca;
    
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
            _trocado = null;
            _sérião = null;
            _penca = null;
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
            _trocado = null;
            _sérião = null;
            _penca = null;
            TipoAssim = TipoAssim.Pingado;
        }
    }

    public decimal? Trocado
    {
        get => _trocado;
        set
        {
            _mimimi = null;
            _pingado = null;
            _trocado = value;
            _sérião = null;
            _penca = null;
            TipoAssim = TipoAssim.Trocado;
        }
    }

    public bool? Sérião
    {
        get => _sérião;
        set
        {
            _mimimi = null;
            _pingado = null;
            _trocado = null;
            _sérião = value;
            _penca = null;
            TipoAssim = TipoAssim.Sérião;
        }
    }

    public IReadOnlyList<object>? Penca
    {
        get => _penca;
        set
        {
            _mimimi = null;
            _pingado = null;
            _trocado = null;
            _sérião = null;
            _penca = value;
            TipoAssim = TipoAssim.Penca;
        }
    }
    
    /// <summary>
    /// Sabe?
    /// </summary>
    public TipoAssim TipoAssim { get; private set; } = TipoAssim.Nem;
}