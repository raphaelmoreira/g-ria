namespace G_ria.Xodó.Basicão;

internal sealed record ProgramaResolvido(int QuantidadeDeVariáveis, IReadOnlyList<InstruçãoResolvida> Instruções,
    IReadOnlyList<FunçãoResolvida> Funções);
internal sealed record FunçãoResolvida(int Aridade, int QuantidadeDeLocais, IReadOnlyList<InstruçãoResolvida> Corpo);
internal readonly record struct Endereço(int Posição, bool Global);
internal abstract record InstruçãoResolvida(Trecho Trecho);
internal sealed record Guarda(Endereço Destino, TipoAssim Tipo, ExpressãoResolvida Valor, Trecho Trecho)
    : InstruçãoResolvida(Trecho);
/// <summary>Manda um <b>Mimimi</b> ou um <b>Trocado</b> pra Matraca. Não devolve valor. É gritaria, não é expressão.</summary>
/// <remarks>O <b>Blá</b> escreve o decimal com ponto e bota uma quebra de linha no fim.</remarks>
/// <completion nome="Blá" categoria="Função nativa" ordem="0">
/// <assinatura>Blá(valor)</assinatura><insercao>Blá("|")</insercao>
/// </completion>
/// <example><code>Blá("Ô, mundo!");</code></example>
internal sealed record Blá(ExpressãoResolvida Valor, Trecho Trecho) : InstruçãoResolvida(Trecho);
internal sealed record SepáResolvido(ExpressãoResolvida Condição, IReadOnlyList<InstruçãoResolvida> Então,
    IReadOnlyList<InstruçãoResolvida> Dalinha, Trecho Trecho) : InstruçãoResolvida(Trecho);
internal abstract record LaçoResolvido(Guarda? Início, ExpressãoResolvida Condição, Guarda? Passo,
    IReadOnlyList<InstruçãoResolvida> Corpo, Trecho Trecho) : InstruçãoResolvida(Trecho);
internal sealed record TocaOBarcoResolvido(ExpressãoResolvida Condição, IReadOnlyList<InstruçãoResolvida> Corpo,
    Trecho Trecho) : LaçoResolvido(null, Condição, null, Corpo, Trecho);
internal sealed record ContaNoDedoResolvido(Guarda Início, ExpressãoResolvida Condição, Guarda Passo,
    IReadOnlyList<InstruçãoResolvida> Corpo, Trecho Trecho) : LaçoResolvido(Início, Condição, Passo, Corpo, Trecho);
internal sealed record BrécaResolvido(Trecho Trecho) : InstruçãoResolvida(Trecho);
internal sealed record PulaEssaResolvido(Trecho Trecho) : InstruçãoResolvida(Trecho);
internal sealed record VazaResolvido(ExpressãoResolvida? Valor, Trecho Trecho) : InstruçãoResolvida(Trecho);
internal sealed record Chama(ExpressãoResolvida Chamada, Trecho Trecho) : InstruçãoResolvida(Trecho);
internal sealed record CaiDentroResolvido(IReadOnlyList<InstruçãoResolvida> Corpo, Endereço? Erro, bool SóBuracoNegro,
    IReadOnlyList<InstruçãoResolvida> DeuRuim, Trecho Trecho) : InstruçãoResolvida(Trecho);
internal sealed record CelokoResolvido(ExpressãoResolvida Mensagem, Trecho Trecho) : InstruçãoResolvida(Trecho);

