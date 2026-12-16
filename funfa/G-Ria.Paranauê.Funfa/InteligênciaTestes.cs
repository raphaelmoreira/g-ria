using G_Ria.Caranga.Web.Playground;
using G_ria.Xodó.Basicão;
using Xunit;
using System.Xml.Linq;

namespace G_ria.Paranauê.Funfa;

public class InteligênciaTestes
{
    [Fact]
    public void DocumentacaoCompiladaTrazSummaryHerdadoERemarksSemCatalogoDuplicado()
    {
        var sugestões = Inteligência.Consultar("", 0).Sugestões;
        var mimimi = Assert.Single(sugestões, s => s.Nome == "Mimimi");
        Assert.Contains("O camarada mais flow da turma.", mimimi.Descrição);
        Assert.Contains("Mãe-mória", mimimi.Descrição);
        Assert.Contains("Declara texto. Junte dois textos com +.", mimimi.Descrição);
        var blá = Assert.Single(sugestões, s => s.Nome == "Blá");
        Assert.Equal("Função nativa", blá.Categoria);
        Assert.Contains("Não devolve valor.", blá.Descrição);
        Assert.Contains("quebra de linha", blá.Descrição);
        Assert.Equal(new[] { "Mimimi", "Trocado", "Blá" },
            blá.Negritos.Select(n => blá.Descrição.Substring(n.Início, n.Comprimento)));
    }

    [Fact]
    public void AlterarDocumentacaoDoNucleoAtualizaCategoriaEDetalhesSemEditarAInterface()
    {
        using var recurso = typeof(Documentação).Assembly.GetManifestResourceStream("G-Ria.Xodó.xml")!;
        var xml = XDocument.Load(recurso);
        var membro = xml.Descendants("member").Single(m => (string?)m.Attribute("name") == "T:G_ria.Xodó.Basicão.Blá");
        membro.Element("completion")!.SetAttributeValue("categoria", "Categoria atualizada no núcleo");
        membro.Element("summary")!.ReplaceNodes(XElement.Parse("<para>Resumo atualizado com &lt;texto&gt; e <see langword='null'/>.</para>"));
        membro.Element("remarks")!.ReplaceNodes(XElement.Parse("<para>Mais detalhes para <paramref name='texto'/>.</para>"));
        var declaração = xml.Descendants("completion").Single(c => (string?)c.Attribute("nome") == "puxadinho");
        declaração.Element("descricaoChamada")!.ReplaceNodes(XElement.Parse("<para>Descrição da chamada atualizada no núcleo.</para>"));
        var (itens, descriçãoDeFunção) = Documentação.Ler(xml);
        var sugestão = Assert.Single(itens, s => s.Nome == "Blá");
        Assert.Equal("Categoria atualizada no núcleo", sugestão.Categoria);
        Assert.Equal("Resumo atualizado com <texto> e null.\n\nMais detalhes para texto.", sugestão.Descrição);
        Assert.Equal("Descrição da chamada atualizada no núcleo.", descriçãoDeFunção.Texto);
    }

    [Fact]
    public void LeNegritoDoXmlSemInterpretarTextoLiteralOuOutrasTagsComoMarcacao()
    {
        using var recurso = typeof(Documentação).Assembly.GetManifestResourceStream("G-Ria.Xodó.xml")!;
        var xml = XDocument.Load(recurso);
        var membro = xml.Descendants("member").Single(m => (string?)m.Attribute("name") == "T:G_ria.Xodó.Basicão.Blá");
        membro.Element("summary")!.ReplaceNodes(XElement.Parse(
            "<para>☕  &lt;b&gt;literal&lt;/b&gt; <c><b class='qualquer'> Blá</b>;</c> <i>outro</i>.</para>",
            LoadOptions.PreserveWhitespace));
        membro.Element("remarks")!.ReplaceNodes(XElement.Parse("<para>Depois, <b>Mimimi</b>.</para>"));
        var sugestão = Assert.Single(Documentação.Ler(xml).Itens, s => s.Nome == "Blá");
        Assert.Equal("☕ <b>literal</b> Blá; outro.\n\nDepois, Mimimi.", sugestão.Descrição);
        Assert.Equal(new[] { "Blá", "Mimimi" },
            sugestão.Negritos.Select(n => sugestão.Descrição.Substring(n.Início, n.Comprimento)));
    }

    private static Consulta NoCursor(string código)
    {
        var posição = código.IndexOf('|');
        return Inteligência.Consultar(código.Remove(posição, 1), posição);
    }

