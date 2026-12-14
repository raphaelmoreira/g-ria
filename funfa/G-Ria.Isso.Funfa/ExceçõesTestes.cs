using G_ria.Xodó.Basicão;
using Xunit;

namespace G_Ria.Isso.Funfa;

public class ExceçõesTestes
{
    [Fact]
    public void LexadorReconheceApenasGrafiasOficiaisSemApelidos()
    {
        var léxico = Lexador.Ler(new Fonte("caiDentro deuRuim celoko caidentro deuruim Celoko try catch throw"));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal(
            [
                TipoToken.CaiDentro, TipoToken.DeuRuim, TipoToken.Celoko,
                TipoToken.Nome, TipoToken.Nome, TipoToken.Nome,
                TipoToken.Nome, TipoToken.Nome, TipoToken.Nome, TipoToken.Fim
            ],
            léxico.Tokens.Select(t => t.Tipo).ToArray());
    }

    [Theory]
    [InlineData("caiDentro { Blá(\"oi\"); }", "GR112")]
    [InlineData("deuRuim { Blá(\"oi\"); }", "GR112")]
    [InlineData("caiDentro { } deuRuim () { }", "GR102")]
    [InlineData("caiDentro { } deuRuim (err { }", "GR105")]
    [InlineData("celoko;", "GR104")]
    [InlineData("celoko \"ops\"", "GR101")]
    public void ParserRejeitaSintaxeInválida(string fonte, string código)
    {
        var análise = Pasquale.Vai.Analise(fonte);

        Assert.Contains(análise.Diagnósticos, d => d.Código == código);
    }

