using System.Text;
using G_ria.Paranauê;
using G_ria.Xodó.Basicão;

namespace G_Ria.Corre;

public static class Program
{
    public static int Main(string[] args)
    {
        var entradaRedirecionada = Console.IsInputRedirected;
        var codificaçãoDeEntradaOriginal = entradaRedirecionada ? Console.InputEncoding : null;
        var codificaçãoDeSaídaOriginal = Console.OutputEncoding;
        var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        try
        {
            if (entradaRedirecionada)
                Console.InputEncoding = utf8;
            Console.OutputEncoding = utf8;
            return Execute(args, Console.In, Console.Out, Console.Error, !entradaRedirecionada);
        }
        finally
        {
            Console.OutputEncoding = codificaçãoDeSaídaOriginal;
            if (codificaçãoDeEntradaOriginal is not null)
                Console.InputEncoding = codificaçãoDeEntradaOriginal;
        }
    }

    public static int Execute(string[] args, TextReader entrada, TextWriter saída, TextWriter erros,
        bool interativo = false) =>
        args switch
        {
            ["compile", var arquivo] => Compile(arquivo, Path.ChangeExtension(arquivo, Griac.Extensão), erros),
            ["compile", var arquivo, var destino] => Compile(arquivo, destino, erros),
            ["rode", var arquivo] => Rode(arquivo, saída, erros),
            ["proseie"] => Proseie(entrada, saída, erros, interativo),
            _ => MostreUso(erros)
        };

    private static int MostreUso(TextWriter erros)
    {
        erros.WriteLine("Uai, chama o Corre assim: compile arquivo.gria [destino.griac], rode arquivo.gria, rode arquivo.griac ou proseie.");
        return 1;
    }

    private static int Rode(string arquivo, TextWriter saída, TextWriter erros)
    {
        ResultadoDaLetra retorno;
        if (arquivo.EndsWith(Griac.Extensão, StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                using var origem = File.OpenRead(arquivo);
                retorno = Máquina.Rode(Griac.Leia(origem));
            }
            catch (InvalidDataException erro)
            {
                erros.WriteLine($"‘{arquivo}’: {erro.Message}");
                return 1;
            }
            catch (Exception erro) when (erro is IOException or UnauthorizedAccessException or ArgumentException)
            {
                erros.WriteLine($"Vixe, não consegui abrir ‘{arquivo}’ pra leitura.");
                return 1;
            }
        }
        else
        {
            var fonte = LeiaFonte(arquivo, erros);
            if (fonte is null)
                return 1;
            retorno = Pasquale.Vai.DaALetra(fonte);
        }

        EscrevaSaída(saída, retorno.Saída);
        MostreDiagnósticos(erros, retorno.Diagnósticos);
        return retorno.Diagnósticos.Count == 0 ? 0 : 1;
    }

