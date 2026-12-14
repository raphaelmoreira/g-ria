using G_ria.Xodó.Basicão;
using Xunit;

namespace G_Ria.Isso.Funfa;

public class FunçõesTestes
{
    [Fact]
    public void ChamadasCompostasAvaliamArgumentosNaOrdemDoChamador()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            Pingado ordem = 0;
            Pingado resultado = junta(marca(1), marca(2));
            puxadinho marca(n) {
                ordem = ordem * 10 + n;
                vaza ordem;
            }
            puxadinho junta(a, b) {
                vaza a * 100 + b;
            }
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal(112L, retorno.Resultado?.Pingado);
    }

    [Fact]
    public void ParâmetrosELocaisNãoVazamEntreChamadas()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            Pingado número = 5;
            puxadinho altera(número) {
                número = número + 1;
                temporário = número * 2;
                vaza temporário + lêGlobal();
            }
            puxadinho lêGlobal() {
                vaza número;
            }
            Pingado resultado = altera(número) + altera(número) + número;
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal(39L, retorno.Resultado?.Pingado);
    }

    [Fact]
    public void LocalDoChamadorNãoResolveNomeNaFunçãoChamada()
    {
        var análise = Pasquale.Vai.Analise("""
            puxadinho fora(segredo) { vaza dentro(); }
            puxadinho dentro() { vaza segredo; }
            """);

        ConfereDiagnóstico(análise.Diagnósticos, "GR201", 2, 27);
    }

    [Fact]
    public void LeituraGlobalAntesDaInicializaçãoApontaParaONome()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            puxadinho leia() { vaza depois; }
            Pingado antes = leia();
            Pingado depois = 42;
            """);

        ConfereDiagnóstico(retorno.Diagnósticos, "GR201", 1, 25);
    }

    [Fact]
    public void FunçãoLêGlobalAntesEDepoisDeUmaDeclaraçãoTipada()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            x = "antes";
            puxadinho lê() { vaza x; }
            Blá(x);
            Blá(lê());
            Mimimi x = "depois";
            Blá(lê());
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal(new[] { "antes", "antes", "depois" }, retorno.Saída);
    }

    [Fact]
    public void VazaSaiDosLaçosEBrécaSaiSóDoLaçoInterno()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            puxadinho ache() {
                contaNoDedo (i = 0; i < 5; i = i + 1) {
                    tocaOBarco (éVera) {
                        sepá (i == 2) { vaza i; }
                        bréca;
                    }
                }
                vaza -1;
            }
            Pingado resultado = ache();
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal(2L, retorno.Resultado?.Pingado);
    }

    [Fact]
    public void RecursãoMútuaNãoCompartilhaParâmetros()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            puxadinho éPar(n) {
                vaza n == 0 tantoFaz éÍmpar(n - 1);
            }
            puxadinho éÍmpar(n) {
                vaza n != 0 grudado éPar(n - 1);
            }
            Sérião resultado = éPar(8) grudado éÍmpar(7);
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.True(retorno.Resultado?.Sérião);
    }

    [Fact]
    public void RecursãoNoLimiteApontaParaAChamadaQueNãoCabe()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            puxadinho semFim() {
                semFim();
            }
            semFim();
            """);

        var diagnóstico = ConfereDiagnóstico(retorno.Diagnósticos, "GR307", 2, 5);
        Assert.Contains("Vixe", diagnóstico.Mensagem);
    }

    [Fact]
    public void RecursãoComBlocosAninhadosTambémRespeitaOLimite()
    {
        var blocos = string.Concat(Enumerable.Repeat("tocaOBarco (éVera) {", 255));
        var fonte = "puxadinho semFim() {" + blocos + "\n    semFim();\n" + new string('}', 256) + "\nsemFim();";

        var retorno = Pasquale.Vai.DaALetra(fonte);

        ConfereDiagnóstico(retorno.Diagnósticos, "GR307", 2, 5);
    }

    [Fact]
    public async Task ConcatenaçãoRecursivaDeTextosVaziosNãoExpandeCópias()
    {
        var execução = Task.Run(() => Pasquale.Vai.DaALetra("""
            puxadinho duplica(texto) { vaza texto + texto; }
            puxadinho dobra(n) {
                sepá (n == 0) { vaza ""; }
                vaza duplica(dobra(n - 1));
            }
            Blá(dobra(30));
            """));

        var retorno = await execução.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal(string.Empty, Assert.Single(retorno.Saída));
    }

    [Fact]
    public void PodeChamarSemAproveitarRetornoOuSemDevolverValor()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            puxadinho eco(texto) {
                Blá(texto);
            }
            puxadinho chega() {
                vaza;
                Blá("Não era pra chegar aqui.");
            }
            puxadinho cumprimenta() { vaza "bão?"; }
            chega();
            cumprimenta();
            eco(cumprimenta());
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal("bão?", Assert.Single(retorno.Saída));
        Assert.Null(retorno.Resultado);
    }

    [Theory]
    [InlineData("vaza;", "GR207", 1, 1)]
    [InlineData("sepá (migué) { vaza 42; }", "GR207", 1, 16)]
    [InlineData("puxadinho id(a) { vaza a; }\nid();", "GR203", 2, 1)]
    [InlineData("puxadinho id(a) { vaza a; }\nx = id(1, 2);", "GR203", 2, 5)]
    [InlineData("puxadinho eco() {}\nx = eco();", "GR308", 2, 5)]
    [InlineData("puxadinho eco() { vaza; }\nx = eco();", "GR308", 2, 5)]
    [InlineData("puxadinho id(a, a) {}", "GR209", 1, 17)]
    [InlineData("puxadinho id() {}\npuxadinho id() {}", "GR208", 2, 11)]
    [InlineData("puxadinho Blá(texto) {}", "GR208", 1, 11)]
    [InlineData("sepá (éVera) { puxadinho id() {} }", "GR111", 1, 16)]
    public void DiagnósticosDeFunçãoTêmPosição(string fonte, string código, int linha, int coluna)
    {
        var retorno = Pasquale.Vai.DaALetra(fonte);

        ConfereDiagnóstico(retorno.Diagnósticos, código, linha, coluna);
    }

    [Fact]
    public void ExecuçõesDistintasNãoCompartilhamFunções()
    {
        var pasquale = Pasquale.Vai;
        Assert.Empty(pasquale.DaALetra("puxadinho cumprimenta() { vaza \"bão?\"; }").Diagnósticos);

        var retorno = pasquale.DaALetra("cumprimenta();");

        ConfereDiagnóstico(retorno.Diagnósticos, "GR202", 1, 1);
    }

    private static Diagnóstico ConfereDiagnóstico(IReadOnlyList<Diagnóstico> diagnósticos, string código, int linha,
        int coluna)
    {
        var diagnóstico = Assert.Single(diagnósticos);
        Assert.Equal(código, diagnóstico.Código);
        Assert.Equal(linha, diagnóstico.Trecho.Início.Linha);
        Assert.Equal(coluna, diagnóstico.Trecho.Início.Coluna);
        return diagnóstico;
    }
}
