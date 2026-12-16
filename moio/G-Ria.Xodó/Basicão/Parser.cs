using System.Globalization;

namespace G_ria.Xodó.Basicão;

public sealed record ResultadoSintático(Programa Programa, IReadOnlyList<Diagnóstico> Diagnósticos);

public static class Parser
{
    public static ResultadoSintático Ler(ResultadoLéxico léxico) => new Leitura(léxico).Ler();

    private sealed class Leitura(ResultadoLéxico léxico)
    {
        private const int LimiteDeAninhamento = 256;
        private readonly List<Diagnóstico> _diagnósticos = [.. léxico.Diagnósticos];
        private int _cursor;
        private int _profundidade;
        private int _blocosAbertos;
        private Token Atual => léxico.Tokens[_cursor];
        private Token Anterior => léxico.Tokens[_cursor - 1];
        private TipoToken PróximoTipo => léxico.Tokens[Math.Min(_cursor + 1, léxico.Tokens.Count - 1)].Tipo;

        public ResultadoSintático Ler()
        {
            var instruções = LerInstruções();
            var inícioPrograma = instruções.Count > 0 ? instruções[0].Trecho.Início : Atual.Trecho.Início;
            return new(new(instruções, new(inícioPrograma, Atual.Trecho.Fim)),
                _diagnósticos.OrderBy(d => d.Trecho.Início.Deslocamento).ToList().AsReadOnly());
        }

        private IReadOnlyList<Instrução> LerInstruções()
        {
            var instruções = new List<Instrução>();
            while (!FimDeInstruções())
            {
                var início = _cursor;
                try
                {
                    instruções.Add(LerInstrução());
                }
                catch (SintaxeInválida erro)
                {
                    if (_cursor == início && Atual.Tipo != TipoToken.AbreChave)
                        Avançar();
                    while (!FimDeInstruções() && Atual.Tipo != TipoToken.PontoEVírgula &&
                           (erro.AninhamentoDemais || !ComeçaInstrução()))
                    {
                        if (Avançar().Tipo == TipoToken.AbreChave)
                            PularBlocoAberto();
                    }
                    if (Atual.Tipo == TipoToken.PontoEVírgula)
                        Avançar();
                }
            }

            return instruções.AsReadOnly();
        }

        private bool FimDeInstruções() =>
            Atual.Tipo == TipoToken.Fim || _blocosAbertos > 0 && Atual.Tipo == TipoToken.FechaChave;

