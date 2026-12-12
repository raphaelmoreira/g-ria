namespace G_ria.Xodó.Basicão;

public abstract record Nó(Trecho Trecho);

public sealed record Programa(IReadOnlyList<Instrução> Instruções, Trecho Trecho) : Nó(Trecho);

public abstract record Instrução(Trecho Trecho) : Nó(Trecho);

public sealed record Declaração(Token Nome, Expressão Valor, Trecho Trecho) : Instrução(Trecho);

public sealed record Atribuição(Token Nome, Expressão Valor, Trecho Trecho) : Instrução(Trecho);

public sealed record ChamadaComoInstrução(Chamada Chamada, Trecho Trecho) : Instrução(Trecho);

public abstract record Expressão(Trecho Trecho) : Nó(Trecho);

public sealed record LiteralTexto(string Valor, Trecho Trecho) : Expressão(Trecho);

public sealed record LeituraNome(Token Nome) : Expressão(Nome.Trecho);

public sealed record Concatenação(Expressão Esquerda, Expressão Direita, Trecho Trecho) : Expressão(Trecho);

public sealed record Parênteses(Expressão Conteúdo, Trecho Trecho) : Expressão(Trecho);

public sealed record Chamada(Token Nome, IReadOnlyList<Expressão> Argumentos, Trecho Trecho) : Expressão(Trecho);
