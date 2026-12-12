namespace G_ria.Paranauê;

public enum OpCódigo : byte
{
    Fim = 0,
    Empilhe = 1,
    Carregue = 2,
    Guarde = 3,
    GuardeMimimi = 4,
    GuardePingado = 5,
    GuardeBão = 6,
    Blá = 7,
    Some = 8,
    Subtraia = 9,
    Multiplique = 10,
    Divida = 11,
    InvertaSinal = 12,
    Negue = 13,
    Igual = 14,
    Diferente = 15,
    Menor = 16,
    MenorOuIgual = 17,
    Maior = 18,
    MaiorOuIgual = 19,
    Pule = 20,
    PuleSeFalso = 21,
    CurtoSeFalso = 22,
    CurtoSeVerdadeiro = 23,
    ConfiraBão = 24
}

public readonly record struct Ordem(OpCódigo Código, int Operando = 0);

public sealed class Bytecode
{
    internal Bytecode(int quantidadeDeCompartimentos, IReadOnlyList<object> constantes, IReadOnlyList<Ordem> código)
    {
        QuantidadeDeCompartimentos = quantidadeDeCompartimentos;
        Constantes = constantes;
        Código = código;
    }

    public int QuantidadeDeCompartimentos { get; }
    public IReadOnlyList<object> Constantes { get; }
    public IReadOnlyList<Ordem> Código { get; }
}
