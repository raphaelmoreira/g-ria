using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace G_Ria.Caranga.Web.Playground;

internal sealed record TextoDeAjuda(string Texto, TrechoEmNegrito[] Negritos);

// O compilador C# extrai os comentários do núcleo; o build incorpora esse XML na aplicação.
// Não há catálogo paralelo nem consulta HTTP que possa ficar desatualizada no Pages.
internal static class Documentação
{
    public static (Sugestão[] Itens, TextoDeAjuda DescriçãoDeFunção) Carregar()
    {
        using var xml = typeof(Documentação).Assembly.GetManifestResourceStream("G-Ria.Xodó.xml")
            ?? throw new InvalidOperationException("Documentação do núcleo não incorporada pelo build.");
        return Ler(XDocument.Load(xml, LoadOptions.PreserveWhitespace));
    }

    internal static (Sugestão[] Itens, TextoDeAjuda DescriçãoDeFunção) Ler(XDocument xml)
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
                var descrição = Formatar(Conteúdo(m, "summary", []), Conteúdo(m, "remarks", []));
                return new Sugestão((string)item.Attribute("nome")!, (string)item.Attribute("categoria")!,
                    item.Element("assinatura")!.Value, descrição.Texto,
                    Conteúdo(m, "example", [])?.Value.Trim() ?? "", molde.Replace("|", ""), molde.IndexOf('|'), descrição.Negritos);
            }).ToArray();
        return (itens, Formatar(verbetes.Elements("completion").Elements("descricaoChamada").Single()));

        XElement? Conteúdo(XElement membro, string tag, HashSet<string> visitados)
        {
            if (membro.Element(tag) is { } conteúdo) return conteúdo;
            if ((string?)membro.Element("inheritdoc")?.Attribute("cref") is not { } origem) return null;
            if (!visitados.Add(origem)) throw new InvalidOperationException("Ciclo no inheritdoc: " + origem);
            return Conteúdo(membros[origem], tag, visitados);
        }
    }

    private static TextoDeAjuda Formatar(params XElement?[] elementos)
    {
        var texto = new StringBuilder();
        var negritos = new List<TrechoEmNegrito>();
        var separador = "";
        foreach (var elemento in elementos.OfType<XElement>())
        {
            separador = "\n\n";
            LerNós(elemento, false);
        }
        return new(texto.ToString(), negritos.ToArray());

        void LerNós(XElement pai, bool negrito)
        {
            foreach (var nó in pai.Nodes())
            {
                switch (nó)
                {
                    case XText literal:
                        Acrescentar(literal.Value, negrito);
                        break;
                    case XElement filho when filho.Name.LocalName == "para":
                        separador = "\n\n";
                        LerNós(filho, negrito);
                        separador = "\n\n";
                        break;
                    case XElement filho when filho.Name.LocalName is "paramref" or "typeparamref":
                        Acrescentar((string?)filho.Attribute("name") ?? "", negrito);
                        break;
                    case XElement filho when filho.Name.LocalName is "see" or "seealso" && filho.Value.Length == 0:
                        Acrescentar((string?)filho.Attribute("langword") ??
                            ((string?)filho.Attribute("cref"))?.Split('.').Last() ?? "", negrito);
                        break;
                    case XElement filho:
                        LerNós(filho, negrito || filho.Name == "b");
                        break;
                }
            }
        }

        void Acrescentar(string trecho, bool negrito)
        {
            var normalizado = Regex.Replace(trecho, @"\s+", " ");
            var conteúdo = normalizado.Trim(' ');
            if (normalizado.StartsWith(' ') && separador.Length == 0) separador = " ";
            if (conteúdo.Length > 0)
            {
                if (texto.Length > 0) texto.Append(separador);
                if (negrito) negritos.Add(new(texto.Length, conteúdo.Length));
                texto.Append(conteúdo);
                separador = "";
            }
            if (normalizado.EndsWith(' ') && separador.Length == 0) separador = " ";
        }
    }
}
