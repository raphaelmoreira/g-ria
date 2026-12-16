using G_ria.Xodó.Basicão;

namespace G_ria.Paranauê;

public enum OpCódigo : byte
{
    Fim = 0,
    Empilhe = 1,
    Carregue = 2,
    Guarde = 3,
    GuardeMimimi = 4,
    GuardePingado = 5,
    GuardeSérião = 6,
    Blá = 7,
    Some = 8,
    Subtraia = 9,
    Multiplique = 10,
    Divida = 11,
    InvertaSinal = 12,
    Nem = 13,
    Igual = 14,
    Diferente = 15,
    Menor = 16,
    MenorOuIgual = 17,
    Maior = 18,
    MaiorOuIgual = 19,
    Pule = 20,
    PuleSeFalso = 21,
    Grudado = 22,
    TantoFaz = 23,
    ConfiraSérião = 24,
    CarregueLocal = 25,
    GuardeLocal = 26,
    GuardeMimimiLocal = 27,
    GuardePingadoLocal = 28,
    GuardeSériãoLocal = 29,
    Chame = 30,
    ChameEDescarte = 31,
    Vaza = 32,
    VazaSemValor = 33,
    ArmeTratador = 34,
    DesarmeTratador = 35,
    Celoko = 36,
    Descarte = 37,
    GuardePenca = 38,
    GuardePencaLocal = 39,
    MontePenca = 40,
    LeiaItem = 41,
    TroqueItem = 42,
    Tentos = 43,
    BotaMais = 44,
    Desembucha = 45,
    ViraPingado = 46,
    GuardeTrocado = 47,
    GuardeTrocadoLocal = 48,
    ArmeTratadorBuracoNegro = 49
}

public readonly record struct Ordem(OpCódigo Código, int Operando = 0);

internal readonly record struct EntradaDeFunção(int Início, int Aridade, int QuantidadeDeLocais);
internal readonly record struct OrigemDaOrdem(Trecho Trecho, int Nome);

public sealed class Bytecode
{
    internal Bytecode(int quantidadeDeCompartimentos, IReadOnlyList<object> constantes, IReadOnlyList<Ordem> código,
        int início, IReadOnlyList<EntradaDeFunção> funções, IReadOnlyList<string> nomes,
        IReadOnlyList<OrigemDaOrdem> origens)
    {
        QuantidadeDeCompartimentos = quantidadeDeCompartimentos;
        Constantes = constantes;
        Código = código;
        Início = início;
        Funções = funções;
        Nomes = nomes;
        Origens = origens;
    }

    public int QuantidadeDeCompartimentos { get; }
    public IReadOnlyList<object> Constantes { get; }
    public IReadOnlyList<Ordem> Código { get; }
    internal int Início { get; }
    internal IReadOnlyList<EntradaDeFunção> Funções { get; }
    internal IReadOnlyList<string> Nomes { get; }
    internal IReadOnlyList<OrigemDaOrdem> Origens { get; }
}
