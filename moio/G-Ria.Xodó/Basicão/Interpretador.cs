using System.Globalization;
using System.Text;

namespace G_ria.Xodó.Basicão;

internal sealed class Interpretador(
    ProgramaResolvido programa, ISaída saída, IEntrada? entrada, OpçõesDeExecução opções, CancellationToken cancelamento,
    object?[] globais, IReadOnlyDictionary<int, TipoAssim>? tiposGlobais)
{
    internal const int LimiteDeChamadas = 32;

    private sealed record TextoJunto(object Esquerda, object Direita, int Tamanho);
    private readonly record struct CursorDeBloco(IReadOnlyList<InstruçãoResolvida> Instruções,
        int Índice = 0, LaçoResolvido? Laço = null, CaiDentroResolvido? CaiDentro = null);

    private readonly Stack<object> _valores = new();
    private readonly OrçamentoDePencas _orçamentoDePencas = new(opções.LimiteDeAlocaçãoDePencas);
    private object?[]? _locais;
    private int _profundidade;
    private int _restantes = opções.LimiteDeInstruções;
    private object? _resultado;

    public (Vareiável? Resultado, IReadOnlyList<Diagnóstico> Diagnósticos) Rodar(Trecho trecho)
    {
        try
        {
            RodarInstruções(programa.Instruções);
            ConferirCancelamento(trecho);
            return (_resultado switch
            {
                string texto => new Vareiável { Mimimi = texto },
                long inteiro => new Vareiável { Pingado = inteiro },
                decimal trocado => new Vareiável { Trocado = trocado },
                bool booleano => new Vareiável { Sérião = booleano },
                Penca lista => new Vareiável { Penca = lista },
                _ => null
            }, []);
        }
        catch (Falha falha)
        {
            return (null, [new(falha.Código, falha.Message, falha.Trecho ?? trecho)]);
        }
    }

    private object? RodarInstruções(IReadOnlyList<InstruçãoResolvida> instruções)
    {
        var baseDaPilha = _valores.Count;
        var pendentes = new Stack<CursorDeBloco>();
        var bloco = new CursorDeBloco(instruções);
        while (true)
        {
            try
            {
                if (bloco.Índice == bloco.Instruções.Count)
                {
                    if (bloco.Laço is { } laço)
                    {
                        PrepararLaço(laço.Passo);
                        if (TestarLaço(laço))
                        {
                            bloco = bloco with { Índice = 0 };
                            continue;
                        }
                    }
                    if (!pendentes.TryPop(out bloco))
                        return null;
                    continue;
                }

                var instrução = bloco.Instruções[bloco.Índice];
                bloco = bloco with { Índice = bloco.Índice + 1 };
                if (instrução is not LaçoResolvido)
                    Contar(instrução.Trecho);

                switch (instrução)
                {
                    case Guarda guarda:
                        Guardar(guarda);
                        break;
                    case Blá blá:
                        var valor = Avaliar(blá.Valor);
                        if (valor is decimal trocado)
                        {
                            var linha = Conta.Formatar(trocado);
                            ConferirTamanhoDoTexto(linha.Length, blá.Valor.Trecho);
                            saída.EscreverLinha(linha);
                        }
                        else
                        {
                            ExigirTipo(valor, TipoAssim.Mimimi, blá.Valor.Trecho);
                            saída.EscreverLinha(Texto(valor, blá.Valor.Trecho));
                        }
                        if (_locais is null)
                            _resultado = null;
                        ConferirCancelamento(blá.Trecho);
                        break;
                    case Chama chama:
                        ExecutarOperações(chama.Chamada);
                        if (_locais is null)
                            _resultado = null;
                        break;
                    case SepáResolvido sepá:
                        var ramo = Testar(sepá.Condição) ? sepá.Então : sepá.Dalinha;
                        pendentes.Push(bloco);
                        bloco = new(ramo);
                        break;
                    case LaçoResolvido laço:
                        PrepararLaço(laço.Início);
                        if (TestarLaço(laço))
                        {
                            pendentes.Push(bloco);
                            bloco = new(laço.Corpo, Laço: laço);
                        }
                        break;
                    case BrécaResolvido:
                        while (bloco.Laço is null)
                            bloco = pendentes.Pop();
                        bloco = pendentes.Pop();
                        break;
                    case PulaEssaResolvido:
                        while (bloco.Laço is null)
                            bloco = pendentes.Pop();
                        bloco = bloco with { Índice = bloco.Instruções.Count };
                        break;
                    case VazaResolvido vaza:
                        return vaza.Valor is null ? null : Avaliar(vaza.Valor);
                    case CaiDentroResolvido caiDentro:
                        pendentes.Push(bloco);
                        bloco = new(caiDentro.Corpo, CaiDentro: caiDentro);
                        break;
                    case CelokoResolvido celoko:
                        var lançado = Avaliar(celoko.Mensagem);
                        ExigirTipo(lançado, TipoAssim.Mimimi, celoko.Trecho);
                        var mensagem = Texto(lançado, celoko.Trecho);
                        throw new Falha(Exceção(mensagem, celoko.Trecho), mensagem);
                }
            }
            catch (Falha falha) when (falha.Capturável)
            {
                while (bloco.CaiDentro is null || bloco.CaiDentro.SóBuracoNegro && falha is not BuracoNegro)
                    if (!pendentes.TryPop(out bloco))
                        throw;

                while (_valores.Count > baseDaPilha)
                    _valores.Pop();
                var caiDentro = bloco.CaiDentro;
                if (caiDentro.Erro is { } endereço)
                {
                    Memória(endereço)[endereço.Posição] = falha.MensagemDeCaptura;
                    if (_locais is null)
                        _resultado = falha.MensagemDeCaptura;
                }
                bloco = new(caiDentro.DeuRuim);
            }
        }
    }

