using G_ria.Xodó.Basicão;
using Xunit;

namespace G_Ria.Isso.Funfa;

public class ParserTestes
{
    [Fact]
    public void RecuperaPontoEVírgulaAntesDoFimDoBlocoSemPerderDalinha()
    {
        var sintaxe = Parser.Ler(Lexador.Ler(new Fonte("sepá (falso) { bréca } dalinha { Pingado n = 42; }")));

        Assert.Equal("GR101", Assert.Single(sintaxe.Diagnósticos).Código);
        var sepá = Assert.IsType<Sepá>(Assert.Single(sintaxe.Programa.Instruções));
        Assert.IsType<Bréca>(Assert.Single(sepá.Então.Instruções));
        var declaração = Assert.IsType<Declaração>(Assert.Single(sepá.Dalinha!.Instruções));
        Assert.Equal(TipoAssim.Pingado, declaração.Tipo);
        Assert.Equal(42L, Assert.IsType<LiteralInteiro>(declaração.Valor).Valor);
    }

    [Fact]
    public void MontaÁrvoreComDeclaraçãoAtribuiçãoChamadaEGrupos()
    {
        const string rabisco = "Mimimi nome = \"A\"; nome = nome + (\"B\" + \"C\"); Blá(nome);";
        var sintaxe = Parser.Ler(Lexador.Ler(new Fonte(rabisco)));

        Assert.Empty(sintaxe.Diagnósticos);
        var nós = sintaxe.Programa.Instruções;
        Assert.Equal(3, nós.Count);
        var declaração = Assert.IsType<Declaração>(nós[0]);
        Assert.Equal("nome", declaração.Nome.Valor);
        Assert.Equal("A", Assert.IsType<LiteralTexto>(declaração.Valor).Valor);
        var atribuição = Assert.IsType<Atribuição>(nós[1]);
        var concatenação = Assert.IsType<Concatenação>(atribuição.Valor);
        Assert.Equal("nome", Assert.IsType<LeituraNome>(concatenação.Esquerda).Nome.Valor);
        var grupo = Assert.IsType<Parênteses>(concatenação.Direita);
        Assert.IsType<Concatenação>(grupo.Conteúdo);
        Assert.Equal("(\"B\" + \"C\")", rabisco[grupo.Trecho.Início.Deslocamento..grupo.Trecho.Fim.Deslocamento]);
        var chamada = Assert.IsType<ChamadaComoInstrução>(nós[2]).Chamada;
        Assert.Equal("Blá", chamada.Nome.Valor);
        Assert.IsType<LeituraNome>(Assert.Single(chamada.Argumentos));
    }

    [Fact]
    public void RecuperaSepáInválidoSemFecharOBlocoExterno()
    {
        const string rabisco = "sepá (verdadeiro) { sepá () {} Blá(\"dentro\"); } Blá(\"fora\");";
        var sintaxe = Parser.Ler(Lexador.Ler(new Fonte(rabisco)));

        Assert.Equal("GR104", Assert.Single(sintaxe.Diagnósticos).Código);
        Assert.Collection(sintaxe.Programa.Instruções,
            nó =>
            {
                var bloco = Assert.IsType<Sepá>(nó).Então;
                ConferirChamada(Assert.Single(bloco.Instruções), "dentro");
            },
            nó => ConferirChamada(nó, "fora"));

        static void ConferirChamada(Instrução instrução, string esperado)
        {
            var chamada = Assert.IsType<ChamadaComoInstrução>(instrução).Chamada;
            Assert.Equal(esperado, Assert.IsType<LiteralTexto>(Assert.Single(chamada.Argumentos)).Valor);
        }
    }

    [Fact]
    public void RecuperaInstruçãoSeguinteDepoisDePontoEVírgulaAusente()
    {
        var sintaxe = Parser.Ler(Lexador.Ler(new Fonte("Mimimi t = \"A\"\nBlá(t);")));

        var erro = Assert.Single(sintaxe.Diagnósticos);
        Assert.Equal("GR101", erro.Código);
        Assert.Equal(new Trecho(new(14, 1, 15), new(14, 1, 15)), erro.Trecho);
        Assert.Collection(sintaxe.Programa.Instruções,
            nó => Assert.IsType<Declaração>(nó),
            nó => Assert.IsType<ChamadaComoInstrução>(nó));
    }

    [Theory]
    [InlineData("(")]
    [InlineData("Blá(")]
    public void DiagnosticaExpressãoFundaSemPerderAPróximaInstrução(string abertura)
    {
        const int profundidade = 100_000;
        var rabisco = "texto = " + string.Concat(Enumerable.Repeat(abertura, profundidade)) +
            "\"antes\"" + new string(')', profundidade) + "; Blá(\"depois\");";
        var sintaxe = Parser.Ler(Lexador.Ler(new Fonte(rabisco)));

        var erro = Assert.Single(sintaxe.Diagnósticos);
        Assert.Equal("GR106", erro.Código);
        Assert.True(erro.Trecho.Início.Deslocamento > "texto = ".Length);
        var chamada = Assert.IsType<ChamadaComoInstrução>(Assert.Single(sintaxe.Programa.Instruções));
        Assert.Equal("depois", Assert.IsType<LiteralTexto>(Assert.Single(chamada.Chamada.Argumentos)).Valor);
    }
}