        private Instrução LerInstrução()
        {
            var início = Atual.Trecho.Início;
            switch (Atual.Tipo)
            {
                case TipoToken.Sepá:
                    Avançar();
                    var condiçãoSepá = LerCondição();
                    var então = LerBloco();
                    Bloco? dalinha = null;
                    if (Atual.Tipo == TipoToken.Dalinha)
                    {
                        Avançar();
                        dalinha = LerBloco();
                    }
                    return new Sepá(condiçãoSepá, então, dalinha, new(início, (dalinha ?? então).Trecho.Fim));
                case TipoToken.TocaOBarco:
                    Avançar();
                    var condiçãoTocaOBarco = LerCondição();
                    var corpo = LerBloco();
                    return new TocaOBarco(condiçãoTocaOBarco, corpo, new(início, corpo.Trecho.Fim));
                case TipoToken.ContaNoDedo:
                    return LerContaNoDedo();
                case TipoToken.Bréca:
                    Avançar();
                    return new Bréca(new(início, FecharInstrução()));
                case TipoToken.PulaEssa:
                    Avançar();
                    return new PulaEssa(new(início, FecharInstrução()));
                case TipoToken.Puxadinho:
                    if (_blocosAbertos > 0)
                        _diagnósticos.Add(new("GR111", "Opa, ‘puxadinho’ só vale fora de blocos.", Atual.Trecho));
                    return LerPuxadinho();
                case TipoToken.Vaza:
                    Avançar();
                    var valor = Atual.Tipo == TipoToken.PontoEVírgula ? null : LerExpressão();
                    return new Vaza(valor, new(início, FecharInstrução()));
                case TipoToken.CaiDentro:
                    Avançar();
                    var tentativa = LerBloco();
                    Exigir(TipoToken.DeuRuim, "GR112", "Opa, faltou ‘deuRuim’ depois do ‘caiDentro’.");
                    Token? erro = null;
                    var sóBuracoNegro = false;
                    if (Atual.Tipo == TipoToken.AbreParêntese)
                    {
                        Avançar();
                        if (Atual.Tipo == TipoToken.BuracoNegro)
                        {
                            sóBuracoNegro = true;
                            Avançar();
                        }
                        erro = Exigir(TipoToken.Nome, "GR102", "Cadê o nome da variável do erro?");
                        FecharParêntese();
                    }
                    var tratamento = LerBloco();
                    return new CaiDentro(tentativa, erro, tratamento, new(início, tratamento.Trecho.Fim))
                        { SóBuracoNegro = sóBuracoNegro };
                case TipoToken.DeuRuim:
                    _diagnósticos.Add(new("GR112", "Opa, ‘deuRuim’ só vale depois de um ‘caiDentro’.", Atual.Trecho));
                    throw new SintaxeInválida();
                case TipoToken.Celoko:
                    Avançar();
                    var mensagem = LerExpressão();
                    return new Celoko(mensagem, new(início, FecharInstrução()));
            }

            var tipo = Atual.Tipo switch
            {
                TipoToken.Mimimi => TipoAssim.Mimimi,
                TipoToken.Pingado => TipoAssim.Pingado,
                TipoToken.Trocado => TipoAssim.Trocado,
                TipoToken.Sérião => TipoAssim.Sérião,
                TipoToken.Penca => TipoAssim.Penca,
                _ => TipoAssim.Nem
            };
            if (tipo != TipoAssim.Nem)
                Avançar();
            var nome = Exigir(TipoToken.Nome, "GR102", "Cadê o nome dessa instrução?");

            if (tipo == TipoAssim.Nem)
            {
                Expressão alvo = Atual.Tipo == TipoToken.AbreParêntese ? LerChamada(nome) : new LeituraNome(nome);
                alvo = LerÍndices(alvo);
                if (alvo is Chamada chamada)
                    return new ChamadaComoInstrução(chamada, new(início, FecharInstrução()));
                if (alvo is LeituraIndexada destino)
                {
                    Exigir(TipoToken.Igual, "GR103", "Opa, faltou ‘=’ antes do valor.");
                    var item = LerExpressão();
                    return new AtribuiçãoIndexada(destino, item, new(início, FecharInstrução()));
                }
            }

            Exigir(TipoToken.Igual, "GR103", "Opa, faltou ‘=’ antes do valor.");
            var expressão = LerExpressão();
            var trecho = new Trecho(início, FecharInstrução());
            return tipo == TipoAssim.Nem ? new Atribuição(nome, expressão, trecho)
                : new Declaração(nome, expressão, trecho) { Tipo = tipo };
        }

        private Puxadinho LerPuxadinho()
        {
            var início = Avançar().Trecho.Início;
            var nome = Exigir(TipoToken.Nome, "GR102", "Cadê o nome dessa função?");
            AbrirParêntese();
            var parâmetros = new List<Token>();
            if (Atual.Tipo != TipoToken.FechaParêntese)
            {
                parâmetros.Add(Exigir(TipoToken.Nome, "GR102", "Cadê o nome desse parâmetro?"));
                while (Atual.Tipo == TipoToken.Vírgula)
                {
                    Avançar();
                    parâmetros.Add(Exigir(TipoToken.Nome, "GR102", "Cadê o nome desse parâmetro?"));
                }
            }
            FecharParêntese();
            var corpo = LerBloco();
            return new(nome, parâmetros.AsReadOnly(), corpo, new(início, corpo.Trecho.Fim));
        }

        private ContaNoDedo LerContaNoDedo()
        {
            var início = Avançar().Trecho.Início;
            AbrirParêntese();
            var inicialização = LerAtribuiçãoDeLaço();
            Exigir(TipoToken.PontoEVírgula, "GR101", "Opa, faltou ‘;’ depois do início do laço.");
            var condição = LerExpressão();
            Exigir(TipoToken.PontoEVírgula, "GR101", "Opa, faltou ‘;’ depois da condição do laço.");
            var passo = LerAtribuiçãoDeLaço();
            FecharParêntese();
            var corpo = LerBloco();
            return new(inicialização, condição, passo, corpo, new(início, corpo.Trecho.Fim));
        }