internal sealed record ExpressãoResolvida(IReadOnlyList<Operação> Operações, Trecho Trecho);
internal abstract record Operação(Trecho Trecho);
internal sealed record Constante(object Valor, Trecho Trecho) : Operação(Trecho);
internal sealed record Carrega(Endereço Endereço, string Nome, Trecho Trecho) : Operação(Trecho);
internal sealed record Invoca(int Função, int Aridade, string Nome, bool DescartaResultado, Trecho Trecho) : Operação(Trecho);
internal sealed record Calcula(TipoToken Tipo, Trecho Trecho) : Operação(Trecho);
internal sealed record CalculaUnária(TipoToken Tipo, Trecho Trecho) : Operação(Trecho);
internal sealed record SaltaSe(bool Valor, int Destino, Trecho Trecho) : Operação(Trecho);
internal sealed record ConfereSérião(Trecho Trecho) : Operação(Trecho);
internal sealed record MontaPenca(int Quantidade, Trecho Trecho) : Operação(Trecho);
internal sealed record LêItem(Trecho Trecho) : Operação(Trecho);
internal sealed record TrocaItem(Trecho Trecho) : Operação(Trecho);
/// <summary><b>tentos</b> conta a turma da <b>Penca</b> e devolve um <b>Pingado</b>. <b>Penca</b> vazia? Dá zero, sem caô.</summary>
/// <completion nome="tentos" categoria="Função nativa" ordem="21">
/// <assinatura>tentos(lista)</assinatura><insercao>tentos(|)</insercao>
/// </completion>
/// <example><code>Pingado total = tentos(["café", "bolo"]);</code></example>
internal sealed record Tentos(bool DescartaResultado, Trecho Trecho) : Operação(Trecho);
/// <summary><b>botaMais</b> encaixa mais um valor no fim da <b>Penca</b>. A lista cresce, mas a função sai de mãos abanando: não devolve valor.</summary>
/// <completion nome="botaMais" categoria="Função nativa" ordem="22">
/// <assinatura>botaMais(lista, valor)</assinatura><insercao>botaMais(|, )</insercao>
/// </completion>
/// <example><code>botaMais(feira, "pão de queijo");</code></example>
internal sealed record BotaMais(Trecho Trecho) : Operação(Trecho);
/// <summary><b>Desembucha</b> mostra a pergunta e espera a pessoa soltar o verbo. Devolve o que ela digitou num <b>Mimimi</b>.</summary>
/// <remarks>Passe um <b>Mimimi</b> como pergunta. Se a entrada acabar ou a pessoa cancelar a caixinha, volta um <b>Mimimi</b> vazio.</remarks>
/// <completion nome="Desembucha" categoria="Função nativa" ordem="23">
/// <assinatura>Desembucha(pergunta)</assinatura><insercao>Desembucha("|")</insercao>
/// </completion>
/// <example><code>Mimimi nome = Desembucha("Qual seu nome?");</code></example>
internal sealed record Desembucha(bool DescartaResultado, Trecho Trecho) : Operação(Trecho);
/// <summary><b>viraPingado</b> pega um <b>Mimimi</b> com jeito de número inteiro e devolve um <b>Pingado</b>.</summary>
/// <remarks>Se o texto não for um inteiro que cabe num <b>Pingado</b>, o trem dá ruim. Dá pra pegar a exceção com <b>caiDentro</b> e <b>deuRuim</b>.</remarks>
/// <completion nome="viraPingado" categoria="Função nativa" ordem="24">
/// <assinatura>viraPingado(mimimi)</assinatura><insercao>viraPingado("|")</insercao>
/// </completion>
/// <example><code><b>Pingado</b> idade = <b>viraPingado</b>(<b>Desembucha</b>("Idade?"));</code></example>
internal sealed record ViraPingado(bool DescartaResultado, Trecho Trecho) : Operação(Trecho);

internal sealed class Validador(Validador? anterior = null)
{
    private readonly record struct Variável(Endereço Endereço, TipoAssim Tipo);
    private readonly record struct Assinatura(int Índice, int Aridade);

    private readonly List<Dictionary<string, Variável>> _escopos =
        [anterior is null ? new(StringComparer.Ordinal) : new(anterior._escopos[0], StringComparer.Ordinal)];
    private readonly List<Diagnóstico> _diagnósticos = [];
    private readonly Dictionary<string, Assinatura> _funções =
        anterior is null ? new(StringComparer.Ordinal) : new(anterior._funções, StringComparer.Ordinal);
    private readonly List<FunçãoResolvida> _corpos = anterior is null ? [] : new(anterior._corpos);
    private int _quantidadeDeVariáveis = anterior?.QuantidadeDeGlobais ?? 0;
    private int _quantidadeDeLocais;
    private bool _emFunção;
    private int _laços;

    public int QuantidadeDeGlobais => _escopos[0].Values.Select(variável => variável.Endereço.Posição + 1)
        .DefaultIfEmpty().Max();

    public Dictionary<int, TipoAssim> TiposGlobais() => _escopos[0].Values
        .ToDictionary(variável => variável.Endereço.Posição, variável => variável.Tipo);

