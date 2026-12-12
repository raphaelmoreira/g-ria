using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using G_ria.Xodó.Basicão;
using Microsoft.Win32;

namespace G_Ria.Caranga
{
    public partial class MainWindow
    {
        private const string Filtro = "Rabiscos do g-RIA (*.gria)|*.gria";
        private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

        private string? _arquivo;
        private string _textoGuardado = "";
        private CancellationTokenSource? _partida;

        public MainWindow()
        {
            InitializeComponent();
            AtualizarTítulo();
            Rabisco.Focus();
        }

        private bool TemRabiscoSolto => Rabisco.Text != _textoGuardado;

        private void AtualizarTítulo()
        {
            var nome = _arquivo is null ? "Rabisco sem nome" : Path.GetFileName(_arquivo);
            Title = $"Caranga Studio — {nome}{(TemRabiscoSolto ? " *" : "")}";
        }

        private void Arquivo_CanExecute(object sender, CanExecuteRoutedEventArgs e) =>
            e.CanExecute = _partida is null;

        private void Novo_OnExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (PodeLargarRabisco())
                TrocarRabisco(null, "");
        }

        private void Abrir_OnExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            var janela = new OpenFileDialog { Title = "Qual rabisco nóis abre?", Filter = Filtro };
            if (janela.ShowDialog(this) != true || !ÉRabisco(janela.FileName) || !PodeLargarRabisco())
                return;

