using System;
using System.Linq;
using System.Windows;
using G_ria.Xodó.Basicão;

namespace G_Ria.Caranga
{
    public partial class MainWindow
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void DarPartida_OnClick(object sender, RoutedEventArgs e)
        {
            var eDaí = Pasquale.Vai.DaALetra(Rabisco.Text);
            var recado = eDaí.Diagnósticos.Count != 0
                ? string.Join(Environment.NewLine, eDaí.Diagnósticos.Select(d =>
                    $"{d.Código} ({d.Trecho.Início.Linha}:{d.Trecho.Início.Coluna}): {d.Mensagem}"))
                : eDaí.Saída.Count != 0 ? string.Join(Environment.NewLine, eDaí.Saída) : eDaí.Resultado?.Mimimi;
            MessageBox.Show($"'Plim' (sineta da máquina de escrever): {recado}");
        }
    }
}