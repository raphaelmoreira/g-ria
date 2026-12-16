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

        return new(new Emissor().Emitir(programa), []);
    }

    private sealed class Emissor
    {
        private readonly List<Ordem> _código = [];
        private readonly List<OrigemDaOrdem> _origens = [];
        private readonly List<string> _nomes = [];
        private readonly Dictionary<string, int> _índicesDosNomes = new(StringComparer.Ordinal);
        private readonly List<object> _constantes = [];
        private readonly Dictionary<object, int> _índices = [];
        private readonly Stack<(List<int> Saídas, List<int> Continuações, int Tratadores)> _saídasDosLaços = new();
        private int _tratadores;

        public Bytecode Emitir(ProgramaResolvido programa)
        {
            var funções = new List<EntradaDeFunção>();
            foreach (var função in programa.Funções)
            {
                funções.Add(new(_código.Count, função.Aridade, função.QuantidadeDeLocais));
                Emitir(função.Corpo);
                Emitir(OpCódigo.VazaSemValor);
            }

            var início = _código.Count;
            Emitir(programa.Instruções);
            Emitir(OpCódigo.Fim);
            return new(programa.QuantidadeDeVariáveis, _constantes.AsReadOnly(), _código.AsReadOnly(),
                início, funções.AsReadOnly(), _nomes.AsReadOnly(), _origens.AsReadOnly());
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
                    case Blá blá:
                        EmitirExpressão(blá.Valor);
                        Emitir(OpCódigo.Blá, trecho: blá.Valor.Trecho);
                        break;
                    case SepáResolvido sepá:
                        EmitirSepá(sepá);
                        break;
                    case LaçoResolvido laço:
                        EmitirLaço(laço);
                        break;
                    case BrécaResolvido:
                        EmitirSaltoDoLaço(_saídasDosLaços.Peek().Saídas);
                        break;
                    case PulaEssaResolvido:
                        EmitirSaltoDoLaço(_saídasDosLaços.Peek().Continuações);
                        break;
                    case Chama chama:
                        EmitirExpressão(chama.Chamada);
                        break;
                    case VazaResolvido { Valor: { } valor }:
                        EmitirExpressão(valor);
                        Emitir(OpCódigo.Vaza);
                        break;
                    case VazaResolvido:
                        Emitir(OpCódigo.VazaSemValor);
                        break;
                    case CaiDentroResolvido caiDentro:
                        EmitirCaiDentro(caiDentro);
                        break;
                    case CelokoResolvido celoko:
                        EmitirExpressão(celoko.Mensagem);
                        Emitir(OpCódigo.Celoko, trecho: celoko.Trecho);
                        break;
                    default:
                        throw new InvalidOperationException($"Instrução resolvida inesperada: {instrução.GetType().Name}.");
                }
            }
        }

        private void EmitirGuarda(Guarda guarda)
        {
            EmitirExpressão(guarda.Valor);
            var código = (guarda.Destino.Global, guarda.Tipo) switch
            {
                (true, TipoAssim.Nem) => OpCódigo.Guarde,
                (true, TipoAssim.Mimimi) => OpCódigo.GuardeMimimi,
                (true, TipoAssim.Pingado) => OpCódigo.GuardePingado,
                (true, TipoAssim.Trocado) => OpCódigo.GuardeTrocado,
                (true, TipoAssim.Sérião) => OpCódigo.GuardeSérião,
                (true, TipoAssim.Penca) => OpCódigo.GuardePenca,
                (false, TipoAssim.Nem) => OpCódigo.GuardeLocal,
                (false, TipoAssim.Mimimi) => OpCódigo.GuardeMimimiLocal,
                (false, TipoAssim.Pingado) => OpCódigo.GuardePingadoLocal,
                (false, TipoAssim.Trocado) => OpCódigo.GuardeTrocadoLocal,
                (false, TipoAssim.Sérião) => OpCódigo.GuardeSériãoLocal,
                (false, TipoAssim.Penca) => OpCódigo.GuardePencaLocal,
                _ => throw new InvalidOperationException($"Tipo resolvido inesperado: {guarda.Tipo}.")
            };
            Emitir(código, guarda.Destino.Posição, guarda.Valor.Trecho);
        }

        private void EmitirSepá(SepáResolvido sepá)
        {
            EmitirExpressão(sepá.Condição);
            var seFalso = Emitir(OpCódigo.PuleSeFalso, trecho: sepá.Condição.Trecho);
            Emitir(sepá.Então);
            if (sepá.Dalinha.Count == 0)
            {
                FixarDestino(seFalso);
                return;
            }

            var fim = Emitir(OpCódigo.Pule);
            FixarDestino(seFalso);
            Emitir(sepá.Dalinha);
            FixarDestino(fim);
        }

        private void EmitirLaço(LaçoResolvido laço)
        {
            if (laço.Início is { } início)
                EmitirGuarda(início);

            var teste = _código.Count;
            EmitirExpressão(laço.Condição);
            var seFalso = Emitir(OpCódigo.PuleSeFalso, trecho: laço.Condição.Trecho);
            _saídasDosLaços.Push(([], [], _tratadores));
            Emitir(laço.Corpo);
            var (saídas, continuações, _) = _saídasDosLaços.Pop();
            foreach (var continuação in continuações)
                FixarDestino(continuação);
            if (laço.Passo is { } passo)
                EmitirGuarda(passo);
            Emitir(OpCódigo.Pule, teste);
            FixarDestino(seFalso);
            foreach (var saída in saídas)
                FixarDestino(saída);
        }

        private void EmitirSaltoDoLaço(List<int> destinos)
        {
            for (var i = _saídasDosLaços.Peek().Tratadores; i < _tratadores; i++)
                Emitir(OpCódigo.DesarmeTratador);
            destinos.Add(Emitir(OpCódigo.Pule));
        }

        private void EmitirCaiDentro(CaiDentroResolvido caiDentro)
        {
            var tratador = Emitir(caiDentro.SóBuracoNegro ? OpCódigo.ArmeTratadorBuracoNegro : OpCódigo.ArmeTratador,
                trecho: caiDentro.Trecho);
            _tratadores++;
            Emitir(caiDentro.Corpo);
            _tratadores--;
            Emitir(OpCódigo.DesarmeTratador);
            var fim = Emitir(OpCódigo.Pule);
            FixarDestino(tratador);
            if (caiDentro.Erro is { } erro)
                Emitir(erro.Global ? OpCódigo.GuardeMimimi : OpCódigo.GuardeMimimiLocal, erro.Posição);
            else
                Emitir(OpCódigo.Descarte);
            Emitir(caiDentro.DeuRuim);
            FixarDestino(fim);
        }

        private void EmitirExpressão(ExpressãoResolvida expressão)
        {
            var começo = _código.Count;
            foreach (var operação in expressão.Operações)
            {
                switch (operação)
                {
                    case Constante constante:
                        Emitir(OpCódigo.Empilhe, ÍndiceDaConstante(constante.Valor), operação.Trecho);
                        break;
                    case Carrega carrega:
                        Emitir(carrega.Endereço.Global ? OpCódigo.Carregue : OpCódigo.CarregueLocal,
                            carrega.Endereço.Posição, operação.Trecho, carrega.Nome);
                        break;
                    case Invoca invoca:
                        Emitir(invoca.DescartaResultado ? OpCódigo.ChameEDescarte : OpCódigo.Chame,
                            invoca.Função, operação.Trecho, invoca.Nome);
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
                        }, trecho: operação.Trecho);
                        break;
                    case CalculaUnária unária:
                        Emitir(unária.Tipo == TipoToken.Nem ? OpCódigo.Nem : OpCódigo.InvertaSinal,
                            trecho: operação.Trecho);
                        break;
                    case SaltaSe salto:
                        Emitir(salto.Valor ? OpCódigo.TantoFaz : OpCódigo.Grudado,
                            começo + salto.Destino, operação.Trecho);
                        break;
                    case ConfereSérião:
                        Emitir(OpCódigo.ConfiraSérião, trecho: operação.Trecho);
                        break;
                    case MontaPenca monta:
                        Emitir(OpCódigo.MontePenca, monta.Quantidade, operação.Trecho);
                        break;
                    case LêItem:
                        Emitir(OpCódigo.LeiaItem, trecho: operação.Trecho);
                        break;
                    case TrocaItem:
                        Emitir(OpCódigo.TroqueItem, trecho: operação.Trecho);
                        break;
                    case Tentos tentos:
                        Emitir(OpCódigo.Tentos, tentos.DescartaResultado ? 1 : 0, operação.Trecho);
                        break;
                    case Desembucha desembucha:
                        Emitir(OpCódigo.Desembucha, desembucha.DescartaResultado ? 1 : 0, operação.Trecho);
                        break;
                    case ViraPingado viraPingado:
                        Emitir(OpCódigo.ViraPingado, viraPingado.DescartaResultado ? 1 : 0, operação.Trecho);
                        break;
                    case BotaMais:
                        Emitir(OpCódigo.BotaMais, trecho: operação.Trecho);
                        break;
                    default:
                        throw new InvalidOperationException($"Operação resolvida inesperada: {operação.GetType().Name}.");
                }
            }
        }

        private int ÍndiceDaConstante(object valor)
        {
            if (!_índices.TryGetValue(valor, out var índice))
            {
                índice = _constantes.Count;
                _constantes.Add(valor);
                _índices.Add(valor, índice);
            }
            return índice;
        }

        private int Emitir(OpCódigo código, int operando = 0, Trecho trecho = default, string? nome = null)
        {
            var índiceDoNome = -1;
            if (nome is not null && !_índicesDosNomes.TryGetValue(nome, out índiceDoNome))
            {
                índiceDoNome = _nomes.Count;
                _nomes.Add(nome);
                _índicesDosNomes.Add(nome, índiceDoNome);
            }
            var posição = _código.Count;
            _código.Add(new(código, operando));
            _origens.Add(new(trecho, índiceDoNome));
            return posição;
        }

        private void FixarDestino(int posição) =>
            _código[posição] = _código[posição] with { Operando = _código.Count };
    }
}
