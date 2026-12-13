using System.Globalization;
using System.Text;
using G_ria.Xodó.Basicão;

namespace G_Ria.Caranga.Web.Playground;

public sealed record Sugestão(string Nome, string Categoria, string Assinatura, string Descrição,
    string Exemplo, string Inserção, int Cursor);
public sealed record AjudaDeChamada(string Nome, string[] Parâmetros, int Ativo);
public sealed record Consulta(int Início, int Fim, string Prefixo, IReadOnlyList<Sugestão> Sugestões,
    AjudaDeChamada? Chamada);

// Usa o mesmo léxico do motor; não executa código e tolera um programa ainda incompleto.
public static class Inteligência
{
    private static Sugestão Item(string nome, string categoria, string assinatura, string descrição, string exemplo, string molde)
    {
        var cursor = molde.IndexOf('|');
        return new(nome, categoria, assinatura, descrição, exemplo, molde.Replace("|", ""), cursor);
    }

    private static readonly Sugestão[] Catálogo =
    [
        Item("Blá", "Função nativa", "Blá(texto)", "Escreve um Mimimi na Matraca. Não devolve valor.", "Blá(\"Ô, mundo!\");", "Blá(\"|\")"),
        Item("Mimimi", "Tipo", "Mimimi nome = texto;", "Declara texto. Junte dois textos com +.", "Mimimi nome = \"Zé\";", "Mimimi |"),
        Item("Pingado", "Tipo", "Pingado nome = inteiro;", "Declara um inteiro de 64 bits.", "Pingado visitas = 5;", "Pingado |"),
        Item("Bão", "Tipo", "Bão nome = condição;", "Declara verdadeiro ou falso.", "Bão temCafé = verdadeiro;", "Bão |"),
        Item("sepá", "Decisão", "sepá (condição) { ... }", "Executa o bloco quando a condição é verdadeira.", "sepá (idade >= 18) { Blá(\"Pode entrar!\"); }", "sepá (|) {\n    \n}"),
        Item("dalinha", "Decisão", "dalinha { ... }", "É o outro caminho de um sepá, quando a condição é falsa.", "sepá (temCafé) { Blá(\"Bora!\"); } dalinha { Blá(\"Espera...\"); }", "dalinha {\n    |\n}"),
        Item("enquanto", "Laço", "enquanto (condição) { ... }", "Repete enquanto a condição for verdadeira.", "enquanto (n < 5) { n = n + 1; }", "enquanto (|) {\n    \n}"),
        Item("percorre", "Laço", "percorre (início; condição; passo) { ... }", "Repete com início, condição e passo. O contador fica no laço.", "percorre (i = 0; i < 5; i = i + 1) { Blá(\"Oi!\"); }", "percorre (i = 0; i < |; i = i + 1) {\n    \n}"),
        Item("pare", "Controle", "pare;", "Sai do laço mais próximo.", "enquanto (verdadeiro) { pare; }", "pare;|"),
        Item("função", "Declaração", "função nome(parâmetros) { ... }", "Declara uma função fora dos blocos; pode chamar antes de declarar.", "função dobro(n) { devolve n * 2; }", "função |() {\n    \n}"),
        Item("devolve", "Controle", "devolve valor;", "Sai da função. Sem valor, só encerra a chamada.", "devolve n * 2;", "devolve |;"),
        Item("caiDentro", "Exceção", "caiDentro { ... } deuRuim (erro) { ... }", "Tenta rodar o bloco; se der erro, cai no deuRuim.", "caiDentro { celoko \"Faltou café!\"; } deuRuim (erro) { Blá(erro); }", "caiDentro {\n    |\n} deuRuim (erro) {\n    \n}"),
        Item("deuRuim", "Exceção", "deuRuim (erro) { ... }", "Captura um celoko ou erro de execução vindo do caiDentro.", "caiDentro { celoko \"Acabou o bolo!\"; } deuRuim (erro) { Blá(erro); }", "deuRuim (erro) {\n    |\n}"),
        Item("celoko", "Exceção", "celoko mensagem;", "Lança uma exceção de texto (Mimimi), capturada por deuRuim.", "celoko \"Faltou café!\";", "celoko \"|\";"),
        Item("verdadeiro", "Valor", "verdadeiro", "Valor Bão afirmativo.", "Bão pronto = verdadeiro;", "verdadeiro|"),
        Item("falso", "Valor", "falso", "Valor Bão negativo.", "Bão pronto = falso;", "falso|"),
        Item("e", "Operador", "condição e condição", "As duas condições precisam ser verdadeiras.", "temCafé e temBolo", "e |"),
        Item("ou", "Operador", "condição ou condição", "Basta uma condição verdadeira.", "temCafé ou temChá", "ou |"),
        Item("não", "Operador", "não condição", "Inverte uma condição Bão.", "não temCafé", "não |")
    ];

