using System.Globalization;
using System.Numerics;

namespace G_ria.Xodó.Basicão;

internal static class Conta
{
    public static bool ÉNúmero(object valor) => valor is long or decimal;

    public static string Formatar(decimal valor)
    {
        var texto = valor.ToString(CultureInfo.InvariantCulture);
        return texto.Contains('.') ? texto.TrimEnd('0').TrimEnd('.') : texto;
    }

    public static object Calcular(TipoToken operação, object esquerda, object direita, Trecho trecho)
    {
        var decimalNaConta = esquerda is decimal || direita is decimal;
        try
        {
            return decimalNaConta
                ? Calcular(operação, EmDecimal(esquerda), EmDecimal(direita), trecho)
                : Calcular(operação, (long)esquerda, (long)direita, trecho);
        }
        catch (OverflowException)
        {
            throw Estouro(decimalNaConta ? TipoAssim.Trocado : TipoAssim.Pingado, trecho);
        }
    }

    public static object InverterSinal(object valor, Trecho trecho)
    {
        if (valor is decimal trocado)
            return -trocado;
        try
        {
            return checked(-(long)valor);
        }
        catch (OverflowException)
        {
            throw Estouro(TipoAssim.Pingado, trecho);
        }
    }

    private static decimal EmDecimal(object valor) => valor is decimal trocado ? trocado : (long)valor;

    private static Falha Estouro(TipoAssim tipo, Trecho trecho) =>
        new("GR302", $"Vixe, a conta estourou o tamanho de um {tipo}.", trecho);

    private static object Calcular<T>(TipoToken operação, T a, T b, Trecho trecho) where T : INumber<T> =>
        operação switch
        {
            TipoToken.Mais => checked(a + b),
            TipoToken.Menos => checked(a - b),
            TipoToken.Vezes => checked(a * b),
            TipoToken.Dividido => b != T.Zero ? checked(a / b) : throw new BuracoNegro(trecho),
            TipoToken.IgualIgual => a == b,
            TipoToken.Diferente => a != b,
            TipoToken.Menor => a < b,
            TipoToken.MenorOuIgual => a <= b,
            TipoToken.Maior => a > b,
            TipoToken.MaiorOuIgual => a >= b,
            _ => throw new InvalidOperationException()
        };
}
