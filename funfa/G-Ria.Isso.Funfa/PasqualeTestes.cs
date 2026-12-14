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
    [InlineData("escreva(\"A\");", "GR202")]
    [InlineData("Blá();", "GR203")]
    [InlineData("Blá(\"A\", \"B\");", "GR203")]
    [InlineData("x = Blá(\"A\");", "GR204")]
    public void DiagnosticaNomeOuChamadaInválida(string rabisco, string código)
    {
        var retorno = Pasquale.Vai.DaALetra(rabisco);

        Assert.Empty(retorno.Saída);
        Assert.Equal(código, Assert.Single(retorno.Diagnósticos).Código);
    }

    [Fact]
    public void SessãoGuardaValoresEFunçõesSemCompartilháLosComOutrasSessões()
    {
        var sessão = Pasquale.Vai.AbraSessão();
        Assert.Empty(sessão.DaALetra("""
            nome = "Raphael";
            puxadino leia() { devolve nome; }
            """).Diagnósticos);
        Assert.Empty(sessão.DaALetra("""nome = nome + " Moreira";""").Diagnósticos);

        var retorno = sessão.DaALetra("Blá(leia());");
        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal("Raphael Moreira", Assert.Single(retorno.Saída));
        Assert.Equal("GR202", Assert.Single(Pasquale.Vai.AbraSessão().DaALetra("leia();").Diagnósticos).Código);
        Assert.Equal("GR201", Assert.Single(Pasquale.Vai.DaALetra("Blá(nome);").Diagnósticos).Código);
    }

    [Fact]
    public void SessãoDescartaAlteraçõesDeComandoQueFalhaDuranteExecução()
    {
        var sessão = Pasquale.Vai.AbraSessão();
        Assert.Empty(sessão.DaALetra("""nome = "Raphael";""").Diagnósticos);

        var falha = sessão.DaALetra("""
            puxadino leia() { devolve nome; }
            nome = "Outro";
            novo = 1 / 0;
            """);
        Assert.Equal("GR301", Assert.Single(falha.Diagnósticos).Código);
        Assert.Equal("GR201", Assert.Single(sessão.DaALetra("Blá(novo);").Diagnósticos).Código);
        Assert.Equal("GR202", Assert.Single(sessão.DaALetra("leia();").Diagnósticos).Código);

        var retorno = sessão.DaALetra("puxadino leia() { devolve nome; } Blá(leia());");
        Assert.Empty(retorno.Diagnósticos);
        Assert.Equal("Raphael", Assert.Single(retorno.Saída));
    }

    [Fact]
    public void SessãoRespeitaTipoDeclaradoDepoisQueFunçãoSeLigouÀGlobal()
    {
        var sessão = Pasquale.Vai.AbraSessão();
        Assert.Empty(sessão.DaALetra("""
            conta = "antes";
            puxadino mude(valor) { conta = valor; }
            """).Diagnósticos);
        Assert.Empty(sessão.DaALetra("Pingado conta = 42;").Diagnósticos);
        Assert.Equal("GR303", Assert.Single(sessão.DaALetra("""mude("texto");""").Diagnósticos).Código);
        Assert.Empty(sessão.DaALetra("mude(43);").Diagnósticos);
        Assert.Equal(43L, sessão.DaALetra("cópia = conta;").Resultado?.Pingado);
    }

    private sealed class SaídaDeTeste : ISaída
    {
        public List<string> Linhas { get; } = [];

        public void EscreverLinha(string linha) => Linhas.Add(linha);
    }
}