        private Atribuição LerAtribuiçãoDeLaço()
        {
            var nome = Exigir(TipoToken.Nome, "GR102", "Cadê a variável desse laço?");
            Exigir(TipoToken.Igual, "GR103", "Opa, faltou ‘=’ antes do valor.");
            var valor = LerExpressão();
            return new(nome, valor, new(nome.Trecho.Início, valor.Trecho.Fim));
        }

        private Expressão LerCondição()
        {
            AbrirParêntese();
            var condição = LerExpressão();
            FecharParêntese();
            return condição;
        }

        private Bloco LerBloco()
        {
            var início = Exigir(TipoToken.AbreChave, "GR107", "Opa, faltou ‘{’ pra abrir o bloco.").Trecho.Início;
            if (_blocosAbertos == LimiteDeAninhamento)
            {
                _diagnósticos.Add(new("GR106", "Vixe, tem bloco demais um dentro do outro.", Anterior.Trecho));
                PularBlocoAberto();
                return new([], new(início, Anterior.Trecho.Fim));
            }
            _blocosAbertos++;
            try
            {
                var instruções = LerInstruções();
                var fim = Exigir(TipoToken.FechaChave, "GR108", "Vixe, faltou ‘}’ pra fechar o bloco.").Trecho.Fim;
                return new(instruções, new(início, fim));
            }
            finally
            {
                _blocosAbertos--;
            }
        }

        private void PularBlocoAberto()
        {
            var abertos = 1;
            while (abertos != 0 && Atual.Tipo != TipoToken.Fim)
            {
                abertos += Avançar().Tipo switch
                {
                    TipoToken.AbreChave => 1,
                    TipoToken.FechaChave => -1,
                    _ => 0
                };
            }
        }

        private Posição FecharInstrução()
        {
            if (Atual.Tipo == TipoToken.PontoEVírgula)
                return Avançar().Trecho.Fim;

            var fim = Anterior.Trecho.Fim;
            _diagnósticos.Add(new("GR101", "Opa, faltou ‘;’ no fim desta instrução.", new(fim, fim)));
            while (!FimDeInstruções() && Atual.Tipo != TipoToken.PontoEVírgula && !ComeçaInstrução())
                Avançar();
            if (Atual.Tipo == TipoToken.PontoEVírgula)
                Avançar();
            return fim;
        }

        private Expressão LerExpressão() => LerBinária(1);

        private Expressão LerBinária(int mínimo)
        {
            var esquerda = LerUnária();
            while (Precedência(Atual.Tipo) is var nível && nível >= mínimo)
            {
                var operador = Avançar();
                var direita = LerBinária(nível + 1);
                var trecho = new Trecho(esquerda.Trecho.Início, direita.Trecho.Fim);
                esquerda = operador.Tipo == TipoToken.Mais
                    ? new Concatenação(esquerda, direita, trecho)
                    : new OperaçãoBinária(esquerda, operador, direita, trecho);
                if (nível == 4 && Precedência(Atual.Tipo) == nível)
                {
                    _diagnósticos.Add(new("GR110", "Opa, compare dois valores de cada vez.", Atual.Trecho));
                    throw new SintaxeInválida();
                }
            }
            return esquerda;
        }

        private static int Precedência(TipoToken tipo) => tipo switch
        {
            TipoToken.TantoFaz => 1,
            TipoToken.Grudado => 2,
            TipoToken.IgualIgual or TipoToken.Diferente => 3,
            TipoToken.Menor or TipoToken.MenorOuIgual or TipoToken.Maior or TipoToken.MaiorOuIgual => 4,
            TipoToken.Mais or TipoToken.Menos => 5,
            TipoToken.Vezes or TipoToken.Dividido => 6,
            _ => 0
        };

