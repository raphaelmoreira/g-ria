using G_ria.Xodó.Basicão;
using Xunit;

namespace G_Ria.Isso.Funfa;

public class PasqualeTestes
{
    [Fact]
    public void SeparaResultadoDaSaídaETambémEscreveNoHost()
    {
        var saída = new SaídaDeTeste();
        var retorno = Pasquale.Vai.DaALetra("café = \"a\"; Bla\u0301(cafe\u0301); café = café + (\"b\" + \"c\");", saída);

        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal("abc", retorno.Resultado?.Mimimi);
        Assert.Equal(new[] { "a" }, retorno.Saída);
        Assert.Equal(retorno.Saída, saída.Linhas);
    }

    [Fact]
    public void ValidaProgramaTodoAntesDeMandarSaída()
    {
        const string rabisco = "Blá(\"antes\");\nBlá(falta);";
        var saída = new SaídaDeTeste();
        var retorno = Pasquale.Vai.DaALetra(rabisco, saída);

        Assert.Empty(saída.Linhas);
        Assert.Empty(retorno.Saída);
        Assert.Null(retorno.Resultado);
        var erro = Assert.Single(retorno.Diagnósticos);
        Assert.Equal("GR201", erro.Código);
        Assert.Equal(new Trecho(new(18, 2, 5), new(23, 2, 10)), erro.Trecho);
        Assert.Equal(erro, Assert.Single(Pasquale.Vai.Analise(rabisco).Diagnósticos));
    }

    [Theory]
    [InlineData("café = \"A\"; Blá(Café);", "GR201")]
    [InlineData("café = \"A\"; Blá(cafe);", "GR201")]
    [InlineData("x = x + \"A\";", "GR201")]
    [InlineData("Bla(\"A\");", "GR202")]
    [InlineData("Blá();", "GR203")]
    [InlineData("escreva(\"A\", \"B\");", "GR203")]
    [InlineData("x = Blá(\"A\");", "GR204")]
    public void DiagnosticaNomeOuChamadaInválida(string rabisco, string código)
    {
        var retorno = Pasquale.Vai.DaALetra(rabisco);

        Assert.Empty(retorno.Saída);
        Assert.Equal(código, Assert.Single(retorno.Diagnósticos).Código);
    }

    private sealed class SaídaDeTeste : ISaída
    {
        public List<string> Linhas { get; } = [];

        public void EscreverLinha(string linha) => Linhas.Add(linha);
    }
}
