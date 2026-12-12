using System.Text;

namespace G_ria.Xodó.Basicão;

public readonly record struct Posição(int Deslocamento, int Linha, int Coluna);

public readonly record struct Trecho(Posição Início, Posição Fim)
{
    public int Comprimento => Fim.Deslocamento - Início.Deslocamento;
}

public sealed class Fonte
{
    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
    private readonly List<int> _inícios = [0];

    public Fonte(string texto)
    {
        Texto = texto;
        for (var i = 0; i < texto.Length; i++)
        {
            if (!ÉFimDeLinha(texto[i]))
                continue;
            if (texto[i] == '\r' && i + 1 < texto.Length && texto[i + 1] == '\n')
                i++;
            _inícios.Add(i + 1);
        }
    }

    public string Texto { get; }

    public static Fonte DeUtf8(ReadOnlySpan<byte> bytes) => new(Utf8.GetString(bytes));

    internal static bool ÉFimDeLinha(char caractere) =>
        caractere is '\r' or '\n' or '\u0085' or '\u2028' or '\u2029';

    public Posição PosiçãoEm(int deslocamento)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(deslocamento);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(deslocamento, Texto.Length);
        var linha = _inícios.BinarySearch(deslocamento);
        if (linha < 0)
            linha = ~linha - 1;
        return new(deslocamento, linha + 1, deslocamento - _inícios[linha] + 1);
    }

    public Trecho TrechoEntre(int início, int fim) => new(PosiçãoEm(início), PosiçãoEm(fim));
}

public sealed record Diagnóstico(string Código, string Mensagem, Trecho Trecho);
