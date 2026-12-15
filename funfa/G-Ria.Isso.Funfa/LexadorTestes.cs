using System.Text;
using G_ria.Xodó.Basicão;
using Xunit;

namespace G_Ria.Isso.Funfa;

public class LexadorTestes
{
    [Fact]
    public void LêOperadoresDeDoisCaracteresEDiferenciaDivisãoDeComentário()
    {
        const string rabisco = "Se\u0301ria\u0303o resultado = 4/2<=2 grudado 4>=2 grudado 2==2 grudado 2!=3; // divisão";
        var léxico = Lexador.Ler(new Fonte(rabisco));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal(new[] { TipoToken.Sérião, TipoToken.Nome, TipoToken.Igual, TipoToken.Inteiro, TipoToken.Dividido,
            TipoToken.Inteiro, TipoToken.MenorOuIgual, TipoToken.Inteiro, TipoToken.Grudado, TipoToken.Inteiro,
            TipoToken.MaiorOuIgual, TipoToken.Inteiro, TipoToken.Grudado, TipoToken.Inteiro, TipoToken.IgualIgual,
            TipoToken.Inteiro, TipoToken.Grudado, TipoToken.Inteiro, TipoToken.Diferente, TipoToken.Inteiro,
            TipoToken.PontoEVírgula, TipoToken.Fim }, léxico.Tokens.Select(t => t.Tipo));
        Assert.Equal(2, léxico.Tokens[6].Trecho.Comprimento);
        Assert.Equal("Se\u0301ria\u0303o", léxico.Tokens[0].Grafia);
    }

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

    [Theory]
    [InlineData("\n")]
    [InlineData("\r")]
    [InlineData("\r\n")]
    [InlineData("\u0085")]
    [InlineData("\u2028")]
    [InlineData("\u2029")]
    public void EnxergaOFimDeLinhaNaPosiçãoNoComentárioENoTexto(string quebra)
    {
        const string comentário = "// sumiu";
        const string linha2 = "Blá(\"incompleto";
        var rabisco = comentário + quebra + linha2 + quebra + "Blá(\"ok\");";
        var léxico = Lexador.Ler(new Fonte(rabisco));

        var inícioLinha2 = comentário.Length + quebra.Length;
        Assert.Equal(new Posição(inícioLinha2, 2, 1), léxico.Tokens[0].Trecho.Início);
        Assert.Equal("incompleto", léxico.Tokens[2].Valor);
        var erro = Assert.Single(léxico.Diagnósticos);
        Assert.Equal("GR002", erro.Código);
        Assert.Equal(new Trecho(new(inícioLinha2 + 4, 2, 5),
            new(inícioLinha2 + linha2.Length, 2, linha2.Length + 1)), erro.Trecho);
        Assert.Equal(new Posição(inícioLinha2 + linha2.Length + quebra.Length, 3, 1), léxico.Tokens[3].Trecho.Início);
        Assert.Equal("ok", léxico.Tokens[5].Valor);
    }

    [Fact]
    public void AceitaLetraUnicodeForaDoPlanoBásico()
    {
        var léxico = Lexador.Ler(new Fonte("𐐀1"));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal("𐐀1", léxico.Tokens[0].Valor);
        Assert.Equal(3, léxico.Tokens[0].Trecho.Comprimento);
    }

    [Fact]
    public void ReconheceSepáEDalinhaENãoMaisSeOuSenão()
    {
        var léxico = Lexador.Ler(new Fonte("sepá sepa\u0301 dalinha se senão"));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal(new[] { TipoToken.Sepá, TipoToken.Sepá, TipoToken.Dalinha, TipoToken.Nome, TipoToken.Nome,
            TipoToken.Fim }, léxico.Tokens.Select(t => t.Tipo));
        Assert.Equal("sepa\u0301", léxico.Tokens[1].Grafia);
        Assert.Equal("sepá", léxico.Tokens[1].Valor);
    }

    [Fact]
    public void ReconheceSóAGrafiaExataDeTocaOBarcoComoPalavraReservada()
    {
        var léxico = Lexador.Ler(new Fonte("tocaOBarco enquanto TocaOBarco tocaobarco"));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal(new[] { TipoToken.TocaOBarco, TipoToken.Nome, TipoToken.Nome, TipoToken.Nome, TipoToken.Fim },
            léxico.Tokens.Select(t => t.Tipo));
    }

