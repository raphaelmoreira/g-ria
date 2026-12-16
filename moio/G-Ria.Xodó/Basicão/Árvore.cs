namespace G_ria.Xodó.Basicão;

public abstract record Nó(Trecho Trecho);

public sealed record Programa(IReadOnlyList<Instrução> Instruções, Trecho Trecho) : Nó(Trecho);

public abstract record Instrução(Trecho Trecho) : Nó(Trecho);

public sealed record Declaração(Token Nome, Expressão Valor, Trecho Trecho) : Instrução(Trecho)
{
    public TipoAssim Tipo { get; init; } = TipoAssim.Mimimi;
}

public sealed record Atribuição(Token Nome, Expressão Valor, Trecho Trecho) : Instrução(Trecho);

public sealed record AtribuiçãoIndexada(LeituraIndexada Destino, Expressão Valor, Trecho Trecho) : Instrução(Trecho);

public sealed record ChamadaComoInstrução(Chamada Chamada, Trecho Trecho) : Instrução(Trecho);

public sealed record Bloco(IReadOnlyList<Instrução> Instruções, Trecho Trecho) : Nó(Trecho);

public sealed record Sepá(Expressão Condição, Bloco Então, Bloco? Dalinha, Trecho Trecho) : Instrução(Trecho);

public sealed record TocaOBarco(Expressão Condição, Bloco Corpo, Trecho Trecho) : Instrução(Trecho);

public sealed record ContaNoDedo(Atribuição Início, Expressão Condição, Atribuição Passo, Bloco Corpo, Trecho Trecho)
    : Instrução(Trecho);

public sealed record Bréca(Trecho Trecho) : Instrução(Trecho);

public sealed record PulaEssa(Trecho Trecho) : Instrução(Trecho);

public sealed record Puxadinho(Token Nome, IReadOnlyList<Token> Parâmetros, Bloco Corpo, Trecho Trecho) : Instrução(Trecho);

public sealed record Vaza(Expressão? Valor, Trecho Trecho) : Instrução(Trecho);

public sealed record CaiDentro(Bloco Corpo, Token? Erro, Bloco DeuRuim, Trecho Trecho) : Instrução(Trecho)
{
    public bool SóBuracoNegro { get; init; }
}

public sealed record Celoko(Expressão Mensagem, Trecho Trecho) : Instrução(Trecho);

public abstract record Expressão(Trecho Trecho) : Nó(Trecho);

public sealed record LiteralTexto(string Valor, Trecho Trecho) : Expressão(Trecho);

public sealed record LiteralInteiro(long Valor, Trecho Trecho) : Expressão(Trecho);

public sealed record LiteralTrocado(decimal Valor, Trecho Trecho) : Expressão(Trecho);

public sealed record LiteralBooleano(bool Valor, Trecho Trecho) : Expressão(Trecho);

public sealed record LiteralPenca(IReadOnlyList<Expressão> Itens, Trecho Trecho) : Expressão(Trecho);

public sealed record LeituraIndexada(Expressão Lista, Expressão Índice, Trecho Trecho) : Expressão(Trecho);

public sealed record LeituraNome(Token Nome) : Expressão(Nome.Trecho);

public sealed record Concatenação(Expressão Esquerda, Expressão Direita, Trecho Trecho) : Expressão(Trecho);

public sealed record OperaçãoBinária(Expressão Esquerda, Token Operador, Expressão Direita, Trecho Trecho)
    : Expressão(Trecho);

public sealed record OperaçãoUnária(Token Operador, Expressão Operando, Trecho Trecho) : Expressão(Trecho);

public sealed record Parênteses(Expressão Conteúdo, Trecho Trecho) : Expressão(Trecho);

public sealed record Chamada(Token Nome, IReadOnlyList<Expressão> Argumentos, Trecho Trecho) : Expressão(Trecho);
