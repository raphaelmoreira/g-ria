using System.Text;
using G_ria.Xodó.Basicão;

namespace G_ria.Paranauê;

public static class Máquina
{
    private static readonly Trecho TrechoDoArtefato = new(new(0, 1, 1), new(0, 1, 1));

    public static ResultadoDaLetra Rode(Bytecode bytecode, ISaída? saída = null) =>
        Rode(bytecode, saída, new());

    public static ResultadoDaLetra Rode(
        Bytecode bytecode, ISaída? saída, OpçõesDeExecução opções, CancellationToken cancelamento = default)
    {
        ArgumentNullException.ThrowIfNull(bytecode);
        ArgumentNullException.ThrowIfNull(opções);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(opções.LimiteDeInstruções);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(opções.LimiteDeTexto);

        return new Execução(bytecode, saída, opções, cancelamento).Rodar();
    }

    private sealed class Falha(string código, string mensagem) : Exception(mensagem)
    {
        public Diagnóstico Diagnóstico { get; } = new(código, mensagem, TrechoDoArtefato);
    }

    private sealed record TextoJunto(object Esquerda, object Direita, int Tamanho);

    private sealed class Execução(
        Bytecode bytecode, ISaída? saída, OpçõesDeExecução opções, CancellationToken cancelamento)
    {
        private readonly Stack<object> _pilha = new();
        private readonly Dictionary<int, object> _compartimentos = new();
        private readonly List<string> _linhas = [];
        private object? _resultado;

        public ResultadoDaLetra Rodar()
        {
            var restantes = opções.LimiteDeInstruções;
            var posição = 0;
            try
            {
                while (true)
                {
                    ConferirCancelamento();
                    if (restantes-- == 0)
                        throw new Falha("GR304", "Vixe, a execução bateu no limite de instruções.");

                    var (código, operando) = bytecode.Código[posição++];
                    switch (código)
                    {
                        case OpCódigo.Fim:
                            return new(_resultado switch
                            {
                                string texto => new Vareiável { Mimimi = texto },
                                long inteiro => new Vareiável { Pingado = inteiro },
                                bool booleano => new Vareiável { Bão = booleano },
                                _ => null
                            }, _linhas.AsReadOnly(), []);
                        case OpCódigo.Empilhe:
                            var constante = bytecode.Constantes[operando];
                            if (constante is string literal)
                                ConferirTamanhoDoTexto(literal.Length);
                            _pilha.Push(constante);
                            break;
                        case OpCódigo.Carregue:
                            if (!_compartimentos.TryGetValue(operando, out var armazenado))
                                throw new Falha("GR201", $"Uai, a variável no compartimento {operando} ainda não foi definida.");
                            _pilha.Push(armazenado);
                            break;
                        case OpCódigo.Guarde:
                        case OpCódigo.GuardeMimimi:
                        case OpCódigo.GuardePingado:
                        case OpCódigo.GuardeBão:
                            Guardar(código, operando);
                            break;
                        case OpCódigo.Blá:
                            var valor = Retirar();
                            ExigirTipo(valor, TipoAssim.Mimimi);
                            var linha = Texto(valor);
                            _linhas.Add(linha);
                            saída?.EscreverLinha(linha);
                            _resultado = null;
                            ConferirCancelamento();
                            break;
                        case OpCódigo.InvertaSinal:
                            _pilha.Push(InverterSinal(Retirar()));
                            break;
                        case OpCódigo.Negue:
                            _pilha.Push(!Booleano(Retirar()));
                            break;
                        case OpCódigo.Some:
                        case OpCódigo.Subtraia:
                        case OpCódigo.Multiplique:
                        case OpCódigo.Divida:
                        case OpCódigo.Igual:
                        case OpCódigo.Diferente:
                        case OpCódigo.Menor:
                        case OpCódigo.MenorOuIgual:
                        case OpCódigo.Maior:
                        case OpCódigo.MaiorOuIgual:
                            var direita = Retirar();
                            var esquerda = Retirar();
                            _pilha.Push(Calcular(código, esquerda, direita));
                            break;
                        case OpCódigo.Pule:
                            posição = operando;
                            break;
                        case OpCódigo.PuleSeFalso:
                            if (!Booleano(Retirar()))
                                posição = operando;
                            break;
                        case OpCódigo.CurtoSeFalso:
                        case OpCódigo.CurtoSeVerdadeiro:
                            if (Booleano(Espiar()) == (código == OpCódigo.CurtoSeVerdadeiro))
                                posição = operando;
                            else
                                _pilha.Pop();
                            break;
                        case OpCódigo.ConfiraBão:
                            Booleano(Espiar());
                            break;
                        default:
                            throw new InvalidDataException($"Uai, não conheço a ordem {(byte)código} do .griac.");
                    }
                }
            }
            catch (Falha falha)
            {
                return new(null, _linhas.AsReadOnly(), [falha.Diagnóstico]);
            }
        }

        private object Retirar() => _pilha.TryPop(out var valor) ? valor : throw PilhaVazia();

        private object Espiar() => _pilha.TryPeek(out var valor) ? valor : throw PilhaVazia();

        private static InvalidDataException PilhaVazia() =>
            new("Uai, tem ordem no .griac querendo tirar valor de uma pilha vazia.");

        private void Guardar(OpCódigo código, int compartimento)
        {
            var valor = Retirar();
            var tipo = código switch
            {
                OpCódigo.GuardeMimimi => TipoAssim.Mimimi,
                OpCódigo.GuardePingado => TipoAssim.Pingado,
                OpCódigo.GuardeBão => TipoAssim.Bão,
                _ => TipoAssim.Nem
            };
            if (tipo != TipoAssim.Nem)
                ExigirTipo(valor, tipo);
            if (valor is TextoJunto)
                valor = Texto(valor);
            _compartimentos[compartimento] = valor;
            _resultado = valor;
        }

        private object Calcular(OpCódigo código, object esquerda, object direita)
        {
            var tipo = TipoDe(esquerda);
            if (código is OpCódigo.Igual or OpCódigo.Diferente)
            {
                ExigirTipo(direita, tipo);
                var iguais = tipo == TipoAssim.Mimimi
                    ? string.Equals(Texto(esquerda), Texto(direita), StringComparison.Ordinal)
                    : esquerda.Equals(direita);
                return código == OpCódigo.Igual ? iguais : !iguais;
            }

            if (código == OpCódigo.Some && tipo == TipoAssim.Mimimi)
            {
                ExigirTipo(direita, tipo);
                var tamanhoEsquerda = TamanhoDoTexto(esquerda);
                var tamanhoDireita = TamanhoDoTexto(direita);
                if (tamanhoEsquerda == 0)
                    return direita;
                if (tamanhoDireita == 0)
                    return esquerda;
                var tamanho = (long)tamanhoEsquerda + tamanhoDireita;
                ConferirTamanhoDoTexto(tamanho);
                return new TextoJunto(esquerda, direita, (int)tamanho);
            }

            var a = Inteiro(esquerda);
            var b = Inteiro(direita);
            try
            {
                return código switch
                {
                    OpCódigo.Some => checked(a + b),
                    OpCódigo.Subtraia => checked(a - b),
                    OpCódigo.Multiplique => checked(a * b),
                    OpCódigo.Divida => b != 0 ? checked(a / b)
                        : throw new Falha("GR301", "Opa, não dá pra dividir por zero."),
                    OpCódigo.Menor => a < b,
                    OpCódigo.MenorOuIgual => a <= b,
                    OpCódigo.Maior => a > b,
                    OpCódigo.MaiorOuIgual => a >= b,
                    _ => throw new InvalidOperationException()
                };
            }
            catch (OverflowException)
            {
                throw Estouro();
            }
        }

        private static long InverterSinal(object valor)
        {
            try
            {
                return checked(-Inteiro(valor));
            }
            catch (OverflowException)
            {
                throw Estouro();
            }
        }

        private static Falha Estouro() => new("GR302", "Vixe, a conta estourou o tamanho de um Pingado.");

        private static TipoAssim TipoDe(object valor) => valor switch
        {
            long => TipoAssim.Pingado,
            bool => TipoAssim.Bão,
            _ => TipoAssim.Mimimi
        };

        private static void ExigirTipo(object valor, TipoAssim esperado)
        {
            var encontrado = TipoDe(valor);
            if (encontrado != esperado)
                throw new Falha("GR303", $"Uai, aqui era pra ser {esperado}, mas veio {encontrado}.");
        }

        private static long Inteiro(object valor)
        {
            ExigirTipo(valor, TipoAssim.Pingado);
            return (long)valor;
        }

        private static bool Booleano(object valor)
        {
            ExigirTipo(valor, TipoAssim.Bão);
            return (bool)valor;
        }

        private static int TamanhoDoTexto(object valor) => valor is string texto ? texto.Length : ((TextoJunto)valor).Tamanho;

        private void ConferirTamanhoDoTexto(long tamanho)
        {
            if (tamanho > opções.LimiteDeTexto)
                throw new Falha("GR306", "Vixe, esse Mimimi passou do limite de tamanho.");
        }

        private string Texto(object valor)
        {
            if (valor is string texto)
                return texto;

            var partes = new Stack<object>();
            var linha = new StringBuilder();
            partes.Push(valor);
            while (partes.TryPop(out var parte))
            {
                ConferirCancelamento();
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

        private void ConferirCancelamento()
        {
            if (cancelamento.IsCancellationRequested)
                throw new Falha("GR305", "Pronto, a execução foi cancelada.");
        }
    }
}
