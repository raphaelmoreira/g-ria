using G_ria.Paranauê;
using G_ria.Xodó.Basicão;

namespace G_Ria.Caranga.Web.Playground;

public enum Caminho { Interpretador, Bytecode }

public sealed record Volta(IReadOnlyList<string> Saída, IReadOnlyList<Diagnóstico> Diagnósticos, int? Instruções = null);

/// <summary>Uma execução nova por partida; limites menores para o navegador.</summary>
public static class Motor
{
    public const int LimiteDeFonte = 16_000;
    public const int LimiteDeSaída = 20_000;
    private static readonly OpçõesDeExecução Opções = new(10_000)
    {
        LimiteDeTexto = 4_096,
        LimiteDeAlocaçãoDePencas = 1024 * 1024
    };

    public static Volta Rode(string fonte, Caminho caminho, IEntrada? entrada = null)
    {
        var matraca = new Matraca(entrada);
        int? instruções = null;
        if (fonte.Length > LimiteDeFonte)
            return new([], [Recado("GRW001", $"Esse rabisco tá grande demais, sô. O terreiro aceita até {LimiteDeFonte:N0} caracteres.")]);
        try
        {
            ResultadoDaLetra resultado;
            if (caminho == Caminho.Bytecode)
            {
                var compilação = Compilador.Compile(fonte);
                if (compilação.Artefato is not { } bytecode)
                    return new([], compilação.Diagnósticos);
                instruções = bytecode.Código.Count;
                resultado = Máquina.Rode(bytecode, matraca, Opções, entrada: matraca);
            }
            else
                resultado = Pasquale.Vai.DaALetra(fonte, matraca, Opções, entrada: matraca);
            return new(resultado.Saída, resultado.Diagnósticos, instruções);
        }
        catch (MatracaCheia)
        {
            return new(matraca.Linhas, [Recado("GRW002", "A Matraca encheu! Reduza a saída e dê partida de novo.")], instruções);
        }
    }

    private static Diagnóstico Recado(string código, string mensagem) =>
        new(código, mensagem, new(new(0, 1, 1), new(0, 1, 1)));

    private sealed class MatracaCheia : Exception;
    private sealed class Matraca(IEntrada? entrada) : ISaída, IEntrada
    {
        private int _tamanho;
        private int _linhasJáMostradas;
        public List<string> Linhas { get; } = [];
        public void EscreverLinha(string linha)
        {
            if (linha.Length + 1 > LimiteDeSaída - _tamanho)
                throw new MatracaCheia();
            _tamanho += linha.Length + 1;
            Linhas.Add(linha);
        }

        public string? LerLinha(string pergunta)
        {
            if (entrada is null)
                return null;
            if (_linhasJáMostradas < Linhas.Count)
            {
                pergunta = string.Join("\n", Linhas.Skip(_linhasJáMostradas)) + "\n\n" + pergunta;
                _linhasJáMostradas = Linhas.Count;
            }
            return entrada.LerLinha(pergunta);
        }
    }
}
