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
            ["rode", var arquivo] => Rode(arquivo, entrada, saída, erros),
            ["proseie"] => Proseie(entrada, saída, erros, interativo),
            _ => MostreUso(erros)
        };

    private static int MostreUso(TextWriter erros)
    {
        erros.WriteLine("Uai, chama o Corre assim: compile arquivo.gria [destino.griac], rode arquivo.gria, rode arquivo.griac ou proseie.");
        return 1;
    }

    private static int Rode(string arquivo, TextReader entrada, TextWriter saída, TextWriter erros)
    {
        var terminal = new Terminal(entrada, saída);
        ResultadoDaLetra retorno;
        if (arquivo.EndsWith(Griac.Extensão, StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                using var origem = File.OpenRead(arquivo);
                retorno = Máquina.Rode(Griac.Leia(origem), terminal, new(), entrada: terminal);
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
            retorno = Pasquale.Vai.DaALetra(fonte, terminal, new(), entrada: terminal);
        }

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

            Griac.GraveAtomicamente(retorno.Artefato, destinoCompleto,
                temporário => erros.WriteLine($"Vixe, não consegui apagar o arquivo temporário ‘{temporário}’."));
            return 0;
        }
        catch (Exception erro) when (erro is IOException or UnauthorizedAccessException or ArgumentException)
        {
            erros.WriteLine($"Vixe, não consegui gravar ‘{destino}’.");
            return 1;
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
        var aguardaDalinha = false;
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
            if (aguardaDalinha && (encerrou || !PodeContinuarComDalinha(linha!)))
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
            aguardaDalinha = PodeTerDalinha(comando);
            if (!aguardaDalinha)
                Envie(comando, aceiteContinuação: true);
        }

        void Envie(string comando, bool aceiteContinuação)
        {
            var terminal = new Terminal(entrada, saída, reterSaída: true);
            var retorno = sessão.DaALetra(comando, terminal, new(), entrada: terminal);
            if (retorno.Diagnósticos.Count == 0)
            {
                terminal.MostreSaída();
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

    private static bool PodeContinuarComDalinha(string linha)
    {
        if (string.IsNullOrWhiteSpace(linha))
            return false;

        var léxico = Lexador.Ler(new Fonte(linha));
        return léxico.Tokens[0].Tipo == TipoToken.Dalinha ||
            léxico.Tokens[0].Tipo == TipoToken.Fim && léxico.Diagnósticos.Count == 0;
    }

    private static bool PodeTerDalinha(string comando)
    {
        if (!comando.Contains('}'))
            return false;

        var sintaxe = Parser.Ler(Lexador.Ler(new Fonte(comando)));
        return sintaxe.Diagnósticos.Count == 0 &&
            sintaxe.Programa.Instruções.LastOrDefault() is Sepá { Dalinha: null };
    }

    private static bool FaltaMaisUmaLinha(string fonte, IReadOnlyList<Diagnóstico> diagnósticos)
    {
        var tokens = Lexador.Ler(new Fonte(fonte)).Tokens;
        var fimDoÚltimoToken = tokens.Count > 1 ? tokens[^2].Trecho.Fim.Deslocamento : 0;
        return diagnósticos.All(diagnóstico => diagnóstico.Código switch
        {
            "GR101" => diagnóstico.Trecho.Início.Deslocamento == fimDoÚltimoToken,
            "GR102" or "GR103" or "GR104" or "GR105" or "GR107" or "GR108" or "GR112" or "GR113" =>
                diagnóstico.Trecho.Início.Deslocamento == fonte.Length,
            _ => false
        });
    }

    private sealed class Terminal(TextReader entrada, TextWriter saída, bool reterSaída = false) : IEntrada, ISaída
    {
        private readonly List<string> _linhas = [];

        public void EscreverLinha(string linha)
        {
            if (reterSaída)
                _linhas.Add(linha);
            else
                saída.WriteLine(linha);
        }

        public void MostreSaída()
        {
            foreach (var linha in _linhas)
                saída.WriteLine(linha);
            _linhas.Clear();
        }

        public string? LerLinha(string pergunta)
        {
            MostreSaída();
            saída.WriteLine(pergunta);
            saída.Flush();
            return entrada.ReadLine();
        }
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