    private static int Compile(string arquivo, string destino, TextWriter erros)
    {
        if (!destino.EndsWith(Griac.Extensão, StringComparison.OrdinalIgnoreCase))
        {
            erros.WriteLine($"Uai, o artefato compilado precisa terminar com ‘{Griac.Extensão}’.");
            return 1;
        }

        string? temporário = null;
        try
        {
            var destinoCompleto = Path.GetFullPath(destino);
            var comparação = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            if (string.Equals(Path.GetFullPath(arquivo), destinoCompleto, comparação))
            {
                erros.WriteLine("Opa, não vou sobrescrever o arquivo de entrada com o artefato compilado.");
                return 1;
            }

            var fonte = LeiaFonte(arquivo, erros);
            if (fonte is null)
                return 1;

            var retorno = Compilador.Compile(fonte);
            if (retorno.Artefato is null)
            {
                MostreDiagnósticos(erros, retorno.Diagnósticos);
                return 1;
            }

            var caminhoTemporário = Path.Combine(Path.GetDirectoryName(destinoCompleto)!, $".griac-{Guid.NewGuid():N}.tmp");
            using (var saída = new FileStream(caminhoTemporário, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                temporário = caminhoTemporário;
                Griac.Grave(retorno.Artefato, saída);
            }
            File.Move(temporário, destinoCompleto, overwrite: true);
            temporário = null;
            return 0;
        }
        catch (Exception erro) when (erro is IOException or UnauthorizedAccessException or ArgumentException)
        {
            erros.WriteLine($"Vixe, não consegui gravar ‘{destino}’.");
            return 1;
        }
        finally
        {
            if (temporário is not null)
            {
                try
                {
                    File.Delete(temporário);
                }
                catch (Exception erro) when (erro is IOException or UnauthorizedAccessException)
                {
                    erros.WriteLine($"Vixe, não consegui apagar o arquivo temporário ‘{temporário}’.");
                }
            }
        }
    }

    private static string? LeiaFonte(string arquivo, TextWriter erros)
    {
        try
        {
            return Fonte.DeUtf8(File.ReadAllBytes(arquivo)).Texto;
        }
        catch (DecoderFallbackException)
        {
            erros.WriteLine($"Vixe, ‘{arquivo}’ não tá em UTF-8.");
            return null;
        }
        catch (Exception erro) when (erro is IOException or UnauthorizedAccessException or ArgumentException)
        {
            erros.WriteLine($"Vixe, não consegui abrir ‘{arquivo}’ pra leitura.");
            return null;
        }
    }

    private static int Proseie(TextReader entrada, TextWriter saída, TextWriter erros, bool interativo)
    {
        var sessão = Pasquale.Vai.AbraSessão();
        var trecho = new StringBuilder();
        IReadOnlyList<Diagnóstico> diagnósticosPendentes = [];
        var aguardaSenão = false;
        var houveErro = false;

        if (interativo)
            erros.WriteLine("Bora prosear! Digite :sair pra fechar a prosa.");

        while (true)
        {
            if (interativo)
            {
                erros.Write(trecho.Length == 0 ? "prosa> " : "...> ");
                erros.Flush();
            }

            var linha = entrada.ReadLine();
            var encerrou = linha is null || linha.Trim() == ":sair";
            if (aguardaSenão && (encerrou || !PodeContinuarComSenão(linha!)))
                Envie(trecho.ToString(), aceiteContinuação: false);
            if (encerrou)
            {
                MostreDiagnósticos(erros, diagnósticosPendentes);
                return houveErro || diagnósticosPendentes.Count != 0 ? 1 : 0;
            }

            if (trecho.Length != 0)
                trecho.Append('\n');
            trecho.Append(linha);
            var comando = trecho.ToString();
            aguardaSenão = PodeTerSenão(comando);
            if (!aguardaSenão)
                Envie(comando, aceiteContinuação: true);
        }

        void Envie(string comando, bool aceiteContinuação)
        {
            var retorno = sessão.DaALetra(comando);
            if (retorno.Diagnósticos.Count == 0)
            {
                EscrevaSaída(saída, retorno.Saída);
            }
            else if (aceiteContinuação && FaltaMaisUmaLinha(comando, retorno.Diagnósticos))
            {
                diagnósticosPendentes = retorno.Diagnósticos;
                return;
            }
            else
            {
                MostreDiagnósticos(erros, retorno.Diagnósticos);
                houveErro = true;
            }

            diagnósticosPendentes = [];
            trecho.Clear();
        }
    }

    private static bool PodeContinuarComSenão(string linha)
    {
        if (string.IsNullOrWhiteSpace(linha))
            return false;

        var léxico = Lexador.Ler(new Fonte(linha));
        return léxico.Tokens[0].Tipo == TipoToken.Senão ||
            léxico.Tokens[0].Tipo == TipoToken.Fim && léxico.Diagnósticos.Count == 0;
    }

    private static bool PodeTerSenão(string comando)
    {
        if (!comando.Contains('}'))
            return false;

        var sintaxe = Parser.Ler(Lexador.Ler(new Fonte(comando)));
        return sintaxe.Diagnósticos.Count == 0 &&
            sintaxe.Programa.Instruções.LastOrDefault() is Se { Senão: null };
    }

    private static bool FaltaMaisUmaLinha(string fonte, IReadOnlyList<Diagnóstico> diagnósticos)
    {
        var tokens = Lexador.Ler(new Fonte(fonte)).Tokens;
        var fimDoÚltimoToken = tokens.Count > 1 ? tokens[^2].Trecho.Fim.Deslocamento : 0;
        return diagnósticos.All(diagnóstico => diagnóstico.Código switch
        {
            "GR101" => diagnóstico.Trecho.Início.Deslocamento == fimDoÚltimoToken,
            "GR102" or "GR103" or "GR104" or "GR105" or "GR107" or "GR108" =>
                diagnóstico.Trecho.Início.Deslocamento == fonte.Length,
            _ => false
        });
    }

    private static void EscrevaSaída(TextWriter saída, IEnumerable<string> linhas)
    {
        foreach (var linha in linhas)
            saída.WriteLine(linha);
    }

    private static void MostreDiagnósticos(TextWriter erros, IReadOnlyList<Diagnóstico> diagnósticos)
    {
        foreach (var diagnóstico in diagnósticos)
        {
            var posição = diagnóstico.Trecho.Início;
            erros.WriteLine($"{diagnóstico.Código} {posição.Linha}:{posição.Coluna}: {diagnóstico.Mensagem}");
        }
    }
}
