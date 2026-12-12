using System.Text;
using G_ria.Xodó.Basicão;
using Xunit;

namespace G_Ria.Isso.Funfa;

public class LexadorTestes
{
    [Fact]
    public void LêUtf8NormalizandoNomeMasNãoGrafiaNemTexto()
    {
        const string rabisco = "Bla\u0301(_cafe\u03012, \"mundiça\u0301 //\");";
        var léxico = Lexador.Ler(Fonte.DeUtf8(Encoding.UTF8.GetBytes(rabisco)));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal(new[] { TipoToken.Nome, TipoToken.AbreParêntese, TipoToken.Nome, TipoToken.Vírgula,
            TipoToken.Texto, TipoToken.FechaParêntese, TipoToken.PontoEVírgula, TipoToken.Fim },
            léxico.Tokens.Select(t => t.Tipo));
        Assert.Equal("Bla\u0301", léxico.Tokens[0].Grafia);
        Assert.Equal("Blá", léxico.Tokens[0].Valor);
        Assert.Equal(4, léxico.Tokens[0].Trecho.Comprimento);
        Assert.Equal("_café2", léxico.Tokens[2].Valor);
        Assert.Equal("mundiça\u0301 //", léxico.Tokens[4].Valor);
    }

    [Fact]
    public void PulaComentáriosEContaPosiçõesNoOriginal()
    {
        const string rabisco = "// ê\r\n\tBlá(\"\");\r// fim";
        var léxico = Lexador.Ler(new Fonte(rabisco));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal(new Trecho(new(7, 2, 2), new(10, 2, 5)), léxico.Tokens[0].Trecho);
        Assert.Equal("", léxico.Tokens[2].Valor);
        Assert.Equal(new Posição(rabisco.Length, 3, 7), léxico.Tokens[^1].Trecho.Início);
    }

    [Fact]
    public void ApontaCaractereInválidoEAspasNãoFechadas()
    {
        var léxico = Lexador.Ler(new Fonte("@ \"texto\nBlá(\"bão\");"));

        Assert.Collection(léxico.Diagnósticos,
            caractere =>
            {
                Assert.Equal("GR001", caractere.Código);
                Assert.Equal(new Trecho(new(0, 1, 1), new(1, 1, 2)), caractere.Trecho);
            },
            aspas =>
            {
                Assert.Equal("GR002", aspas.Código);
                Assert.Equal(new Trecho(new(2, 1, 3), new(8, 1, 9)), aspas.Trecho);
            });
        Assert.Equal("Blá", léxico.Tokens[1].Valor);
    }

    [Fact]
    public void AceitaLetraUnicodeForaDoPlanoBásico()
    {
        var léxico = Lexador.Ler(new Fonte("𐐀1"));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal("𐐀1", léxico.Tokens[0].Valor);
        Assert.Equal(3, léxico.Tokens[0].Trecho.Comprimento);
    }
}
