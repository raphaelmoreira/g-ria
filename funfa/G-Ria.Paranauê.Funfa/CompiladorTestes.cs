using G_ria.Paranauê;
using G_ria.Xodó.Basicão;
using Xunit;

namespace G_Ria.Paranauê.Funfa;

public class CompiladorTestes
{
    [Theory]
    [InlineData("ola-do-artigo.gria")]
    [InlineData("mimimi-do-artigo.gria")]
    [InlineData("raphael-do-artigo.gria")]
    [InlineData("ola-do-manual.gria")]
    [InlineData("if_while_bool.gria")]
    [InlineData("test.gria")]
    public void ProgramasDoSubconjuntoViraramArtefato(string arquivo)
    {
        var fonte = Fonte.DeUtf8(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, arquivo)));
        var bytecode = CompilarELer(fonte.Texto);

        Assert.Contains(bytecode.Código, ordem => ordem.Código == OpCódigo.Blá);
        Assert.Equal(new Ordem(OpCódigo.Fim), bytecode.Código[^1]);
    }

    [Fact]
    public void ConstantesECompartimentosPreservamOsEscopos()
    {
        var bytecode = CompilarELer("""
            Mimimi prosa = "olá";
            sepá (éVera) {
                Mimimi prosa = "ô";
                Blá(prosa + "olá");
            }
            Blá(prosa);
            """);

        Assert.Equal(2, bytecode.QuantidadeDeCompartimentos);
        Assert.Equal(new object[] { "olá", true, "ô" }, bytecode.Constantes);
        Assert.Equal(new[] { new Ordem(OpCódigo.GuardeMimimi, 0), new(OpCódigo.GuardeMimimi, 1) },
            bytecode.Código.Where(ordem => ordem.Código == OpCódigo.GuardeMimimi));
        Assert.Equal(new[] { new Ordem(OpCódigo.Carregue, 1), new(OpCódigo.Carregue, 0) },
            bytecode.Código.Where(ordem => ordem.Código == OpCódigo.Carregue));
        Assert.Equal(new[] { new Ordem(OpCódigo.Empilhe, 0), new(OpCódigo.Empilhe, 1),
            new(OpCódigo.Empilhe, 2), new(OpCódigo.Empilhe, 0) },
            bytecode.Código.Where(ordem => ordem.Código == OpCódigo.Empilhe));
        Assert.Equal(2, bytecode.Código.Count(ordem => ordem.Código == OpCódigo.Blá));
    }

    [Fact]
    public void CurtosEDecisãoSaltamParaOsDestinosAbsolutos()
    {
        var bytecode = CompilarELer("""
            Sérião piá = éVera;
            sepá (migué grudado (1 / 0 == 0) tantoFaz éVera) { Blá("sim"); }
            dalinha { Blá("não"); }
            """);

        Assert.Equal(new object[] { true, false, 1L, 0L, "sim", "não" }, bytecode.Constantes);
        Assert.Equal(new Ordem[] {
            new(OpCódigo.Empilhe, 0), new(OpCódigo.GuardeSérião, 0),
            new(OpCódigo.Empilhe, 1), new(OpCódigo.Grudado, 10),
            new(OpCódigo.Empilhe, 2), new(OpCódigo.Empilhe, 3), new(OpCódigo.Divida),
            new(OpCódigo.Empilhe, 3), new(OpCódigo.Igual), new(OpCódigo.ConfiraSérião),
            new(OpCódigo.TantoFaz, 13), new(OpCódigo.Empilhe, 0), new(OpCódigo.ConfiraSérião),
            new(OpCódigo.PuleSeFalso, 17), new(OpCódigo.Empilhe, 4), new(OpCódigo.Blá),
            new(OpCódigo.Pule, 19), new(OpCódigo.Empilhe, 5), new(OpCódigo.Blá), new(OpCódigo.Fim)
        }, bytecode.Código);
    }

    [Fact]
    public void BrécaSaiSóDoLaçoMaisInternoEPulaOPasso()
    {
        var bytecode = CompilarELer("""
            contaNoDedo (i = 0; i < 2; i = i + 1) {
                tocaOBarco (éVera) { bréca; }
                bréca;
            }
            Blá("fim");
            """);

        Assert.Equal(1, bytecode.QuantidadeDeCompartimentos);
        Assert.Equal(new object[] { 0L, 2L, true, 1L, "fim" }, bytecode.Constantes);
        Assert.Equal(new Ordem[] {
            new(OpCódigo.Empilhe, 0), new(OpCódigo.Guarde, 0),
            new(OpCódigo.Carregue, 0), new(OpCódigo.Empilhe, 1), new(OpCódigo.Menor), new(OpCódigo.PuleSeFalso, 16),
            new(OpCódigo.Empilhe, 2), new(OpCódigo.PuleSeFalso, 10), new(OpCódigo.Pule, 10), new(OpCódigo.Pule, 6),
            new(OpCódigo.Pule, 16), new(OpCódigo.Carregue, 0), new(OpCódigo.Empilhe, 3), new(OpCódigo.Some),
            new(OpCódigo.Guarde, 0), new(OpCódigo.Pule, 2), new(OpCódigo.Empilhe, 4), new(OpCódigo.Blá), new(OpCódigo.Fim)
        }, bytecode.Código);
    }

    [Theory]
    [InlineData("Blá(@);", "GR001")]
    [InlineData("Blá(\"oi\")", "GR101")]
    [InlineData("Blá(cadê);", "GR201")]
    [InlineData("viraPingado();", "GR203")]
    [InlineData("Pingado x = viraPingado(\"1\", \"2\");", "GR203")]
    [InlineData("vaza 1;", "GR207")]
    [InlineData("puxadinho id(a) { vaza a; }\nid();", "GR203")]
    [InlineData("puxadinho id(a) { vaza a; }\nx = id(1, 2);", "GR203")]
    [InlineData("puxadinho id(a, a) {}", "GR209")]
    [InlineData("puxadinho id() {}\npuxadinho id() {}", "GR208")]
    [InlineData("puxadinho id() { nãoExiste(); }", "GR202")]
    public void FonteInválidaTrazDiagnósticoDoXodóESemArtefato(string fonte, string código)
    {
        var resultado = Compilador.Compile(fonte);

        Assert.Null(resultado.Artefato);
        Assert.Contains(resultado.Diagnósticos, diagnóstico => diagnóstico.Código == código);
        Assert.Equal(Pasquale.Vai.Analise(fonte).Diagnósticos.ToArray(), resultado.Diagnósticos.ToArray());
    }

    [Theory]
    [InlineData("puxadinho prosa() {}")]
    [InlineData("puxadinho prosa() { vaza \"ô\"; } Blá(prosa());")]
    public void FunçãoDoUsuárioViraArtefato(string fonte)
    {
        Assert.Empty(Pasquale.Vai.Analise(fonte).Diagnósticos);
        Assert.Contains(new Ordem(OpCódigo.VazaSemValor), CompilarELer(fonte).Código);
    }

    [Theory]
    [InlineData(OpCódigo.Nem, 13)]
    [InlineData(OpCódigo.Grudado, 22)]
    [InlineData(OpCódigo.TantoFaz, 23)]
    [InlineData(OpCódigo.Vaza, 32)]
    [InlineData(OpCódigo.VazaSemValor, 33)]
    public void NúmerosDosComandosNoArtefatoNãoMudam(OpCódigo código, int número) =>
        Assert.Equal(número, (int)código);

    [Fact]
    public void LêOsBytesDaVersãoDoisEGravaNaVersãoTrês()
    {
        var bytecode = CompilarELer("Blá(\"é\");");
        using var destino = new MemoryStream();
        Griac.Grave(bytecode, destino);

        const string trechoDoLiteral = "040000000100000005000000070000000100000008000000FFFFFFFF";
        var versãoDois = Convert.FromHexString("47524941" + "0200" + "00000000" + "01000000" +
            "01" + "01000000" + "E900" + "000000000000000000000000" +
            "03000000" + "0100000000" + "0700000000" + "0000000000" +
            trechoDoLiteral + trechoDoLiteral + "000000000000000000000000000000000000000000000000FFFFFFFF");
        using var origem = new MemoryStream(versãoDois);
        Assert.Equal("é", Assert.Single(Máquina.Rode(Griac.Leia(origem)).Saída));

        versãoDois[4] = 3;
        Assert.Equal(versãoDois, destino.ToArray());
    }

    [Theory]
    [InlineData("x = 1.5;", "tipo de constante")]
    [InlineData("caiDentro {} deuRuim (BuracoNegro erro) {}", "ordem 49")]
    public void NãoLêRecursosDaVersãoTrêsEmArtefatoComCabeçalhoDaVersãoDois(string fonte, string mensagem)
    {
        using var destino = new MemoryStream();
        Griac.Grave(CompilarELer(fonte), destino);
        var bytes = destino.ToArray();
        bytes[4] = 2;
        using var origem = new MemoryStream(bytes);
        Assert.Contains(mensagem, Assert.Throws<InvalidDataException>(() => Griac.Leia(origem)).Message);
    }

    [Theory]
    [InlineData("475249410400")] // versão desconhecida
    [InlineData("47524941010000000000000000000100000000")] // instrução truncada
    [InlineData("47524941010000000000000000000200000014020000000000000000")] // salto fora do código
    public void RecusaArtefatoForaDoContrato(string bytes)
    {
        using var origem = new MemoryStream(Convert.FromHexString(bytes));
        Assert.Throws<InvalidDataException>(() => Griac.Leia(origem));
    }

    [Theory]
    [InlineData(26, 1)] // aridade maior que a quantidade de locais
    [InlineData(42, 25)] // leitura de local sem slot reservado
    [InlineData(42, 20)] // salto da função para o programa principal
    [InlineData(47, 33)] // retorno fora de função
    [InlineData(76, 0)] // nome onde não cabe
    public void RecusaMetadadosEOrdensInválidosDeFunção(int posição, byte valor)
    {
        using var destino = new MemoryStream();
        Griac.Grave(CompilarELer("puxadinho vazia() {}"), destino);
        var bytes = destino.ToArray();
        bytes[posição] = valor;
        if (valor == (byte)OpCódigo.Pule)
            bytes[posição + 1] = 1;
        using var origem = new MemoryStream(bytes);
        Assert.Throws<InvalidDataException>(() => Griac.Leia(origem));
    }

    private static Bytecode CompilarELer(string fonte)
    {
        var resultado = Compilador.Compile(fonte);
        Assert.Empty(resultado.Diagnósticos);
        var original = Assert.IsType<Bytecode>(resultado.Artefato);
        using var arquivo = new MemoryStream();
        Griac.Grave(original, arquivo);
        arquivo.Position = 0;
        var lido = Griac.Leia(arquivo);
        Assert.Equal(original.QuantidadeDeCompartimentos, lido.QuantidadeDeCompartimentos);
        Assert.Equal(original.Constantes.ToArray(), lido.Constantes.ToArray());
        Assert.Equal(original.Código.ToArray(), lido.Código.ToArray());
        return lido;
    }
}
