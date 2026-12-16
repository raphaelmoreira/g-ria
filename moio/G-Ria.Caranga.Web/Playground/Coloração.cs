using G_ria.Xodó.Basicão;

namespace G_Ria.Caranga.Web.Playground;

public sealed record Segmento(string Texto, string? Classe);

// Usa o mesmo Lexador do núcleo para colorir palavras-chave sem lista paralela.
public static class Coloração
{
    private static readonly Dictionary<string, string> Categorias = Documentação.Carregar().Itens
        .ToDictionary(item => item.Nome, item => item.Categoria, StringComparer.Ordinal);

    public static IReadOnlyList<Segmento> Colorir(string fonte)
    {
        if (string.IsNullOrEmpty(fonte))
            return [];
        if (fonte.Length > Motor.LimiteDeFonte)
            return [new(fonte, null)];

        var tokens = Lexador.Ler(new(fonte)).Tokens;
        var segmentos = new List<Segmento>(tokens.Count * 2);
        var cursor = 0;

        foreach (var token in tokens)
        {
            if (token.Tipo == TipoToken.Fim)
                break;

            var início = token.Trecho.Início.Deslocamento;
            var fim = token.Trecho.Fim.Deslocamento;
            if (início > cursor)
                AdicionarLacuna(segmentos, fonte, cursor, início);

            segmentos.Add(new(fonte[início..fim], ClasseDe(token)));
            cursor = fim;
        }

        if (cursor < fonte.Length)
            AdicionarLacuna(segmentos, fonte, cursor, fonte.Length);

        return segmentos;
    }

    private static string? ClasseDe(Token token)
    {
        if (token.Tipo == TipoToken.Texto)
            return "tok-texto";
        if (token.Tipo is TipoToken.Inteiro or TipoToken.Decimal)
            return "tok-numero";
        if (token.Tipo == TipoToken.Nome)
            return token.Valor is not null && Categorias.ContainsKey(token.Valor)
                ? "tok-nativa"
                : null;
        if (token.Valor is null)
            return null;
        return Categorias.TryGetValue(token.Valor, out var tipo)
            ? tipo switch
            {
                "Tipo" => "tok-tipo",
                "Valor" => "tok-valor",
                "Operador" => "tok-operador",
                _ => "tok-palavra"
            }
            : "tok-palavra";
    }

    private static void AdicionarLacuna(List<Segmento> segmentos, string fonte, int início, int fim)
    {
        var i = início;
        while (i < fim)
        {
            var comentário = fonte.IndexOf("//", i, fim - i, StringComparison.Ordinal);
            if (comentário < 0)
            {
                segmentos.Add(new(fonte[i..fim], null));
                return;
            }
            if (comentário > i)
                segmentos.Add(new(fonte[i..comentário], null));

            var fimDaLinha = comentário + 2;
            while (fimDaLinha < fim && !ÉFimDeLinha(fonte[fimDaLinha]))
                fimDaLinha++;
            segmentos.Add(new(fonte[comentário..fimDaLinha], "tok-comentario"));
            i = fimDaLinha;
        }
    }

    private static bool ÉFimDeLinha(char caractere) =>
        caractere is '\r' or '\n' or '\u0085' or '\u2028' or '\u2029';
}
