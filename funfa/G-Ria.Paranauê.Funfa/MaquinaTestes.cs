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
    [InlineData("se (1) {}", "GR303")]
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
        ConfiraFalha(resultado, código, Assert.Single(esperado.Diagnósticos).Mensagem);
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
        ConfiraFalha(Máquina.Rode(Compile("enquanto (verdadeiro) {}"), null, new(20)),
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
        ConfiraFalha(retorno, "GR306", "Vixe, esse Mimimi passou do limite de tamanho.");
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

    private static void ConfiraParidade(string fonte)
    {
        var esperado = Pasquale.Vai.DaALetra(fonte);
        var resultado = Máquina.Rode(Compile(fonte));

        Assert.Empty(esperado.Diagnósticos);
        Assert.Empty(resultado.Diagnósticos);
        Assert.Equal(esperado.Saída, resultado.Saída);
        Assert.Equal(esperado.Resultado?.TipoAssim, resultado.Resultado?.TipoAssim);
        Assert.Equal(esperado.Resultado?.Mimimi, resultado.Resultado?.Mimimi);
        Assert.Equal(esperado.Resultado?.Pingado, resultado.Resultado?.Pingado);
        Assert.Equal(esperado.Resultado?.Bão, resultado.Resultado?.Bão);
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
