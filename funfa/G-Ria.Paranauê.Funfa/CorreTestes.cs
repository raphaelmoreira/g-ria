using System.Diagnostics;
using System.Text;
using G_Ria.Corre;
using G_ria.Xodó.Basicão;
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

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RodeMostraAPerguntaAntesDeLerAResposta(bool compilado)
    {
        using var pasta = new PastaTemporária();
        var fonte = Path.Combine(pasta.Caminho, "prosa.gria");
        File.WriteAllText(fonte, """
            Blá("Ô, sô!");
            Desembucha("Tudo bão?");
            Mimimi nome = Desembucha("Qual seu nome?");
            Blá(nome);
            """);
        if (compilado)
            Assert.Equal((0, "", ""), Execute(["compile", fonte]));

        var (código, saída, erros) = Execute(
            ["rode", compilado ? Path.ChangeExtension(fonte, ".griac") : fonte], "Sim\nJoão\n");

        Assert.Equal(0, código);
        Assert.Empty(erros);
        Assert.Equal(string.Join(Environment.NewLine, "Ô, sô!", "Tudo bão?", "Qual seu nome?", "João", ""), saída);
    }

    [Fact]
    public void ProseieLêRespostaSemInterpretáLaComoComando()
    {
        var (código, saída, erros) = Execute(["proseie"], """
            Mimimi nome = Desembucha("Qual seu nome?");
            João
            Blá(nome);
            """);

        Assert.Equal(0, código);
        Assert.Empty(erros);
        Assert.Equal(string.Join(Environment.NewLine, "Qual seu nome?", "João", ""), saída);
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
        Assert.Contains("compile arquivo.gria [destino.griac], rode arquivo.gria, rode arquivo.griac ou proseie", erros);
    }

    [Theory]
    [InlineData("ola-do-artigo.gria", false)]
    [InlineData("mimimi-do-artigo.gria", true)]
    [InlineData("raphael-do-artigo.gria", false)]
    [InlineData("ola-do-manual.gria", false)]
    [InlineData("if_while_bool.gria", false)]
    [InlineData("test.gria", false)]
    [InlineData("functions.gria", false)]
    [InlineData("functions-primos.gria", true)]
    public async Task ArtefatoRodaEmOutroProcessoSemAFonte(string nome, bool destinoExplícito)
    {
        using var pasta = new PastaTemporária();
        var arquivo = Path.Combine(pasta.Caminho, nome);
        File.Copy(Path.Combine(AppContext.BaseDirectory, nome), arquivo);
        var fonte = Fonte.DeUtf8(File.ReadAllBytes(arquivo));
        var esperado = Pasquale.Vai.DaALetra(fonte.Texto);
        Assert.Empty(esperado.Diagnósticos);

        var artefato = destinoExplícito
            ? Path.Combine(pasta.Caminho, "outra prosa.GRIAC")
            : Path.ChangeExtension(arquivo, ".griac");
        var compilação = await ExecuteEmProcesso(destinoExplícito ? ["compile", arquivo, artefato] : ["compile", arquivo]);
        Assert.Equal((0, "", ""), compilação);
        Assert.True(File.Exists(artefato));

        File.Delete(arquivo);
        Assert.False(File.Exists(arquivo));
        var execução = await ExecuteEmProcesso("rode", artefato);

        Assert.Equal(0, execução.Código);
        Assert.Empty(execução.Erros);
        Assert.Equal(string.Concat(esperado.Saída.Select(linha => linha + Environment.NewLine)), execução.Saída);
    }

    [Theory]
    [InlineData("Blá(\"antes\");\npuxadinho funda() {\n  funda();\n}\nfunda();", true, "GR307")]
    [InlineData("Blá(\"antes\");\npuxadinho vazia() { vaza; }\nx = vazia();", true, "GR308")]
    [InlineData("puxadinho id(a) { vaza a; }\nid();", false, "GR203")]
    [InlineData("vaza 42;", false, "GR207")]
    public async Task FunçõesTrazemOMesmoDiagnósticoQueOInterpretador(string fonte, bool geraArtefato, string código)
    {
        using var pasta = new PastaTemporária();
        var arquivo = Path.Combine(pasta.Caminho, "prosa.gria");
        var artefato = Path.ChangeExtension(arquivo, ".griac");
        File.WriteAllText(arquivo, fonte);
        var esperado = await ExecuteEmProcesso("rode", arquivo);
        Assert.Equal(1, esperado.Código);
        Assert.StartsWith(código + " ", esperado.Erros);

        var compilação = await ExecuteEmProcesso("compile", arquivo);
        Assert.Equal(geraArtefato, File.Exists(artefato));
        if (!geraArtefato)
        {
            Assert.Equal(esperado, compilação);
            return;
        }

        Assert.Equal((0, "", ""), compilação);
        File.Delete(arquivo);
        Assert.Equal(esperado, await ExecuteEmProcesso("rode", artefato));
    }

    [Theory]
    [InlineData("47524941010000000000000000000100000000", "o .griac acabou antes da hora")]
    [InlineData("475249410400", "não conheço a versão 4 do .griac")]
    [InlineData("47524941010000000000000000000200000007000000000000000000", "pilha vazia")]
    public async Task RodeRecusaArtefatoInválido(string bytes, string diagnóstico)
    {
        using var pasta = new PastaTemporária();
        var artefato = Path.Combine(pasta.Caminho, "prosa.griac");
        File.WriteAllBytes(artefato, Convert.FromHexString(bytes));

        var (código, saída, erros) = await ExecuteEmProcesso("rode", artefato);

        Assert.NotEqual(0, código);
        Assert.Empty(saída);
        Assert.Contains(diagnóstico, erros);
    }

    [Theory]
    [InlineData("426CC3A128224F692229", "GR101")]
    [InlineData("FF", "não tá em UTF-8")]
    public async Task CompileRecusaFonteInválidaSemCriarArtefato(string bytes, string diagnóstico)
    {
        using var pasta = new PastaTemporária();
        var arquivo = Path.Combine(pasta.Caminho, "prosa.gria");
        File.WriteAllBytes(arquivo, Convert.FromHexString(bytes));

        var (código, saída, erros) = await ExecuteEmProcesso("compile", arquivo);

        Assert.NotEqual(0, código);
        Assert.Empty(saída);
        Assert.Contains(diagnóstico, erros);
        Assert.False(File.Exists(Path.ChangeExtension(arquivo, ".griac")));
    }

    [Fact]
    public void CompileRecusaDestinoSemExtensãoGriac()
    {
        var arquivo = Path.Combine(AppContext.BaseDirectory, "ola-do-artigo.gria");
        using var pasta = new PastaTemporária();
        var destino = Path.Combine(pasta.Caminho, "prosa.txt");

        var (código, saída, erros) = Execute(["compile", arquivo, destino]);

        Assert.NotEqual(0, código);
        Assert.Empty(saída);
        Assert.Contains("precisa terminar com ‘.griac’", erros);
        Assert.Empty(Directory.EnumerateFileSystemEntries(pasta.Caminho));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CompileRecusaSobrescreverAEntrada(bool destinoExplícito)
    {
        using var pasta = new PastaTemporária();
        var arquivo = Path.Combine(pasta.Caminho, "prosa.griac");
        const string fonte = "Blá(\"ô\");";
        File.WriteAllText(arquivo, fonte);
        var destino = Path.Combine(pasta.Caminho, ".", "prosa.griac");

        var (código, saída, erros) = Execute(destinoExplícito ? ["compile", arquivo, destino] : ["compile", arquivo]);

        Assert.NotEqual(0, código);
        Assert.Empty(saída);
        Assert.Contains("não vou sobrescrever o arquivo de entrada", erros);
        Assert.Equal(fonte, File.ReadAllText(arquivo));
    }

    [Fact]
    public void CompileSubstituiArtefatoQueJáExiste()
    {
        var arquivo = Path.Combine(AppContext.BaseDirectory, "ola-do-artigo.gria");
        using var pasta = new PastaTemporária();
        var artefato = Path.Combine(pasta.Caminho, "prosa.griac");
        File.WriteAllBytes(artefato, new byte[1024]);

        Assert.Equal((0, "", ""), Execute(["compile", arquivo, artefato]));
        Assert.Equal((0, "Olá, mundo!" + Environment.NewLine, ""), Execute(["rode", artefato]));
        Assert.Equal(artefato, Assert.Single(Directory.EnumerateFileSystemEntries(pasta.Caminho)));
    }

    [Fact]
    public void CompileComDiagnósticoPreservaArtefatoAnterior()
    {
        using var pasta = new PastaTemporária();
        var arquivo = Path.Combine(pasta.Caminho, "prosa.gria");
        var artefato = Path.ChangeExtension(arquivo, ".griac");
        File.WriteAllText(arquivo, "puxadinho prosa() { vaza \"Ô, sô!\"; } Blá(prosa());");
        Assert.Equal((0, "", ""), Execute(["compile", arquivo]));
        var anterior = File.ReadAllBytes(artefato);

        File.WriteAllText(arquivo, "Blá(semNome);");
        var (código, saída, erros) = Execute(["compile", arquivo]);

        Assert.Equal(1, código);
        Assert.Empty(saída);
        Assert.StartsWith("GR201 1:5:", erros);
        Assert.Equal(anterior, File.ReadAllBytes(artefato));
        Assert.Equal((0, "Ô, sô!" + Environment.NewLine, ""), Execute(["rode", artefato]));
    }

    [Fact]
    public void CompileRemoveTemporárioQuandoNãoConseguePublicarArtefato()
    {
        var arquivo = Path.Combine(AppContext.BaseDirectory, "ola-do-artigo.gria");
        using var pasta = new PastaTemporária();
        var destino = Directory.CreateDirectory(Path.Combine(pasta.Caminho, "prosa.griac")).FullName;

        var (código, saída, erros) = Execute(["compile", arquivo, destino]);

        Assert.NotEqual(0, código);
        Assert.Empty(saída);
        Assert.Contains("não consegui gravar", erros);
        Assert.Equal(destino, Assert.Single(Directory.EnumerateFileSystemEntries(pasta.Caminho)));
        Assert.True(Directory.Exists(destino));
    }

    [Fact]
    public async Task CompileAvisaQuandoNãoConsegueGravarOArtefato()
    {
        var arquivo = Path.Combine(AppContext.BaseDirectory, "ola-do-artigo.gria");
        using var pasta = new PastaTemporária();
        var artefato = Path.Combine(pasta.Caminho, "pasta-inexistente", "prosa.griac");

        var (código, saída, erros) = await ExecuteEmProcesso("compile", arquivo, artefato);

        Assert.NotEqual(0, código);
        Assert.Empty(saída);
        Assert.Contains($"não consegui gravar ‘{artefato}’", erros);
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
            puxadinho diga() { nome = "local"; vaza nome; }
            Blá(diga());
            Pingado nome = 42;
            Blá(diga());
            sepá (nome == 42) { Blá("global"); }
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
            tocaOBarco (conta < 30000) { conta = conta + 1; }
            tocaOBarco (conta < 60000) { conta = conta + 1; }
            sepá (conta == 60000) { Blá("chegou"); }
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
    public void ProseieAceitaPencaEmMaisDeUmaLinha()
    {
        var (código, saída, erros) = Execute(["proseie"], """
            Penca quitutes = ["café",
                "bolo"
            ];
            Blá(quitutes[1]);
            """);

        Assert.Equal(0, código);
        Assert.Equal("bolo" + Environment.NewLine, saída);
        Assert.Empty(erros);
    }

    [Fact]
    public void ProseieEsperaAbrirEFecharBlocoDeFluxoEmMaisDeUmaLinha()
    {
        var (código, saída, erros) = Execute(["proseie"], """
            sepá (1 == 1)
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
    public void ProseieExecutaSepáSemDalinhaAoReceberLinhaEmBranco()
    {
        var (código, saída, erros) = Execute(["proseie"], """
            sepá (éVera) { Blá("então"); }

            Blá("fora");
            """);

        Assert.Equal(0, código);
        Assert.Equal($"então{Environment.NewLine}fora{Environment.NewLine}", saída);
        Assert.Empty(erros);
    }

    [Theory]
    [InlineData("éVera", 1)]
    [InlineData("migué", 10)]
    public void ProseieMantémDalinhaDaPróximaLinhaNoMesmoComando(string condição, int esperado)
    {
        var (código, saída, erros) = Execute(["proseie"], $$"""
            Pingado conta = 0;
            sepá ({{condição}}) {
                conta = conta + 1;
            }
            dalinha {
                conta = conta + 10;
            }
            sepá (conta == {{esperado}}) { Blá("certo"); }
            """);

        Assert.Equal(0, código);
        Assert.Equal("certo" + Environment.NewLine, saída);
        Assert.Empty(erros);
    }

    [Fact]
    public void ProseieAceitaComentárioEntreSepáEDalinha()
    {
        var (código, saída, erros) = Execute(["proseie"], """
            Mimimi texto = "antes";
            sepá (éVera) {
                Blá("então");
            }
            // Ainda tem dalinha.
              // Outra linha de comentário.
            dalinha {
                texto = "dalinha";
            }
            Blá(texto);
            """);

        Assert.Equal(0, código);
        Assert.Equal($"então{Environment.NewLine}antes{Environment.NewLine}", saída);
        Assert.Empty(erros);
    }

    [Fact]
    public void ProseieAceitaCaiDentroEDeuRuimEmVáriasLinhas()
    {
        var (código, saída, erros) = Execute(["proseie"], """
            caiDentro {
                celoko "Faltou café!";
            }
            deuRuim (erro) {
                Blá("peguei: " + erro);
            }
            """);

        Assert.Equal(0, código);
        Assert.Equal("peguei: Faltou café!" + Environment.NewLine, saída);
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

    private static async Task<(int Código, string Saída, string Erros)> ExecuteEmProcesso(params string[] args)
    {
        var executável = OperatingSystem.IsWindows() ? "G-Ria.Corre.exe" : "G-Ria.Corre";
        var início = new ProcessStartInfo(Path.Combine(AppContext.BaseDirectory, executável))
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        foreach (var arg in args)
            início.ArgumentList.Add(arg);

        using var processo = Process.Start(início)!;
        var saída = processo.StandardOutput.ReadToEndAsync();
        var erros = processo.StandardError.ReadToEndAsync();
        await processo.WaitForExitAsync();
        return (processo.ExitCode, await saída, await erros);
    }

    private sealed class PastaTemporária : IDisposable
    {
        public string Caminho { get; } = Directory.CreateTempSubdirectory("corre-").FullName;

        public void Dispose() => Directory.Delete(Caminho, recursive: true);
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