    [Fact]
    public void CompletaBuracoNegroSemDuplicarOVínculoDoErro()
    {
        var item = Assert.Single(NoCursor("caiDentro {} deuRuim (Bur| erro) {}").Sugestões);
        Assert.Equal("BuracoNegro", item.Inserção);
        Assert.Equal("Exceção", item.Categoria);
    }

    [Fact]
    public void CatalogoVazioExplicaTodosOsComandosAtuaisSemAliasesAntigos()
    {
        var consulta = Inteligência.Consultar("", 0);
        Assert.Equal(27, consulta.Sugestões.Count);
        Assert.Contains(consulta.Sugestões, s => s.Nome == "sepá");
        Assert.Contains(consulta.Sugestões, s => s.Nome == "dalinha");
        Assert.Contains(consulta.Sugestões, s => s.Nome == "caiDentro");
        Assert.Contains(consulta.Sugestões, s => s.Nome == "deuRuim");
        Assert.Contains(consulta.Sugestões, s => s.Nome == "celoko");
        foreach (var nome in new[] { "Penca", "tentos", "botaMais", "Desembucha", "viraPingado", "Trocado", "BuracoNegro" })
        {
            var item = Assert.Single(consulta.Sugestões, s => s.Nome == nome);
            Assert.Contains(nome, item.Negritos.Select(n => item.Descrição.Substring(n.Início, n.Comprimento)));
        }
        Assert.DoesNotContain(consulta.Sugestões, s => s.Nome == "Trem");
        Assert.DoesNotContain(consulta.Sugestões, s => s.Nome == "quantos");
        Assert.DoesNotContain(consulta.Sugestões, s => s.Nome is "e" or "ou" or "não");
        foreach (var nome in new[] { "grudado", "tantoFaz" })
        {
            var operador = Assert.Single(consulta.Sugestões, s => s.Nome == nome);
            Assert.Equal($"condição {nome} condição", operador.Assinatura);
            Assert.Contains(nome, operador.Negritos.Select(n => operador.Descrição.Substring(n.Início, n.Comprimento)));
        }
        var negação = Assert.Single(consulta.Sugestões, s => s.Nome == "nem");
        Assert.Equal("nem condição", negação.Assinatura);
        Assert.Contains("nem", negação.Negritos.Select(n => negação.Descrição.Substring(n.Início, n.Comprimento)));
        Assert.DoesNotContain(consulta.Sugestões, s => s.Nome is "Bão" or "verdadeiro" or "falso");
        var tipoBooleano = Assert.Single(consulta.Sugestões, s => s.Nome == "Sérião");
        Assert.Equal("Sérião nome = condição;", tipoBooleano.Assinatura);
        Assert.Equal(new[] { "Sérião", "éVera", "migué" },
            tipoBooleano.Negritos.Select(n => tipoBooleano.Descrição.Substring(n.Início, n.Comprimento)));
        foreach (var nome in new[] { "éVera", "migué" })
        {
            var literal = Assert.Single(consulta.Sugestões, s => s.Nome == nome);
            var negritos = literal.Negritos.Select(n => literal.Descrição.Substring(n.Início, n.Comprimento)).ToArray();
            Assert.Contains("éVera", negritos);
            Assert.Contains("migué", negritos);
        }
        Assert.DoesNotContain(consulta.Sugestões, s => s.Nome is "se" or "senão" or "escreva" or "try" or "catch" or "throw");
        Assert.DoesNotContain(consulta.Sugestões, s => s.Nome == "enquanto");
        var laço = Assert.Single(consulta.Sugestões, s => s.Nome == "tocaOBarco");
        Assert.Equal("tocaOBarco (condição) { ... }", laço.Assinatura);
        Assert.Equal(new[] { "tocaOBarco", "éVera", "migué" },
            laço.Negritos.Select(n => laço.Descrição.Substring(n.Início, n.Comprimento)));
        Assert.DoesNotContain(consulta.Sugestões, s => s.Nome == "percorre");
        var laçoComPasso = Assert.Single(consulta.Sugestões, s => s.Nome == "contaNoDedo");
        Assert.Equal("contaNoDedo (início; condição; passo) { ... }", laçoComPasso.Assinatura);
        Assert.Equal(new[] { "contaNoDedo", "migué" },
            laçoComPasso.Negritos.Select(n => laçoComPasso.Descrição.Substring(n.Início, n.Comprimento)));
        Assert.DoesNotContain(consulta.Sugestões, s => s.Nome is "pare" or "breca");
        var saídaDoLaço = Assert.Single(consulta.Sugestões, s => s.Nome == "bréca");
        Assert.Equal(new[] { "bréca", "contaNoDedo" },
            saídaDoLaço.Negritos.Select(n => saídaDoLaço.Descrição.Substring(n.Início, n.Comprimento)));
        Assert.DoesNotContain(consulta.Sugestões, s => s.Nome is "continue" or "segueRetoTodaVida" or "pulaessa");
        var próximaVolta = Assert.Single(consulta.Sugestões, s => s.Nome == "pulaEssa");
        Assert.Equal("pulaEssa;", próximaVolta.Assinatura);
        Assert.Equal(new[] { "pulaEssa", "contaNoDedo", "tocaOBarco" },
            próximaVolta.Negritos.Select(n => próximaVolta.Descrição.Substring(n.Início, n.Comprimento)));
        Assert.DoesNotContain(consulta.Sugestões, s => s.Nome is "função" or "funcao" or "puxadino");
        var declaração = Assert.Single(consulta.Sugestões, s => s.Nome == "puxadinho");
        Assert.Equal("puxadinho nome(parâmetros) { ... }", declaração.Assinatura);
        var negrito = Assert.Single(declaração.Negritos);
        Assert.Equal("puxadinho", declaração.Descrição.Substring(negrito.Início, negrito.Comprimento));
        Assert.DoesNotContain(consulta.Sugestões, s => s.Nome == "devolve");
        var saídaDaFunção = Assert.Single(consulta.Sugestões, s => s.Nome == "vaza");
        Assert.Equal("vaza valor;", saídaDaFunção.Assinatura);
        Assert.Equal(new[] { "vaza", "puxadinho", "vaza" },
            saídaDaFunção.Negritos.Select(n => saídaDaFunção.Descrição.Substring(n.Início, n.Comprimento)));
        foreach (var sugestão in consulta.Sugestões)
        {
            Assert.False(string.IsNullOrWhiteSpace(sugestão.Descrição));
            Assert.False(string.IsNullOrWhiteSpace(sugestão.Exemplo));
            Assert.InRange(sugestão.Cursor, 0, sugestão.Inserção.Length);
            Assert.Empty(Lexador.Ler(new(sugestão.Inserção)).Diagnósticos);
        }
    }

