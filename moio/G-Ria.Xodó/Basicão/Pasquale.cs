namespace G_ria.Xodó.Basicão;

public interface ISaída
{
    void EscreverLinha(string linha);
}

public sealed record Análise(Programa Programa, IReadOnlyList<Diagnóstico> Diagnósticos);

public sealed record ResultadoDaLetra(
    Vareiável? Resultado, IReadOnlyList<string> Saída, IReadOnlyList<Diagnóstico> Diagnósticos);

public class Pasquale
{
    public static Pasquale Vai { get; } = new();

    public Análise Analise(string papagaiada) => Preparar(papagaiada).Análise;

    public ResultadoDaLetra DaALetra(string papagaiada, ISaída? saída = null)
    {
        var (análise, programa) = Preparar(papagaiada);
        if (programa is null)
            return new(null, [], análise.Diagnósticos);

        var matraca = new Matraca(saída);
        var resultado = Interpretador.Rodar(programa, matraca);
        return new(resultado, matraca.Linhas.AsReadOnly(), análise.Diagnósticos);
    }

    private static (Análise Análise, ProgramaResolvido? Programa) Preparar(string papagaiada)
    {
        var sintaxe = Parser.Ler(Lexador.Ler(new Fonte(papagaiada)));
        if (sintaxe.Diagnósticos.Count != 0)
            return (new(sintaxe.Programa, sintaxe.Diagnósticos), null);

        var (programa, diagnósticos) = new Validador().Resolver(sintaxe.Programa);
        return (new(sintaxe.Programa, diagnósticos), diagnósticos.Count == 0 ? programa : null);
    }

    private sealed class Matraca(ISaída? saída) : ISaída
    {
        public List<string> Linhas { get; } = [];

        public void EscreverLinha(string linha)
        {
            Linhas.Add(linha);
            saída?.EscreverLinha(linha);
        }
    }
}