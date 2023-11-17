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
            MessageBox.Show($"'Plim' (sineta da máquina de escrever): {eDaí.Mimimi}");
        }
    }
}