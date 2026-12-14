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
            puxadino marca(n) {
                ordem = ordem * 10 + n;
                devolve ordem;
            }
            puxadino junta(a, b) {
                devolve a * 100 + b;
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
            puxadino altera(número) {
                número = número + 1;
                temporário = número * 2;
                devolve temporário + lêGlobal();
            }
            puxadino lêGlobal() {
                devolve número;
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
            puxadino fora(segredo) { devolve dentro(); }
            puxadino dentro() { devolve segredo; }
            """);

        ConfereDiagnóstico(análise.Diagnósticos, "GR201", 2, 29);
    }

    [Fact]
    public void LeituraGlobalAntesDaInicializaçãoApontaParaONome()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            puxadino leia() { devolve depois; }
            Pingado antes = leia();
            Pingado depois = 42;
            """);

        ConfereDiagnóstico(retorno.Diagnósticos, "GR201", 1, 27);
    }

    [Fact]
    public void FunçãoLêGlobalAntesEDepoisDeUmaDeclaraçãoTipada()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            x = "antes";
            puxadino lê() { devolve x; }
            Blá(x);
            Blá(lê());
            Mimimi x = "depois";
            Blá(lê());
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal(new[] { "antes", "antes", "depois" }, retorno.Saída);
    }

    [Fact]
    public void DevolveSaiDosLaçosEBrécaSaiSóDoLaçoInterno()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            puxadino ache() {
                contaNoDedo (i = 0; i < 5; i = i + 1) {
                    tocaOBarco (verdadeiro) {
                        sepá (i == 2) { devolve i; }
                        bréca;
                    }
                }
                devolve -1;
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
            puxadino éPar(n) {
                devolve n == 0 ou éÍmpar(n - 1);
            }
            puxadino éÍmpar(n) {
                devolve n != 0 e éPar(n - 1);
            }
            Bão resultado = éPar(8) e éÍmpar(7);
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.True(retorno.Resultado?.Bão);
    }

    [Fact]
    public void RecursãoNoLimiteApontaParaAChamadaQueNãoCabe()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            puxadino semFim() {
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
        var blocos = string.Concat(Enumerable.Repeat("tocaOBarco (verdadeiro) {", 255));
        var fonte = "puxadino semFim() {" + blocos + "\n    semFim();\n" + new string('}', 256) + "\nsemFim();";

        var retorno = Pasquale.Vai.DaALetra(fonte);

        ConfereDiagnóstico(retorno.Diagnósticos, "GR307", 2, 5);
    }

    [Fact]
    public async Task ConcatenaçãoRecursivaDeTextosVaziosNãoExpandeCópias()
    {
        var execução = Task.Run(() => Pasquale.Vai.DaALetra("""
            puxadino duplica(texto) { devolve texto + texto; }
            puxadino dobra(n) {
                sepá (n == 0) { devolve ""; }
                devolve duplica(dobra(n - 1));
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
            puxadino eco(texto) {
                Blá(texto);
            }
            puxadino chega() {
                devolve;
                Blá("Não era pra chegar aqui.");
            }
            puxadino cumprimenta() { devolve "bão?"; }
            chega();
            cumprimenta();
            eco(cumprimenta());
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal("bão?", Assert.Single(retorno.Saída));
        Assert.Null(retorno.Resultado);
    }

    [Theory]
    [InlineData("devolve;", "GR207", 1, 1)]
    [InlineData("sepá (falso) { devolve 42; }", "GR207", 1, 16)]
    [InlineData("puxadino id(a) { devolve a; }\nid();", "GR203", 2, 1)]
    [InlineData("puxadino id(a) { devolve a; }\nx = id(1, 2);", "GR203", 2, 5)]
    [InlineData("puxadino eco() {}\nx = eco();", "GR308", 2, 5)]
    [InlineData("puxadino eco() { devolve; }\nx = eco();", "GR308", 2, 5)]
    [InlineData("puxadino id(a, a) {}", "GR209", 1, 16)]
    [InlineData("puxadino id() {}\npuxadino id() {}", "GR208", 2, 10)]
    [InlineData("puxadino Blá(texto) {}", "GR208", 1, 10)]
    [InlineData("sepá (verdadeiro) { puxadino id() {} }", "GR111", 1, 21)]
    public void DiagnósticosDeFunçãoTêmPosição(string fonte, string código, int linha, int coluna)
    {
        var retorno = Pasquale.Vai.DaALetra(fonte);

        ConfereDiagnóstico(retorno.Diagnósticos, código, linha, coluna);
    }

    [Fact]
    public void ExecuçõesDistintasNãoCompartilhamFunções()
    {
        var pasquale = Pasquale.Vai;
        Assert.Empty(pasquale.DaALetra("puxadino cumprimenta() { devolve \"bão?\"; }").Diagnósticos);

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
