namespace G_ria.Xodó.Basicão;

public interface ISaída
{
    void EscreverLinha(string linha);
}

public interface IEntrada
{
    string? LerLinha(string pergunta);
}

public sealed record Análise(Programa Programa, IReadOnlyList<Diagnóstico> Diagnósticos);

public sealed record ResultadoDaLetra(
    Vareiável? Resultado, IReadOnlyList<string> Saída, IReadOnlyList<Diagnóstico> Diagnósticos);

public sealed record OpçõesDeExecução(int LimiteDeInstruções = 100_000)
{
    public int LimiteDeTexto { get; init; } = 1_000_000;
    /// <summary>Orçamento aproximado em bytes para listas, itens novos e textos guardados nas listas, por execução.</summary>
    public int LimiteDeAlocaçãoDePencas { get; init; } = 64 * 1024 * 1024;
}

public class Pasquale
{
    public static Pasquale Vai { get; } = new();

    public Análise Analise(string papagaiada) => Preparar(papagaiada).Análise;

    public Sessão AbraSessão() => new();

    public ResultadoDaLetra DaALetra(string papagaiada, ISaída? saída = null) =>
        DaALetra(papagaiada, saída, new());

    public ResultadoDaLetra DaALetra(
        string papagaiada, ISaída? saída, OpçõesDeExecução opções, CancellationToken cancelamento = default,
        IEntrada? entrada = null) =>
        Executar(papagaiada, saída, entrada, opções, cancelamento, new(), null, out _);

    public sealed class Sessão
    {
        private Validador? _validador;
        private object?[] _globais = [];

        public ResultadoDaLetra DaALetra(string papagaiada, ISaída? saída = null) =>
            DaALetra(papagaiada, saída, new());

        public ResultadoDaLetra DaALetra(
            string papagaiada, ISaída? saída, OpçõesDeExecução opções, CancellationToken cancelamento = default,
            IEntrada? entrada = null)
        {
            var validador = new Validador(_validador);
            var retorno = Executar(papagaiada, saída, entrada, opções, cancelamento, validador, _globais, out var globais);
            if (globais is not null)
            {
                Array.Resize(ref globais, validador.QuantidadeDeGlobais);
                _validador = validador;
                _globais = globais;
            }
            return retorno;
        }
    }

    private static ResultadoDaLetra Executar(string papagaiada, ISaída? saída, IEntrada? entrada, OpçõesDeExecução opções,
        CancellationToken cancelamento, Validador validador, object?[]? memóriaAnterior, out object?[]? memóriaConfirmada)
    {
        memóriaConfirmada = null;
        ArgumentNullException.ThrowIfNull(opções);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(opções.LimiteDeInstruções);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(opções.LimiteDeTexto);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(opções.LimiteDeAlocaçãoDePencas);
        if (cancelamento.IsCancellationRequested)
        {
            var início = new Posição(0, 1, 1);
            return new(null, [], [Interpretador.Cancelado(new(início, início))]);
        }

        var (análise, programa) = Preparar(papagaiada, validador);
        if (programa is null)
            return new(null, [], análise.Diagnósticos);

        var matraca = new Matraca(saída);
        var globais = new object?[programa.QuantidadeDeVariáveis];
        if (memóriaAnterior is not null)
            Penca.CopiarMemória(memóriaAnterior, globais);
        var tiposGlobais = memóriaAnterior is null ? null : validador.TiposGlobais();
        var (resultado, diagnósticos) = new Interpretador(programa, matraca, entrada, opções, cancelamento, globais, tiposGlobais)
            .Rodar(análise.Programa.Trecho);
        if (diagnósticos.Count == 0)
            memóriaConfirmada = globais;
        return new(resultado, matraca.Linhas.AsReadOnly(), diagnósticos);
    }

    internal static (Análise Análise, ProgramaResolvido? Programa) Preparar(string papagaiada) =>
        Preparar(papagaiada, new());

    private static (Análise Análise, ProgramaResolvido? Programa) Preparar(string papagaiada, Validador validador)
    {
        var sintaxe = Parser.Ler(Lexador.Ler(new Fonte(papagaiada)));
        if (sintaxe.Diagnósticos.Count != 0)
            return (new(sintaxe.Programa, sintaxe.Diagnósticos), null);

        var (programa, diagnósticos) = validador.Resolver(sintaxe.Programa);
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