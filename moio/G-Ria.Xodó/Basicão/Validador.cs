namespace G_ria.Xodó.Basicão;

internal sealed record ProgramaResolvido(int QuantidadeDeVariáveis, IReadOnlyList<InstruçãoResolvida> Instruções);
internal abstract record InstruçãoResolvida(Trecho Trecho);
internal sealed record Guarda(int Destino, TipoAssim Tipo, ExpressãoResolvida Valor, Trecho Trecho)
    : InstruçãoResolvida(Trecho);
internal sealed record Escreve(ExpressãoResolvida Valor, Trecho Trecho) : InstruçãoResolvida(Trecho);
internal sealed record Decide(ExpressãoResolvida Condição, IReadOnlyList<InstruçãoResolvida> Então,
    IReadOnlyList<InstruçãoResolvida> Senão, Trecho Trecho) : InstruçãoResolvida(Trecho);
internal sealed record Repete(Guarda? Início, ExpressãoResolvida Condição, Guarda? Passo,
    IReadOnlyList<InstruçãoResolvida> Corpo, Trecho Trecho) : InstruçãoResolvida(Trecho);
internal sealed record Interrompe(Trecho Trecho) : InstruçãoResolvida(Trecho);

internal sealed record ExpressãoResolvida(IReadOnlyList<Operação> Operações, Trecho Trecho);
internal abstract record Operação(Trecho Trecho);
internal sealed record Constante(object Valor, Trecho Trecho) : Operação(Trecho);
internal sealed record Carrega(int Posição, Trecho Trecho) : Operação(Trecho);
internal sealed record Calcula(TipoToken Tipo, Trecho Trecho) : Operação(Trecho);
internal sealed record CalculaUnária(TipoToken Tipo, Trecho Trecho) : Operação(Trecho);
internal sealed record SaltaSe(bool Valor, int Destino, Trecho Trecho) : Operação(Trecho);
internal sealed record ConfereBão(Trecho Trecho) : Operação(Trecho);

internal sealed class Validador
{
    private readonly record struct Variável(int Posição, TipoAssim Tipo);

    private readonly List<Dictionary<string, Variável>> _escopos = [new(StringComparer.Ordinal)];
    private readonly List<Diagnóstico> _diagnósticos = [];
    private int _quantidadeDeVariáveis;
    private int _laços;

    public (ProgramaResolvido Programa, IReadOnlyList<Diagnóstico> Diagnósticos) Resolver(Programa programa)
    {
        var instruções = ResolverInstruções(programa.Instruções);
        return (new(_quantidadeDeVariáveis, instruções), _diagnósticos.AsReadOnly());
    }

    private List<InstruçãoResolvida> ResolverInstruções(IReadOnlyList<Instrução> instruções)
    {
        var resolvidas = new List<InstruçãoResolvida>();
        foreach (var instrução in instruções)
        {
            switch (instrução)
            {
                case Declaração declaração:
                    resolvidas.Add(ResolverAtribuição(declaração.Nome, declaração.Valor, declaração.Tipo, declaração.Trecho));
                    break;
                case Atribuição atribuição:
                    resolvidas.Add(ResolverAtribuição(atribuição));
                    break;
                case ChamadaComoInstrução { Chamada: var chamada }:
                    if (Conhece(chamada) && ConfereArgumentos(chamada))
                        resolvidas.Add(new Escreve(ResolverExpressão(chamada.Argumentos[0]), chamada.Trecho));
                    break;
                case Se se:
                    resolvidas.Add(new Decide(ResolverExpressão(se.Condição), ResolverBloco(se.Então),
                        se.Senão is null ? [] : ResolverBloco(se.Senão), se.Trecho));
                    break;
                case Enquanto enquanto:
                    var condição = ResolverExpressão(enquanto.Condição);
                    resolvidas.Add(new Repete(null, condição, null, ResolverCorpoDeLaço(enquanto.Corpo), enquanto.Trecho));
                    break;
                case Percorre percorre:
                    resolvidas.Add(ResolverPercorre(percorre));
                    break;
                case Pare pare:
                    if (_laços == 0)
                        _diagnósticos.Add(new("GR206", "Opa, ‘pare’ só vale dentro de um laço.", pare.Trecho));
                    else
                        resolvidas.Add(new Interrompe(pare.Trecho));
                    break;
            }
        }
        return resolvidas;
    }

    private List<InstruçãoResolvida> ResolverBloco(Bloco bloco)
    {
        _escopos.Add(new(StringComparer.Ordinal));
        var corpo = ResolverInstruções(bloco.Instruções);
        _escopos.RemoveAt(_escopos.Count - 1);
        return corpo;
    }

    private List<InstruçãoResolvida> ResolverCorpoDeLaço(Bloco bloco)
    {
        _laços++;
        var corpo = ResolverBloco(bloco);
        _laços--;
        return corpo;
    }

