using G_Ria.Caranga.Web.Playground;
using Xunit;

namespace G_Ria.Paranauê.Funfa;

public sealed class ColoraçãoTestes
{
    [Fact]
    public void ColoreTrocadoELiteralDecimal()
    {
        var segmentos = Coloração.Colorir("Trocado preço = 3.5; deuRuim (BuracoNegro erro) {}");
        Assert.Contains(segmentos, s => s.Texto == "Trocado" && s.Classe == "tok-tipo");
        Assert.Contains(segmentos, s => s.Texto == "3.5" && s.Classe == "tok-numero");
        Assert.Contains(segmentos, s => s.Texto == "BuracoNegro" && s.Classe == "tok-palavra");
    }

    [Fact]
    public void PencaTemCorDeTipoEFunçõesNativasTêmCorDeNativa()
    {
        var segmentos = Coloração.Colorir("Penca feira = []; botaMais(feira, tentos(feira)); quantos(feira);");
        Assert.Equal("tok-tipo", Assert.Single(segmentos, s => s.Texto == "Penca").Classe);
        Assert.Equal("tok-nativa", Assert.Single(segmentos, s => s.Texto == "tentos").Classe);
        Assert.Equal("tok-nativa", Assert.Single(segmentos, s => s.Texto == "botaMais").Classe);
        Assert.Null(Assert.Single(segmentos, s => s.Texto == "quantos").Classe);
    }

    [Fact]
    public void PreservaTextoExatoEmTodosOsExemplos()
    {
        foreach (var exemplo in Exemplos.Todos)
        {
            var segmentos = Coloração.Colorir(exemplo.Código);
            Assert.Equal(exemplo.Código, string.Concat(segmentos.Select(s => s.Texto)));
        }
    }

    [Fact]
    public void DestacaPalavrasChaveDoNúcleoESeparaNomesDoUsuário()
    {
        const string fonte = """
            // Comentário com sepá
            Mimimi recado = "sepá não colore aqui";
            Sérião ok = éVera;
            sepá (nem migué) {
                Blá(recado);
            } dalinha {
                Pingado n = 42;
            }
            """;

        var segmentos = Coloração.Colorir(fonte);
        Assert.Equal(fonte, string.Concat(segmentos.Select(s => s.Texto)));
        Assert.Contains(segmentos, s => s.Texto == "// Comentário com sepá" && s.Classe == "tok-comentario");
        Assert.Contains(segmentos, s => s.Texto == "Mimimi" && s.Classe == "tok-tipo");
        Assert.Contains(segmentos, s => s.Texto == "Sérião" && s.Classe == "tok-tipo");
        Assert.Contains(segmentos, s => s.Texto == "Pingado" && s.Classe == "tok-tipo");
        Assert.Contains(segmentos, s => s.Texto == "éVera" && s.Classe == "tok-valor");
        Assert.Contains(segmentos, s => s.Texto == "migué" && s.Classe == "tok-valor");
        Assert.Contains(segmentos, s => s.Texto == "sepá" && s.Classe == "tok-palavra");
        Assert.Contains(segmentos, s => s.Texto == "dalinha" && s.Classe == "tok-palavra");
        Assert.Contains(segmentos, s => s.Texto == "nem" && s.Classe == "tok-operador");
        Assert.Null(Assert.Single(Coloração.Colorir("não")).Classe);
        Assert.Contains(segmentos, s => s.Texto == "Blá" && s.Classe == "tok-nativa");
        Assert.Contains(segmentos, s => s.Texto == "\"sepá não colore aqui\"" && s.Classe == "tok-texto");
        Assert.Contains(segmentos, s => s.Texto == "42" && s.Classe == "tok-numero");
        Assert.Contains(segmentos, s => s.Texto == "recado" && s.Classe is null);
        Assert.Contains(segmentos, s => s.Texto == "ok" && s.Classe is null);
        Assert.Contains(segmentos, s => s.Texto == "n" && s.Classe is null);
    }

    [Fact]
    public void ColoreTodasAsPalavrasChaveCadastradasNoNúcleo()
    {
        var itens = Documentação.Carregar().Itens;
        Assert.NotEmpty(itens);
        foreach (var item in itens)
        {
            var segmentos = Coloração.Colorir(item.Nome);
            var único = Assert.Single(segmentos);
            Assert.Equal(item.Nome, único.Texto);
            Assert.NotNull(único.Classe);
        }
    }

    [Fact]
    public void ToleraFonteVazioOuAcimaDoLimite()
    {
        Assert.Empty(Coloração.Colorir(""));
        var gigante = new string('a', Motor.LimiteDeFonte + 1);
        var segmentos = Coloração.Colorir(gigante);
        var único = Assert.Single(segmentos);
        Assert.Equal(gigante, único.Texto);
        Assert.Null(único.Classe);
    }
}