    [Fact]
    public void CaiDentroSemErroPulaDeuRuim()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            caiDentro {
                Blá("tudo certo");
            } deuRuim (erro) {
                Blá("não roda: " + erro);
            }
            Blá("seguiu");
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal(["tudo certo", "seguiu"], retorno.Saída);
    }

    [Fact]
    public void CelokoÉCapturadoPorDeuRuimComESemVariável()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            caiDentro {
                Blá("antes");
                celoko "Faltou " + "café!";
                Blá("depois");
            } deuRuim (erro) {
                Blá("peguei: " + erro);
            }
            caiDentro {
                celoko ("sem variável");
            } deuRuim {
                Blá("tratou");
            }
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal(["antes", "peguei: Faltou café!", "tratou"], retorno.Saída);
    }

    [Fact]
    public void CelokoSemCaiDentroDevolveGR309()
    {
        const string fonte = "Blá(\"antes\"); celoko \"Acabou o bolo!\"; Blá(\"depois\");";
        var retorno = Pasquale.Vai.DaALetra(fonte);

        Assert.Equal(["antes"], retorno.Saída);
        var erro = Assert.Single(retorno.Diagnósticos);
        Assert.Equal("GR309", erro.Código);
        Assert.Equal("Celoko! Acabou o bolo!", erro.Mensagem);
        Assert.Equal("celoko \"Acabou o bolo!\";", fonte.Substring(erro.Trecho.Início.Deslocamento, erro.Trecho.Comprimento));
    }

    [Fact]
    public void CelokoVazioSemCaiDentroDevolveMensagemCurta()
    {
        var retorno = Pasquale.Vai.DaALetra("celoko \"\";");

        var erro = Assert.Single(retorno.Diagnósticos);
        Assert.Equal("GR309", erro.Código);
        Assert.Equal("Celoko!", erro.Mensagem);
    }

    [Fact]
    public void CelokoExigeMimimi()
    {
        var retorno = Pasquale.Vai.DaALetra("celoko 42;");

        var erro = Assert.Single(retorno.Diagnósticos);
        Assert.Equal("GR303", erro.Código);
    }

    [Theory]
    [InlineData("x = 1 / 0;", "Opa, não dá pra dividir por zero.")]
    [InlineData("x = 9223372036854775807 + 1;", "Vixe, a conta estourou o tamanho de um Pingado.")]
    [InlineData("Pingado x = \"oi\";", "Uai, aqui era pra ser Pingado, mas veio Mimimi.")]
    [InlineData("celoko 123;", "Uai, aqui era pra ser Mimimi, mas veio Pingado.")]
    public void DeuRuimCapturaErrosDeExecução(string instrução, string mensagemEsperada)
    {
        var retorno = Pasquale.Vai.DaALetra($$"""
            caiDentro {
                {{instrução}}
            } deuRuim (erro) {
                Blá(erro);
            }
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal([mensagemEsperada], retorno.Saída);
    }

    [Fact]
    public void VariávelDoDeuRuimFicaNoEscopoSombreiaForaETemTipoMimimi()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            Mimimi erro = "fora";
            caiDentro {
                celoko "dentro";
            } deuRuim (erro) {
                Blá(erro);
            }
            Blá(erro);
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal(["dentro", "fora"], retorno.Saída);

        var vazou = Pasquale.Vai.Analise("caiDentro { celoko \"x\"; } deuRuim (err) { } Blá(err);");
        Assert.Contains(vazou.Diagnósticos, d => d.Código == "GR201");

        var tipoErrado = Pasquale.Vai.DaALetra("caiDentro { celoko \"x\"; } deuRuim (err) { err = 1; }");
        Assert.Equal("GR303", Assert.Single(tipoErrado.Diagnósticos).Código);
    }

    [Fact]
    public void ExceçãoPropagaEntreFunçõesEAninhamentosERelançamento()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            puxadino explode() {
                celoko "boom";
            }
            puxadino seguro() {
                caiDentro {
                    devolve 10 + explode();
                } deuRuim (err) {
                    Blá("interno: " + err);
                    devolve 41;
                }
            }
            caiDentro {
                Pingado valor = 1 + seguro();
                sepá (valor == 42) {
                    Blá("somou 42");
                }
                caiDentro {
                    explode();
                } deuRuim (err) {
                    celoko "relançado: " + err;
                }
            } deuRuim (err) {
                Blá(err);
            }
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal(["interno: boom", "somou 42", "relançado: boom"], retorno.Saída);
    }

    [Fact]
    public void BrécaEDevolveDentroDoCaiDentroDesarmamTratador()
    {
        var comBréca = Pasquale.Vai.DaALetra("""
            contaNoDedo (i = 0; i < 3; i = i + 1) {
                caiDentro {
                    sepá (i == 1) { bréca; }
                } deuRuim {
                    Blá("não deveria pegar");
                }
            }
            celoko "fora do laço";
            """);

        Assert.Empty(comBréca.Saída);
        Assert.Equal("GR309", Assert.Single(comBréca.Diagnósticos).Código);

        var comDevolve = Pasquale.Vai.DaALetra("""
            puxadino saiCedo() {
                caiDentro {
                    devolve 7;
                } deuRuim {
                    devolve 0;
                }
            }
            Pingado n = saiCedo();
            celoko "depois da função";
            """);

        Assert.Equal("GR309", Assert.Single(comDevolve.Diagnósticos).Código);
    }

    [Fact]
    public void FalhaNaCondiçãoDoSepáDentroDoCaiDentroDesarmaOTratador()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            caiDentro {
                sepá (1 / 0 == 1) {
                    Blá("então");
                }
                Blá("depois do sepá");
            } deuRuim {
                Blá("pegou");
            }
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal(["pegou"], retorno.Saída);

        var relançado = Pasquale.Vai.DaALetra("""
            caiDentro {
                sepá (1 / 0 == 1) {
                    Blá("então");
                }
            } deuRuim {
                celoko "do catch";
            }
            """);

        var erro = Assert.Single(relançado.Diagnósticos);
        Assert.Equal("GR309", erro.Código);
        Assert.Equal("Celoko! do catch", erro.Mensagem);
    }

    [Fact]
    public void DeuRuimNãoCapturaLimitesDoHostNemCancelamento()
    {
        var limiteInstruções = Pasquale.Vai.DaALetra(
            "caiDentro { tocaOBarco (verdadeiro) { } } deuRuim { Blá(\"pegou\"); }",
            null, new(50));
        Assert.Empty(limiteInstruções.Saída);
        Assert.Equal("GR304", Assert.Single(limiteInstruções.Diagnósticos).Código);

        var limiteTexto = Pasquale.Vai.DaALetra(
            "caiDentro { Mimimi x = \"123456\"; } deuRuim { Blá(\"pegou\"); }",
            null, new() { LimiteDeTexto = 3 });
        Assert.Empty(limiteTexto.Saída);
        Assert.Equal("GR306", Assert.Single(limiteTexto.Diagnósticos).Código);

        using var cts = new CancellationTokenSource();
        var cancelado = Pasquale.Vai.DaALetra(
            "caiDentro { Blá(\"antes\"); Blá(\"depois\"); } deuRuim { Blá(\"pegou\"); }",
            new CancelaAoEscrever(cts), new(), cts.Token);
        Assert.Equal(["antes"], cancelado.Saída);
        Assert.Equal("GR305", Assert.Single(cancelado.Diagnósticos).Código);
    }

    private sealed class CancelaAoEscrever(CancellationTokenSource cts) : ISaída
    {
        public void EscreverLinha(string linha) => cts.Cancel();
    }
}
