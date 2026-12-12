using G_Ria.Corre;
using Xunit;

namespace G_Ria.Paranauê.Funfa;

public class CorreTestes
{
    [Theory]
    [InlineData("ola-do-artigo.gria", "Olá, mundo!")]
    [InlineData("mimimi-do-artigo.gria", "Olár, mundiça!")]
    [InlineData("raphael-do-artigo.gria", "Olá, Raphael")]
    [InlineData("ola-do-manual.gria", "Olar Mundice!")]
    public void RodeSóEscreveASaídaDoPrograma(string arquivo, string esperado)
    {
        var (código, saída, erros) = Execute(["rode", Path.Combine(AppContext.BaseDirectory, arquivo)]);

        Assert.Equal(0, código);
        Assert.Equal(esperado + Environment.NewLine, saída);
        Assert.Empty(erros);
    }

    [Fact]
    public void RodeRetornaDiagnósticoComLinhaEColuna()
    {
        var (código, saída, erros) = Execute(["rode", Path.Combine(AppContext.BaseDirectory, "variavel-indefinida.gria")]);

        Assert.NotEqual(0, código);
        Assert.Empty(saída);
        Assert.Equal("GR201 2:5: Uai, a variável ‘texto’ ainda não foi definida." + Environment.NewLine, erros);
    }

    [Fact]
    public void RodeAvisaQuandoNãoConsegueAbrirOArquivo()
    {
        var arquivo = Path.Combine(AppContext.BaseDirectory, "arquivo-inexistente.gria");
        var (código, saída, erros) = Execute(["rode", arquivo]);

        Assert.NotEqual(0, código);
        Assert.Empty(saída);
        Assert.Contains($"não consegui abrir ‘{arquivo}’", erros);
    }

    [Fact]
    public void UsoErradoVaiPraSaídaDeErros()
    {
        var (código, saída, erros) = Execute(["rode"]);

        Assert.NotEqual(0, código);
        Assert.Empty(saída);
        Assert.Contains("rode arquivo.gria ou proseie", erros);
    }

    [Fact]
    public void ProseieGuardaVariáveisESóMostraCadaSaídaUmaVez()
    {
        var (código, saída, erros) = Execute(["proseie"], """
            Mimimi nome = "Raphael";
            Blá("Olá, " + nome);
            nome = nome + " Moreira";
            Blá(nome);
            :sair
            Blá("Não era pra chegar aqui.");
            """);

        Assert.Equal(0, código);
        Assert.Equal($"Olá, Raphael{Environment.NewLine}Raphael Moreira{Environment.NewLine}", saída);
        Assert.Empty(erros);
    }

    [Fact]
    public void ProseieAceitaInstruçõesEmMaisDeUmaLinha()
    {
        var (código, saída, erros) = Execute(["proseie"], """
            texto = "Olár, " + // Já termino.
                "mundiça!"
            ;
            Blá(
                texto
            );
            """);

        Assert.Equal(0, código);
        Assert.Equal("Olár, mundiça!" + Environment.NewLine, saída);
        Assert.Empty(erros);
    }

    [Fact]
    public void ProseieNãoGuardaComandoComErroERetornaFalha()
    {
        var (código, saída, erros) = Execute(["proseie"], """
            nome = "Raphael";
            nome = "Outro"; Blá(quem);
            Blá(nome);
            """);

        Assert.NotEqual(0, código);
        Assert.Equal("Raphael" + Environment.NewLine, saída);
        Assert.StartsWith("GR201 1:21: ", erros);
    }

    [Fact]
    public void ProseieAcusaInstruçãoPendenteAoTerminarAEntrada()
    {
        var (código, saída, erros) = Execute(["proseie"], "Blá(\"Olar Mundice!\")");

        Assert.NotEqual(0, código);
        Assert.Empty(saída);
        Assert.StartsWith("GR101 1:21: ", erros);
    }

    private static (int Código, string Saída, string Erros) Execute(string[] args, string texto = "")
    {
        using var entrada = new StringReader(texto);
        using var saída = new StringWriter();
        using var erros = new StringWriter();
        var código = Program.Execute(args, entrada, saída, erros);
        return (código, saída.ToString(), erros.ToString());
    }
}