            try
            {
                var bytes = File.ReadAllBytes(janela.FileName).AsSpan();
                if (bytes.StartsWith(new byte[] { 0xEF, 0xBB, 0xBF }))
                    bytes = bytes[3..];
                TrocarRabisco(janela.FileName, Utf8.GetString(bytes));
            }
            catch (Exception erro) when (erro is IOException or UnauthorizedAccessException or DecoderFallbackException)
            {
                MostrarEnrosco("Eita, num deu pra ler esse trem. Confere o arquivo e se ele tá em UTF-8.");
            }
        }

        private void Salvar_OnExecuted(object sender, ExecutedRoutedEventArgs e) => GuardarRabisco();

        private bool ÉRabisco(string caminho)
        {
            if (string.Equals(Path.GetExtension(caminho), ".gria", StringComparison.OrdinalIgnoreCase))
                return true;

            MostrarEnrosco("Ô, esse trem precisa ter .gria no fim do nome.");
            return false;
        }

        private void MostrarEnrosco(string recado) =>
            MessageBox.Show(this, recado, "A Caranga engasgou", MessageBoxButton.OK, MessageBoxImage.Warning);

        private bool GuardarRabisco()
        {
            var caminho = _arquivo;
            if (caminho is null)
            {
                var janela = new SaveFileDialog
                {
                    Title = "Onde nóis guarda esse rabisco?",
                    Filter = Filtro,
                    DefaultExt = ".gria"
                };
                if (janela.ShowDialog(this) != true || !ÉRabisco(janela.FileName))
                    return false;
                caminho = janela.FileName;
            }

            try
            {
                var texto = Rabisco.Text;
                EscreverRabisco(caminho, texto);
                _arquivo = caminho;
                _textoGuardado = texto;
                AtualizarTítulo();
                Recado.Text = "Rabisco guardadinho, sô.";
                return true;
            }
            catch (Exception erro) when (erro is IOException or UnauthorizedAccessException or EncoderFallbackException)
            {
                MostrarEnrosco("Vixe, num deu pra guardar o rabisco. Confere o caminho e a permissão.");
                return false;
            }
        }

        private static void EscreverRabisco(string caminho, string texto)
        {
            var conteúdo = Utf8.GetBytes(texto);
            var provisório = Path.Combine(Path.GetDirectoryName(caminho)!, $".{Guid.NewGuid():N}.tmp");
            var criado = false;
            var substituindo = false;
            try
            {
                using (var arquivo = new FileStream(provisório, FileMode.CreateNew, FileAccess.Write))
                {
                    criado = true;
                    arquivo.Write(conteúdo);
                }
                substituindo = File.Exists(caminho);
                if (substituindo)
                    File.Replace(provisório, caminho, null);
                else
                    File.Move(provisório, caminho);
                criado = false;
            }
            finally
            {
                if (criado && (!substituindo || File.Exists(caminho)))
                {
                    try
                    {
                        File.Delete(provisório);
                    }
                    catch (Exception erro) when (erro is IOException or UnauthorizedAccessException)
                    {
                        Trace.TraceError(erro.ToString());
                    }
                }
            }
        }

        private bool PodeLargarRabisco()
        {
            if (!TemRabiscoSolto)
                return true;

            var resposta = MessageBox.Show(this, "Tem rabisco solto, sô. Bora guardar antes de largar?",
                "Ô, espera aí!", MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
            return resposta == MessageBoxResult.No || (resposta == MessageBoxResult.Yes && GuardarRabisco());
        }

        private void TrocarRabisco(string? arquivo, string texto)
        {
            _arquivo = arquivo;
            Rabisco.IsUndoEnabled = false;
            Rabisco.Text = texto;
            Rabisco.IsUndoEnabled = true;
            Rabisco.Select(0, 0);
            Rabisco.Focus();
            _textoGuardado = Rabisco.Text;
            AtualizarTítulo();
            LimparMatraca();
            Recado.Text = arquivo is null ? "Bora rabiscar, sô." : "Trem aberto, sô.";
        }

        private void Rabisco_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            AtualizarTítulo();
            if (Tropecos.ItemsSource is not null)
            {
                Tropecos.ItemsSource = null;
                Recado.Text = "Rabisco mudou. Dá partida de novo pra conferir.";
            }
        }

        private void AoFechar(object? sender, CancelEventArgs e)
        {
            e.Cancel = !PodeLargarRabisco();
            if (!e.Cancel)
                _partida?.Cancel();
        }

        private async void DarPartida_OnClick(object sender, RoutedEventArgs e)
        {
            if (_partida is not null)
                return;

            var texto = Rabisco.Text;
            using var partida = new CancellationTokenSource();
            _partida = partida;
            var token = partida.Token;
            LimparMatraca();
            PrepararPainel(rodando: true);
            Recado.Text = "Caranga rodando...";

            try
            {
                var resultado = await Task.Run(() => Pasquale.Vai.DaALetra(texto, new FreioNaSaída(token)), token);
                token.ThrowIfCancellationRequested();

                Saida.Text = string.Join(Environment.NewLine, resultado.Saída);
                if (resultado.Diagnósticos.Count > 0)
                    Tropecos.ItemsSource = resultado.Diagnósticos.Select(d => new Tropeco(d)).ToList();
                Recado.Text = resultado.Diagnósticos.Count > 0
                    ? "Eita, o trem tropeçou. Clica no recado da Matraca."
                    : "A Caranga chegou, sô.";
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                Recado.Text = "Caranga parada, sô.";
            }
            catch (Exception erro)
            {
                Trace.TraceError(erro.ToString());
                Saida.Text = "Vixe, deu um enrosco na hora de rodar o rabisco.";
                Recado.Text = "A Caranga engasgou.";
            }
            finally
            {
                _partida = null;
                PrepararPainel(rodando: false);
            }
        }

        private void PuxarFreio_OnClick(object sender, RoutedEventArgs e)
        {
            _partida?.Cancel();
            PuxarFreio.IsEnabled = false;
            Recado.Text = "Pedindo pro trem encostar...";
        }

        private void PrepararPainel(bool rodando)
        {
            Rabisco.IsReadOnly = rodando;
            DarPartida.IsEnabled = !rodando;
            PuxarFreio.IsEnabled = rodando;
            CommandManager.InvalidateRequerySuggested();
        }

        private void LimparMatraca()
        {
            Saida.Text = "";
            Tropecos.ItemsSource = null;
            PapelDaMatraca.ScrollToTop();
        }

        private void Tropeco_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { DataContext: Tropeco { Diagnóstico: var diagnóstico } })
                return;

            var trecho = diagnóstico.Trecho;
            var início = trecho.Início.Deslocamento;
            var linha = Rabisco.GetLineIndexFromCharacterIndex(início);
            Rabisco.Focus();
            Rabisco.Select(início, trecho.Comprimento);
            if (linha >= 0)
                Rabisco.ScrollToLine(linha);
            else
                Rabisco.ScrollToEnd();
        }

        private sealed record Tropeco(Diagnóstico Diagnóstico)
        {
            public string Recado => $"{Diagnóstico.Código} • linha {Diagnóstico.Trecho.Início.Linha}, " +
                                    $"coluna {Diagnóstico.Trecho.Início.Coluna}: {Diagnóstico.Mensagem}";
        }

        private sealed class FreioNaSaída(CancellationToken token) : ISaída
        {
            public void EscreverLinha(string linha) => token.ThrowIfCancellationRequested();
        }
    }
}