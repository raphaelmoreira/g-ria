using G_ria.Xodó.Basicão;
using Xunit;

namespace G_Ria.Paranauê.Funfa;

public class ProgramasTestes
{
    [Theory]
    [InlineData("ola-do-artigo.gria", "Olá, mundo!")]
    [InlineData("mimimi-do-artigo.gria", "Olár, mundiça!")]
    [InlineData("raphael-do-artigo.gria", "Olá, Raphael")]
    [InlineData("ola-do-manual.gria", "Olar Mundice!")]
    public void RodaProgramaPublicado(string arquivo, string esperado)
    {
        var fonte = Fonte.DeUtf8(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, arquivo)));
        var retorno = Pasquale.Vai.DaALetra(fonte.Texto);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal(esperado, Assert.Single(retorno.Saída));
    }

    [Theory]
    [InlineData("if_while_bool.gria", "dentro do dalinha|dentro do dalinha|dentro do dalinha|dentro do sepá: bréca|tocaOBarco acabou|booleanos conferem|cond4")]
    [InlineData("test.gria", "contas conferem|lulu_la1|atribuições conferem")]
    [InlineData("functions.gria", "Maior de três: deu certinho!|Fatorial de 5: deu certinho!|Catalão de 5: deu certinho!|Fibonacci de 8: deu certinho!")]
    [InlineData("functions-primos.gria", "Primos abaixo de 20: deu certinho!")]
    public void RodaCenáriosPortadosDoCscs(string arquivo, string esperado)
    {
        var fonte = Fonte.DeUtf8(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, arquivo)));
        var retorno = Pasquale.Vai.DaALetra(fonte.Texto);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal(esperado.Split('|'), retorno.Saída);
    }

    [Fact]
    public void ExecuçõesDistintasNaMesmaFachadaNãoCompartilhamVariáveis()
    {
        var pasquale = Pasquale.Vai;
        Assert.Empty(pasquale.DaALetra("texto = \"Raphael\";").Diagnósticos);

        var retorno = pasquale.DaALetra("Blá(texto);");
        Assert.Empty(retorno.Saída);
        Assert.Equal("GR201", Assert.Single(retorno.Diagnósticos).Código);
    }
}
