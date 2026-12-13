using System.Buffers;
using System.Globalization;
using System.Text;

namespace G_ria.Xodó.Basicão;

public enum TipoToken
{
    Fim,
    Nome,
    /// <inheritdoc cref="Vareiável.Mimimi" />
    /// <remarks>Declara texto. Junte dois textos com +.</remarks>
    /// <completion nome="Mimimi" categoria="Tipo" ordem="1">
    /// <assinatura>Mimimi nome = texto;</assinatura><insercao>Mimimi |</insercao>
    /// </completion>
    /// <example><code>Mimimi nome = "Zé";</code></example>
    Mimimi,
    Texto,
    Igual,
    Mais,
    PontoEVírgula,
    AbreParêntese,
    FechaParêntese,
    Vírgula,
    /// <summary>Declara um inteiro de 64 bits.</summary>
    /// <completion nome="Pingado" categoria="Tipo" ordem="2">
    /// <assinatura>Pingado nome = inteiro;</assinatura><insercao>Pingado |</insercao>
    /// </completion>
    /// <example><code>Pingado visitas = 5;</code></example>
    Pingado,
    /// <summary>Declara verdadeiro ou falso.</summary>
    /// <completion nome="Bão" categoria="Tipo" ordem="3">
    /// <assinatura>Bão nome = condição;</assinatura><insercao>Bão |</insercao>
    /// </completion>
    /// <example><code>Bão temCafé = verdadeiro;</code></example>
    Bão,
    Inteiro,
    /// <summary>Valor Bão afirmativo.</summary>
    /// <completion nome="verdadeiro" categoria="Valor" ordem="14">
    /// <assinatura>verdadeiro</assinatura><insercao>verdadeiro|</insercao>
    /// </completion>
    /// <example><code>Bão pronto = verdadeiro;</code></example>
    Verdadeiro,
    /// <summary>Valor Bão negativo.</summary>
    /// <completion nome="falso" categoria="Valor" ordem="15">
    /// <assinatura>falso</assinatura><insercao>falso|</insercao>
    /// </completion>
    /// <example><code>Bão pronto = falso;</code></example>
    Falso,
    /// <summary>Executa o bloco quando a condição é verdadeira.</summary>
    /// <completion nome="sepá" categoria="Decisão" ordem="4">
    /// <assinatura>sepá (condição) { ... }</assinatura><insercao>sepá (|) {&#10;    &#10;}</insercao>
    /// </completion>
    /// <example><code>sepá (idade &gt;= 18) { Blá("Pode entrar!"); }</code></example>
    Sepá,
    /// <summary>É o outro caminho de um sepá, quando a condição é falsa.</summary>
    /// <completion nome="dalinha" categoria="Decisão" ordem="5">
    /// <assinatura>dalinha { ... }</assinatura><insercao>dalinha {&#10;    |&#10;}</insercao>
    /// </completion>
    /// <example><code>sepá (temCafé) { Blá("Bora!"); } dalinha { Blá("Espera..."); }</code></example>
    Dalinha,
    /// <summary>Repete enquanto a condição for verdadeira.</summary>
    /// <completion nome="enquanto" categoria="Laço" ordem="6">
    /// <assinatura>enquanto (condição) { ... }</assinatura><insercao>enquanto (|) {&#10;    &#10;}</insercao>
    /// </completion>
    /// <example><code>enquanto (n &lt; 5) { n = n + 1; }</code></example>
    Enquanto,
    /// <summary>Repete com início, condição e passo. O contador fica no laço.</summary>
    /// <completion nome="percorre" categoria="Laço" ordem="7">
    /// <assinatura>percorre (início; condição; passo) { ... }</assinatura><insercao>percorre (i = 0; i &lt; |; i = i + 1) {&#10;    &#10;}</insercao>
    /// </completion>
    /// <example><code>percorre (i = 0; i &lt; 5; i = i + 1) { Blá("Oi!"); }</code></example>
    Percorre,
    /// <summary>Sai do laço mais próximo.</summary>
    /// <completion nome="pare" categoria="Controle" ordem="8">
    /// <assinatura>pare;</assinatura><insercao>pare;|</insercao>
    /// </completion>
    /// <example><code>enquanto (verdadeiro) { pare; }</code></example>
    Pare,
    /// <summary>As duas condições precisam ser verdadeiras.</summary>
    /// <completion nome="e" categoria="Operador" ordem="16">
    /// <assinatura>condição e condição</assinatura><insercao>e |</insercao>
    /// </completion>
    /// <example><code>temCafé e temBolo</code></example>
    E,
    /// <summary>Basta uma condição verdadeira.</summary>
    /// <completion nome="ou" categoria="Operador" ordem="17">
    /// <assinatura>condição ou condição</assinatura><insercao>ou |</insercao>
    /// </completion>
    /// <example><code>temCafé ou temChá</code></example>
    Ou,
    /// <summary>Inverte uma condição Bão.</summary>
    /// <completion nome="não" categoria="Operador" ordem="18">
    /// <assinatura>não condição</assinatura><insercao>não |</insercao>
    /// </completion>
    /// <example><code>não temCafé</code></example>
    Não,
    Menos,
    Vezes,
    Dividido,
    IgualIgual,
    Diferente,
    Menor,
    MenorOuIgual,
    Maior,
    MaiorOuIgual,
    AbreChave,
    FechaChave,
    /// <summary>Declara uma função fora dos blocos; pode chamar antes de declarar.</summary>
    /// <completion nome="função" categoria="Declaração" ordem="9">
    /// <assinatura>função nome(parâmetros) { ... }</assinatura><insercao>função |() {&#10;    &#10;}</insercao>
    /// </completion>
    /// <example><code>função dobro(n) { devolve n * 2; }</code></example>
    Função,
    /// <summary>Sai da função. Sem valor, só encerra a chamada.</summary>
    /// <completion nome="devolve" categoria="Controle" ordem="10">
    /// <assinatura>devolve valor;</assinatura><insercao>devolve |;</insercao>
    /// </completion>
    /// <example><code>devolve n * 2;</code></example>
    Devolve,
    /// <summary>Tenta rodar o bloco; se der erro, cai no deuRuim.</summary>
    /// <completion nome="caiDentro" categoria="Exceção" ordem="11">
    /// <assinatura>caiDentro { ... } deuRuim (erro) { ... }</assinatura><insercao>caiDentro {&#10;    |&#10;} deuRuim (erro) {&#10;    &#10;}</insercao>
    /// </completion>
    /// <example><code>caiDentro { celoko "Faltou café!"; } deuRuim (erro) { Blá(erro); }</code></example>
    CaiDentro,
    /// <summary>Captura um celoko ou erro de execução vindo do caiDentro.</summary>
    /// <completion nome="deuRuim" categoria="Exceção" ordem="12">
    /// <assinatura>deuRuim (erro) { ... }</assinatura><insercao>deuRuim (erro) {&#10;    |&#10;}</insercao>
    /// </completion>
    /// <example><code>caiDentro { celoko "Acabou o bolo!"; } deuRuim (erro) { Blá(erro); }</code></example>
    DeuRuim,
    /// <summary>Lança uma exceção de texto (Mimimi), capturada por deuRuim.</summary>
    /// <completion nome="celoko" categoria="Exceção" ordem="13">
    /// <assinatura>celoko mensagem;</assinatura><insercao>celoko "|";</insercao>
    /// </completion>
    /// <example><code>celoko "Faltou café!";</code></example>
    Celoko
}

