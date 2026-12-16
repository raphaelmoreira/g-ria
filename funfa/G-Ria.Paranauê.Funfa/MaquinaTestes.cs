using System.Globalization;
using G_ria.Paranauê;
using G_ria.Xodó.Basicão;
using Xunit;

namespace G_Ria.Paranauê.Funfa;

public class MaquinaTestes
{
    [Fact]
    public void TrocadoFuncionaNosDoisMotoresMesmoComCulturaDeVírgula()
    {
        const string fonte = """
            puxadinho calcula(a, b) {
                Trocado conta = a + b * 2;
                conta = conta / 2 - 1;
                vaza -conta;
            }
            Trocado saldo = calcula(3.5, 2);
            sepá (saldo < -2 grudado -3 < saldo grudado saldo == -2.75 grudado saldo != -2) {
                Blá(saldo);
            }
            sepá (2 == 2.00 grudado 2.0 <= 2 grudado 2 >= 2.0 grudado 3 > 2.0) {
                Blá("bateu");
            }
            sepá (7 / 2 == 3) {
                Blá(7 / 2.0);
            }
            Trocado resultado = saldo;
            """;
        var cultura = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-BR");
            var interpretado = Pasquale.Vai.DaALetra(fonte);
            var compilado = Máquina.Rode(CompileELê(fonte));
            foreach (var retorno in new[] { interpretado, compilado })
            {
                Assert.Empty(retorno.Diagnósticos);
                Assert.Equal(new[] { "-2.75", "bateu", "3.5" }, retorno.Saída);
                Assert.Equal(TipoAssim.Trocado, retorno.Resultado?.TipoAssim);
                Assert.Equal(-2.75m, retorno.Resultado?.Trocado);
            }
        }
        finally
        {
            CultureInfo.CurrentCulture = cultura;
        }
    }

    [Theory]
    [InlineData("1 / 0")]
    [InlineData("3.5 / 0")]
    [InlineData("1 / -0.0")]
    public void BuracoNegroÉCapturadoPorTratadorTipadoOuGenérico(string conta)
    {
        const string recado = "Dividiu por zero e abriu um buraco negro, sô!";
        var fonte = $$"""
            puxadinho dividir() { vaza {{conta}}; }
            caiDentro {
                Blá(dividir());
            } deuRuim (BuracoNegro erro) {
                Blá(erro);
            }
            caiDentro {
                Blá(dividir());
            } deuRuim (erro) {
                Blá(erro);
            }
            """;
        foreach (var retorno in new[] { Pasquale.Vai.DaALetra(fonte), Máquina.Rode(CompileELê(fonte)) })
        {
            Assert.Empty(retorno.Diagnósticos);
            Assert.Equal(new[] { recado, recado }, retorno.Saída);
        }
    }

    [Fact]
    public void BuracoNegroIgnoraCelokoMesmoComOMesmoRecado()
    {
        const string recado = "Dividiu por zero e abriu um buraco negro, sô!";
        const string fonte = $$"""
            puxadinho tropeça() {
                caiDentro {
                    celoko "{{recado}}";
                } deuRuim (BuracoNegro erro) {
                    Blá("não era pra pegar");
                }
            }
            caiDentro {
                tropeça();
            } deuRuim (erro) {
                Blá(erro);
            }
            tropeça();
            """;
        var interpretado = Pasquale.Vai.DaALetra(fonte);
        var compilado = Máquina.Rode(CompileELê(fonte));
        Assert.Equal(recado, Assert.Single(interpretado.Saída));
        Assert.Equal(recado, Assert.Single(compilado.Saída));
        var erro = Assert.Single(interpretado.Diagnósticos);
        Assert.Equal("GR309", erro.Código);
        Assert.Equal(erro, Assert.Single(compilado.Diagnósticos));
    }

    [Theory]
    [InlineData(""" "5" """, 5L)]
    [InlineData(""" " " + "+42 " """, 42L)]
    [InlineData("\"\u00a05\u00a0\"", 5L)]
    [InlineData(""" "-9223372036854775808" """, long.MinValue)]
    [InlineData(""" "9223372036854775807" """, long.MaxValue)]
    public void ViraPingadoDevolveInteiroNosDoisMotores(string expressão, long número)
    {
        var fonte = $"viraPingado(\"0\"); Pingado resultado = viraPingado({expressão});";
        var interpretado = Pasquale.Vai.DaALetra(fonte);
        var compilado = Máquina.Rode(CompileELê(fonte));

        Assert.Empty(interpretado.Diagnósticos);
        Assert.Empty(compilado.Diagnósticos);
        Assert.Equal(número, interpretado.Resultado?.Pingado);
        Assert.Equal(número, compilado.Resultado?.Pingado);
    }

    [Theory]
    [InlineData("abacate")]
    [InlineData("")]
    [InlineData("1.5")]
    [InlineData("5\0")]
    [InlineData("5\0\u00a0")]
    [InlineData("9223372036854775808")]
    public void ViraPingadoRejeitaTextoInválidoMesmoSemUsarOResultado(string texto)
    {
        var fonte = $"viraPingado(\"{texto}\");";
        var interpretado = Pasquale.Vai.DaALetra(fonte);
        var compilado = Máquina.Rode(CompileELê(fonte));

        var erro = Assert.Single(interpretado.Diagnósticos);
        Assert.Equal("GR312", erro.Código);
        Assert.Equal($"Ô loco, \"{texto}\" não é número nem aqui nem na China, sô!", erro.Mensagem);
        Assert.Equal(erro, Assert.Single(compilado.Diagnósticos));
    }

    [Theory]
    [InlineData(60)]
    [InlineData(1)]
    public void ViraPingadoLimitaORecadoMesmoQuandoCapturado(int limite)
    {
        var texto = new string('x', limite);
        var fonte = $$"""caiDentro { viraPingado("{{texto}}"); } deuRuim (erro) { Blá(erro); }""";
        var opções = new OpçõesDeExecução { LimiteDeTexto = limite };
        var interpretado = Pasquale.Vai.DaALetra(fonte, null, opções);
        var compilado = Máquina.Rode(CompileELê(fonte), null, opções);

        Assert.Empty(interpretado.Diagnósticos);
        Assert.Empty(compilado.Diagnósticos);
        var recado = Assert.Single(interpretado.Saída);
        Assert.Equal(recado, Assert.Single(compilado.Saída));
        Assert.InRange(recado.Length, 1, limite);
        Assert.Contains("…", recado);
        if (limite == 60)
        {
            Assert.StartsWith("Ô loco, \"x", recado);
            Assert.EndsWith("…\" não é número nem aqui nem na China, sô!", recado);
        }
    }

    [Theory]
    [InlineData("Penca feira = [1, 2];", false)]
    [InlineData("Penca feira = [1, 2, 3];", true)]
    [InlineData("Penca feira = []; botaMais(feira, 1); botaMais(feira, 2);", false)]
    [InlineData("Penca feira = []; botaMais(feira, 1); botaMais(feira, 2); botaMais(feira, 3);", true)]
    public void LimitaAlocaçãoDeCélulasMesmoSemTexto(string fonte, bool estoura)
    {
        var opções = new OpçõesDeExecução { LimiteDeAlocaçãoDePencas = 96 };
        var interpretado = Pasquale.Vai.DaALetra(fonte, null, opções);
        var compilado = Máquina.Rode(CompileELê(fonte), null, opções);
        Assert.Equal(interpretado.Diagnósticos.ToArray(), compilado.Diagnósticos.ToArray());
        if (estoura)
            Assert.Equal("GR311", Assert.Single(interpretado.Diagnósticos).Código);
        else
            Assert.Empty(interpretado.Diagnósticos);
    }

    [Fact]
    public void PencaPreservaOrdemTiposEReferênciasNosDoisMotores()
    {
        const string fonte = """
            Pingado ordem = 0;
            puxadinho marca(n) { ordem = ordem * 10 + n; vaza ordem; }
            puxadinho mexe(lista) {
                Penca local = ["ca" + "fé", [marca(1), marca(2)]];
                lista[0][1] = local[1][1];
                botaMais(lista, local[0]);
                vaza lista;
            }
            Penca vazia = [];
            Penca feira = [[0, tentos(vazia)], éVera];
            Penca deVolta = mexe(feira);
            Penca resultado = [feira[0][1], feira[1], deVolta[2], -[3][0], feira == deVolta];
            """;

        foreach (var retorno in new[] { Pasquale.Vai.DaALetra(fonte), Máquina.Rode(CompileELê(fonte)) })
        {
            Assert.Empty(retorno.Diagnósticos);
            Assert.Equal(TipoAssim.Penca, retorno.Resultado?.TipoAssim);
            Assert.Equal(new object[] { 12L, true, "café", -3L, true }, retorno.Resultado?.Penca);
        }
    }

    [Theory]
    [InlineData("x = [1][-1];", "GR310")]
    [InlineData("Penca feira = []; feira[9223372036854775807] = 0;", "GR310")]
    [InlineData("x = [1][migué];", "GR303")]
    [InlineData("x = 1; x[0] = 0;", "GR303")]
    [InlineData("Penca feira = 1;", "GR303")]
    [InlineData("x = tentos(1);", "GR303")]
    [InlineData("botaMais(1, 2);", "GR303")]
    public void PencaPreservaDiagnósticosNosDoisMotores(string fonte, string código)
    {
        var interpretado = Pasquale.Vai.DaALetra(fonte);
        var compilado = Máquina.Rode(CompileELê(fonte));
        Assert.Equal(código, Assert.Single(interpretado.Diagnósticos).Código);
        Assert.Equal(interpretado.Diagnósticos.ToArray(), compilado.Diagnósticos.ToArray());
    }

    [Theory]
    [InlineData("Trem lista = [];")]
    [InlineData("penca lista = [];")]
    [InlineData("tentos();")]
    [InlineData("botaMais([]);")]
    [InlineData("x = botaMais([], 1);")]
    public void PencaNãoTemApelidoENativasRespeitamAssinatura(string fonte)
    {
        var interpretado = Pasquale.Vai.DaALetra(fonte);
        var compilado = Compilador.Compile(fonte);
        Assert.NotEmpty(interpretado.Diagnósticos);
        Assert.Equal(interpretado.Diagnósticos.ToArray(), compilado.Diagnósticos.ToArray());
    }

    [Theory]
    [InlineData("x = quantos([]);")]
    [InlineData("quantos([]);")]
    [InlineData("x = tento([]);")]
    public void NomeAntigoOuSingularDeTentosÉFunçãoDesconhecida(string fonte)
    {
        var interpretado = Pasquale.Vai.DaALetra(fonte);
        var compilado = Compilador.Compile(fonte);
        Assert.Equal("GR202", Assert.Single(interpretado.Diagnósticos).Código);
        Assert.Equal(interpretado.Diagnósticos.ToArray(), compilado.Diagnósticos.ToArray());
    }

    [Fact]
    public void DeuRuimCapturaÍndiceForaDaPenca()
    {
        const string fonte = "caiDentro { x = [][0]; } deuRuim (erro) { Blá(erro); }";
        foreach (var retorno in new[] { Pasquale.Vai.DaALetra(fonte), Máquina.Rode(CompileELê(fonte)) })
        {
            Assert.Empty(retorno.Diagnósticos);
            Assert.Equal("Uai, o índice 0 tá fora da Penca.", Assert.Single(retorno.Saída));
        }
    }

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
    [InlineData("Sérião x = nem (3 > 5) grudado (\"o\" + \"i\") == \"oi\";")]
    [InlineData("x = migué grudado (1 / 0 == 0);")]
    [InlineData("x = éVera tantoFaz (1 / 0 == 0);")]
    public void PreservaResultadoInclusiveAoPularExpressão(string fonte) => ConfiraParidade(fonte);

    [Theory]
    [InlineData("""
        Pingado total = 0;
        contaNoDedo (i = 0; i < 4; i = i + 1) {
            sepá (i == 1) { pulaEssa; }
            Pingado n = 0;
            tocaOBarco (n < 3) {
                n = n + 1;
                sepá (n == 2) { pulaEssa; }
                total = total + n;
            }
            Blá("volta");
        }
        res = total;
        """)]
    [InlineData("""
        Pingado soma = 0;
        contaNoDedo (i = 0; i < 4; i = i + 1) {
            caiDentro {
                sepá (i == 2) { pulaEssa; }
                soma = soma + i;
            } deuRuim {
                Blá("não");
            }
        }
        caiDentro { celoko "fora"; } deuRuim (erro) { Blá(erro); }
        res = soma;
        """)]
    public void PulaEssaPreservaParidadeNoBytecode(string fonte) => ConfiraParidade(fonte);

    [Theory]
    [InlineData("""
        Pingado ordem = 0;
        Pingado resultado = combina(marca(1), marca(2));
        puxadinho marca(n) { ordem = ordem * 10 + n; vaza ordem; }
        puxadinho combina(a, b) { vaza a * 100 + b; }
        """, 112L)]
    [InlineData("""
        Pingado número = 5;
        puxadinho leia() { vaza número; }
        puxadinho muda(número) {
            número = número + 1;
            Pingado temporário = número * 2;
            vaza temporário + leia();
        }
        resultado = muda(número) + muda(número) + número;
        """, 39L)]
    [InlineData("""
        puxadinho ache() {
            contaNoDedo (i = 0; i < 5; i = i + 1) {
                tocaOBarco (éVera) { sepá (i == 2) { vaza i; } bréca; }
            }
            vaza -1;
        }
        resultado = ache();
        """, 2L)]
    [InlineData("""
        puxadinho par(n) { sepá (n == 0 tantoFaz ímpar(n - 1) == 1) { vaza 1; } vaza 0; }
        puxadinho ímpar(n) { sepá (n != 0 grudado par(n - 1) == 1) { vaza 1; } vaza 0; }
        resultado = ímpar(31);
        """, 1L)]
    public void PreservaResultadoComQuadrosDeChamada(string fonte, long esperado)
    {
        Assert.Equal(esperado, Pasquale.Vai.DaALetra(fonte).Resultado?.Pingado);
        ConfiraParidade(fonte);
    }

    [Fact]
    public void ChamadaComoInstruçãoDescartaValorESaiComOuSemVaza()
    {
        const string fonte = """
            puxadinho eco() { Blá("ô"); }
            puxadinho chega() { vaza; Blá("não"); }
            puxadinho valor() { vaza 5; }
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
    [InlineData("puxadinho afunda() {\n  afunda();\n}\nafunda();", "GR307")]
    [InlineData("puxadinho afunda(n) { sepá (n == 0) { vaza 0; } vaza afunda(n - 1); }\nx = afunda(32);", "GR307")]
    [InlineData("puxadinho vazia() {}\nx = vazia();", "GR308")]
    [InlineData("puxadinho vazia() { vaza; }\nx = vazia();", "GR308")]
    [InlineData("puxadinho leia() { vaza depois; }\nx = leia();\ndepois = 42;", "GR201")]
    [InlineData("puxadinho conta(n) { vaza 5 / n; }\nx = conta(0);", "GR301")]
    [InlineData("puxadinho eco(n) { Pingado x = n; vaza x; }\nx = eco(migué);", "GR303")]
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
    [InlineData("x = 8 / 0.0;", "GR301")]
    [InlineData("x = 79228162514264337593543950335.0 * 2;", "GR302")]
    [InlineData("Trocado x = 1.0; x = 1;", "GR303")]
    [InlineData("viraPingado(3.5);", "GR303")]
    [InlineData("x = 9223372036854775807 + 1;", "GR302")]
    [InlineData("x = -9223372036854775808 - 1;", "GR302")]
    [InlineData("x = 9223372036854775807 * 2;", "GR302")]
    [InlineData("x = -9223372036854775808 / -1;", "GR302")]
    [InlineData("x = --9223372036854775808;", "GR302")]
    [InlineData("Pingado x = 1; x = migué;", "GR303")]
    [InlineData("Sérião x = 1;", "GR303")]
    [InlineData("Mimimi x = \"oi\" + 2;", "GR303")]
    [InlineData("Blá(1);", "GR303")]
    [InlineData("viraPingado(42);", "GR303")]
    [InlineData("sepá (1) {}", "GR303")]
    [InlineData("x = éVera grudado 1;", "GR303")]
    [InlineData("x = migué tantoFaz (1 / 0 == 0);", "GR301")]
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
        ConfiraFalha(Máquina.Rode(Compile("tocaOBarco (éVera) {}"), null, new(20)),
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
        puxadinho explode() { celoko "boom"; }
        puxadinho seguro() {
            caiDentro {
                vaza 10 + explode();
            } deuRuim (err) {
                Blá(err);
                vaza 41;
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
        puxadinho saiCedo() {
            caiDentro { vaza 5; } deuRuim { vaza 0; }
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
    [InlineData("puxadinho explode() { celoko \"na função\"; }\nexplode();", "GR309")]
    [InlineData("contaNoDedo (i = 0; i < 2; i = i + 1) { caiDentro { bréca; } deuRuim { Blá(\"não\"); } }\nceloko \"fora\";", "GR309")]
    [InlineData("contaNoDedo (i = 0; i < 2; i = i + 1) { caiDentro { pulaEssa; } deuRuim { Blá(\"não\"); } }\nceloko \"fora\";", "GR309")]
    [InlineData("puxadinho sai() { caiDentro { vaza 1; } deuRuim { vaza 0; } }\nx = sai();\nceloko \"fora\";", "GR309")]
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
        var laço = CompileELê("caiDentro { tocaOBarco (éVera) { } } deuRuim { Blá(\"pegou\"); }");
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
        Assert.Equal(esperado.Resultado?.Sérião, resultado.Resultado?.Sérião);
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
