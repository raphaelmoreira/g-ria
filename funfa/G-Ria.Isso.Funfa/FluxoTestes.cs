using G_ria.Xodó.Basicão;
using Xunit;

namespace G_Ria.Isso.Funfa;

public class FluxoTestes
{
    [Theory]
    [InlineData("1 + 2 * 3 - 4 / 2", 5L)]
    [InlineData("2 - 11 - 3 * 7", -30L)]
    [InlineData("-7 / 2", -3L)]
    [InlineData("-9223372036854775808", long.MinValue)]
    [InlineData("9223372036854775807", long.MaxValue)]
    public void CalculaPingado(string expressão, long esperado)
    {
        var retorno = Pasquale.Vai.DaALetra($"Pingado conta = {expressão};");

        Assert.Empty(retorno.Diagnósticos);
        var valor = Assert.IsType<Vareiável>(retorno.Resultado);
        Assert.Equal(TipoAssim.Pingado, valor.TipoAssim);
        Assert.Equal(esperado, valor.Pingado);
        Assert.Null(valor.Mimimi);
    }

    [Theory]
    [InlineData("1 + 2 * 3 >= 7 e 4 < 5", true)]
    [InlineData("verdadeiro ou falso e falso", true)]
    [InlineData("falso e (1 / 0 == 0)", false)]
    [InlineData("verdadeiro ou (1 / 0 == 0)", true)]
    [InlineData("(falso ou verdadeiro) e não (verdadeiro == falso)", true)]
    [InlineData("(\"a\" + \"b\") == \"ab\" e \"a\" != \"A\"", true)]
    public void CalculaBãoComPrecedênciaECurtoCircuito(string expressão, bool esperado)
    {
        var retorno = Pasquale.Vai.DaALetra($"Bão conta = {expressão};");

        Assert.Empty(retorno.Diagnósticos);
        var valor = Assert.IsType<Vareiável>(retorno.Resultado);
        Assert.Equal(TipoAssim.Bão, valor.TipoAssim);
        Assert.Equal(esperado, valor.Bão);
    }