public sealed record Token(TipoToken Tipo, string Grafia, Trecho Trecho, string? Valor = null);

public sealed record ResultadoLéxico(IReadOnlyList<Token> Tokens, IReadOnlyList<Diagnóstico> Diagnósticos);

public static class Lexador
{
    public static ResultadoLéxico Ler(Fonte fonte) => new Leitura(fonte).Ler();

    private sealed class Leitura(Fonte fonte)
    {
        private readonly List<Token> _tokens = [];
        private readonly List<Diagnóstico> _diagnósticos = [];
        private string Texto => fonte.Texto;
        private int _cursor;

        public ResultadoLéxico Ler()
        {
            if (Texto.Length > 0 && Texto[0] == '\uFEFF')
                _cursor++;

            while (_cursor < Texto.Length)
            {
                var início = _cursor;
                var caractere = Texto[_cursor];
                if (char.IsWhiteSpace(caractere))
                {
                    _cursor++;
                    continue;
                }

                if (caractere == '/' && _cursor + 1 < Texto.Length && Texto[_cursor + 1] == '/')
                {
                    _cursor += 2;
                    while (_cursor < Texto.Length && !Fonte.ÉFimDeLinha(Texto[_cursor]))
                        _cursor++;
                    continue;
                }

                if (caractere == '"')
                {
                    LerTexto(início);
                    continue;
                }

                var válido = Rune.DecodeFromUtf16(Texto.AsSpan(_cursor), out var letra, out var tamanho)
                             == OperationStatus.Done;
                if (válido && ComeçaNome(letra))
                {
                    _cursor += tamanho;
                    while (_cursor < Texto.Length &&
                           Rune.DecodeFromUtf16(Texto.AsSpan(_cursor), out letra, out tamanho) == OperationStatus.Done &&
                           ContinuaNome(letra))
                        _cursor += tamanho;

                    var nome = Texto[início.._cursor].Normalize();
                    var palavra = nome switch
                    {
                        "Mimimi" => TipoToken.Mimimi,
                        "Pingado" => TipoToken.Pingado,
                        "Bão" => TipoToken.Bão,
                        "verdadeiro" => TipoToken.Verdadeiro,
                        "falso" => TipoToken.Falso,
                        "sepá" => TipoToken.Sepá,
                        "dalinha" => TipoToken.Dalinha,
                        "enquanto" => TipoToken.Enquanto,
                        "percorre" => TipoToken.Percorre,
                        "pare" => TipoToken.Pare,
                        "função" => TipoToken.Função,
                        "devolve" => TipoToken.Devolve,
                        "caiDentro" => TipoToken.CaiDentro,
                        "deuRuim" => TipoToken.DeuRuim,
                        "celoko" => TipoToken.Celoko,
                        "e" => TipoToken.E,
                        "ou" => TipoToken.Ou,
                        "não" => TipoToken.Não,
                        _ => TipoToken.Nome
                    };
                    Adicionar(palavra, início, nome);
                    continue;
                }

                if (char.IsAsciiDigit(caractere))
                {
                    do
                        _cursor++;
                    while (_cursor < Texto.Length && char.IsAsciiDigit(Texto[_cursor]));
                    Adicionar(TipoToken.Inteiro, início);
                    continue;
                }

                _cursor += válido ? tamanho : 1;
                var seguidoDeIgual = _cursor < Texto.Length && Texto[_cursor] == '=';
                var tipo = (caractere, seguidoDeIgual) switch
                {
                    ('=', true) => TipoToken.IgualIgual,
                    ('!', true) => TipoToken.Diferente,
                    ('<', true) => TipoToken.MenorOuIgual,
                    ('>', true) => TipoToken.MaiorOuIgual,
                    ('=', _) => TipoToken.Igual,
                    ('<', _) => TipoToken.Menor,
                    ('>', _) => TipoToken.Maior,
                    ('+', _) => TipoToken.Mais,
                    ('-', _) => TipoToken.Menos,
                    ('*', _) => TipoToken.Vezes,
                    ('/', _) => TipoToken.Dividido,
                    (';', _) => TipoToken.PontoEVírgula,
                    ('(', _) => TipoToken.AbreParêntese,
                    (')', _) => TipoToken.FechaParêntese,
                    ('{', _) => TipoToken.AbreChave,
                    ('}', _) => TipoToken.FechaChave,
                    (',', _) => TipoToken.Vírgula,
                    _ => (TipoToken?)null
                };
                if (tipo is { } pontuação)
                {
                    if (pontuação is TipoToken.IgualIgual or TipoToken.Diferente or TipoToken.MenorOuIgual or TipoToken.MaiorOuIgual)
                        _cursor++;
                    Adicionar(pontuação, início);
                }
                else
                    _diagnósticos.Add(new("GR001", $"Opa, não conheço esse caractere: ‘{Texto[início.._cursor]}’.",
                        fonte.TrechoEntre(início, _cursor)));
            }

            Adicionar(TipoToken.Fim, _cursor);
            return new(_tokens.AsReadOnly(), _diagnósticos.AsReadOnly());
        }

        private void LerTexto(int início)
        {
            _cursor++;
            while (_cursor < Texto.Length && Texto[_cursor] != '"' && !Fonte.ÉFimDeLinha(Texto[_cursor]))
                _cursor++;
            var valor = Texto[(início + 1).._cursor];
            if (_cursor < Texto.Length && Texto[_cursor] == '"')
                _cursor++;
            else
                _diagnósticos.Add(new("GR002", "Vixe, faltou fechar as aspas desse texto.",
                    fonte.TrechoEntre(início, _cursor)));
            Adicionar(TipoToken.Texto, início, valor);
        }

        private void Adicionar(TipoToken tipo, int início, string? valor = null) =>
            _tokens.Add(new(tipo, Texto[início.._cursor], fonte.TrechoEntre(início, _cursor), valor));

        private static bool ComeçaNome(Rune letra) => letra.Value == '_' || Rune.IsLetter(letra);

        private static bool ContinuaNome(Rune letra) =>
            ComeçaNome(letra) || Rune.IsDigit(letra) || Rune.GetUnicodeCategory(letra) is
                UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark or UnicodeCategory.EnclosingMark;
    }
}
