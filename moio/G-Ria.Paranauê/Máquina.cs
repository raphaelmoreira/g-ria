using System.Text;
using G_ria.Xodó.Basicão;

namespace G_ria.Paranauê;

public static class Máquina
{
    private static readonly Trecho TrechoDoArtefato = new(new(0, 1, 1), new(0, 1, 1));

    public static ResultadoDaLetra Rode(Bytecode bytecode, ISaída? saída = null) =>
        Rode(bytecode, saída, new());

    public static ResultadoDaLetra Rode(
        Bytecode bytecode, ISaída? saída, OpçõesDeExecução opções, CancellationToken cancelamento = default,
        IEntrada? entrada = null)
    {
        ArgumentNullException.ThrowIfNull(bytecode);
        ArgumentNullException.ThrowIfNull(opções);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(opções.LimiteDeInstruções);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(opções.LimiteDeTexto);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(opções.LimiteDeAlocaçãoDePencas);

        return new Execução(bytecode, saída, entrada, opções, cancelamento).Rodar();
    }

    private sealed record TextoJunto(object Esquerda, object Direita, int Tamanho);
    private sealed record Quadro(int EndereçoDeVolta, int BaseDaPilha, bool DescartaResultado,
        Dictionary<int, object> Locais);
    private readonly record struct Tratador(int Destino, int ProfundidadeDeChamadas, int BaseDaPilha, bool SóBuracoNegro);