    [Fact]
    public void DeclaraçãoNoBlocoPodeSombrearEOutraAtribuiçãoAtualizaEscopoExterno()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            Mimimi texto = "fora";
            Mimimi saída = "";
            sepá (verdadeiro) {
                Mimimi texto = texto + " e dentro";
                saída = texto;
            } dalinha {
                saída = "errado";
            }
            Blá(saída);
            Blá(texto);
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal(new[] { "fora e dentro", "fora" }, retorno.Saída);
    }

    [Fact]
    public void BrécaAninhadoSaiDoLaçoMaisPróximoSemExecutarPasso()
    {
        var retorno = Pasquale.Vai.DaALetra("""
            Pingado total = 0;
            Pingado interno = 0;
            contaNoDedo (i = 0; i < 3; i = i + 1) {
                contaNoDedo (interno = 0; interno < 3; interno = interno + 1) {
                    sepá (interno == 1) { bréca; }
                    total = total + 1;
                }
                total = total + interno;
            }
            res = total;
            """);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal(6L, retorno.Resultado?.Pingado);
    }

    [Theory]
    [InlineData("sepá (verdadeiro) { local = 1; } res = local;", "GR201", "local")]
    [InlineData("contaNoDedo (i = 0; i < 1; i = i + 1) {} res = i;", "GR201", "i")]
    [InlineData("sepá (falso) { bréca; }", "GR206", "bréca;")]
    [InlineData("Pingado x = 1; x = falso;", "GR303", "falso")]
    [InlineData("Bão x = 1;", "GR303", "1")]
    [InlineData("Mimimi x = \"Oi\" + 2;", "GR303", "\"Oi\" + 2")]
    [InlineData("sepá (1) {}", "GR303", "1")]
    [InlineData("res = verdadeiro e 1;", "GR303", "1")]
    [InlineData("res = falso ou (1 / 0 == 0);", "GR301", "/")]
    [InlineData("res = 8 / 0;", "GR301", "/")]
    [InlineData("res = 9223372036854775808;", "GR109", "9223372036854775808")]
    [InlineData("res = 9223372036854775807 + 1;", "GR302", "9223372036854775807 + 1")]
    [InlineData("res = -9223372036854775808 / -1;", "GR302", "/")]
    [InlineData("res = --9223372036854775808;", "GR302", "-")]
    public void DevolveDiagnósticoComTrecho(string rabisco, string código, string destacado)
    {
        var retorno = Pasquale.Vai.DaALetra(rabisco);

        Assert.Null(retorno.Resultado);
        var erro = Assert.Single(retorno.Diagnósticos);
        Assert.Equal(código, erro.Código);
        Assert.Equal(destacado, rabisco[erro.Trecho.Início.Deslocamento..erro.Trecho.Fim.Deslocamento]);
    }

    [Fact]
    public void ContaCadaTesteDeCondiçãoMesmoQuandoOCorpoDoLaçoEstáVazio()
    {
        var retorno = Pasquale.Vai.DaALetra("Blá(\"antes\"); tocaOBarco (verdadeiro) {}", null, new(3));

        Assert.Null(retorno.Resultado);
        Assert.Equal("antes", Assert.Single(retorno.Saída));
        Assert.Equal("GR304", Assert.Single(retorno.Diagnósticos).Código);
        Assert.Empty(Pasquale.Vai.DaALetra("tocaOBarco (falso) {}", null, new(1)).Diagnósticos);
    }

    [Fact]
    public void LimitePadrãoParaCrescimentoExponencialDeTextoAntesDoLimiteDeInstruções()
    {
        const string rabisco = "Mimimi x = \"a\"; tocaOBarco (verdadeiro) { x = x + x; }";
        var retorno = Pasquale.Vai.DaALetra(rabisco);

        Assert.Null(retorno.Resultado);
        var erro = Assert.Single(retorno.Diagnósticos);
        Assert.Equal("GR306", erro.Código);
        Assert.Equal("x + x", rabisco[erro.Trecho.Início.Deslocamento..erro.Trecho.Fim.Deslocamento]);
    }

    [Fact]
    public void AplicaLimiteDeTextoConfigurávelEmUnidadesUtf16ALiteraisEConcatenação()
    {
        var opções = new OpçõesDeExecução { LimiteDeTexto = 4 };
        var retorno = Pasquale.Vai.DaALetra("x = \"🧉\" + \"🧉\";", null, opções);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal("🧉🧉", retorno.Resultado?.Mimimi);
        Assert.Equal("GR306", Assert.Single(Pasquale.Vai.DaALetra("x = \"🧉🧉!\";", null, opções).Diagnósticos).Código);
        Assert.Equal("GR306", Assert.Single(Pasquale.Vai.DaALetra("x = \"🧉\" + (\"🧉\" + \"!\");", null, opções).Diagnósticos).Código);
    }

    [Fact]
    public void NãoComeçaExecuçãoJáCancelada()
    {
        var retorno = Pasquale.Vai.DaALetra("Blá(\"não chega aqui\");", null, new(), new(true));

        Assert.Empty(retorno.Saída);
        Assert.Null(retorno.Resultado);
        Assert.Equal("GR305", Assert.Single(retorno.Diagnósticos).Código);
    }

    [Fact]
    public void CancelaExecuçãoEmAndamentoEPreservaSaídaJáEmitida()
    {
        using var cancelamento = new CancellationTokenSource();
        var saída = new SaídaQueCancela(cancelamento);
        var retorno = Pasquale.Vai.DaALetra("tocaOBarco (verdadeiro) { Blá(\"uma vez\"); }",
            saída, new(), cancelamento.Token);

        Assert.Equal("uma vez", Assert.Single(retorno.Saída));
        Assert.Null(retorno.Resultado);
        Assert.Equal("GR305", Assert.Single(retorno.Diagnósticos).Código);
    }

    private sealed class SaídaQueCancela(CancellationTokenSource cancelamento) : ISaída
    {
        public void EscreverLinha(string linha) => cancelamento.Cancel();
    }
}
