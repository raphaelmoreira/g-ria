using System.Globalization;
using System.Text;
using G_ria.Xodó.Basicão;

namespace G_Ria.Caranga.Web.Playground;

public sealed record TrechoEmNegrito(int Início, int Comprimento);
public sealed record Sugestão(string Nome, string Categoria, string Assinatura, string Descrição,
    string Exemplo, string Inserção, int Cursor, TrechoEmNegrito[] Negritos);
public sealed record AjudaDeChamada(string Nome, string[] Parâmetros, int Ativo);
public sealed record Consulta(int Início, int Fim, string Prefixo, IReadOnlyList<Sugestão> Sugestões,
    AjudaDeChamada? Chamada);

// Usa o mesmo léxico do motor; não executa código e tolera um programa ainda incompleto.
public static class Inteligência
{
    private static Sugestão Item(string nome, string categoria, string assinatura, TextoDeAjuda descrição, string exemplo, string molde)
    {
        var cursor = molde.IndexOf('|');
        return new(nome, categoria, assinatura, descrição.Texto, exemplo, molde.Replace("|", ""), cursor, descrição.Negritos);
    }

    private static readonly (Sugestão[] Itens, TextoDeAjuda DescriçãoDeFunção) Catálogo = Documentação.Carregar();

    public static Consulta Consultar(string fonte, int posição)
    {
        posição = Math.Clamp(posição, 0, fonte.Length);
        if (fonte.Length > Motor.LimiteDeFonte) return new(posição, posição, "", [], null);
        var tokens = Lexador.Ler(new(fonte)).Tokens;
        var catálogo = Catálogo.Itens.ToList();
        var funções = Catálogo.Itens.Where(item => item.Categoria == "Função nativa")
            .ToDictionary(item => item.Nome, item => item.Assinatura[(item.Nome.Length + 1)..^1]
                .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries), StringComparer.Ordinal);
        var profundidade = 0;
        for (var i = 0; i + 2 < tokens.Count; i++)
        {
            if (tokens[i].Tipo == TipoToken.AbreChave) profundidade++;
            if (tokens[i].Tipo == TipoToken.FechaChave) profundidade--;
            if (profundidade != 0 || tokens[i].Tipo != TipoToken.Puxadinho ||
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
            catálogo.Add(Item(nome, "Sua função", assinatura, Catálogo.DescriçãoDeFunção, assinatura, nome + "(|)"));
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

        var pilha = new List<(TipoToken Fechamento, AjudaDeChamada? Chamada)>();
        for (var i = 0; i < tokens.Count && tokens[i].Trecho.Início.Deslocamento < posição; i++)
        {
            if (tokens[i].Tipo == TipoToken.AbreParêntese)
            {
                var nome = i > 0 && tokens[i - 1].Tipo == TipoToken.Nome ? tokens[i - 1].Valor! : "";
                var declaração = i >= 2 && tokens[i - 2].Tipo == TipoToken.Puxadinho;
                pilha.Add((TipoToken.FechaParêntese,
                    !declaração && funções.TryGetValue(nome, out var parâmetros) ? new(nome, parâmetros, 0) : null));
            }
            else if (tokens[i].Tipo == TipoToken.AbreColchete)
                pilha.Add((TipoToken.FechaColchete, null));
            else if (pilha.Count > 0 && tokens[i].Tipo == pilha[^1].Fechamento)
                pilha.RemoveAt(pilha.Count - 1);
            else if (tokens[i].Tipo == TipoToken.Vírgula && pilha.Count > 0 && pilha[^1].Chamada is { } chamada)
                pilha[^1] = (TipoToken.FechaParêntese, chamada with { Ativo = chamada.Ativo + 1 });
        }
        var ajuda = emComentário ? null : pilha.LastOrDefault(c => c.Chamada is not null).Chamada;
        if (emTexto || emComentário) return new(posição, posição, "", [], ajuda);

        var palavra = tokens.FirstOrDefault(t => t.Trecho.Início.Deslocamento < posição &&
            t.Trecho.Fim.Deslocamento >= posição && (t.Tipo == TipoToken.Nome || Catálogo.Itens.Any(c => c.Nome == t.Valor)));
        var início = palavra?.Trecho.Início.Deslocamento ?? posição;
        var fim = palavra?.Trecho.Fim.Deslocamento ?? posição;
        var prefixo = fonte[início..posição];
        var prefixoNormalizado = prefixo.Normalize();
        var filtro = SemAcentos(prefixo);
        var resto = fonte[fim..];
        var próximos = tokens.SkipWhile(t => t.Trecho.Início.Deslocamento < fim).ToArray();
        return new(início, fim, prefixo, catálogo
            .Where(c => SemAcentos(c.Nome).StartsWith(filtro, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.Nome == prefixoNormalizado ? 0 :
                c.Nome.StartsWith(prefixoNormalizado, StringComparison.OrdinalIgnoreCase) ? 1 : 2)
            .Select(c => PreservarContinuação(c, resto, próximos)).ToArray(), ajuda);
    }

    private static Sugestão PreservarContinuação(Sugestão item, string resto, IReadOnlyList<Token> próximos)
    {
        // Preserve só uma continuação compatível, nunca qualquer texto à direita:
        // `bréca }` e `pulaEssa }` ainda precisam de ;, enquanto `Mimimi` antes de nome precisa de espaço.
        var próximo = próximos[0].Tipo;
        var atribuição = próximo == TipoToken.Nome && próximos.Count > 1 && próximos[1].Tipo == TipoToken.Igual;
        var chamadaNativa = próximo == TipoToken.Nome &&
            Catálogo.Itens.Any(c => c.Categoria == "Função nativa" && c.Nome == próximos[0].Valor) &&
            próximos.Count > 1 && próximos[1].Tipo == TipoToken.AbreParêntese;
        var expressão = !atribuição && (!chamadaNativa || próximos[0].Valor is "tentos" or "Desembucha" or "viraPingado") &&
            próximo is TipoToken.Nome or TipoToken.Texto or TipoToken.Inteiro or TipoToken.Decimal or TipoToken.ÉVera or TipoToken.Migué or
                TipoToken.Menos or TipoToken.Nem or TipoToken.AbreParêntese or TipoToken.AbreColchete;
        var preservar = item.Categoria is "Função nativa" or "Sua função"
            ? próximo == TipoToken.AbreParêntese
            : item.Nome switch
            {
                "sepá" or "tocaOBarco" or "contaNoDedo" => próximo == TipoToken.AbreParêntese,
                "dalinha" or "caiDentro" => próximo == TipoToken.AbreChave,
                "deuRuim" => próximo is TipoToken.AbreParêntese or TipoToken.AbreChave,
                "BuracoNegro" => próximo == TipoToken.Nome && próximos[1].Tipo == TipoToken.FechaParêntese,
                _ when item.Categoria == "Tipo" => atribuição,
                "puxadinho" => ÉCabeçalho(próximos),
                "vaza" => expressão || próximo == TipoToken.PontoEVírgula,
                "celoko" => expressão || próximo == TipoToken.PontoEVírgula,
                "bréca" or "pulaEssa" => próximo == TipoToken.PontoEVírgula,
                "grudado" or "tantoFaz" or "nem" => expressão,
                _ => false
            };
        if (!preservar) return item;
        var separar = item.Categoria == "Tipo" || item.Nome is "BuracoNegro" or "puxadinho" or "grudado" or "tantoFaz" or "nem" or "celoko" ||
            item.Nome == "vaza" && expressão;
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