    [Theory]
    [InlineData("Bl|", "Blá")]
    [InlineData("bla|", "Blá")]
    [InlineData("Ser|", "Sérião")]
    [InlineData("éV|", "éVera")]
    [InlineData("ev|", "éVera")]
    [InlineData("eve|", "éVera")]
    [InlineData("migu|", "migué")]
    [InlineData("e|", "éVera")]
    [InlineData("gru|", "grudado")]
    [InlineData("tantof|", "tantoFaz")]
    [InlineData("ne|", "nem")]
    [InlineData("sepa|", "sepá")]
    [InlineData("puxa|", "puxadinho")]
    [InlineData("Bla\u0301|", "Blá")]
    public void FiltraComOuSemAcentosECaixa(string código, string esperado) =>
        Assert.Equal(esperado, Assert.Single(NoCursor(código).Sugestões).Nome);

    [Fact]
    public void PriorizaGrafiaDigitadaSemDescartarSugestõesComAcento()
    {
        var sugestão = NoCursor("gru|\npuxadinho grú() {}\npuxadinho gru() {}").Sugestões;
        Assert.Equal(new[] { "gru", "grudado", "grú" }, sugestão.Select(s => s.Nome));
        Assert.Equal("gru()", sugestão[0].Inserção);
        Assert.Equal(new[] { "sepá", "Sérião" }, NoCursor("Se|").Sugestões.Select(s => s.Nome));
    }

    [Theory]
    [InlineData("// Bl|")]
    [InlineData("Mimimi nome = \"Bl|\";")]
    [InlineData("Blá(\"// Bl|")]
    [InlineData("\"texto\"; // puxadinho falsa(n) { } fa|")]
    public void NaoSugereDentroDeTextoOuComentario(string código) =>
        Assert.Empty(NoCursor(código).Sugestões);

    [Fact]
    public void RetomaAposComentarioETextoIncompletoNaLinhaAnterior()
    {
        Assert.Equal("Blá", Assert.Single(NoCursor("// comentário\nBl|").Sugestões).Nome);
        Assert.Equal("Blá", Assert.Single(NoCursor("\"não fechou\nBl|").Sugestões).Nome);
    }

    [Fact]
    public void SubstituiPalavraInteiraSemAfetarVizinhosOuOffsetsUnicode()
    {
        var consulta = NoCursor("// ☕\nBl|ablá(\"oi\");");
        Assert.Equal(5, consulta.Início);
        Assert.Equal(11, consulta.Fim);
        Assert.Equal("Bl", consulta.Prefixo);
        Assert.Equal("Blá", Assert.Single(consulta.Sugestões).Nome);
    }