    public static Consulta Consultar(string fonte, int posição)
    {
        posição = Math.Clamp(posição, 0, fonte.Length);
        if (fonte.Length > Motor.LimiteDeFonte) return new(posição, posição, "", [], null);
        var tokens = Lexador.Ler(new(fonte)).Tokens;
        var catálogo = Catálogo.ToList();
        var funções = new Dictionary<string, string[]>(StringComparer.Ordinal) { ["Blá"] = ["texto"] };
        var profundidade = 0;
        for (var i = 0; i + 2 < tokens.Count; i++)
        {
            if (tokens[i].Tipo == TipoToken.AbreChave) profundidade++;
            if (tokens[i].Tipo == TipoToken.FechaChave) profundidade--;
            if (profundidade != 0 || tokens[i].Tipo != TipoToken.Função ||
                tokens[i + 1].Tipo != TipoToken.Nome || tokens[i + 2].Tipo != TipoToken.AbreParêntese) continue;
            var parâmetros = new List<string>();
            var j = i + 3;
            while (j < tokens.Count && tokens[j].Tipo == TipoToken.Nome)
            {
                parâmetros.Add(tokens[j++].Valor!);
                if (j >= tokens.Count || tokens[j].Tipo != TipoToken.Vírgula) break;
                j++;
            }
            if (j >= tokens.Count || tokens[j].Tipo != TipoToken.FechaParêntese) continue;
            var nome = tokens[i + 1].Valor!;
            if (!funções.TryAdd(nome, parâmetros.ToArray())) continue;
            var assinatura = $"{nome}({string.Join(", ", parâmetros)})";
            catálogo.Add(Item(nome, "Sua função", assinatura, "Declarada neste rabisco. Passe um argumento por parâmetro.", assinatura, nome + "(|)"));
        }

        // Aspas e comentários seguem as regras do Lexador, inclusive texto incompleto.
        var emTexto = false;
        var emComentário = false;
        for (var i = 0; i < posição; i++)
        {
            if (fonte[i] is '\r' or '\n' or '\u0085' or '\u2028' or '\u2029') { emTexto = emComentário = false; continue; }
            if (emComentário) continue;
            if (fonte[i] == '"') emTexto = !emTexto;
            if (!emTexto && fonte[i] == '/' && i + 1 < posição && fonte[i + 1] == '/') emComentário = true;
        }

        var pilha = new List<AjudaDeChamada?>();
        for (var i = 0; i < tokens.Count && tokens[i].Trecho.Início.Deslocamento < posição; i++)
        {
            if (tokens[i].Tipo == TipoToken.AbreParêntese)
            {
                var nome = i > 0 && tokens[i - 1].Tipo == TipoToken.Nome ? tokens[i - 1].Valor! : "";
                var declaração = i >= 2 && tokens[i - 2].Tipo == TipoToken.Função;
                pilha.Add(!declaração && funções.TryGetValue(nome, out var parâmetros) ? new(nome, parâmetros, 0) : null);
            }
            else if (tokens[i].Tipo == TipoToken.FechaParêntese && pilha.Count > 0) pilha.RemoveAt(pilha.Count - 1);
            else if (tokens[i].Tipo == TipoToken.Vírgula && pilha.Count > 0 && pilha[^1] is { } chamada)
                pilha[^1] = chamada with { Ativo = chamada.Ativo + 1 };
        }
        var ajuda = emComentário ? null : pilha.LastOrDefault(c => c is not null);
        if (emTexto || emComentário) return new(posição, posição, "", [], ajuda);

        var palavra = tokens.FirstOrDefault(t => t.Trecho.Início.Deslocamento < posição &&
            t.Trecho.Fim.Deslocamento >= posição && (t.Tipo == TipoToken.Nome || Catálogo.Any(c => c.Nome == t.Valor)));
        var início = palavra?.Trecho.Início.Deslocamento ?? posição;
        var fim = palavra?.Trecho.Fim.Deslocamento ?? posição;
        var prefixo = fonte[início..posição];
        var filtro = SemAcentos(prefixo);
        var resto = fonte[fim..];
        var próximos = tokens.SkipWhile(t => t.Trecho.Início.Deslocamento < fim).ToArray();
        return new(início, fim, prefixo, catálogo
            .Where(c => SemAcentos(c.Nome).StartsWith(filtro, StringComparison.OrdinalIgnoreCase))
            .Select(c => PreservarContinuação(c, resto, próximos)).ToArray(), ajuda);
    }

