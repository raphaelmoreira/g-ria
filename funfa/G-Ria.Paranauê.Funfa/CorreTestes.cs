using System.Diagnostics;
using System.Text;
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
    public void ProseieNãoReligaLocalDeFunçãoQuandoSurgeGlobalComMesmoNome()
    {
        var (código, saída, erros) = Execute(["proseie"], """
            função diga() { nome = "local"; devolve nome; }
            Blá(diga());
            Pingado nome = 42;
            Blá(diga());
            se (nome == 42) { Blá("global"); }
            """);

        Assert.Equal(0, código);
        Assert.Equal($"local{Environment.NewLine}local{Environment.NewLine}global{Environment.NewLine}", saída);
        Assert.Empty(erros);
    }

    [Fact]
    public void ProseieRenovaLimiteDeInstruçõesSemReexecutarComandos()
    {
        var (código, saída, erros) = Execute(["proseie"], """
            Pingado conta = 0;
            enquanto (conta < 30000) { conta = conta + 1; }
            enquanto (conta < 60000) { conta = conta + 1; }
            se (conta == 60000) { Blá("chegou"); }
            """);

        Assert.Equal(0, código);
        Assert.Equal("chegou" + Environment.NewLine, saída);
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
    public void ProseieEsperaAbrirEFecharBlocoDeFluxoEmMaisDeUmaLinha()
    {
        var (código, saída, erros) = Execute(["proseie"], """
            se (1 == 1)
            {
                Blá("dentro");
            }
            Blá("fora");
            """);

        Assert.Equal(0, código);
        Assert.Equal($"dentro{Environment.NewLine}fora{Environment.NewLine}", saída);
        Assert.Empty(erros);
    }

    [Fact]
    public void ProseieExecutaSeSemSenãoAoReceberLinhaEmBranco()
    {
        var (código, saída, erros) = Execute(["proseie"], """
            se (verdadeiro) { Blá("então"); }

            Blá("fora");
            """);

        Assert.Equal(0, código);
        Assert.Equal($"então{Environment.NewLine}fora{Environment.NewLine}", saída);
        Assert.Empty(erros);
    }

    [Theory]
    [InlineData("verdadeiro", 1)]
    [InlineData("falso", 10)]
    public void ProseieMantémSenãoDaPróximaLinhaNoMesmoComando(string condição, int esperado)
    {
        var (código, saída, erros) = Execute(["proseie"], $$"""
            Pingado conta = 0;
            se ({{condição}}) {
                conta = conta + 1;
            }
            senão {
                conta = conta + 10;
            }
            se (conta == {{esperado}}) { Blá("certo"); }
            """);

        Assert.Equal(0, código);
        Assert.Equal("certo" + Environment.NewLine, saída);
        Assert.Empty(erros);
    }

    [Fact]
    public void ProseieAceitaComentárioEntreSeESenão()
    {
        var (código, saída, erros) = Execute(["proseie"], """
            Mimimi texto = "antes";
            se (verdadeiro) {
                Blá("então");
            }
            // Ainda tem senão.
              // Outra linha de comentário.
            senão {
                texto = "senão";
            }
            Blá(texto);
            """);

        Assert.Equal(0, código);
        Assert.Equal($"então{Environment.NewLine}antes{Environment.NewLine}", saída);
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

    [Fact]
    public async Task ProseieLêEEscreveUtf8ComEntradaESaídasRedirecionadas()
    {
        var executável = OperatingSystem.IsWindows() ? "G-Ria.Corre.exe" : "G-Ria.Corre";
        var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        var início = new ProcessStartInfo(Path.Combine(AppContext.BaseDirectory, executável))
        {
            ArgumentList = { "proseie" },
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = utf8,
            StandardOutputEncoding = utf8,
            StandardErrorEncoding = utf8
        };
        using var processo = Process.Start(início)!;
        var saída = processo.StandardOutput.ReadToEndAsync();
        var erros = processo.StandardError.ReadToEndAsync();
        await processo.StandardInput.WriteLineAsync("Blá(\"Olár, mundiça! 🪗\");");
        await processo.StandardInput.WriteLineAsync("Blá(coração);");
        processo.StandardInput.Close();
        await processo.WaitForExitAsync();

        Assert.NotEqual(0, processo.ExitCode);
        Assert.Equal("Olár, mundiça! 🪗" + Environment.NewLine, await saída);
        Assert.Contains("‘coração’ ainda não foi definida.", await erros);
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
