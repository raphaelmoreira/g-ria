using System.Text;

namespace G_ria.Xodó.Basicão;

internal sealed class Interpretador(
    ProgramaResolvido programa, ISaída saída, OpçõesDeExecução opções, CancellationToken cancelamento)
{
    private sealed class Falha(Diagnóstico diagnóstico) : Exception(diagnóstico.Mensagem)
    {
        public Diagnóstico Diagnóstico { get; } = diagnóstico;
    }

    private sealed record TextoJunto(object Esquerda, object Direita, int Tamanho);

    private readonly object?[] _memória = new object?[programa.QuantidadeDeVariáveis];
    private readonly Stack<object> _valores = new();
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
                bool booleano => new Vareiável { Bão = booleano },
                _ => null
            }, []);
        }
        catch (Falha falha)
        {
            return (null, [falha.Diagnóstico]);
        }
    }

    private bool RodarInstruções(IReadOnlyList<InstruçãoResolvida> instruções)
    {
        foreach (var instrução in instruções)
        {
            if (instrução is not Repete)
                Contar(instrução.Trecho);

            switch (instrução)
            {
                case Guarda guarda:
                    Guardar(guarda);
                    break;
                case Escreve escreve:
                    var valor = Avaliar(escreve.Valor);
                    ExigirTipo(valor, TipoAssim.Mimimi, escreve.Valor.Trecho);
                    saída.EscreverLinha(Texto(valor, escreve.Valor.Trecho));
                    _resultado = null;
                    ConferirCancelamento(escreve.Trecho);
                    break;
                case Decide decide:
                    if (RodarInstruções(Testar(decide.Condição) ? decide.Então : decide.Senão))
                        return true;
                    break;
                case Repete repete:
                    RodarLaço(repete);
                    break;
                case Interrompe:
                    return true;
            }
        }
        return false;
    }

    private void RodarLaço(Repete repete)
    {
        if (repete.Início is { } início)
        {
            Contar(início.Trecho);
            Guardar(início);
        }
        while (true)
        {
            Contar(repete.Condição.Trecho);
            if (!Testar(repete.Condição) || RodarInstruções(repete.Corpo))
                return;
            if (repete.Passo is { } passo)
            {
                Contar(passo.Trecho);
                Guardar(passo);
            }
        }
    }

    private void Guardar(Guarda guarda)
    {
        var valor = Avaliar(guarda.Valor);
        if (guarda.Tipo != TipoAssim.Nem)
            ExigirTipo(valor, guarda.Tipo, guarda.Valor.Trecho);
        if (valor is TextoJunto)
            valor = Texto(valor, guarda.Valor.Trecho);
        _memória[guarda.Destino] = _resultado = valor;
    }

    private bool Testar(ExpressãoResolvida expressão) => Booleano(Avaliar(expressão), expressão.Trecho);

    private object Avaliar(ExpressãoResolvida expressão)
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
                        _valores.Push(_memória[carrega.Posição]!);
                        break;
                    case CalculaUnária unária:
                        var operando = _valores.Pop();
                        if (unária.Tipo == TipoToken.Não)
                            _valores.Push(!Booleano(operando, operação.Trecho));
                        else
                            _valores.Push(checked(-Inteiro(operando, operação.Trecho)));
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
                    case ConfereBão:
                        Booleano(_valores.Peek(), operação.Trecho);
                        break;
                }
            }
            catch (OverflowException)
            {
                throw new Falha(new("GR302", "Vixe, a conta estourou o tamanho de um Pingado.", operação.Trecho));
            }
        }
        return _valores.Pop();
    }

    private object Calcular(Calcula operação, object esquerda, object direita)
    {
        var trecho = operação.Trecho;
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
            var tamanho = (long)TamanhoDoTexto(esquerda) + TamanhoDoTexto(direita);
            ConferirTamanhoDoTexto(tamanho, trecho);
            return new TextoJunto(esquerda, direita, (int)tamanho);
        }

        var a = Inteiro(esquerda, trecho);
        var b = Inteiro(direita, trecho);
        return operação.Tipo switch
        {
            TipoToken.Mais => checked(a + b),
            TipoToken.Menos => checked(a - b),
            TipoToken.Vezes => checked(a * b),
            TipoToken.Dividido => b != 0 ? checked(a / b)
                : throw new Falha(new("GR301", "Opa, não dá pra dividir por zero.", trecho)),
            TipoToken.Menor => a < b,
            TipoToken.MenorOuIgual => a <= b,
            TipoToken.Maior => a > b,
            TipoToken.MaiorOuIgual => a >= b,
            _ => throw new InvalidOperationException()
        };
    }

    private static TipoAssim TipoDe(object valor) => valor switch
    {
        long => TipoAssim.Pingado,
        bool => TipoAssim.Bão,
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

    private static bool Booleano(object valor, Trecho trecho)
    {
        ExigirTipo(valor, TipoAssim.Bão, trecho);
        return (bool)valor;
    }

    private static int TamanhoDoTexto(object valor) => valor is string texto ? texto.Length : ((TextoJunto)valor).Tamanho;

    private void ConferirTamanhoDoTexto(long tamanho, Trecho trecho)
    {
        if (tamanho > opções.LimiteDeTexto)
            throw new Falha(new("GR306", "Vixe, esse Mimimi passou do limite de tamanho.", trecho));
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
            throw new Falha(new("GR304", "Vixe, a execução bateu no limite de instruções.", trecho));
        _restantes--;
    }

    private void ConferirCancelamento(Trecho trecho)
    {
        if (cancelamento.IsCancellationRequested)
            throw new Falha(Cancelado(trecho));
    }

    internal static Diagnóstico Cancelado(Trecho trecho) => new("GR305", "Pronto, a execução foi cancelada.", trecho);
}
