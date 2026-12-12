namespace G_ria.Xodó.Basicão;

public sealed record ResultadoSintático(Programa Programa, IReadOnlyList<Diagnóstico> Diagnósticos);

public static class Parser
{
    public static ResultadoSintático Ler(ResultadoLéxico léxico) => new Leitura(léxico).Ler();

    private sealed class Leitura(ResultadoLéxico léxico)
    {
        private const int LimiteDeExpressõesAninhadas = 256;
        private readonly List<Diagnóstico> _diagnósticos = [.. léxico.Diagnósticos];
        private int _cursor;
        private int _profundidade;
        private Token Atual => léxico.Tokens[_cursor];
        private Token Anterior => léxico.Tokens[_cursor - 1];
        private TipoToken PróximoTipo => léxico.Tokens[Math.Min(_cursor + 1, léxico.Tokens.Count - 1)].Tipo;

        public ResultadoSintático Ler()
        {
            var instruções = new List<Instrução>();
            while (Atual.Tipo != TipoToken.Fim)
            {
                var início = _cursor;
                try
                {
                    instruções.Add(LerInstrução());
                }
                catch (SintaxeInválida erro)
                {
                    if (_cursor == início)
                        Avançar();
                    while (Atual.Tipo is not (TipoToken.Fim or TipoToken.PontoEVírgula) &&
                           (erro.AninhamentoDemais || !ComeçaInstrução()))
                        Avançar();
                    if (Atual.Tipo == TipoToken.PontoEVírgula)
                        Avançar();
                }
            }

            var inícioPrograma = instruções.Count > 0 ? instruções[0].Trecho.Início : Atual.Trecho.Início;
            return new(new(instruções.AsReadOnly(), new(inícioPrograma, Atual.Trecho.Fim)),
                _diagnósticos.OrderBy(d => d.Trecho.Início.Deslocamento).ToList().AsReadOnly());
        }

        private Instrução LerInstrução()
        {
            var início = Atual.Trecho.Início;
            var declaração = Atual.Tipo == TipoToken.Mimimi;
            if (declaração)
                Avançar();
            var nome = Exigir(TipoToken.Nome, "GR102", "Cadê o nome dessa instrução?");

            if (!declaração && Atual.Tipo == TipoToken.AbreParêntese)
            {
                var chamada = LerChamada(nome);
                return new ChamadaComoInstrução(chamada, new(início, FecharInstrução()));
            }

            Exigir(TipoToken.Igual, "GR103", "Opa, faltou ‘=’ antes do valor.");
            var expressão = LerExpressão();
            var trecho = new Trecho(início, FecharInstrução());
            return declaração ? new Declaração(nome, expressão, trecho) : new Atribuição(nome, expressão, trecho);
        }

        private Posição FecharInstrução()
        {
            if (Atual.Tipo == TipoToken.PontoEVírgula)
                return Avançar().Trecho.Fim;

            var fim = Anterior.Trecho.Fim;
            _diagnósticos.Add(new("GR101", "Opa, faltou ‘;’ no fim desta instrução.", new(fim, fim)));
            while (Atual.Tipo is not (TipoToken.Fim or TipoToken.PontoEVírgula) && !ComeçaInstrução())
                Avançar();
            if (Atual.Tipo == TipoToken.PontoEVírgula)
                Avançar();
            return fim;
        }

        private Expressão LerExpressão()
        {
            if (_profundidade == LimiteDeExpressõesAninhadas)
            {
                _diagnósticos.Add(new("GR106", "Vixe, tem expressão demais uma dentro da outra.", Atual.Trecho));
                throw new SintaxeInválida(aninhamentoDemais: true);
            }

            _profundidade++;
            try
            {
                var esquerda = LerPrimário();
                while (Atual.Tipo == TipoToken.Mais)
                {
                    Avançar();
                    var direita = LerPrimário();
                    esquerda = new Concatenação(esquerda, direita, new(esquerda.Trecho.Início, direita.Trecho.Fim));
                }
                return esquerda;
            }
            finally
            {
                _profundidade--;
            }
        }

        private Expressão LerPrimário()
        {
            switch (Atual.Tipo)
            {
                case TipoToken.Texto:
                    var texto = Avançar();
                    return new LiteralTexto(texto.Valor!, texto.Trecho);
                case TipoToken.Nome:
                    var nome = Avançar();
                    return Atual.Tipo == TipoToken.AbreParêntese ? LerChamada(nome) : new LeituraNome(nome);
                case TipoToken.AbreParêntese:
                    var início = Avançar().Trecho.Início;
                    var conteúdo = LerExpressão();
                    return new Parênteses(conteúdo, new(início, FecharParêntese().Trecho.Fim));
                default:
                    _diagnósticos.Add(new("GR104", "Uai, esperava um texto, nome ou parêntese.", Atual.Trecho));
                    throw new SintaxeInválida();
            }
        }

        private Chamada LerChamada(Token nome)
        {
            Avançar();
            var argumentos = new List<Expressão>();
            if (Atual.Tipo != TipoToken.FechaParêntese)
            {
                argumentos.Add(LerExpressão());
                while (Atual.Tipo == TipoToken.Vírgula)
                {
                    Avançar();
                    argumentos.Add(LerExpressão());
                }
            }
            return new(nome, argumentos.AsReadOnly(), new(nome.Trecho.Início, FecharParêntese().Trecho.Fim));
        }

        private Token FecharParêntese() =>
            Exigir(TipoToken.FechaParêntese, "GR105", "Vixe, faltou fechar o parêntese.");

        private bool ComeçaInstrução() => Atual.Tipo == TipoToken.Mimimi ||
            Atual.Tipo == TipoToken.Nome && PróximoTipo is TipoToken.Igual or TipoToken.AbreParêntese;

        private Token Exigir(TipoToken tipo, string código, string mensagem)
        {
            if (Atual.Tipo == tipo)
                return Avançar();
            _diagnósticos.Add(new(código, mensagem, Atual.Trecho));
            throw new SintaxeInválida();
        }

        private Token Avançar() => léxico.Tokens[_cursor++];

        private sealed class SintaxeInválida(bool aninhamentoDemais = false) : Exception
        {
            public bool AninhamentoDemais { get; } = aninhamentoDemais;
        }
    }
}
