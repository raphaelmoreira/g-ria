using System.Buffers;
using System.Globalization;
using System.Text;

namespace G_ria.Xodó.Basicão;

public enum TipoToken
{
    Fim,
    Nome,
    /// <inheritdoc cref="Vareiável.Mimimi" />
    /// <remarks>Declara texto. Junte dois textos com +. É a famigerada concatenação: faca na mantêga, né não? Se for texto literal, bota entre aspas duplas, numa linha só. O resto da tagarelice fica pra próxima edição.</remarks>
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
    /// <summary>O malabarista numérico da G-RIA: guarda inteiro de 64 bits com sinal. Saldo negativo pode, chapa; fração não cabe nem dobrada.</summary>
    /// <completion nome="Pingado" categoria="Tipo" ordem="2">
    /// <assinatura>Pingado nome = inteiro;</assinatura><insercao>Pingado |</insercao>
    /// </completion>
    /// <example><code>Pingado visitas = 5;</code></example>
    Pingado,
    /// <summary>O tipo do «vai ou racha»: declara um valor que só pode ser <b>verdadeiro</b> ou <b>falso</b>. «Sim, mas veja bem» é lero-lero, não é um terceiro valor.</summary>
    /// <completion nome="Bão" categoria="Tipo" ordem="3">
    /// <assinatura>Bão nome = condição;</assinatura><insercao>Bão |</insercao>
    /// </completion>
    /// <example><code>Bão temCafé = verdadeiro;</code></example>
    Bão,
    Inteiro,
    /// <summary>«Sim, rapá, é isso mermo»: é o valor afirmativo do tipo <b>Bão</b>. Se for ele o resultado da condição do <b>sepá</b>, o bloco roda, zoião estalado e tudo.</summary>
    /// <completion nome="verdadeiro" categoria="Valor" ordem="14">
    /// <assinatura>verdadeiro</assinatura><insercao>verdadeiro|</insercao>
    /// </completion>
    /// <example><code>Bão pronto = verdadeiro;</code></example>
    Verdadeiro,
    /// <summary>O valor negativo do tipo <b>Bão</b>. Se a condição do <b>sepá</b> der <b>falso</b>, aquele bloco não roda. Serve de quê, maluco? Quem roda é o <b>dalinha</b>, se houver.</summary>
    /// <completion nome="falso" categoria="Valor" ordem="15">
    /// <assinatura>falso</assinatura><insercao>falso|</insercao>
    /// </completion>
    /// <example><code>Bão pronto = falso;</code></example>
    Falso,
    /// <summary>O «vai» do «vai ou racha»: só roda o bloco se a condição der <b>verdadeiro</b>. Deu <b>falso</b>? Pff, até parece. O <b>dalinha</b> assume, se tiver um.</summary>
    /// <completion nome="sepá" categoria="Decisão" ordem="4">
    /// <assinatura>sepá (condição) { ... }</assinatura><insercao>sepá (|) {&#10;    &#10;}</insercao>
    /// </completion>
    /// <example><code>sepá (idade &gt;= 18) { Blá("Pode entrar!"); }</code></example>
    Sepá,
    /// <summary>O «racha» do «vai ou racha»: vem logo depois do bloco do <b>sepá</b> e só roda se a condição dele der <b>falso</b>. É o caminho das predas quando o asfalto acaba.</summary>
    /// <completion nome="dalinha" categoria="Decisão" ordem="5">
    /// <assinatura>dalinha { ... }</assinatura><insercao>dalinha {&#10;    |&#10;}</insercao>
    /// </completion>
    /// <example><code>sepá (temCafé) { Blá("Bora!"); } dalinha { Blá("Espera..."); }</code></example>
    Dalinha,
    /// <summary>Com <b>tocaOBarco</b>, quem manda na remada é a condição: testa antes de cada volta e só roda o bloco se der <b>verdadeiro</b>. Deu <b>falso</b> logo de cara? O barco nem desamarra, chapa.</summary>
    /// <completion nome="tocaOBarco" categoria="Laço" ordem="6">
    /// <assinatura>tocaOBarco (condição) { ... }</assinatura><insercao>tocaOBarco (|) {&#10;    &#10;}</insercao>
    /// </completion>
    /// <example><code>tocaOBarco (n &lt; 5) { n = n + 1; }</code></example>
    TocaOBarco,
    /// <summary>Com <b>contaNoDedo</b>, dá pra contar as voltas sem perder a conta, sô: faz a atribuição inicial uma vez, testa a condição antes de cada volta e só dá o passo depois do bloco.</summary>
    /// <remarks>Deu <b>falso</b> no teste? Acabou o rodopio. Nome novo no cabeçalho fica no laço, que o escopo num é a casa da mãe Joana.</remarks>
    /// <completion nome="contaNoDedo" categoria="Laço" ordem="7">
    /// <assinatura>contaNoDedo (início; condição; passo) { ... }</assinatura><insercao>contaNoDedo (i = 0; i &lt; |; i = i + 1) {&#10;    &#10;}</insercao>
    /// </completion>
    /// <example><code>contaNoDedo (i = 0; i &lt; 5; i = i + 1) { Blá("Oi!"); }</code></example>
    ContaNoDedo,
    /// <summary>Com <b>bréca</b>, puxa o freio de mão do laço mais de dentro: sai dele na hora. Num <b>contaNoDedo</b>, nem executa o passo dessa volta. É de dar tranco no espírito.</summary>
    /// <completion nome="bréca" categoria="Controle" ordem="8">
    /// <assinatura>bréca;</assinatura><insercao>bréca;|</insercao>
    /// </completion>
    /// <example><code>tocaOBarco (verdadeiro) { bréca; }</code></example>
    Bréca,
    /// <summary>O <b>e</b> é arroz com fejãozin: só dá <b>verdadeiro</b> se os dois lados derem <b>verdadeiro</b>. Deu <b>falso</b> à esquerda? A G-RIA nem avalia o lado direito. Tá sentindo a sinergia, véi?</summary>
    /// <completion nome="e" categoria="Operador" ordem="16">
    /// <assinatura>condição e condição</assinatura><insercao>e |</insercao>
    /// </completion>
    /// <example><code>temCafé e temBolo</code></example>
    E,
    /// <summary>Com <b>ou</b>, serve pão de queijo, serve proteína de soja, servem os dois: um lado <b>verdadeiro</b> já resolve. Deu <b>verdadeiro</b> à esquerda? Nem avalia o que sobrou na marmita, ali do lado direito.</summary>
    /// <completion nome="ou" categoria="Operador" ordem="17">
    /// <assinatura>condição ou condição</assinatura><insercao>ou |</insercao>
    /// </completion>
    /// <example><code>temCafé ou temChá</code></example>
    Ou,
    /// <summary>O <b>não</b> é a botinada lógica da G-RIA: pega um <b>Bão</b> e troca <b>verdadeiro</b> por <b>falso</b>, ou <b>falso</b> por <b>verdadeiro</b>. Tudo pelo avesso, pra manter a sanidade suave na nave.</summary>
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
    /// <summary>Com <b>puxadino</b>, cê dá um cantinho pra uma função: bota nome, parâmetros e corpo, fora de qualquer bloco. Pode chamar antes de declarar, que nessa fita até o protocolo é relapso.</summary>
    /// <completion nome="puxadino" categoria="Declaração" ordem="9">
    /// <assinatura>puxadino nome(parâmetros) { ... }</assinatura><insercao>puxadino |() {&#10;    &#10;}</insercao>
    /// <descricaoChamada>Essa joça foi declarada neste rabisco com <b>puxadino</b>. Passe um argumento por parâmetro, na ordem: o sábio do platô que me desculpe, mas aqui a ordem dos fatores muda o rolê.</descricaoChamada>
    /// </completion>
    /// <example><code>puxadino dobro(n) { devolve n * 2; }</code></example>
    Puxadino,
    /// <summary>Chega de lero-lero: encerra na hora a função declarada com <b>puxadino</b>. Com valor, manda o dito-cujo de volta pra quem chamou. Com <c><b>devolve</b>;</c>, não manda nadica de nada. É o que cabe no orçamento.</summary>
    /// <completion nome="devolve" categoria="Controle" ordem="10">
    /// <assinatura>devolve valor;</assinatura><insercao>devolve |;</insercao>
    /// </completion>
    /// <example><code>devolve n * 2;</code></example>
    Devolve,
    /// <summary>Tenta rodar o bloco, igual quem desce o barranco de Caranga em dia de chuva. Se pintar um <b>celoko</b> ou erro de execução capturável, o <b>deuRuim</b> assume o volante.</summary>
    /// <remarks>Cancelamento e limite de proteção param a execução sem passar pelo <b>deuRuim</b>. Nem o motor V8 faz milagre, manolo.</remarks>
    /// <completion nome="caiDentro" categoria="Exceção" ordem="11">
    /// <assinatura>caiDentro { ... } deuRuim (erro) { ... }</assinatura><insercao>caiDentro {&#10;    |&#10;} deuRuim (erro) {&#10;    &#10;}</insercao>
    /// </completion>
    /// <example><code>caiDentro { celoko "Faltou café!"; } deuRuim (erro) { Blá(erro); }</code></example>
    CaiDentro,
    /// <summary>O martelinho de ouro do <b>caiDentro</b>: pega <b>celoko</b> e erro de execução capturável. Se quiser o recado, bota um nome entre parênteses: ele recebe a mensagem como <b>Mimimi</b> e só existe nesse bloco.</summary>
    /// <completion nome="deuRuim" categoria="Exceção" ordem="12">
    /// <assinatura>deuRuim (erro) { ... }</assinatura><insercao>deuRuim (erro) {&#10;    |&#10;}</insercao>
    /// </completion>
    /// <example><code>caiDentro { celoko "Acabou o bolo!"; } deuRuim (erro) { Blá(erro); }</code></example>
    DeuRuim,
    /// <summary>Lança uma exceção com um <b>Mimimi</b> de recado. Se nenhum <b>deuRuim</b> catar esse cavaco, a execução para. É o pote da desgraça no final do arco-iro.</summary>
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
                        "tocaOBarco" => TipoToken.TocaOBarco,
                        "contaNoDedo" => TipoToken.ContaNoDedo,
                        "bréca" => TipoToken.Bréca,
                        "puxadino" => TipoToken.Puxadino,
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