    private void PrepararLaço(Guarda? atribuição)
    {
        if (atribuição is not null)
        {
            Contar(atribuição.Trecho);
            Guardar(atribuição);
        }
    }

    private bool TestarLaço(LaçoResolvido laço)
    {
        Contar(laço.Condição.Trecho);
        return Testar(laço.Condição);
    }

    private void Guardar(Guarda guarda)
    {
        var valor = Avaliar(guarda.Valor);
        var tipo = guarda.Tipo;
        if (tipo == TipoAssim.Nem && _locais is not null && guarda.Destino.Global && tiposGlobais is not null)
            tipo = tiposGlobais.GetValueOrDefault(guarda.Destino.Posição);
        if (tipo != TipoAssim.Nem)
            ExigirTipo(valor, tipo, guarda.Valor.Trecho);
        if (valor is TextoJunto)
            valor = Texto(valor, guarda.Valor.Trecho);
        Memória(guarda.Destino)[guarda.Destino.Posição] = valor;
        if (_locais is null)
            _resultado = valor;
    }

    private object?[] Memória(Endereço endereço) => endereço.Global ? globais : _locais!;

    private bool Testar(ExpressãoResolvida expressão) => Booleano(Avaliar(expressão), expressão.Trecho);

    private object Avaliar(ExpressãoResolvida expressão)
    {
        ExecutarOperações(expressão);
        return _valores.Pop();
    }

