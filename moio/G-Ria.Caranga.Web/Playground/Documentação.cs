using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace G_Ria.Caranga.Web.Playground;

// O compilador C# extrai os comentários do núcleo; o build incorpora esse XML na aplicação.
// Não há catálogo paralelo nem consulta HTTP que possa ficar desatualizada no Pages.
internal static class Documentação
{
    public static (Sugestão[] Itens, string DescriçãoDeFunção) Carregar()
    {
        using var xml = typeof(Documentação).Assembly.GetManifestResourceStream("G-Ria.Xodó.xml")
            ?? throw new InvalidOperationException("Documentação do núcleo não incorporada pelo build.");
        return Ler(XDocument.Load(xml));
    }

    internal static (Sugestão[] Itens, string DescriçãoDeFunção) Ler(XDocument xml)
    {
        var membros = xml.Descendants("member").ToDictionary(m => (string)m.Attribute("name")!);
        // O compilador replica os comentários de records no construtor primário.
        // O verbete pertence ao tipo, não a essa cópia sintética.
        var verbetes = membros.Values.Where(m => m.Element("completion") is not null &&
                !((string)m.Attribute("name")!).Contains(".#ctor(", StringComparison.Ordinal))
            .OrderBy(m => (int)m.Element("completion")!.Attribute("ordem")!).ToArray();
        var itens = verbetes
            .Select(m =>
            {
                var item = m.Element("completion")!;
                var molde = item.Element("insercao")!.Value;
                var descrição = string.Join("\n\n", new[] { "summary", "remarks" }
                    .Select(tag => Texto(Conteúdo(m, tag, []))).Where(t => t.Length > 0));
                return new Sugestão((string)item.Attribute("nome")!, (string)item.Attribute("categoria")!,
                    item.Element("assinatura")!.Value, descrição,
                    Conteúdo(m, "example", [])?.Value.Trim() ?? "", molde.Replace("|", ""), molde.IndexOf('|'));
            }).ToArray();
        return (itens, Texto(verbetes.Elements("completion").Elements("descricaoChamada").Single()));

        XElement? Conteúdo(XElement membro, string tag, HashSet<string> visitados)
        {
            if (membro.Element(tag) is { } conteúdo) return conteúdo;
            if ((string?)membro.Element("inheritdoc")?.Attribute("cref") is not { } origem) return null;
            if (!visitados.Add(origem)) throw new InvalidOperationException("Ciclo no inheritdoc: " + origem);
            return Conteúdo(membros[origem], tag, visitados);
        }
    }

    private static string Texto(XElement? elemento)
    {
        if (elemento is null) return "";
        // Parágrafos são preservados; indentação XML e quebras de linha do C# não aparecem na tela.
        return string.Join("\n\n", Nós(elemento).Split('\u001e', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => Regex.Replace(p, @"\s+", " ").Trim()).Where(p => p.Length > 0));

        static string Nós(XElement pai) => string.Concat(pai.Nodes().Select(nó => nó switch
        {
            XText texto => texto.Value,
            XElement filho when filho.Name.LocalName == "para" => "\u001e" + Nós(filho) + "\u001e",
            XElement filho when filho.Name.LocalName is "see" or "seealso" =>
                filho.Value.Length > 0 ? filho.Value : (string?)filho.Attribute("langword") ??
                    ((string?)filho.Attribute("cref"))?.Split('.').Last() ?? "",
            XElement filho when filho.Name.LocalName is "paramref" or "typeparamref" => (string?)filho.Attribute("name") ?? "",
            XElement filho => Nós(filho),
            _ => ""
        }));
    }
}
