using G_ria.Xodó.Basicão;

namespace G_ria.Paranauê;

public sealed record ResultadoDaCompilação(Bytecode? Artefato, IReadOnlyList<Diagnóstico> Diagnósticos);

public static class Compilador
{
    public static ResultadoDaCompilação Compile(string papagaiada)
    {
        var (análise, programa) = Pasquale.Preparar(papagaiada);
        if (programa is null)
            return new(null, análise.Diagnósticos);

        if (programa.Funções.Count != 0)
        {
            var nome = análise.Programa.Instruções.OfType<Função>().First().Nome;
            return new(null, [new("GR401", $"Calma aí, o Paranauê ainda não compila funções do usuário como ‘{nome.Grafia}’ (nem ‘devolve’).",
                nome.Trecho)]);
        }

        return new(new Emissor().Emitir(programa), []);
    }

    private sealed class Emissor
    {
        private readonly List<Ordem> _código = [];
        private readonly List<object> _constantes = [];
        private readonly Dictionary<object, int> _índices = [];
        private readonly Stack<List<int>> _saídasDosLaços = new();

        public Bytecode Emitir(ProgramaResolvido programa)
        {
            Emitir(programa.Instruções);
            Emitir(OpCódigo.Fim);
            return new(programa.QuantidadeDeVariáveis, _constantes.AsReadOnly(), _código.AsReadOnly());
        }

        private void Emitir(IReadOnlyList<InstruçãoResolvida> instruções)
        {
            foreach (var instrução in instruções)
            {
                switch (instrução)
                {
                    case Guarda guarda:
                        EmitirGuarda(guarda);
                        break;
                    case Escreve escreve:
                        EmitirExpressão(escreve.Valor);
                        Emitir(OpCódigo.Blá);
                        break;
                    case Decide decide:
                        EmitirDecisão(decide);
                        break;
                    case Repete repete:
                        EmitirLaço(repete);
                        break;
                    case Interrompe:
                        _saídasDosLaços.Peek().Add(Emitir(OpCódigo.Pule));
                        break;
                    default:
                        throw new InvalidOperationException($"Instrução resolvida inesperada: {instrução.GetType().Name}.");
                }
            }
        }

        private void EmitirGuarda(Guarda guarda)
        {
            EmitirExpressão(guarda.Valor);
            var código = guarda.Tipo switch
            {
                TipoAssim.Nem => OpCódigo.Guarde,
                TipoAssim.Mimimi => OpCódigo.GuardeMimimi,
                TipoAssim.Pingado => OpCódigo.GuardePingado,
                TipoAssim.Bão => OpCódigo.GuardeBão,
                _ => throw new InvalidOperationException($"Tipo resolvido inesperado: {guarda.Tipo}.")
            };
            Emitir(código, guarda.Destino.Posição);
        }

        private void EmitirDecisão(Decide decide)
        {
            EmitirExpressão(decide.Condição);
            var seFalso = Emitir(OpCódigo.PuleSeFalso);
            Emitir(decide.Então);
            if (decide.Senão.Count == 0)
            {
                FixarDestino(seFalso);
                return;
            }

            var fim = Emitir(OpCódigo.Pule);
            FixarDestino(seFalso);
            Emitir(decide.Senão);
            FixarDestino(fim);
        }

        private void EmitirLaço(Repete repete)
        {
            if (repete.Início is { } início)
                EmitirGuarda(início);

            var teste = _código.Count;
            EmitirExpressão(repete.Condição);
            var seFalso = Emitir(OpCódigo.PuleSeFalso);
            _saídasDosLaços.Push([]);
            Emitir(repete.Corpo);
            if (repete.Passo is { } passo)
                EmitirGuarda(passo);
            Emitir(OpCódigo.Pule, teste);
            FixarDestino(seFalso);
            foreach (var saída in _saídasDosLaços.Pop())
                FixarDestino(saída);
        }

        private void EmitirExpressão(ExpressãoResolvida expressão)
        {
            var começo = _código.Count;
            foreach (var operação in expressão.Operações)
            {
                switch (operação)
                {
                    case Constante constante:
                        if (!_índices.TryGetValue(constante.Valor, out var índice))
                        {
                            índice = _constantes.Count;
                            _constantes.Add(constante.Valor);
                            _índices.Add(constante.Valor, índice);
                        }
                        Emitir(OpCódigo.Empilhe, índice);
                        break;
                    case Carrega carrega:
                        Emitir(OpCódigo.Carregue, carrega.Endereço.Posição);
                        break;
                    case Calcula calcula:
                        Emitir(calcula.Tipo switch
                        {
                            TipoToken.Mais => OpCódigo.Some,
                            TipoToken.Menos => OpCódigo.Subtraia,
                            TipoToken.Vezes => OpCódigo.Multiplique,
                            TipoToken.Dividido => OpCódigo.Divida,
                            TipoToken.IgualIgual => OpCódigo.Igual,
                            TipoToken.Diferente => OpCódigo.Diferente,
                            TipoToken.Menor => OpCódigo.Menor,
                            TipoToken.MenorOuIgual => OpCódigo.MenorOuIgual,
                            TipoToken.Maior => OpCódigo.Maior,
                            TipoToken.MaiorOuIgual => OpCódigo.MaiorOuIgual,
                            _ => throw new InvalidOperationException($"Operador binário inesperado: {calcula.Tipo}.")
                        });
                        break;
                    case CalculaUnária unária:
                        Emitir(unária.Tipo == TipoToken.Não ? OpCódigo.Negue : OpCódigo.InvertaSinal);
                        break;
                    case SaltaSe salto:
                        Emitir(salto.Valor ? OpCódigo.CurtoSeVerdadeiro : OpCódigo.CurtoSeFalso,
                            começo + salto.Destino);
                        break;
                    case ConfereBão:
                        Emitir(OpCódigo.ConfiraBão);
                        break;
                    default:
                        throw new InvalidOperationException($"Operação resolvida inesperada: {operação.GetType().Name}.");
                }
            }
        }

        private int Emitir(OpCódigo código, int operando = 0)
        {
            var posição = _código.Count;
            _código.Add(new(código, operando));
            return posição;
        }

        private void FixarDestino(int posição) =>
            _código[posição] = _código[posição] with { Operando = _código.Count };
    }
}