    [Fact]
    public void DescobreFuncoesAntesEDepoisDoCursorMesmoComChamadaIncompleta()
    {
        var consulta = NoCursor("so|\npuxadinho somar(a, b) { vaza a + b; }");
        var soma = Assert.Single(consulta.Sugestões);
        Assert.Equal("somar(a, b)", soma.Assinatura);
        Assert.Contains("declarada neste rabisco", soma.Descrição);
        Assert.Contains("um argumento por parâmetro", soma.Descrição);
        var negrito = Assert.Single(soma.Negritos);
        Assert.Equal("puxadinho", soma.Descrição.Substring(negrito.Início, negrito.Comprimento));
        Assert.Equal("somar()", soma.Inserção);
        Assert.Equal(6, soma.Cursor);
        Assert.DoesNotContain(Inteligência.Consultar("// puxadinho falsa(a) { }\n\"puxadinho outra(b)\";", 0).Sugestões,
            s => s.Categoria == "Sua função");
        Assert.Empty(NoCursor("so|\nfunção somar(a, b) { vaza a + b; }").Sugestões);
        Assert.Empty(NoCursor("so|\npuxadino somar(a, b) { vaza a + b; }").Sugestões);
    }

    [Fact]
    public void AjudaDistingueVirgulasDeChamadasAninhadasETextos()
    {
        const string funções = "puxadinho somar(a, b) { vaza a + b; }\n";
        var consulta = NoCursor(funções + "somar(somar(1, 2), |);");
        Assert.Equal(new[] { "a", "b" }, consulta.Chamada!.Parâmetros);
        Assert.Equal(1, consulta.Chamada.Ativo);
        Assert.Equal(0, NoCursor(funções + "somar(somar(|").Chamada!.Ativo);
        Assert.Null(NoCursor(funções + "somar(1, 2);|").Chamada);
        Assert.Equal(0, NoCursor("Blá(\"uma, prosa|\");").Chamada!.Ativo);
        Assert.Null(NoCursor("puxadinho somar(a, |b) { }").Chamada);
    }

    [Fact]
    public void LimitaFonteSemExecutarNemExigirProgramaValido()
    {
        Assert.Empty(Inteligência.Consultar(new string('x', Motor.LimiteDeFonte + 1), 1).Sugestões);
        Assert.NotEmpty(Inteligência.Consultar("", -1).Sugestões);
        Assert.Equal("Blá", Assert.Single(Inteligência.Consultar("Bl", 100).Sugestões).Nome);
    }

    [Theory]
    [InlineData("sepa| (éVera) { Blá(\"oi\"); }", "sepá")]
    [InlineData("toca|\n(éVera) { }", "tocaOBarco")]
    [InlineData("conta| (i = 0; i < 2; i = i + 1) { }", "contaNoDedo")]
    [InlineData("dali| { }", "dalinha")]
    [InlineData("caiD| { }", "caiDentro")]
    [InlineData("deuR| (erro) { }", "deuRuim")]
    [InlineData("deuR| { }", "deuRuim")]
    [InlineData("celo| \"ops\";", "celoko")]
    [InlineData("celo| ;", "celoko")]
    [InlineData("puxa| somar(a, b) { }", "puxadinho")]
    [InlineData("va| 42;", "vaza")]
    [InlineData("éVera gru| migué;", "grudado")]
    [InlineData("migué tantoF| éVera;", "tantoFaz")]
    [InlineData("sepá (ne| migué) {}", "nem")]
    [InlineData("bre|;", "bréca")]
    [InlineData("pula|;", "pulaEssa")]
    [InlineData("Mi| nome = \"oi\";", "Mimimi")]
    [InlineData("Bl| (\"oi\");", "Blá")]
    public void PreservaSintaxeExistenteAoCompletar(string código, string nome)
    {
        var sugestão = Assert.Single(NoCursor(código).Sugestões, s => s.Nome == nome);
        Assert.Equal(nome, sugestão.Inserção);
        Assert.Equal(nome.Length, sugestão.Cursor);
    }