    private void ExecutarOperações(ExpressãoResolvida expressão)
    {
        for (var i = 0; i < expressão.Operações.Count; i++)
        {
            var operação = expressão.Operações[i];
            ConferirCancelamento(operação.Trecho);
            try
            {
                switch (operação)
                {
                    case Constante constante:
                        if (constante.Valor is string texto)
                            ConferirTamanhoDoTexto(texto.Length, constante.Trecho);
                        _valores.Push(constante.Valor);
                        break;
                    case Carrega carrega:
                        var valor = Memória(carrega.Endereço)[carrega.Endereço.Posição]
                            ?? throw new Falha(new("GR201", $"Uai, a variável ‘{carrega.Nome}’ ainda não foi definida.",
                                carrega.Trecho));
                        _valores.Push(valor);
                        break;
                    case Invoca invoca:
                        Invocar(invoca);
                        break;
                    case MontaPenca monta:
                        if (!_orçamentoDePencas.ReserveLista(monta.Quantidade))
                            throw new Falha(OrçamentoDePencas.Estouro(operação.Trecho), capturável: false);
                        var itens = new object[monta.Quantidade];
                        for (var j = itens.Length - 1; j >= 0; j--)
                            itens[j] = MaterializarItem(_valores.Pop(), operação.Trecho);
                        _valores.Push(new Penca(itens));
                        break;
                    case LêItem:
                        var índiceLido = _valores.Pop();
                        var lida = Lista(_valores.Pop(), operação.Trecho);
                        _valores.Push(lida[Índice(lida, índiceLido, operação.Trecho)]);
                        break;
                    case TrocaItem:
                        var novo = _valores.Pop();
                        var índiceTrocado = _valores.Pop();
                        var alterada = Lista(_valores.Pop(), operação.Trecho);
                        alterada.Trocar(Índice(alterada, índiceTrocado, operação.Trecho), MaterializarItem(novo, operação.Trecho));
                        break;
                    case Tentos tentos:
                        var quantidade = Lista(_valores.Pop(), operação.Trecho).Count;
                        if (!tentos.DescartaResultado)
                            _valores.Push((long)quantidade);
                        break;
                    case Desembucha desembucha:
                        var pergunta = _valores.Pop();
                        ExigirTipo(pergunta, TipoAssim.Mimimi, operação.Trecho);
                        var resposta = entrada?.LerLinha(Texto(pergunta, operação.Trecho)) ?? "";
                        ConferirCancelamento(operação.Trecho);
                        ConferirTamanhoDoTexto(resposta.Length, operação.Trecho);
                        if (!desembucha.DescartaResultado)
                            _valores.Push(resposta);
                        break;
                    case ViraPingado viraPingado:
                        var mimimi = _valores.Pop();
                        ExigirTipo(mimimi, TipoAssim.Mimimi, operação.Trecho);
                        if (ConverterEmPingado(Texto(mimimi, operação.Trecho), operação.Trecho,
                                opções.LimiteDeTexto, out var pingado) is { } falha)
                            throw new Falha(falha);
                        if (!viraPingado.DescartaResultado)
                            _valores.Push(pingado);
                        break;
                    case BotaMais:
                        var extra = _valores.Pop();
                        var destino = Lista(_valores.Pop(), operação.Trecho);
                        if (!_orçamentoDePencas.ReserveItem())
                            throw new Falha(OrçamentoDePencas.Estouro(operação.Trecho), capturável: false);
                        destino.Adicionar(MaterializarItem(extra, operação.Trecho));
                        break;
                    case CalculaUnária unária:
                        var operando = _valores.Pop();
                        if (unária.Tipo == TipoToken.Nem)
                            _valores.Push(!Booleano(operando, operação.Trecho));
                        else
                            _valores.Push(Conta.InverterSinal(Conta.ÉNúmero(operando) ? operando :
                                Inteiro(operando, operação.Trecho), operação.Trecho));
                        break;
                    case Calcula binária:
                        var direita = _valores.Pop();
                        var esquerda = _valores.Pop();
                        _valores.Push(Calcular(binária, esquerda, direita));
                        break;
                    case SaltaSe salto:
                        if (Booleano(_valores.Peek(), salto.Trecho) == salto.Valor)
                            i = salto.Destino - 1;
                        else
                            _valores.Pop();
                        break;
                    case ConfereSérião:
                        Booleano(_valores.Peek(), operação.Trecho);
                        break;
                }
            }
            catch (OverflowException)
            {
                throw new Falha(new("GR302", "Vixe, a conta estourou o tamanho de um Pingado.", operação.Trecho));
            }
        }
    }