    private Repete ResolverPercorre(Percorre percorre)
    {
        _escopos.Add(new(StringComparer.Ordinal));
        var início = ResolverAtribuição(percorre.Início);
        var condição = ResolverExpressão(percorre.Condição);
        var corpo = ResolverCorpoDeLaço(percorre.Corpo);
        var passo = ResolverAtribuição(percorre.Passo);
        _escopos.RemoveAt(_escopos.Count - 1);
        return new(início, condição, passo, corpo, percorre.Trecho);
    }

    private Variável? Procurar(string nome)
    {
        for (var i = _escopos.Count - 1; i >= 0; i--)
            if (_escopos[i].TryGetValue(nome, out var variável))
                return variável;
        return null;
    }

    private Guarda ResolverAtribuição(Atribuição atribuição) =>
        ResolverAtribuição(atribuição.Nome, atribuição.Valor, TipoAssim.Nem, atribuição.Trecho);

    private Guarda ResolverAtribuição(Token nome, Expressão expressão, TipoAssim tipo, Trecho trecho)
    {
        var valor = ResolverExpressão(expressão);
        var escopo = _escopos[^1];
        Variável destino;
        if (tipo == TipoAssim.Nem && Procurar(nome.Valor!) is { } existente)
        {
            destino = existente;
        }
        else if (escopo.TryGetValue(nome.Valor!, out var local) && local.Tipo != TipoAssim.Nem)
        {
            if (local.Tipo != tipo)
                _diagnósticos.Add(new("GR205", $"Uai, ‘{nome.Grafia}’ já foi declarada como {local.Tipo}.", nome.Trecho));
            destino = local;
        }
        else
        {
            destino = new(_quantidadeDeVariáveis++, tipo);
            escopo[nome.Valor!] = destino;
        }
        return new(destino.Posição, destino.Tipo, valor, trecho);
    }

    private ExpressãoResolvida ResolverExpressão(Expressão expressão)
    {
        var operações = new List<Operação>();
        var pendências = new Stack<(Expressão Nó, int Etapa, int Salto)>();
        pendências.Push((expressão, 0, 0));
        while (pendências.TryPop(out var pendência))
        {
            var (nó, etapa, salto) = pendência;
            switch (nó)
            {
                case LiteralTexto literal:
                    operações.Add(new Constante(literal.Valor, literal.Trecho));
                    break;
                case LiteralInteiro literal:
                    operações.Add(new Constante(literal.Valor, literal.Trecho));
                    break;
                case LiteralBooleano literal:
                    operações.Add(new Constante(literal.Valor, literal.Trecho));
                    break;
                case LeituraNome leitura:
                    if (Procurar(leitura.Nome.Valor!) is { } variável)
                        operações.Add(new Carrega(variável.Posição, leitura.Trecho));
                    else
                        _diagnósticos.Add(new("GR201", $"Uai, a variável ‘{leitura.Nome.Grafia}’ ainda não foi definida.",
                            leitura.Trecho));
                    break;
                case Parênteses parênteses:
                    pendências.Push((parênteses.Conteúdo, 0, 0));
                    break;
                case OperaçãoUnária unária when etapa == 0:
                    pendências.Push((nó, 1, 0));
                    pendências.Push((unária.Operando, 0, 0));
                    break;
                case OperaçãoUnária unária:
                    operações.Add(new CalculaUnária(unária.Operador.Tipo, unária.Operador.Trecho));
                    break;
                case Concatenação concatenação when etapa == 0:
                    EnfileirarBinária(concatenação.Esquerda, concatenação.Direita);
                    break;
                case Concatenação:
                    operações.Add(new Calcula(TipoToken.Mais, nó.Trecho));
                    break;
                case OperaçãoBinária binária when binária.Operador.Tipo is TipoToken.E or TipoToken.Ou:
                    if (etapa == 0)
                    {
                        pendências.Push((nó, 1, 0));
                        pendências.Push((binária.Esquerda, 0, 0));
                    }
                    else if (etapa == 1)
                    {
                        pendências.Push((nó, 2, operações.Count));
                        operações.Add(new SaltaSe(binária.Operador.Tipo == TipoToken.Ou, 0, binária.Esquerda.Trecho));
                        pendências.Push((binária.Direita, 0, 0));
                    }
                    else
                    {
                        operações.Add(new ConfereBão(binária.Direita.Trecho));
                        operações[salto] = ((SaltaSe)operações[salto]) with { Destino = operações.Count };
                    }
                    break;
                case OperaçãoBinária binária when etapa == 0:
                    EnfileirarBinária(binária.Esquerda, binária.Direita);
                    break;
                case OperaçãoBinária binária:
                    operações.Add(new Calcula(binária.Operador.Tipo, binária.Operador.Trecho));
                    break;
                case Chamada chamada:
                    if (Conhece(chamada) && ConfereArgumentos(chamada))
                        _diagnósticos.Add(new("GR204", $"Ô, ‘{chamada.Nome.Grafia}’ só escreve; não devolve texto.",
                            chamada.Trecho));
                    break;
            }

            void EnfileirarBinária(Expressão esquerda, Expressão direita)
            {
                pendências.Push((nó, 1, 0));
                pendências.Push((direita, 0, 0));
                pendências.Push((esquerda, 0, 0));
            }
        }
        return new(operações, expressão.Trecho);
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
