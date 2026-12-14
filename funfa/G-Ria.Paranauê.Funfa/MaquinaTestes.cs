using G_ria.Paranauê;
using G_ria.Xodó.Basicão;
using Xunit;

namespace G_Ria.Paranauê.Funfa;

public class MaquinaTestes
{
    [Theory]
    [InlineData("ola-do-artigo.gria")]
    [InlineData("mimimi-do-artigo.gria")]
    [InlineData("raphael-do-artigo.gria")]
    [InlineData("ola-do-manual.gria")]
    [InlineData("if_while_bool.gria")]
    [InlineData("test.gria")]
    [InlineData("functions.gria")]
    [InlineData("functions-primos.gria")]
    public void PreservaSaídaEResultadoDosProgramas(string arquivo)
    {
        var fonte = Fonte.DeUtf8(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, arquivo)));
        ConfiraParidade(fonte.Texto);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Mimimi x = (\"ó\" + \"lá\") + \"\";")]
    [InlineData("Pingado x = -8 / 2;")]
    [InlineData("Bão x = não (3 > 5) e (\"o\" + \"i\") == \"oi\";")]
    [InlineData("x = falso e (1 / 0 == 0);")]
    [InlineData("x = verdadeiro ou (1 / 0 == 0);")]
    public void PreservaResultadoInclusiveAoPularExpressão(string fonte) => ConfiraParidade(fonte);

    [Theory]
    [InlineData("""
        Pingado ordem = 0;
        Pingado resultado = combina(marca(1), marca(2));
        puxadino marca(n) { ordem = ordem * 10 + n; devolve ordem; }
        puxadino combina(a, b) { devolve a * 100 + b; }
        """, 112L)]
    [InlineData("""
        Pingado número = 5;
        puxadino leia() { devolve número; }
        puxadino muda(número) {
            número = número + 1;
            Pingado temporário = número * 2;
            devolve temporário + leia();
        }
        resultado = muda(número) + muda(número) + número;
        """, 39L)]
    [InlineData("""
        puxadino ache() {
            contaNoDedo (i = 0; i < 5; i = i + 1) {
                tocaOBarco (verdadeiro) { sepá (i == 2) { devolve i; } bréca; }
            }
            devolve -1;
        }
        resultado = ache();
        """, 2L)]
    [InlineData("""
        puxadino par(n) { sepá (n == 0 ou ímpar(n - 1) == 1) { devolve 1; } devolve 0; }
        puxadino ímpar(n) { sepá (n != 0 e par(n - 1) == 1) { devolve 1; } devolve 0; }
        resultado = ímpar(31);
        """, 1L)]
    public void PreservaResultadoComQuadrosDeChamada(string fonte, long esperado)
    {
        Assert.Equal(esperado, Pasquale.Vai.DaALetra(fonte).Resultado?.Pingado);
        ConfiraParidade(fonte);
    }

    [Fact]
    public void ChamadaComoInstruçãoDescartaValorESaiComOuSemDevolve()
    {
        const string fonte = """
            puxadino eco() { Blá("ô"); }
            puxadino chega() { devolve; Blá("não"); }
            puxadino valor() { devolve 5; }
            último = 1;
            chega();
            eco();
            valor();
            """;
        ConfiraParidade(fonte);
        var resultado = Máquina.Rode(CompileELê(fonte));
        Assert.Equal("ô", Assert.Single(resultado.Saída));
        Assert.Null(resultado.Resultado);
    }

    [Theory]
    [InlineData("puxadino afunda() {\n  afunda();\n}\nafunda();", "GR307")]
    [InlineData("puxadino afunda(n) { sepá (n == 0) { devolve 0; } devolve afunda(n - 1); }\nx = afunda(32);", "GR307")]
    [InlineData("puxadino vazia() {}\nx = vazia();", "GR308")]
    [InlineData("puxadino vazia() { devolve; }\nx = vazia();", "GR308")]
    [InlineData("puxadino leia() { devolve depois; }\nx = leia();\ndepois = 42;", "GR201")]
    [InlineData("puxadino conta(n) { devolve 5 / n; }\nx = conta(0);", "GR301")]
    [InlineData("puxadino eco(n) { Pingado x = n; devolve x; }\nx = eco(falso);", "GR303")]
    public void FunçõesPreservamDiagnósticoESaída(string trecho, string código)
    {
        var fonte = "Blá(\"antes\");\n" + trecho + "\nBlá(\"depois\");";
        var interpretado = Pasquale.Vai.DaALetra(fonte);
        var compilado = Máquina.Rode(CompileELê(fonte));

        Assert.Equal(código, Assert.Single(interpretado.Diagnósticos).Código);
        Assert.Equal(interpretado.Diagnósticos.ToArray(), compilado.Diagnósticos.ToArray());
        Assert.Equal("antes", Assert.Single(compilado.Saída));
        Assert.Null(compilado.Resultado);
    }

    [Theory]
    [InlineData("x = 8 / 0;", "GR301")]
    [InlineData("x = 9223372036854775807 + 1;", "GR302")]
    [InlineData("x = -9223372036854775808 - 1;", "GR302")]
    [InlineData("x = 9223372036854775807 * 2;", "GR302")]
    [InlineData("x = -9223372036854775808 / -1;", "GR302")]
    [InlineData("x = --9223372036854775808;", "GR302")]
    [InlineData("Pingado x = 1; x = falso;", "GR303")]
    [InlineData("Bão x = 1;", "GR303")]
    [InlineData("Mimimi x = \"oi\" + 2;", "GR303")]
    [InlineData("Blá(1);", "GR303")]
    [InlineData("sepá (1) {}", "GR303")]
    [InlineData("x = verdadeiro e 1;", "GR303")]
    [InlineData("x = falso ou (1 / 0 == 0);", "GR301")]
    public void FalhasDeExecuçãoPreservamDiagnósticoESaídaAnterior(string instrução, string código)
    {
        var fonte = "outro = 5; Blá(\"antes\"); " + instrução + " Blá(\"depois\");";
        var esperado = Pasquale.Vai.DaALetra(fonte);
        var ouviu = new Escuta();
        var resultado = Máquina.Rode(Compile(fonte), ouviu);

        Assert.Null(resultado.Resultado);
        Assert.Equal("antes", Assert.Single(resultado.Saída));
        Assert.Equal(resultado.Saída, ouviu.Linhas);
        Assert.Equal(código, Assert.Single(resultado.Diagnósticos).Código);
        Assert.Equal(esperado.Diagnósticos.ToArray(), resultado.Diagnósticos.ToArray());
    }

    [Fact]
    public void CarregarCompartimentoAindaNãoDefinidoDáDiagnóstico()
    {
        using var origem = new MemoryStream(Convert.FromHexString(
            "475249410100" + "01000000" + "00000000" + "02000000" + "0200000000" + "0000000000"));

        ConfiraFalha(Máquina.Rode(Griac.Leia(origem)), "GR201",
            "Uai, a variável no compartimento 0 ainda não foi definida.");
    }

    [Fact]
    public void LimiteContaAsOrdensExecutadasInclusiveFim()
    {
        var bytecode = Compile("x = 10;");

        ConfiraFalha(Máquina.Rode(bytecode, null, new(2)), "GR304", "Vixe, a execução bateu no limite de instruções.");
        Assert.Equal(10L, Máquina.Rode(bytecode, null, new(3)).Resultado?.Pingado);
        ConfiraFalha(Máquina.Rode(Compile("tocaOBarco (verdadeiro) {}"), null, new(20)),
            "GR304", "Vixe, a execução bateu no limite de instruções.");
    }

    [Theory]
    [InlineData("Blá(\"🪗!\");")]
    [InlineData("Blá(\"🪗\" + \"!\");")]
    public void LimiteDeTextoContaUnidadesUtf16AntesDeEscrever(string fonte)
    {
        var bytecode = Compile(fonte);
        var retorno = Máquina.Rode(bytecode, null, new() { LimiteDeTexto = 2 });

        Assert.Empty(retorno.Saída);
        var esperado = Pasquale.Vai.DaALetra(fonte, null, new() { LimiteDeTexto = 2 });
        Assert.Null(retorno.Resultado);
        Assert.Equal("GR306", Assert.Single(retorno.Diagnósticos).Código);
        Assert.Equal(esperado.Diagnósticos.ToArray(), retorno.Diagnósticos.ToArray());
        Assert.Equal("🪗!", Assert.Single(Máquina.Rode(bytecode, null, new() { LimiteDeTexto = 3 }).Saída));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ObservaCancelamentoAntesDeComeçarEDepoisDeEscrever(bool antes)
    {
        using var cancelamento = new CancellationTokenSource();
        var ouviu = new Escuta(cancelamento.Cancel);
        if (antes)
            cancelamento.Cancel();

        var retorno = Máquina.Rode(Compile("Blá(\"uma\"); Blá(\"outra\");"), ouviu, new(), cancelamento.Token);

        ConfiraFalha(retorno, "GR305", "Pronto, a execução foi cancelada.");
        Assert.Equal(antes ? Array.Empty<string>() : ["uma"], retorno.Saída);
        Assert.Equal(retorno.Saída, ouviu.Linhas);
    }

    [Fact]
    public void RecusaArgumentosInválidos()
    {
        var bytecode = Compile("");

        Assert.Throws<ArgumentNullException>(() => Máquina.Rode(null!));
        Assert.Throws<ArgumentNullException>(() => Máquina.Rode(bytecode, null, null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => Máquina.Rode(bytecode, null, new(0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Máquina.Rode(bytecode, null, new() { LimiteDeTexto = -1 }));
    }

    [Theory]
    [InlineData("""
        caiDentro {
            Blá("ok");
        } deuRuim (err) {
            Blá("não: " + err);
        }
        """)]
    [InlineData("""
        caiDentro {
            celoko "Faltou café!";
        } deuRuim (err) {
            Blá("peguei: " + err);
        }
        """)]
    [InlineData("""
        caiDentro {
            celoko "sem nome";
        } deuRuim {
            Blá("tratou");
        }
        """)]
    [InlineData("""
        puxadino explode() { celoko "boom"; }
        puxadino seguro() {
            caiDentro {
                devolve 10 + explode();
            } deuRuim (err) {
                Blá(err);
                devolve 41;
            }
        }
        caiDentro {
            Pingado total = 1 + seguro();
            sepá (total == 42) { Blá("42"); }
            caiDentro {
                x = 1 / 0;
            } deuRuim (err) {
                celoko "divisão: " + err;
            }
        } deuRuim (err) {
            Blá(err);
        }
        """)]
    [InlineData("""
        puxadino saiCedo() {
            caiDentro { devolve 5; } deuRuim { devolve 0; }
        }
        Pingado soma = saiCedo();
        contaNoDedo (i = 0; i < 4; i = i + 1) {
            caiDentro {
                sepá (i == 2) { bréca; }
                soma = soma + i;
            } deuRuim {
                Blá("não");
            }
        }
        res = soma;
        """)]
    public void ExceçõesPreservamParidadeNoBytecodeENoGriac(string fonte) => ConfiraParidade(fonte);

    [Theory]
    [InlineData("celoko \"Faltou café!\";", "GR309")]
    [InlineData("celoko 123;", "GR303")]
    [InlineData("puxadino explode() { celoko \"na função\"; }\nexplode();", "GR309")]
    [InlineData("contaNoDedo (i = 0; i < 2; i = i + 1) { caiDentro { bréca; } deuRuim { Blá(\"não\"); } }\nceloko \"fora\";", "GR309")]
    [InlineData("puxadino sai() { caiDentro { devolve 1; } deuRuim { devolve 0; } }\nx = sai();\nceloko \"fora\";", "GR309")]
    public void ExceçõesNãoCapturadasPreservamDiagnósticoNoBytecode(string trecho, string código)
    {
        var fonte = "Blá(\"antes\");\n" + trecho + "\nBlá(\"depois\");";
        var interpretado = Pasquale.Vai.DaALetra(fonte);
        var compilado = Máquina.Rode(CompileELê(fonte));

        Assert.Equal(código, Assert.Single(interpretado.Diagnósticos).Código);
        Assert.Equal(interpretado.Diagnósticos.ToArray(), compilado.Diagnósticos.ToArray());
        Assert.Equal("antes", Assert.Single(compilado.Saída));
        Assert.Null(compilado.Resultado);
    }

    [Fact]
    public void DeuRuimNaVmNãoCapturaLimitesDoHost()
    {
        var laço = CompileELê("caiDentro { tocaOBarco (verdadeiro) { } } deuRuim { Blá(\"pegou\"); }");
        var resultadoLaço = Máquina.Rode(laço, null, new(50));
        Assert.Empty(resultadoLaço.Saída);
        Assert.Equal("GR304", Assert.Single(resultadoLaço.Diagnósticos).Código);

        var texto = CompileELê("caiDentro { Mimimi x = \"123456\"; } deuRuim { Blá(\"pegou\"); }");
        var resultadoTexto = Máquina.Rode(texto, null, new() { LimiteDeTexto = 3 });
        Assert.Empty(resultadoTexto.Saída);
        Assert.Equal("GR306", Assert.Single(resultadoTexto.Diagnósticos).Código);
    }

    private static void ConfiraParidade(string fonte)
    {
        var esperado = Pasquale.Vai.DaALetra(fonte);
        var resultado = Máquina.Rode(CompileELê(fonte));

        Assert.Empty(esperado.Diagnósticos);
        Assert.Empty(resultado.Diagnósticos);
        Assert.Equal(esperado.Saída, resultado.Saída);
        Assert.Equal(esperado.Resultado?.TipoAssim, resultado.Resultado?.TipoAssim);
        Assert.Equal(esperado.Resultado?.Mimimi, resultado.Resultado?.Mimimi);
        Assert.Equal(esperado.Resultado?.Pingado, resultado.Resultado?.Pingado);
        Assert.Equal(esperado.Resultado?.Bão, resultado.Resultado?.Bão);
    }

    private static Bytecode CompileELê(string fonte)
    {
        using var artefato = new MemoryStream();
        Griac.Grave(Compile(fonte), artefato);
        artefato.Position = 0;
        return Griac.Leia(artefato);
    }

    private static Bytecode Compile(string fonte)
    {
        var compilação = Compilador.Compile(fonte);
        Assert.Empty(compilação.Diagnósticos);
        return Assert.IsType<Bytecode>(compilação.Artefato);
    }

    private static void ConfiraFalha(ResultadoDaLetra resultado, string código, string mensagem)
    {
        Assert.Null(resultado.Resultado);
        Assert.Equal(new Diagnóstico(código, mensagem, new(new(0, 1, 1), new(0, 1, 1))),
            Assert.Single(resultado.Diagnósticos));
    }

    private sealed class Escuta(Action? aoEscrever = null) : ISaída
    {
        public List<string> Linhas { get; } = [];

        public void EscreverLinha(string linha)
        {
            Linhas.Add(linha);
            aoEscrever?.Invoke();
        }
    }
}