    [Theory]
    [InlineData("puxadinho teste() { va|\nBlá(\"oi\"); }", "vaza", "vaza ;")]
    [InlineData("tocaOBarco (éVera) { bré| }", "bréca", "bréca;")]
    [InlineData("contaNoDedo (i = 0; i < 2; i = i + 1) { pula| }", "pulaEssa", "pulaEssa;")]
    [InlineData("toca| (migué) {}", "tocaOBarco", "tocaOBarco")]
    [InlineData("conta| (i = 0; i < 2; i = i + 1) {}", "contaNoDedo", "contaNoDedo")]
    [InlineData("|nome = \"Zé\";", "Mimimi", "Mimimi ")]
    [InlineData("|n = 1;", "Pingado", "Pingado ")]
    [InlineData("|pronto = éVera;", "Sérião", "Sérião ")]
    [InlineData("|dobro(n) { vaza n * 2; }", "puxadinho", "puxadinho ")]
    [InlineData("puxadinho dobro(n) { |n * 2; }", "vaza", "vaza ")]
    public void CompletacaoProduzCodigoValidoComSeparadoresEPontuacao(string código, string nome, string esperado)
    {
        var consulta = NoCursor(código);
        var item = Assert.Single(consulta.Sugestões, s => s.Nome == nome);
        Assert.Equal(esperado, item.Inserção);
        var fonte = código.Replace("|", "");
        fonte = fonte[..consulta.Início] + item.Inserção + fonte[consulta.Fim..];
        Assert.Empty(Motor.Rode(fonte, Caminho.Interpretador).Diagnósticos);
        Assert.Empty(Motor.Rode(fonte, Caminho.Bytecode).Diagnósticos);
    }

    [Fact]
    public void CelokoAntesDePontoEVirgulaNaoDuplicaPontoEVirgula()
    {
        var consulta = NoCursor("celo|;");
        var item = Assert.Single(consulta.Sugestões);
        Assert.Equal("celoko ", item.Inserção);
        Assert.Equal(7, item.Cursor);
        var programa = "celo;"[..consulta.Início] + item.Inserção + "\"ops\"" + "celo;"[consulta.Fim..];
        Assert.Equal("celoko \"ops\";", programa);
        Assert.Equal("GR309", Assert.Single(Motor.Rode(programa, Caminho.Interpretador).Diagnósticos).Código);
    }

    [Fact]
    public void NaoConfundeProximaInstrucaoComContinuacaoDoComando()
    {
        var declaração = Assert.Single(NoCursor("puxa|\ndobro(2);").Sugestões);
        Assert.Equal("puxadinho () {\n    \n}", declaração.Inserção);
        var consulta = NoCursor("puxadinho teste() { va|\nn = 1; }");
        Assert.Equal("vaza ;", Assert.Single(consulta.Sugestões).Inserção);
        var programa = "puxadinho teste() { vaza ;\nn = 1; }";
        Assert.Empty(Motor.Rode(programa, Caminho.Interpretador).Diagnósticos);
        Assert.Empty(Motor.Rode(programa, Caminho.Bytecode).Diagnósticos);
    }

    [Theory]
    [InlineData("Mim", "Mimimi")]
    [InlineData("Ping", "Pingado")]
    [InlineData("Seriao", "Sérião")]
    public void TipoAcimaDeChamadaMantemEspacoParaNovoNome(string prefixo, string nome)
    {
        var consulta = NoCursor(prefixo + "|\nBlá(\"oi\");");
        var item = Assert.Single(consulta.Sugestões);
        Assert.Equal(nome + " ", item.Inserção);
        Assert.Equal(item.Inserção.Length, item.Cursor);
    }

    [Theory]
    [InlineData("puxa|\ndobro(n) { vaza n * 2; }", "puxadinho")]
    [InlineData("puxadinho resposta() { va|\n42; }", "vaza")]
    [InlineData("puxadinho resposta() { va|\ntentos([]); }", "vaza")]
    [InlineData("puxadinho resposta() { va|\nDesembucha(\"Qual foi?\"); }", "vaza")]
    [InlineData("puxadinho resposta() { va|\nviraPingado(\"5\"); }", "vaza")]
    [InlineData("puxadinho resposta() { va|\n(42); }", "vaza")]
    [InlineData("puxadinho resposta(n) { va|\nn + 1; }", "vaza")]
    [InlineData("puxadinho resposta() { va|\n\"Blá\"; }", "vaza")]
    [InlineData("puxadinho resposta(Blá) { va|\nBlá; }", "vaza")]
    public void PreservaContinuacoesMultilinhaValidas(string código, string nome)
    {
        var consulta = NoCursor(código);
        var item = Assert.Single(consulta.Sugestões);
        Assert.Equal(nome, item.Inserção);
        var fonte = código.Replace("|", "");
        fonte = fonte[..consulta.Início] + item.Inserção + fonte[consulta.Fim..];
        Assert.Empty(Motor.Rode(fonte, Caminho.Interpretador).Diagnósticos);
        Assert.Empty(Motor.Rode(fonte, Caminho.Bytecode).Diagnósticos);
    }
}