    private void Invocar(Invoca chamada)
    {
        if (_profundidade == LimiteDeChamadas)
            throw new Falha(ChamadasDemais(chamada.Nome, chamada.Trecho));

        Contar(chamada.Trecho);
        var função = programa.Funções[chamada.Função];
        var locais = new object?[função.QuantidadeDeLocais];
        for (var i = chamada.Aridade - 1; i >= 0; i--)
            locais[i] = _valores.Pop();

        var locaisDoChamador = _locais;
        _locais = locais;
        _profundidade++;
        try
        {
            var retorno = RodarInstruções(função.Corpo);
            if (!chamada.DescartaResultado)
                _valores.Push(retorno ?? throw new Falha(SemRetorno(chamada.Nome, chamada.Trecho)));
        }
        finally
        {
            _profundidade--;
            _locais = locaisDoChamador;
        }
    }

    internal static Diagnóstico ChamadasDemais(string nome, Trecho trecho) => new("GR307",
        $"Vixe, ‘{nome}’ chamou função demais: a pilha só aguenta {LimiteDeChamadas} chamadas de uma vez.", trecho);

    internal static Diagnóstico SemRetorno(string nome, Trecho trecho) => new("GR308",
        $"Uai, ‘{nome}’ não devolveu valor pra usar aqui.", trecho);

    internal static Diagnóstico Exceção(string mensagem, Trecho trecho) => new("GR309",
        string.IsNullOrEmpty(mensagem) ? "Celoko!" : $"Celoko! {mensagem}", trecho);

    internal static Diagnóstico? ConverterEmPingado(string texto, Trecho trecho, int limite, out long valor)
    {
        var semEspaços = texto.AsSpan().Trim();
        if (long.TryParse(semEspaços, NumberStyles.Integer, CultureInfo.InvariantCulture, out valor) && semEspaços[^1] != '\0')
            return null;

        const string abertura = "Ô loco, \"";
        const string fecho = "\" não é número nem aqui nem na China, sô!";
        var espaço = limite - abertura.Length - fecho.Length;
        if (texto.Length <= espaço)
            return new("GR312", abertura + texto + fecho, trecho);
        if (espaço <= 0)
        {
            const string recado = "Não é número!";
            return new("GR312", recado.Length <= limite ? recado : recado[..(limite - 1)] + "…", trecho);
        }

        var corte = espaço - 1;
        if (corte > 0 && char.IsSurrogatePair(texto, corte - 1))
            corte--;
        return new("GR312", abertura + texto[..corte] + "…" + fecho, trecho);
    }

    private object Calcular(Calcula operação, object esquerda, object direita)
    {
        var trecho = operação.Trecho;
        if (Conta.ÉNúmero(esquerda) && Conta.ÉNúmero(direita))
            return Conta.Calcular(operação.Tipo, esquerda, direita, trecho);

        var tipo = TipoDe(esquerda);
        if (operação.Tipo is TipoToken.IgualIgual or TipoToken.Diferente)
        {
            ExigirTipo(direita, tipo, trecho);
            var iguais = tipo == TipoAssim.Mimimi
                ? string.Equals(Texto(esquerda, trecho), Texto(direita, trecho), StringComparison.Ordinal)
                : esquerda.Equals(direita);
            return operação.Tipo == TipoToken.IgualIgual ? iguais : !iguais;
        }
        if (operação.Tipo == TipoToken.Mais && tipo == TipoAssim.Mimimi)
        {
            ExigirTipo(direita, TipoAssim.Mimimi, trecho);
            var tamanhoEsquerda = TamanhoDoTexto(esquerda);
            var tamanhoDireita = TamanhoDoTexto(direita);
            if (tamanhoEsquerda == 0)
                return direita;
            if (tamanhoDireita == 0)
                return esquerda;
            var tamanho = (long)tamanhoEsquerda + tamanhoDireita;
            ConferirTamanhoDoTexto(tamanho, trecho);
            return new TextoJunto(esquerda, direita, (int)tamanho);
        }