    [Fact]
    public void ReconheceSóAGrafiaExataDeContaNoDedoComoPalavraReservada()
    {
        var léxico = Lexador.Ler(new Fonte("contaNoDedo percorre ContaNoDedo contanodedo"));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal(new[] { TipoToken.ContaNoDedo, TipoToken.Nome, TipoToken.Nome, TipoToken.Nome, TipoToken.Fim },
            léxico.Tokens.Select(t => t.Tipo));
    }

    [Fact]
    public void ReconheceBrécaComAcentoSemApelidos()
    {
        var léxico = Lexador.Ler(new Fonte("bréca bre\u0301ca breca Bréca pare"));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal(new[] { TipoToken.Bréca, TipoToken.Bréca, TipoToken.Nome, TipoToken.Nome, TipoToken.Nome,
            TipoToken.Fim }, léxico.Tokens.Select(t => t.Tipo));
        Assert.Equal("bréca", léxico.Tokens[1].Valor);
    }

    [Fact]
    public void ReconhecePulaEssaSemApelidos()
    {
        var léxico = Lexador.Ler(new Fonte("pulaEssa pulaessa PulaEssa continue segueRetoTodaVida"));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal(new[] { TipoToken.PulaEssa, TipoToken.Nome, TipoToken.Nome, TipoToken.Nome, TipoToken.Nome,
            TipoToken.Fim }, léxico.Tokens.Select(t => t.Tipo));
    }

    [Fact]
    public void ReconheceSóAGrafiaExataDePuxadinhoComoPalavraReservada()
    {
        var léxico = Lexador.Ler(new Fonte("puxadinho puxadino função funcao Puxadinho"));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal(new[] { TipoToken.Puxadinho, TipoToken.Nome, TipoToken.Nome, TipoToken.Nome, TipoToken.Nome,
            TipoToken.Fim }, léxico.Tokens.Select(t => t.Tipo));
    }

    [Fact]
    public void ReconheceSóAGrafiaExataDeVazaComoPalavraReservada()
    {
        var léxico = Lexador.Ler(new Fonte("vaza devolve Vaza"));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal(new[] { TipoToken.Vaza, TipoToken.Nome, TipoToken.Nome, TipoToken.Fim },
            léxico.Tokens.Select(t => t.Tipo));
    }

    [Fact]
    public void ReconheceSóAsGrafiasExatasDosOperadoresLógicos()
    {
        var léxico = Lexador.Ler(new Fonte("grudado tantoFaz nem e ou não Grudado tantofaz Nem"));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal(new[] { TipoToken.Grudado, TipoToken.TantoFaz, TipoToken.Nem, TipoToken.Nome, TipoToken.Nome,
            TipoToken.Nome, TipoToken.Nome, TipoToken.Nome, TipoToken.Nome, TipoToken.Fim }, léxico.Tokens.Select(t => t.Tipo));
    }

    [Fact]
    public void ReconheceSóAsGrafiasExatasDosBooleanosComNormalização()
    {
        var léxico = Lexador.Ler(new Fonte(
            "Sérião éVera migué Se\u0301ria\u0303o e\u0301Vera migue\u0301 Bão verdadeiro falso"));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal(new[] { TipoToken.Sérião, TipoToken.ÉVera, TipoToken.Migué,
            TipoToken.Sérião, TipoToken.ÉVera, TipoToken.Migué,
            TipoToken.Nome, TipoToken.Nome, TipoToken.Nome, TipoToken.Fim }, léxico.Tokens.Select(t => t.Tipo));
    }

    [Theory]
    [InlineData("serião")]
    [InlineData("Seriao")]
    [InlineData("évera")]
    [InlineData("eVera")]
    [InlineData("Migué")]
    [InlineData("migue")]
    public void BooleanosSemOsAcentosOuAMaiúsculaCertaSãoNomes(string grafia)
    {
        var léxico = Lexador.Ler(new Fonte(grafia));

        Assert.Empty(léxico.Diagnósticos);
        Assert.Equal(TipoToken.Nome, léxico.Tokens[0].Tipo);
    }
}
