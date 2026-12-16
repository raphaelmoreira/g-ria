namespace G_ria.Xodó.Basicão;

internal class Falha(string código, string mensagem, Trecho? trecho = null,
    string? mensagemDeCaptura = null, bool capturável = true) : Exception(mensagem)
{
    public Falha(Diagnóstico diagnóstico, string? mensagemDeCaptura = null, bool capturável = true)
        : this(diagnóstico.Código, diagnóstico.Mensagem, diagnóstico.Trecho, mensagemDeCaptura, capturável) { }

    public string Código { get; } = código;
    public Trecho? Trecho { get; } = trecho;
    public string MensagemDeCaptura { get; } = mensagemDeCaptura ?? mensagem;
    public bool Capturável { get; } = capturável;
}

internal sealed class BuracoNegro(Trecho trecho)
    : Falha("GR301", "Dividiu por zero e abriu um buraco negro, sô!", trecho);