        if (!Conta.ÉNúmero(esquerda))
            ExigirTipo(esquerda, TipoAssim.Pingado, trecho);
        ExigirTipo(direita, tipo, trecho);
        throw new InvalidOperationException();
    }

    private static TipoAssim TipoDe(object valor) => valor switch
    {
        long => TipoAssim.Pingado,
        decimal => TipoAssim.Trocado,
        bool => TipoAssim.Sérião,
        Penca => TipoAssim.Penca,
        _ => TipoAssim.Mimimi
    };

    private static void ExigirTipo(object valor, TipoAssim esperado, Trecho trecho)
    {
        var encontrado = TipoDe(valor);
        if (encontrado != esperado)
            throw new Falha(new("GR303", $"Uai, aqui era pra ser {esperado}, mas veio {encontrado}.", trecho));
    }

    private static long Inteiro(object valor, Trecho trecho)
    {
        ExigirTipo(valor, TipoAssim.Pingado, trecho);
        return (long)valor;
    }

    private static Penca Lista(object valor, Trecho trecho)
    {
        ExigirTipo(valor, TipoAssim.Penca, trecho);
        return (Penca)valor;
    }

    private static int Índice(Penca lista, object valor, Trecho trecho)
    {
        var índice = Inteiro(valor, trecho);
        if (!lista.TemÍndice(índice))
            throw new Falha(new("GR310", Penca.RecadoDeÍndice(índice), trecho));
        return (int)índice;
    }

    private object MaterializarItem(object valor, Trecho trecho)
    {
        ConferirCancelamento(trecho);
        if (valor is string or TextoJunto && !_orçamentoDePencas.ReserveTexto(TamanhoDoTexto(valor)))
            throw new Falha(OrçamentoDePencas.Estouro(trecho), capturável: false);
        return valor is TextoJunto ? Texto(valor, trecho) : valor;
    }

    private static bool Booleano(object valor, Trecho trecho)
    {
        ExigirTipo(valor, TipoAssim.Sérião, trecho);
        return (bool)valor;
    }

    private static int TamanhoDoTexto(object valor) => valor is string texto ? texto.Length : ((TextoJunto)valor).Tamanho;

    private void ConferirTamanhoDoTexto(long tamanho, Trecho trecho)
    {
        if (tamanho > opções.LimiteDeTexto)
            throw new Falha(new("GR306", "Vixe, esse Mimimi passou do limite de tamanho.", trecho), capturável: false);
    }

    private string Texto(object valor, Trecho trecho)
    {
        if (valor is string texto)
            return texto;

        var partes = new Stack<object>();
        var linha = new StringBuilder();
        partes.Push(valor);
        while (partes.TryPop(out var parte))
        {
            ConferirCancelamento(trecho);
            if (parte is TextoJunto junto)
            {
                partes.Push(junto.Direita);
                partes.Push(junto.Esquerda);
            }
            else
            {
                linha.Append((string)parte);
            }
        }
        return linha.ToString();
    }

    private void Contar(Trecho trecho)
    {
        ConferirCancelamento(trecho);
        if (_restantes == 0)
            throw new Falha(new("GR304", "Vixe, a execução bateu no limite de instruções.", trecho), capturável: false);
        _restantes--;
    }

    private void ConferirCancelamento(Trecho trecho)
    {
        if (cancelamento.IsCancellationRequested)
            throw new Falha(Cancelado(trecho), capturável: false);
    }

    internal static Diagnóstico Cancelado(Trecho trecho) => new("GR305", "Pronto, a execução foi cancelada.", trecho);
}