    private sealed class Execução(
        Bytecode bytecode, ISaída? saída, IEntrada? entrada, OpçõesDeExecução opções, CancellationToken cancelamento)
    {
        private readonly Stack<object> _pilha = new();
        private readonly OrçamentoDePencas _orçamentoDePencas = new(opções.LimiteDeAlocaçãoDePencas);
        private readonly Dictionary<int, object> _globais = new();
        private readonly Stack<Quadro> _chamadas = new();
        private readonly Stack<Tratador> _tratadores = new();
        private readonly List<string> _linhas = [];
        private object? _resultado;

        public ResultadoDaLetra Rodar()
        {
            var restantes = opções.LimiteDeInstruções;
            var posição = bytecode.Início;
            var trecho = TrechoDoArtefato;
            while (true)
            {
                try
                {
                    while (true)
                    {
                        ConferirCancelamento();
                        if (restantes-- == 0)
                            throw new Falha("GR304", "Vixe, a execução bateu no limite de instruções.", TrechoDoArtefato,
                                capturável: false);

                        var origem = Origem(posição);
                        trecho = origem.Trecho;
                        var (código, operando) = bytecode.Código[posição++];
                        switch (código)
                        {
                            case OpCódigo.Fim:
                                return new(_resultado switch
                                {
                                    string texto => new Vareiável { Mimimi = texto },
                                    long inteiro => new Vareiável { Pingado = inteiro },
                                    decimal trocado => new Vareiável { Trocado = trocado },
                                    bool booleano => new Vareiável { Sérião = booleano },
                                    Penca lista => new Vareiável { Penca = lista },
                                    _ => null
                                }, _linhas.AsReadOnly(), []);
                            case OpCódigo.Empilhe:
                                var constante = bytecode.Constantes[operando];
                                if (constante is string literal)
                                    ConferirTamanhoDoTexto(literal.Length);
                                _pilha.Push(constante);
                                break;
                            case OpCódigo.Carregue:
                            case OpCódigo.CarregueLocal:
                                var memória = código == OpCódigo.Carregue ? _globais : _chamadas.Peek().Locais;
                                if (!memória.TryGetValue(operando, out var armazenado))
                                    throw new Falha("GR201", origem.Nome < 0
                                        ? $"Uai, a variável no compartimento {operando} ainda não foi definida."
                                        : $"Uai, a variável ‘{bytecode.Nomes[origem.Nome]}’ ainda não foi definida.");
                                _pilha.Push(armazenado);
                                break;
                            case OpCódigo.Guarde:
                            case OpCódigo.GuardeMimimi:
                            case OpCódigo.GuardePingado:
                            case OpCódigo.GuardeTrocado:
                            case OpCódigo.GuardeSérião:
                            case OpCódigo.GuardePenca:
                                Guardar(código, operando, _globais);
                                break;
                            case OpCódigo.GuardeLocal:
                            case OpCódigo.GuardeMimimiLocal:
                            case OpCódigo.GuardePingadoLocal:
                            case OpCódigo.GuardeTrocadoLocal:
                            case OpCódigo.GuardeSériãoLocal:
                            case OpCódigo.GuardePencaLocal:
                                Guardar(código, operando, _chamadas.Peek().Locais);
                                break;
                            case OpCódigo.Chame:
                            case OpCódigo.ChameEDescarte:
                                posição = Chamar(operando, posição, código == OpCódigo.ChameEDescarte, origem);
                                break;
                            case OpCódigo.Vaza:
                            case OpCódigo.VazaSemValor:
                                posição = Retornar(código == OpCódigo.Vaza ? Retirar() : null);
                                break;
                            case OpCódigo.ArmeTratador:
                            case OpCódigo.ArmeTratadorBuracoNegro:
                                _tratadores.Push(new(operando, _chamadas.Count, _pilha.Count,
                                    código == OpCódigo.ArmeTratadorBuracoNegro));
                                break;
                            case OpCódigo.DesarmeTratador:
                                if (_tratadores.Count == 0 || _tratadores.Peek().ProfundidadeDeChamadas != _chamadas.Count)
                                    throw new InvalidDataException("Opa, o .griac tentou desarmar um tratador que não existe.");
                                _tratadores.Pop();
                                break;
                            case OpCódigo.Celoko:
                                var lançado = Retirar();
                                ExigirTipo(lançado, TipoAssim.Mimimi);
                                var mensagem = Texto(lançado);
                                throw new Falha(Interpretador.Exceção(mensagem, trecho), mensagem);
                            case OpCódigo.Descarte:
                                Retirar();
                                break;
                            case OpCódigo.MontePenca:
                                if (operando > ValoresNoQuadro)
                                    throw PilhaVazia();
                                if (!_orçamentoDePencas.ReserveLista(operando))
                                    throw new Falha(OrçamentoDePencas.Estouro(trecho), capturável: false);
                                var itens = new object[operando];
                                for (var i = itens.Length - 1; i >= 0; i--)
                                    itens[i] = MaterializarItem(Retirar(), trecho);
                                _pilha.Push(new Penca(itens));
                                break;
                            case OpCódigo.LeiaItem:
                                var índiceLido = Retirar();
                                var lida = Lista(Retirar());
                                _pilha.Push(lida[Índice(lida, índiceLido)]);
                                break;
                            case OpCódigo.TroqueItem:
                                var novo = Retirar();
                                var índiceTrocado = Retirar();
                                var alterada = Lista(Retirar());
                                alterada.Trocar(Índice(alterada, índiceTrocado), MaterializarItem(novo, trecho));
                                if (_chamadas.Count == 0)
                                    _resultado = null;
                                break;
                            case OpCódigo.Tentos:
                                var quantidade = Lista(Retirar()).Count;
                                if (operando == 0)
                                    _pilha.Push((long)quantidade);
                                else if (_chamadas.Count == 0)
                                    _resultado = null;
                                break;
                            case OpCódigo.Desembucha:
                                var pergunta = Retirar();
                                ExigirTipo(pergunta, TipoAssim.Mimimi);
                                var resposta = entrada?.LerLinha(Texto(pergunta)) ?? "";
                                ConferirCancelamento();
                                ConferirTamanhoDoTexto(resposta.Length);
                                if (operando == 0)
                                    _pilha.Push(resposta);
                                else if (_chamadas.Count == 0)
                                    _resultado = null;
                                break;
                            case OpCódigo.ViraPingado:
                                var mimimi = Retirar();
                                ExigirTipo(mimimi, TipoAssim.Mimimi);
                                if (Interpretador.ConverterEmPingado(Texto(mimimi), trecho,
                                        opções.LimiteDeTexto, out var pingado) is { } erro)
                                    throw new Falha(erro);
                                if (operando == 0)
                                    _pilha.Push(pingado);
                                else if (_chamadas.Count == 0)
                                    _resultado = null;
                                break;
                            case OpCódigo.BotaMais:
                                var extra = Retirar();
                                var destino = Lista(Retirar());
                                if (!_orçamentoDePencas.ReserveItem())
                                    throw new Falha(OrçamentoDePencas.Estouro(trecho), capturável: false);
                                destino.Adicionar(MaterializarItem(extra, trecho));
                                if (_chamadas.Count == 0)
                                    _resultado = null;
                                break;
                            case OpCódigo.Blá:
                                var valor = Retirar();
                                string linha;
                                if (valor is decimal número)
                                {
                                    linha = Conta.Formatar(número);
                                    ConferirTamanhoDoTexto(linha.Length);
                                }
                                else
                                {
                                    ExigirTipo(valor, TipoAssim.Mimimi);
                                    linha = Texto(valor);
                                }
                                _linhas.Add(linha);
                                saída?.EscreverLinha(linha);
                                if (_chamadas.Count == 0)
                                    _resultado = null;
                                ConferirCancelamento();
                                break;
                            case OpCódigo.InvertaSinal:
                                var sinal = Retirar();
                                _pilha.Push(Conta.InverterSinal(Conta.ÉNúmero(sinal) ? sinal : Inteiro(sinal), trecho));
                                break;
                            case OpCódigo.Nem:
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
                                _pilha.Push(Calcular(código, esquerda, direita, trecho));
                                break;
                            case OpCódigo.Pule:
                                posição = operando;
                                break;
                            case OpCódigo.PuleSeFalso:
                                if (!Booleano(Retirar()))
                                    posição = operando;
                                break;
                            case OpCódigo.Grudado:
                            case OpCódigo.TantoFaz:
                                if (Booleano(Espiar()) == (código == OpCódigo.TantoFaz))
                                    posição = operando;
                                else
                                    _pilha.Pop();
                                break;
                            case OpCódigo.ConfiraSérião:
                                Booleano(Espiar());
                                break;
                            default:
                                throw new InvalidDataException($"Uai, não conheço a ordem {(byte)código} do .griac.");
                        }
                    }
                }
                catch (Falha falha)
                {
                    if (!falha.Capturável || !EncontrarTratador(falha, out var tratador))
                        return new(null, _linhas.AsReadOnly(), [new(falha.Código, falha.Message, falha.Trecho ?? trecho)]);
                    while (_chamadas.Count > tratador.ProfundidadeDeChamadas)
                        _chamadas.Pop();
                    while (_pilha.Count > tratador.BaseDaPilha)
                        _pilha.Pop();
                    _pilha.Push(falha.MensagemDeCaptura);
                    posição = tratador.Destino;
                }
            }
        }

        private bool EncontrarTratador(Falha falha, out Tratador tratador)
        {
            while (_tratadores.TryPop(out tratador))
                if (!tratador.SóBuracoNegro || falha is BuracoNegro)
                    return true;
            return false;
        }

        private OrigemDaOrdem Origem(int posição)
        {
            if (bytecode.Origens.Count == 0)
                return new(TrechoDoArtefato, -1);
            var origem = bytecode.Origens[posição];
            return origem.Trecho == default ? origem with { Trecho = TrechoDoArtefato } : origem;
        }

        private int Chamar(int índice, int volta, bool descartaResultado, OrigemDaOrdem origem)
        {
            if (_chamadas.Count == Interpretador.LimiteDeChamadas)
                throw new Falha(Interpretador.ChamadasDemais(bytecode.Nomes[origem.Nome], origem.Trecho));

            var função = bytecode.Funções[índice];
            if (função.Aridade > ValoresNoQuadro)
                throw PilhaVazia();

            var locais = new Dictionary<int, object>();
            for (var i = função.Aridade - 1; i >= 0; i--)
                locais.Add(i, Retirar());
            _chamadas.Push(new(volta, _pilha.Count, descartaResultado, locais));
            return função.Início;
        }

        private int Retornar(object? valor)
        {
            while (_tratadores.TryPeek(out var tratador) && tratador.ProfundidadeDeChamadas == _chamadas.Count)
                _tratadores.Pop();
            var quadro = _chamadas.Pop();
            if (_pilha.Count != quadro.BaseDaPilha)
                throw new InvalidDataException("Opa, sobrou valor na pilha da função do .griac.");
            if (!quadro.DescartaResultado)
            {
                if (valor is null)
                {
                    var origem = Origem(quadro.EndereçoDeVolta - 1);
                    throw new Falha(Interpretador.SemRetorno(bytecode.Nomes[origem.Nome], origem.Trecho));
                }
                _pilha.Push(valor);
            }
            else if (_chamadas.Count == 0)
            {
                _resultado = null;
            }
            return quadro.EndereçoDeVolta;
        }

        private int ValoresNoQuadro => _pilha.Count - (_chamadas.TryPeek(out var quadro) ? quadro.BaseDaPilha : 0);

        private object Retirar() => ValoresNoQuadro > 0 ? _pilha.Pop() : throw PilhaVazia();

        private object Espiar() => ValoresNoQuadro > 0 ? _pilha.Peek() : throw PilhaVazia();

        private static InvalidDataException PilhaVazia() =>
            new("Uai, tem ordem no .griac querendo tirar valor de uma pilha vazia.");

        private void Guardar(OpCódigo código, int compartimento, Dictionary<int, object> memória)
        {
            var valor = Retirar();
            var tipo = código switch
            {
                OpCódigo.GuardeMimimi or OpCódigo.GuardeMimimiLocal => TipoAssim.Mimimi,
                OpCódigo.GuardePingado or OpCódigo.GuardePingadoLocal => TipoAssim.Pingado,
                OpCódigo.GuardeTrocado or OpCódigo.GuardeTrocadoLocal => TipoAssim.Trocado,
                OpCódigo.GuardeSérião or OpCódigo.GuardeSériãoLocal => TipoAssim.Sérião,
                OpCódigo.GuardePenca or OpCódigo.GuardePencaLocal => TipoAssim.Penca,
                _ => TipoAssim.Nem
            };
            if (tipo != TipoAssim.Nem)
                ExigirTipo(valor, tipo);
            if (valor is TextoJunto)
                valor = Texto(valor);
            memória[compartimento] = valor;
            if (_chamadas.Count == 0)
                _resultado = valor;
        }

        private object Calcular(OpCódigo código, object esquerda, object direita, Trecho trecho)
        {
            if (Conta.ÉNúmero(esquerda) && Conta.ÉNúmero(direita))
                return Conta.Calcular(código switch
                {
                    OpCódigo.Some => TipoToken.Mais,
                    OpCódigo.Subtraia => TipoToken.Menos,
                    OpCódigo.Multiplique => TipoToken.Vezes,
                    OpCódigo.Divida => TipoToken.Dividido,
                    OpCódigo.Igual => TipoToken.IgualIgual,
                    OpCódigo.Diferente => TipoToken.Diferente,
                    OpCódigo.Menor => TipoToken.Menor,
                    OpCódigo.MenorOuIgual => TipoToken.MenorOuIgual,
                    OpCódigo.Maior => TipoToken.Maior,
                    OpCódigo.MaiorOuIgual => TipoToken.MaiorOuIgual,
                    _ => throw new InvalidOperationException()
                }, esquerda, direita, trecho);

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

            if (!Conta.ÉNúmero(esquerda))
                ExigirTipo(esquerda, TipoAssim.Pingado);
            ExigirTipo(direita, tipo);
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

        private static Penca Lista(object valor)
        {
            ExigirTipo(valor, TipoAssim.Penca);
            return (Penca)valor;
        }

        private static int Índice(Penca lista, object valor)
        {
            var índice = Inteiro(valor);
            if (!lista.TemÍndice(índice))
                throw new Falha("GR310", Penca.RecadoDeÍndice(índice));
            return (int)índice;
        }

        private object MaterializarItem(object valor, Trecho trecho)
        {
            ConferirCancelamento();
            if (valor is string or TextoJunto && !_orçamentoDePencas.ReserveTexto(TamanhoDoTexto(valor)))
                throw new Falha(OrçamentoDePencas.Estouro(trecho), capturável: false);
            return valor is TextoJunto ? Texto(valor) : valor;
        }

        private static bool Booleano(object valor)
        {
            ExigirTipo(valor, TipoAssim.Sérião);
            return (bool)valor;
        }

        private static int TamanhoDoTexto(object valor) => valor is string texto ? texto.Length : ((TextoJunto)valor).Tamanho;

        private void ConferirTamanhoDoTexto(long tamanho)
        {
            if (tamanho > opções.LimiteDeTexto)
                throw new Falha("GR306", "Vixe, esse Mimimi passou do limite de tamanho.", capturável: false);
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
                throw new Falha(Interpretador.Cancelado(TrechoDoArtefato), capturável: false);
        }
    }
}
