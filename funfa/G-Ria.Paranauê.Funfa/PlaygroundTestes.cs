using G_Ria.Caranga.Web.Playground;
using G_ria.Xodó.Basicão;
using Xunit;

namespace G_Ria.Paranauê.Funfa;

public class PlaygroundTestes
{
    [Fact]
    public void AjudaDeChamadaNãoContaVírgulaDeListaComoArgumento()
    {
        var dentro = "botaMais([1, 2";
        var depois = dentro + "], ";
        Assert.Equal(0, Inteligência.Consultar(dentro, dentro.Length).Chamada?.Ativo);
        var ajuda = Assert.IsType<AjudaDeChamada>(Inteligência.Consultar(depois, depois.Length).Chamada);
        Assert.Equal("botaMais", ajuda.Nome);
        Assert.Equal(new[] { "lista", "valor" }, ajuda.Parâmetros);
        Assert.Equal(1, ajuda.Ativo);
        var tipo = Assert.Single(Inteligência.Consultar("Pen feira = [];", 3).Sugestões);
        Assert.Equal("Penca", tipo.Inserção);
    }

    [Theory]
    [InlineData(Caminho.Interpretador)]
    [InlineData(Caminho.Bytecode)]
    public void CausosProntosRodamNosDoisMotores(Caminho caminho)
    {
        var saídas = new[]
        {
            new[] { "Ô, mundo!", "A Caranga tá rodando no navegador, sô." },
            new[] { "Um cafezinho passado na hora!", "Um cafezinho passado na hora!", "Um cafezinho passado na hora!", "Um cafezinho passado na hora!", "Um cafezinho passado na hora!", "Passa o bolo de fubá!" },
            new[] { "Saiu uma fornada de pão de queijo!", "Essa fornada queimou. Pula essa!", "Saiu uma fornada de pão de queijo!", "Saiu uma fornada de pão de queijo!", "Agora pode apagar o forno, sô." },
            new[] { "Tá quente, mas café nóis aceita." },
            new[] { "Fatorial de 5 deu 120. Certinho, sô!" },
            new[] { "Deu ruim: Acabou o pó de café, sô!" },
            new[] { "7", "Dividiu por zero e abriu um buraco negro, sô!" },
            new[] { "Tem café na mesa, sô!", "Tem bolo de fubá na mesa, sô!", "Tem pão de queijo na mesa, sô!" }
        };
        for (var i = 0; i < saídas.Length; i++)
        {
            var volta = Motor.Rode(Exemplos.Todos[i].Código, caminho);
            Assert.Empty(volta.Diagnósticos);
            Assert.Equal(saídas[i], volta.Saída);
            Assert.Equal(caminho == Caminho.Bytecode, volta.Instruções > 0);
        }
        var erro = Assert.Single(Motor.Rode(Exemplos.Todos[^1].Código, caminho).Diagnósticos);
        Assert.Equal(3, erro.Trecho.Início.Linha);
        Assert.Equal("apelido", Exemplos.Todos[^1].Código.Substring(erro.Trecho.Início.Deslocamento, erro.Trecho.Comprimento));
    }

    [Theory]
    [InlineData(Caminho.Interpretador)]
    [InlineData(Caminho.Bytecode)]
    public void DesembuchaLêOQueAEntradaDevolve(Caminho caminho)
    {
        var exemplo = Assert.Single(Exemplos.Todos, causo => causo.Arquivo == "desembucha.gria");
        var entrada = new EntradaDeTeste("  Zé  ", null, null);
        var volta = Motor.Rode(exemplo.Código + """

            Blá("Mais um recado.");
            Desembucha("Pode ignorar a resposta?");
            Desembucha("Já acabou?");
            """, caminho, entrada);

        Assert.Empty(volta.Diagnósticos);
        Assert.Equal(["Qual seu nome?", "Ô,   Zé  !\nMais um recado.\n\nPode ignorar a resposta?", "Já acabou?"],
            entrada.Perguntas);
        Assert.Equal(["Ô,   Zé  !", "Mais um recado."], volta.Saída);
    }

    [Theory]
    [InlineData(Caminho.Interpretador, "Blá(Desembucha(\"?\"));", null, "")]
    [InlineData(Caminho.Bytecode, "Blá(Desembucha(\"?\"));", null, "")]
    [InlineData(Caminho.Interpretador, "Desembucha();", null, "GR203")]
    [InlineData(Caminho.Bytecode, "Desembucha();", null, "GR203")]
    [InlineData(Caminho.Interpretador, "Desembucha(42);", null, "GR303")]
    [InlineData(Caminho.Bytecode, "Desembucha(42);", null, "GR303")]
    public void DesembuchaDistingueEntradaVaziaDeChamadaInválida(
        Caminho caminho, string fonte, string? resposta, string esperado)
    {
        var entrada = new EntradaDeTeste(resposta);
        var volta = Motor.Rode(fonte, caminho, entrada);
        if (esperado == "")
        {
            Assert.Empty(volta.Diagnósticos);
            Assert.Equal("?", Assert.Single(entrada.Perguntas));
            Assert.Equal("", Assert.Single(volta.Saída));
        }
        else
        {
            Assert.Equal(esperado, Assert.Single(volta.Diagnósticos).Código);
            Assert.Empty(entrada.Perguntas);
        }
    }

