using System.Windows.Input;

namespace G_Ria.Caranga.Nacos;

public partial class Cebolinha
{
    public Cebolinha()
    {
        InitializeComponent();
    }
    
    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        if (e.Key != Key.Tab)
        {
            return;
        }
        
        const int tamanhoDoEmpurrão = 4;
        var tab = new string(' ', tamanhoDoEmpurrão);
        var caretPosition = CaretIndex;
        Text = Text.Insert(caretPosition, tab);
        CaretIndex = caretPosition + tamanhoDoEmpurrão + 1;
        e.Handled = true;
    }
}