        private Expressão LerUnária()
        {
            if (_profundidade == LimiteDeAninhamento)
            {
                _diagnósticos.Add(new("GR106", "Vixe, tem expressão demais uma dentro da outra.", Atual.Trecho));
                throw new SintaxeInválida(aninhamentoDemais: true);
            }

            _profundidade++;
            try
            {
                if (Atual.Tipo is TipoToken.Menos or TipoToken.Nem)
                {
                    var operador = Avançar();
                    if (operador.Tipo == TipoToken.Menos && Atual.Tipo == TipoToken.Inteiro &&
                        Atual.Grafia.TrimStart('0') == "9223372036854775808")
                        return new LiteralInteiro(long.MinValue, new(operador.Trecho.Início, Avançar().Trecho.Fim));

                    var operando = LerUnária();
                    return new OperaçãoUnária(operador, operando, new(operador.Trecho.Início, operando.Trecho.Fim));
                }
                return LerÍndices(LerPrimário());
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
                case TipoToken.Inteiro:
                    var inteiro = Avançar();
                    if (!long.TryParse(inteiro.Grafia, NumberStyles.None, CultureInfo.InvariantCulture, out var valor))
                        _diagnósticos.Add(new("GR109", "Vixe, esse inteiro não cabe num Pingado.", inteiro.Trecho));
                    return new LiteralInteiro(valor, inteiro.Trecho);
                case TipoToken.Decimal:
                    var trocado = Avançar();
                    if (!decimal.TryParse(trocado.Grafia, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var fração))
                        _diagnósticos.Add(new("GR109", "Vixe, esse decimal não cabe num Trocado.", trocado.Trecho));
                    return new LiteralTrocado(fração, trocado.Trecho);
                case TipoToken.ÉVera:
                case TipoToken.Migué:
                    var booleano = Avançar();
                    return new LiteralBooleano(booleano.Tipo == TipoToken.ÉVera, booleano.Trecho);
                case TipoToken.Nome:
                    var nome = Avançar();
                    return Atual.Tipo == TipoToken.AbreParêntese ? LerChamada(nome) : new LeituraNome(nome);
                case TipoToken.AbreParêntese:
                    var início = Avançar().Trecho.Início;
                    var conteúdo = LerExpressão();
                    return new Parênteses(conteúdo, new(início, FecharParêntese().Trecho.Fim));
                case TipoToken.AbreColchete:
                    var abre = Avançar();
                    var itens = LerExpressõesSeparadas(TipoToken.FechaColchete);
                    return new LiteralPenca(itens, new(abre.Trecho.Início, FecharColchete().Trecho.Fim));
                default:
                    _diagnósticos.Add(new("GR104", "Uai, esperava um valor, nome ou parêntese.", Atual.Trecho));
                    throw new SintaxeInválida();
            }
        }

        private Expressão LerÍndices(Expressão lista)
        {
            while (Atual.Tipo == TipoToken.AbreColchete)
            {
                Avançar();
                var índice = LerExpressão();
                lista = new LeituraIndexada(lista, índice, new(lista.Trecho.Início, FecharColchete().Trecho.Fim));
            }
            return lista;
        }

        private Chamada LerChamada(Token nome)
        {
            Avançar();
            var argumentos = LerExpressõesSeparadas(TipoToken.FechaParêntese);
            return new(nome, argumentos, new(nome.Trecho.Início, FecharParêntese().Trecho.Fim));
        }

        private IReadOnlyList<Expressão> LerExpressõesSeparadas(TipoToken fecha)
        {
            var expressões = new List<Expressão>();
            if (Atual.Tipo != fecha)
            {
                expressões.Add(LerExpressão());
                while (Atual.Tipo == TipoToken.Vírgula)
                {
                    Avançar();
                    expressões.Add(LerExpressão());
                }
            }
            return expressões.AsReadOnly();
        }

        private Token FecharColchete() =>
            Exigir(TipoToken.FechaColchete, "GR113", "Vixe, faltou fechar o colchete.");

        private Token FecharParêntese() =>
            Exigir(TipoToken.FechaParêntese, "GR105", "Vixe, faltou fechar o parêntese.");

        private Token AbrirParêntese() =>
            Exigir(TipoToken.AbreParêntese, "GR105", "Opa, faltou abrir o parêntese.");

        private bool ComeçaInstrução() =>
            Atual.Tipo is TipoToken.Mimimi or TipoToken.Pingado or TipoToken.Trocado or TipoToken.Sérião or TipoToken.Penca or TipoToken.Sepá or
                TipoToken.TocaOBarco or TipoToken.ContaNoDedo or TipoToken.Bréca or TipoToken.PulaEssa or TipoToken.Vaza or
                TipoToken.CaiDentro or TipoToken.Celoko ||
            _blocosAbertos == 0 && Atual.Tipo == TipoToken.Puxadinho ||
            Atual.Tipo == TipoToken.Nome && PróximoTipo is TipoToken.Igual or TipoToken.AbreParêntese or TipoToken.AbreColchete;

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