    public (ProgramaResolvido Programa, IReadOnlyList<Diagnóstico> Diagnósticos) Resolver(Programa programa)
    {
        var declarações = new List<Puxadinho>();
        foreach (var declaração in programa.Instruções.OfType<Puxadinho>())
        {
            var nome = declaração.Nome;
            if (ÉNativa(nome) || !_funções.TryAdd(nome.Valor!, new(_corpos.Count + declarações.Count, declaração.Parâmetros.Count)))
                _diagnósticos.Add(new("GR208", $"Opa, a função ‘{nome.Grafia}’ já tem dona.", nome.Trecho));
            else
                declarações.Add(declaração);
        }

        var instruções = ResolverInstruções(programa.Instruções);
        _corpos.AddRange(declarações.Select(ResolverPuxadinho));
        return (new(_quantidadeDeVariáveis, instruções, _corpos), _diagnósticos.AsReadOnly());
    }

    private FunçãoResolvida ResolverPuxadinho(Puxadinho declaração)
    {
        _emFunção = true;
        _quantidadeDeLocais = declaração.Parâmetros.Count;
        var parâmetros = new Dictionary<string, Variável>(StringComparer.Ordinal);
        for (var i = 0; i < declaração.Parâmetros.Count; i++)
        {
            var parâmetro = declaração.Parâmetros[i];
            if (!parâmetros.TryAdd(parâmetro.Valor!, new(new(i, Global: false), TipoAssim.Nem)))
                _diagnósticos.Add(new("GR209", $"Uai, o parâmetro ‘{parâmetro.Grafia}’ veio em dobro.", parâmetro.Trecho));
        }
        _escopos.Add(parâmetros);
        var corpo = ResolverInstruções(declaração.Corpo.Instruções);
        _escopos.RemoveAt(_escopos.Count - 1);
        _emFunção = false;
        return new(declaração.Parâmetros.Count, _quantidadeDeLocais, corpo);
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
                case AtribuiçãoIndexada { Destino: var destino, Valor: var item, Trecho: var trecho }:
                    resolvidas.Add(new Chama(ResolverMutação(new TrocaItem(trecho), destino.Lista, destino.Índice, item), trecho));
                    break;
                case ChamadaComoInstrução { Chamada: var chamada }:
                    switch (chamada.Nome.Valor)
                    {
                        case "Blá":
                            if (ConfereArgumentos(chamada, 1))
                                resolvidas.Add(new Blá(ResolverExpressão(chamada.Argumentos[0]), chamada.Trecho));
                            break;
                        case "botaMais":
                            if (ConfereArgumentos(chamada, 2))
                                resolvidas.Add(new Chama(ResolverMutação(new BotaMais(chamada.Trecho),
                                    chamada.Argumentos[0], chamada.Argumentos[1]), chamada.Trecho));
                            break;
                        default:
                            resolvidas.Add(new Chama(ResolverExpressão(chamada, descartarResultado: true), instrução.Trecho));
                            break;
                    }
                    break;
                case Sepá sepá:
                    resolvidas.Add(new SepáResolvido(ResolverExpressão(sepá.Condição), ResolverBloco(sepá.Então),
                        sepá.Dalinha is null ? [] : ResolverBloco(sepá.Dalinha), sepá.Trecho));
                    break;
                case TocaOBarco tocaOBarco:
                    var condição = ResolverExpressão(tocaOBarco.Condição);
                    resolvidas.Add(new TocaOBarcoResolvido(condição, ResolverCorpoDeLaço(tocaOBarco.Corpo), tocaOBarco.Trecho));
                    break;
                case ContaNoDedo contaNoDedo:
                    resolvidas.Add(ResolverContaNoDedo(contaNoDedo));
                    break;
                case Bréca bréca:
                    if (_laços == 0)
                        _diagnósticos.Add(new("GR206", "Opa, ‘bréca’ só vale dentro de um laço.", bréca.Trecho));
                    else
                        resolvidas.Add(new BrécaResolvido(bréca.Trecho));
                    break;
                case PulaEssa pulaEssa:
                    if (_laços == 0)
                        _diagnósticos.Add(new("GR210", "Opa, ‘pulaEssa’ só vale dentro de um laço.", pulaEssa.Trecho));
                    else
                        resolvidas.Add(new PulaEssaResolvido(pulaEssa.Trecho));
                    break;
                case Vaza vaza:
                    if (!_emFunção)
                        _diagnósticos.Add(new("GR207", "Opa, ‘vaza’ só vale dentro de uma função.", vaza.Trecho));
                    else
                        resolvidas.Add(new VazaResolvido(vaza.Valor is null ? null : ResolverExpressão(vaza.Valor),
                            vaza.Trecho));
                    break;
                case CaiDentro caiDentro:
                    resolvidas.Add(ResolverCaiDentro(caiDentro));
                    break;
                case Celoko celoko:
                    resolvidas.Add(new CelokoResolvido(ResolverExpressão(celoko.Mensagem), celoko.Trecho));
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

    private CaiDentroResolvido ResolverCaiDentro(CaiDentro caiDentro)
    {
        var corpo = ResolverBloco(caiDentro.Corpo);
        _escopos.Add(new(StringComparer.Ordinal));
        Endereço? erro = null;
        if (caiDentro.Erro is { } nome)
        {
            var endereço = _emFunção ? new Endereço(_quantidadeDeLocais++, false) : new(_quantidadeDeVariáveis++, true);
            _escopos[^1][nome.Valor!] = new(endereço, TipoAssim.Mimimi);
            erro = endereço;
        }
        var deuRuim = ResolverInstruções(caiDentro.DeuRuim.Instruções);
        _escopos.RemoveAt(_escopos.Count - 1);
        return new(corpo, erro, caiDentro.SóBuracoNegro, deuRuim, caiDentro.Trecho);
    }

    private ContaNoDedoResolvido ResolverContaNoDedo(ContaNoDedo contaNoDedo)
    {
        _escopos.Add(new(StringComparer.Ordinal));
        var início = ResolverAtribuição(contaNoDedo.Início);
        var condição = ResolverExpressão(contaNoDedo.Condição);
        var corpo = ResolverCorpoDeLaço(contaNoDedo.Corpo);
        var passo = ResolverAtribuição(contaNoDedo.Passo);
        _escopos.RemoveAt(_escopos.Count - 1);
        return new(início, condição, passo, corpo, contaNoDedo.Trecho);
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
        else if (escopo.TryGetValue(nome.Valor!, out var local))
        {
            if (local.Tipo == TipoAssim.Nem)
                local = escopo[nome.Valor!] = local with { Tipo = tipo };
            else if (local.Tipo != tipo)
                _diagnósticos.Add(new("GR205", $"Uai, ‘{nome.Grafia}’ já foi declarada como {local.Tipo}.", nome.Trecho));
            destino = local;
        }
        else
        {
            var endereço = _emFunção ? new Endereço(_quantidadeDeLocais++, false) : new(_quantidadeDeVariáveis++, true);
            destino = new(endereço, tipo);
            escopo[nome.Valor!] = destino;
        }
        return new(destino.Endereço, destino.Tipo, valor, trecho);
    }

    private ExpressãoResolvida ResolverMutação(Operação operação, params Expressão[] operandos)
    {
        var operações = new List<Operação>();
        foreach (var operando in operandos)
            ResolverOperações(operando, operações);
        operações.Add(operação);
        return new(operações, operação.Trecho);
    }

    private ExpressãoResolvida ResolverExpressão(Expressão expressão, bool descartarResultado = false)
    {
        var operações = new List<Operação>();
        ResolverOperações(expressão, operações, descartarResultado);
        return new(operações, expressão.Trecho);
    }

    private void ResolverOperações(Expressão expressão, List<Operação> operações, bool descartarResultado = false)
    {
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
                case LiteralTrocado literal:
                    operações.Add(new Constante(literal.Valor, literal.Trecho));
                    break;
                case LiteralBooleano literal:
                    operações.Add(new Constante(literal.Valor, literal.Trecho));
                    break;
                case LiteralPenca literal when etapa == 0:
                    EnfileirarOperandos(literal.Itens);
                    break;
                case LiteralPenca literal:
                    operações.Add(new MontaPenca(literal.Itens.Count, literal.Trecho));
                    break;
                case LeituraIndexada leitura when etapa == 0:
                    EnfileirarBinária(leitura.Lista, leitura.Índice);
                    break;
                case LeituraIndexada:
                    operações.Add(new LêItem(nó.Trecho));
                    break;
                case LeituraNome leitura:
                    if (Procurar(leitura.Nome.Valor!) is { } variável)
                        operações.Add(new Carrega(variável.Endereço, leitura.Nome.Grafia, leitura.Trecho));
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
                case OperaçãoBinária binária when binária.Operador.Tipo is TipoToken.Grudado or TipoToken.TantoFaz:
                    if (etapa == 0)
                    {
                        pendências.Push((nó, 1, 0));
                        pendências.Push((binária.Esquerda, 0, 0));
                    }
                    else if (etapa == 1)
                    {
                        pendências.Push((nó, 2, operações.Count));
                        operações.Add(new SaltaSe(binária.Operador.Tipo == TipoToken.TantoFaz, 0, binária.Esquerda.Trecho));
                        pendências.Push((binária.Direita, 0, 0));
                    }
                    else
                    {
                        operações.Add(new ConfereSérião(binária.Direita.Trecho));
                        operações[salto] = ((SaltaSe)operações[salto]) with { Destino = operações.Count };
                    }
                    break;
                case OperaçãoBinária binária when etapa == 0:
                    EnfileirarBinária(binária.Esquerda, binária.Direita);
                    break;
                case OperaçãoBinária binária:
                    operações.Add(new Calcula(binária.Operador.Tipo, binária.Operador.Trecho));
                    break;
                case Chamada chamada when etapa == 0:
                    if (chamada.Nome.Valor is "tentos" or "Desembucha" or "viraPingado")
                    {
                        if (ConfereArgumentos(chamada, 1, texto: chamada.Nome.Valor is "Desembucha" or "viraPingado"))
                            EnfileirarOperandos(chamada.Argumentos);
                    }
                    else if (ÉNativa(chamada.Nome))
                    {
                        var escreve = chamada.Nome.Valor == "Blá";
                        if (ConfereArgumentos(chamada, escreve ? 1 : 2))
                        {
                            var mensagem = escreve ? "só escreve; não devolve texto" : "só bota mais um; não devolve valor";
                            _diagnósticos.Add(new("GR204", $"Ô, ‘{chamada.Nome.Grafia}’ {mensagem}.", chamada.Trecho));
                        }
                    }
                    else if (!_funções.TryGetValue(chamada.Nome.Valor!, out var função))
                    {
                        _diagnósticos.Add(new("GR202", $"Eita, não conheço a função ‘{chamada.Nome.Grafia}’.",
                            chamada.Nome.Trecho));
                    }
                    else if (ConfereArgumentos(chamada, função.Aridade))
                    {
                        EnfileirarOperandos(chamada.Argumentos, função.Índice);
                    }
                    break;
                case Chamada { Nome.Valor: "tentos" }:
                    operações.Add(new Tentos(descartarResultado && ReferenceEquals(nó, expressão), nó.Trecho));
                    break;
                case Chamada { Nome.Valor: "Desembucha" }:
                    operações.Add(new Desembucha(descartarResultado && ReferenceEquals(nó, expressão), nó.Trecho));
                    break;
                case Chamada { Nome.Valor: "viraPingado" }:
                    operações.Add(new ViraPingado(descartarResultado && ReferenceEquals(nó, expressão), nó.Trecho));
                    break;
                case Chamada chamada:
                    operações.Add(new Invoca(salto, chamada.Argumentos.Count, chamada.Nome.Grafia,
                        descartarResultado && ReferenceEquals(chamada, expressão), chamada.Trecho));
                    break;
            }

            void EnfileirarBinária(Expressão esquerda, Expressão direita)
            {
                pendências.Push((nó, 1, 0));
                pendências.Push((direita, 0, 0));
                pendências.Push((esquerda, 0, 0));
            }

            void EnfileirarOperandos(IReadOnlyList<Expressão> operandos, int argumento = 0)
            {
                pendências.Push((nó, 1, argumento));
                for (var i = operandos.Count - 1; i >= 0; i--)
                    pendências.Push((operandos[i], 0, 0));
            }
        }
    }

    private static bool ÉNativa(Token nome) => nome.Valor is "Blá" or "tentos" or "botaMais" or "Desembucha" or "viraPingado";

    private bool ConfereArgumentos(Chamada chamada, int aridade, bool texto = false)
    {
        if (chamada.Argumentos.Count == aridade)
            return true;
        var mensagem = texto ? $"Calma aí, ‘{chamada.Nome.Grafia}’ pede um argumento de texto."
            : $"Calma aí, ‘{chamada.Nome.Grafia}’ pede {aridade} argumento(s), mas vieram {chamada.Argumentos.Count}.";
        _diagnósticos.Add(new("GR203", mensagem, chamada.Trecho));
        return false;
    }
}