    [Theory]
    [InlineData(Caminho.Interpretador, "5", "Idade anotada, sô!")]
    [InlineData(Caminho.Bytecode, "5", "Idade anotada, sô!")]
    [InlineData(Caminho.Interpretador, "abacate", """Ô loco, "abacate" não é número nem aqui nem na China, sô!""")]
    [InlineData(Caminho.Bytecode, "abacate", """Ô loco, "abacate" não é número nem aqui nem na China, sô!""")]
    public void CausoViraPingadoConverteEntradaOuCapturaFalha(Caminho caminho, string resposta, string saída)
    {
        var exemplo = Assert.Single(Exemplos.Todos, causo => causo.Arquivo == "vira-pingado.gria");
        var entrada = new EntradaDeTeste(resposta);
        var volta = Motor.Rode(exemplo.Código, caminho, entrada);

        Assert.Empty(volta.Diagnósticos);
        Assert.Equal("Idade?", Assert.Single(entrada.Perguntas));
        Assert.Equal(saída, Assert.Single(volta.Saída));
    }

    private sealed class EntradaDeTeste(params string?[] respostas) : IEntrada
    {
        public List<string> Perguntas { get; } = [];

        public string? LerLinha(string pergunta)
        {
            Perguntas.Add(pergunta);
            return respostas[Perguntas.Count - 1];
        }
    }

    [Theory]
    [InlineData(Caminho.Interpretador)]
    [InlineData(Caminho.Bytecode)]
    public void LimitaLacoSemFimEPermiteOutraPartida(Caminho caminho)
    {
        Assert.Equal("GR304", Assert.Single(Motor.Rode("tocaOBarco (éVera) { }", caminho).Diagnósticos).Código);
        Assert.Empty(Motor.Rode("Blá(\"De novo!\");", caminho).Diagnósticos);
    }

    [Theory]
    [InlineData(Caminho.Interpretador, "botaMais(feira, metade + metade);")]
    [InlineData(Caminho.Bytecode, "botaMais(feira, metade + metade);")]
    [InlineData(Caminho.Interpretador, "botaMais(feira, [metade + metade]);")]
    [InlineData(Caminho.Bytecode, "botaMais(feira, [metade + metade]);")]
    [InlineData(Caminho.Interpretador, "feira[0] = metade + metade;")]
    [InlineData(Caminho.Bytecode, "feira[0] = metade + metade;")]
    [InlineData(Caminho.Interpretador, "Mimimi texto = metade + metade; botaMais(feira, texto);")]
    [InlineData(Caminho.Bytecode, "Mimimi texto = metade + metade; botaMais(feira, texto);")]
    public void LimitaTextoGuardadoEmPencasSemCapturar(Caminho caminho, string escrita)
    {
        var fonte = $$"""
            Mimimi metade = "{{new string('a', 2048)}}";
            Penca feira = [""];
            caiDentro {
                contaNoDedo (i = 0; i < 200; i = i + 1) {
                    {{escrita}}
                }
            } deuRuim { Blá("pegou"); }
            """;

        var volta = Motor.Rode(fonte, caminho);

        Assert.Empty(volta.Saída);
        Assert.Equal("GR311", Assert.Single(volta.Diagnósticos).Código);
    }

    [Theory]
    [InlineData(Caminho.Interpretador)]
    [InlineData(Caminho.Bytecode)]
    public void LimitaSaidaTotalMesmoComVariasLinhasCurtas(Caminho caminho)
    {
        var volta = Motor.Rode("tocaOBarco (éVera) { Blá(\"" + new string('x', 100) + "\"); }", caminho);
        Assert.Equal("GRW002", Assert.Single(volta.Diagnósticos).Código);
        Assert.NotEmpty(volta.Saída);
        Assert.True(volta.Saída.Sum(l => l.Length + 1) <= Motor.LimiteDeSaída);
    }

    [Theory]
    [InlineData(Caminho.Interpretador)]
    [InlineData(Caminho.Bytecode)]
    public void EnquantoNaoEApelidoDoLaco(Caminho caminho)
    {
        var volta = Motor.Rode("enquanto (migué) {}", caminho);
        Assert.Equal("GR101", Assert.Single(volta.Diagnósticos).Código);
        Assert.Equal("GR202", Assert.Single(Motor.Rode("enquanto(migué);", caminho).Diagnósticos).Código);
    }