    private static Sugestão PreservarContinuação(Sugestão item, string resto, IReadOnlyList<Token> próximos)
    {
        // Preserve só uma continuação compatível, nunca qualquer texto à direita:
        // `pare }` ainda precisa de ;, enquanto `Mimimi` antes de nome precisa de espaço.
        var próximo = próximos[0].Tipo;
        var atribuição = próximo == TipoToken.Nome && próximos.Count > 1 && próximos[1].Tipo == TipoToken.Igual;
        var chamadaNativa = próximo == TipoToken.Nome && próximos[0].Valor == "Blá" &&
            próximos.Count > 1 && próximos[1].Tipo == TipoToken.AbreParêntese;
        var expressão = !atribuição && !chamadaNativa && próximo is TipoToken.Nome or TipoToken.Texto or TipoToken.Inteiro or
            TipoToken.Verdadeiro or TipoToken.Falso or TipoToken.Menos or TipoToken.Não or TipoToken.AbreParêntese;
        var preservar = item.Categoria is "Função nativa" or "Sua função"
            ? próximo == TipoToken.AbreParêntese
            : item.Nome switch
            {
                "sepá" or "enquanto" or "percorre" => próximo == TipoToken.AbreParêntese,
                "dalinha" or "caiDentro" => próximo == TipoToken.AbreChave,
                "deuRuim" => próximo is TipoToken.AbreParêntese or TipoToken.AbreChave,
                "Mimimi" or "Pingado" or "Bão" => atribuição,
                "função" => ÉCabeçalho(próximos),
                "devolve" => expressão || próximo == TipoToken.PontoEVírgula,
                "celoko" => expressão || próximo == TipoToken.PontoEVírgula,
                "pare" => próximo == TipoToken.PontoEVírgula,
                "e" or "ou" or "não" => expressão,
                _ => false
            };
        if (!preservar) return item;
        var separar = item.Nome is "Mimimi" or "Pingado" or "Bão" or "função" or "e" or "ou" or "não" or "celoko" ||
            item.Nome == "devolve" && expressão;
        var inserção = item.Nome + (separar && resto.Length > 0 && !char.IsWhiteSpace(resto[0]) ? " " : "");
        return item with { Inserção = inserção, Cursor = inserção.Length };
    }

    private static bool ÉCabeçalho(IReadOnlyList<Token> tokens)
    {
        if (tokens.Count < 4 || tokens[0].Tipo != TipoToken.Nome || tokens[1].Tipo != TipoToken.AbreParêntese) return false;
        var i = 2;
        while (i < tokens.Count && tokens[i].Tipo == TipoToken.Nome)
        {
            i++;
            if (i >= tokens.Count || tokens[i].Tipo != TipoToken.Vírgula) break;
            i++;
        }
        return i + 1 < tokens.Count && tokens[i].Tipo == TipoToken.FechaParêntese && tokens[i + 1].Tipo == TipoToken.AbreChave;
    }

    private static string SemAcentos(string texto) => string.Concat(texto.Normalize(NormalizationForm.FormD)
        .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark));
}
