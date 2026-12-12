using System.Windows.Input;

namespace G_Ria.Caranga.Nacos;

/// <summary>
/// O bom radiador nunca explode numa bola de fogo graças a ele.
/// </summary>
public partial class Cebolinha
{
    /// <summary>
    /// Constrói uma nova cebolinha.
    /// </summary>
    public Cebolinha()
    {
        InitializeComponent();
    }
    
    protected override void OnPreviewKeyDown(KeyEventArgs queCeFez)
    {
        if (queCeFez.Key != Key.Tab || Keyboard.Modifiers != ModifierKeys.None || IsReadOnly)
        {
            base.OnPreviewKeyDown(queCeFez);
            return;
        }
        
        const int tamanhoDoEmpurrão = 4;
        var empurrão = new string(' ', tamanhoDoEmpurrão);
        var trilhoDatilografo = SelectionStart;

        SelectedText = empurrão;
        Select(trilhoDatilografo + tamanhoDoEmpurrão, 0);
        
        queCeFez.Handled = true;
    }
}