    [Theory]
    [InlineData(Caminho.Interpretador)]
    [InlineData(Caminho.Bytecode)]
    public void PercorreNaoEApelidoDoLaco(Caminho caminho)
    {
        var volta = Motor.Rode("percorre (i = 0; i < 2; i = i + 1) {}", caminho);
        Assert.Contains(volta.Diagnósticos, d => d.Código == "GR105");
        Assert.Equal("GR202", Assert.Single(Motor.Rode("percorre(0);", caminho).Diagnósticos).Código);
    }

    [Theory]
    [InlineData(Caminho.Interpretador, "pare")]
    [InlineData(Caminho.Bytecode, "pare")]
    [InlineData(Caminho.Interpretador, "breca")]
    [InlineData(Caminho.Bytecode, "breca")]
    public void BrécaNãoTemApelido(Caminho caminho, string grafia)
    {
        var volta = Motor.Rode($"tocaOBarco (éVera) {{ {grafia}; }}", caminho);
        Assert.Equal("GR103", Assert.Single(volta.Diagnósticos).Código);
    }

    [Theory]
    [InlineData(Caminho.Interpretador, "função")]
    [InlineData(Caminho.Bytecode, "função")]
    [InlineData(Caminho.Interpretador, "funcao")]
    [InlineData(Caminho.Bytecode, "funcao")]
    [InlineData(Caminho.Interpretador, "puxadino")]
    [InlineData(Caminho.Bytecode, "puxadino")]
    public void PuxadinhoNãoTemApelido(Caminho caminho, string grafia)
    {
        var volta = Motor.Rode($"{grafia} prosa() {{ Blá(\"Ô, sô!\"); }}", caminho);
        Assert.Equal("GR103", volta.Diagnósticos.First().Código);
        Assert.Empty(volta.Saída);
    }

    [Theory]
    [InlineData(Caminho.Interpretador)]
    [InlineData(Caminho.Bytecode)]
    public void VazaNãoTemApelido(Caminho caminho)
    {
        var comValor = Motor.Rode("puxadinho prosa() { devolve 42; }", caminho);
        var semValor = Motor.Rode("puxadinho prosa() { devolve; }", caminho);

        Assert.Contains(comValor.Diagnósticos, d => d.Código == "GR103");
        Assert.Equal("GR103", Assert.Single(semValor.Diagnósticos).Código);
        Assert.Empty(comValor.Saída);
        Assert.Empty(semValor.Saída);
    }

    [Theory]
    [InlineData(Caminho.Interpretador)]
    [InlineData(Caminho.Bytecode)]
    public void BooleanosNãoTêmApelidos(Caminho caminho)
    {
        var tipo = Motor.Rode("Bão temCor = éVera;", caminho);
        Assert.Contains(tipo.Diagnósticos, d => d.Código == "GR103");
        foreach (var grafia in new[] { "verdadeiro", "falso" })
        {
            var literal = Motor.Rode($"Sérião temCor = {grafia};", caminho);
            Assert.Equal("GR201", Assert.Single(literal.Diagnósticos).Código);
        }
    }

    [Theory]
    [InlineData(Caminho.Interpretador)]
    [InlineData(Caminho.Bytecode)]
    public void BláContinuaExigindoTextoEMostraOTipoSériãoNoErro(Caminho caminho)
    {
        var volta = Motor.Rode("Blá(éVera);", caminho);

        var erro = Assert.Single(volta.Diagnósticos);
        Assert.Equal("GR303", erro.Código);
        Assert.Equal("Uai, aqui era pra ser Mimimi, mas veio Sérião.", erro.Mensagem);
        Assert.Empty(volta.Saída);
    }

    [Theory]
    [InlineData(Caminho.Interpretador)]
    [InlineData(Caminho.Bytecode)]
    public void OperadoresLógicosNãoTêmApelidos(Caminho caminho)
    {
        foreach (var grafia in new[] { "e", "ou" })
        {
            var volta = Motor.Rode($"Sérião pronto = éVera {grafia} migué;", caminho);
            Assert.Contains(volta.Diagnósticos, d => d.Código == "GR101");
            Assert.Empty(volta.Saída);
        }

        foreach (var grafia in new[] { "não", "Nem" })
        {
            var volta = Motor.Rode($"Sérião pronto = {grafia} migué;", caminho);
            Assert.Contains(volta.Diagnósticos, d => d.Código == "GR101");
            Assert.Empty(volta.Saída);
        }
    }

    [Theory]
    [InlineData(Caminho.Interpretador)]
    [InlineData(Caminho.Bytecode)]
    public void RejeitaFonteGiganteEReiniciaVariaveis(Caminho caminho)
    {
        Assert.Equal("GRW001", Assert.Single(Motor.Rode(new string(' ', Motor.LimiteDeFonte + 1), caminho).Diagnósticos).Código);
        Assert.Empty(Motor.Rode("Pingado visita = 7;", caminho).Diagnósticos);
        Assert.NotEmpty(Motor.Rode("Blá(visita);", caminho).Diagnósticos);
    }
}
