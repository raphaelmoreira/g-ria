namespace G_ria.Xodó.Basicão;

internal readonly record struct Pedaço(string? Literal, int PosiçãoNaMemória);

internal sealed record InstruçãoResolvida(int? Destino, IReadOnlyList<Pedaço> Pedaços);

internal sealed record ProgramaResolvido(int QuantidadeDeVariáveis, IReadOnlyList<InstruçãoResolvida> Instruções);

internal sealed class Validador
{
    private readonly Dictionary<string, int> _nomes = new(StringComparer.Ordinal);
    private readonly List<Diagnóstico> _diagnósticos = [];

    public (ProgramaResolvido Programa, IReadOnlyList<Diagnóstico> Diagnósticos) Resolver(Programa programa)
    {
        var instruções = new List<InstruçãoResolvida>();
        foreach (var instrução in programa.Instruções)
        {
            switch (instrução)
            {
                case Declaração declaração:
                    instruções.Add(ResolverAtribuição(declaração.Nome, declaração.Valor));
                    break;
                case Atribuição atribuição:
                    instruções.Add(ResolverAtribuição(atribuição.Nome, atribuição.Valor));
                    break;
                case ChamadaComoInstrução { Chamada: var chamada }:
                    if (Conhece(chamada) && ConfereArgumentos(chamada))
                        instruções.Add(new(null, ResolverExpressão(chamada.Argumentos[0])));
                    break;
            }
        }
        return (new(_nomes.Count, instruções), _diagnósticos.AsReadOnly());
    }

    private InstruçãoResolvida ResolverAtribuição(Token nome, Expressão valor)
    {
        var pedaços = ResolverExpressão(valor);
        if (!_nomes.TryGetValue(nome.Valor!, out var destino))
        {
            destino = _nomes.Count;
            _nomes.Add(nome.Valor!, destino);
        }
        return new(destino, pedaços);
    }

    private List<Pedaço> ResolverExpressão(Expressão expressão)
    {
        var pedaços = new List<Pedaço>();
        var pendências = new Stack<Expressão>();
        pendências.Push(expressão);
        while (pendências.TryPop(out var nó))
        {
            switch (nó)
            {
                case LiteralTexto literal:
                    pedaços.Add(new(literal.Valor, -1));
                    break;
                case LeituraNome leitura:
                    if (_nomes.TryGetValue(leitura.Nome.Valor!, out var posição))
                        pedaços.Add(new(null, posição));
                    else
                        _diagnósticos.Add(new("GR201", $"Uai, a variável ‘{leitura.Nome.Grafia}’ ainda não foi definida.",
                            leitura.Trecho));
                    break;
                case Concatenação concatenação:
                    pendências.Push(concatenação.Direita);
                    pendências.Push(concatenação.Esquerda);
                    break;
                case Parênteses parênteses:
                    pendências.Push(parênteses.Conteúdo);
                    break;
                case Chamada chamada:
                    if (Conhece(chamada) && ConfereArgumentos(chamada))
                        _diagnósticos.Add(new("GR204", $"Ô, ‘{chamada.Nome.Grafia}’ só escreve; não devolve texto.",
                            chamada.Trecho));
                    break;
            }
        }
        return pedaços;
    }

    private bool Conhece(Chamada chamada)
    {
        if (chamada.Nome.Valor is "Blá" or "escreva")
            return true;
        _diagnósticos.Add(new("GR202", $"Eita, não conheço a função ‘{chamada.Nome.Grafia}’.", chamada.Nome.Trecho));
        return false;
    }

    private bool ConfereArgumentos(Chamada chamada)
    {
        if (chamada.Argumentos.Count == 1)
            return true;
        _diagnósticos.Add(new("GR203", $"Calma aí, ‘{chamada.Nome.Grafia}’ pede um argumento de texto.", chamada.Trecho));
        return false;
    }
}

internal static class Interpretador
{
    public static Vareiável? Rodar(ProgramaResolvido programa, ISaída saída)
    {
        var memória = new string[programa.QuantidadeDeVariáveis];
        Vareiável? resultado = null;
        foreach (var instrução in programa.Instruções)
        {
            var texto = string.Concat(instrução.Pedaços.Select(p => p.Literal ?? memória[p.PosiçãoNaMemória]));
            if (instrução.Destino is { } destino)
            {
                memória[destino] = texto;
                resultado = new Vareiável { Mimimi = texto };
            }
            else
            {
                saída.EscreverLinha(texto);
                resultado = null;
            }
        }
        return resultado;
    }
}
