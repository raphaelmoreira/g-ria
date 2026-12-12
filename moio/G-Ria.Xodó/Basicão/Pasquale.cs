namespace G_ria.Xodó.Basicão;

public interface ISaída
{
    void EscreverLinha(string linha);
}

public sealed record Análise(Programa Programa, IReadOnlyList<Diagnóstico> Diagnósticos);

public sealed record ResultadoDaLetra(
    Vareiável? Resultado, IReadOnlyList<string> Saída, IReadOnlyList<Diagnóstico> Diagnósticos);

public sealed record OpçõesDeExecução(int LimiteDeInstruções = 100_000)
{
    public int LimiteDeTexto { get; init; } = 1_000_000;
}

public class Pasquale
{
    public static Pasquale Vai { get; } = new();

    public Análise Analise(string papagaiada) => Preparar(papagaiada).Análise;

    public ResultadoDaLetra DaALetra(string papagaiada, ISaída? saída = null) =>
        DaALetra(papagaiada, saída, new());

    public ResultadoDaLetra DaALetra(
        string papagaiada, ISaída? saída, OpçõesDeExecução opções, CancellationToken cancelamento = default)
    {
        ArgumentNullException.ThrowIfNull(opções);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(opções.LimiteDeInstruções);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(opções.LimiteDeTexto);
        if (cancelamento.IsCancellationRequested)
        {
            var início = new Posição(0, 1, 1);
            return new(null, [], [Interpretador.Cancelado(new(início, início))]);
        }

        var (análise, programa) = Preparar(papagaiada);
        if (programa is null)
            return new(null, [], análise.Diagnósticos);

        var matraca = new Matraca(saída);
        var (resultado, diagnósticos) = new Interpretador(programa, matraca, opções, cancelamento)
            .Rodar(análise.Programa.Trecho);
        return new(resultado, matraca.Linhas.AsReadOnly(), diagnósticos);
    }

    internal static (Análise Análise, ProgramaResolvido? Programa) Preparar(string papagaiada)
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