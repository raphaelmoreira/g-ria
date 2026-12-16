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
    /// <summary><b>Sérião</b> é o tipo do «vai ou racha»: ou dá <b>éVera</b> ou dá <b>migué</b>. «Sim, mas veja bem» é lero-lero, não é um terceiro valor.</summary>
    /// <completion nome="Sérião" categoria="Tipo" ordem="3">
    /// <assinatura>Sérião nome = condição;</assinatura><insercao>Sérião |</insercao>
    /// </completion>
    /// <example><code>Sérião temCafé = éVera;</code></example>
    Sérião,
    Inteiro,
    /// <summary><b>éVera</b> é o «sim, rapá, é isso mermo» do tipo <b>Sérião</b>. Se o teste do <b>sepá</b> der <b>éVera</b>, o bloco roda, zoião estalado e tudo. Não confunda com <b>migué</b>, que é caô.</summary>
    /// <completion nome="éVera" categoria="Valor" ordem="15">
    /// <assinatura>éVera</assinatura><insercao>éVera|</insercao>
    /// </completion>
    /// <example><code>Sérião pronto = éVera;</code></example>
    ÉVera,
    /// <summary><b>migué</b> é o valor falso do tipo <b>Sérião</b>, o avesso de <b>éVera</b>. Se o teste do <b>sepá</b> vier com esse caô, o bloco nem sai do caixote. Quem roda é o <b>dalinha</b>, se houver.</summary>
    /// <completion nome="migué" categoria="Valor" ordem="16">
    /// <assinatura>migué</assinatura><insercao>migué|</insercao>
    /// </completion>
    /// <example><code>Sérião pronto = migué;</code></example>
    Migué,
    /// <summary>O «vai» do «vai ou racha»: só roda o bloco se a condição der <b>éVera</b>. Deu <b>migué</b>? Pff, até parece. O <b>dalinha</b> assume, se tiver um.</summary>
    /// <completion nome="sepá" categoria="Decisão" ordem="4">
    /// <assinatura>sepá (condição) { ... }</assinatura><insercao>sepá (|) {&#10;    &#10;}</insercao>
    /// </completion>
    /// <example><code>sepá (idade &gt;= 18) { Blá("Pode entrar!"); }</code></example>
    Sepá,
    /// <summary>O «racha» do «vai ou racha»: vem logo depois do bloco do <b>sepá</b> e só roda se a condição dele der <b>migué</b>. É o caminho das predas quando o asfalto acaba.</summary>
    /// <completion nome="dalinha" categoria="Decisão" ordem="5">
    /// <assinatura>dalinha { ... }</assinatura><insercao>dalinha {&#10;    |&#10;}</insercao>
    /// </completion>
    /// <example><code>sepá (temCafé) { Blá("Bora!"); } dalinha { Blá("Espera..."); }</code></example>
    Dalinha,
    /// <summary>Com <b>tocaOBarco</b>, quem manda na remada é a condição: testa antes de cada volta e só roda o bloco se der <b>éVera</b>. Deu <b>migué</b> logo de cara? O barco nem desamarra, chapa.</summary>
    /// <completion nome="tocaOBarco" categoria="Laço" ordem="6">
    /// <assinatura>tocaOBarco (condição) { ... }</assinatura><insercao>tocaOBarco (|) {&#10;    &#10;}</insercao>
    /// </completion>
    /// <example><code>tocaOBarco (n &lt; 5) { n = n + 1; }</code></example>
    TocaOBarco,
    /// <summary>Com <b>contaNoDedo</b>, dá pra contar as voltas sem perder a conta, sô: faz a atribuição inicial uma vez, testa a condição antes de cada volta e só dá o passo depois do bloco.</summary>
    /// <remarks>Deu <b>migué</b> no teste? Acabou o rodopio. Nome novo no cabeçalho fica no laço, que o escopo num é a casa da mãe Joana.</remarks>
    /// <completion nome="contaNoDedo" categoria="Laço" ordem="7">
    /// <assinatura>contaNoDedo (início; condição; passo) { ... }</assinatura><insercao>contaNoDedo (i = 0; i &lt; |; i = i + 1) {&#10;    &#10;}</insercao>
    /// </completion>
    /// <example><code>contaNoDedo (i = 0; i &lt; 5; i = i + 1) { Blá("Oi!"); }</code></example>
    ContaNoDedo,
    /// <summary>Com <b>bréca</b>, puxa o freio de mão do laço mais de dentro: sai dele na hora. Num <b>contaNoDedo</b>, nem executa o passo dessa volta. É de dar tranco no espírito.</summary>
    /// <completion nome="bréca" categoria="Controle" ordem="8">
    /// <assinatura>bréca;</assinatura><insercao>bréca;|</insercao>
    /// </completion>
    /// <example><code>tocaOBarco (éVera) { bréca; }</code></example>
    Bréca,
    /// <summary>Com <b>pulaEssa</b>, deixa o resto desta volta pra lá e vai pra próxima do laço mais de dentro. Num <b>contaNoDedo</b>, o passo roda antes do teste; no <b>tocaOBarco</b>, vai direto pro teste. Essa num conta, sô.</summary>
    /// <completion nome="pulaEssa" categoria="Controle" ordem="9">
    /// <assinatura>pulaEssa;</assinatura><insercao>pulaEssa;|</insercao>
    /// </completion>
    /// <example><code>contaNoDedo (i = 0; i &lt; 5; i = i + 1) { sepá (i == 2) { pulaEssa; } Blá("Oi!"); }</code></example>
    PulaEssa,
    /// <summary>O <b>grudado</b> é arroz grudado no fejãozin: só dá <b>éVera</b> se os dois lados derem <b>éVera</b>. Deu <b>migué</b> à esquerda? A G-RIA nem avalia o lado direito. Tá sentindo a sinergia, véi?</summary>
    /// <completion nome="grudado" categoria="Operador" ordem="17">
    /// <assinatura>condição grudado condição</assinatura><insercao>grudado |</insercao>
    /// </completion>
    /// <example><code>temCafé grudado temBolo</code></example>
    Grudado,
    /// <summary>Com <b>tantoFaz</b>, serve pão de queijo, serve proteína de soja, servem os dois: um lado <b>éVera</b> já resolve. Deu <b>éVera</b> à esquerda? Nem avalia o que sobrou na marmita, ali do lado direito.</summary>
    /// <completion nome="tantoFaz" categoria="Operador" ordem="18">
    /// <assinatura>condição tantoFaz condição</assinatura><insercao>tantoFaz |</insercao>
    /// </completion>
    /// <example><code>temCafé tantoFaz temChá</code></example>
    TantoFaz,
    /// <summary>O <b>nem</b> é a botinada lógica da G-RIA: pega um <b>Sérião</b> e troca <b>éVera</b> por <b>migué</b>, ou <b>migué</b> por <b>éVera</b>. Tudo pelo avesso, pra manter a sanidade suave na nave.</summary>
    /// <completion nome="nem" categoria="Operador" ordem="19">
    /// <assinatura>nem condição</assinatura><insercao>nem |</insercao>
    /// </completion>
    /// <example><code>nem temCafé</code></example>
    Nem,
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
    /// <summary>Com <b>puxadinho</b>, cê dá um cantinho pra uma função: bota nome, parâmetros e corpo, fora de qualquer bloco. Pode chamar antes de declarar, que nessa fita até o protocolo é relapso.</summary>
    /// <completion nome="puxadinho" categoria="Declaração" ordem="10">
    /// <assinatura>puxadinho nome(parâmetros) { ... }</assinatura><insercao>puxadinho |() {&#10;    &#10;}</insercao>
    /// <descricaoChamada>Essa joça foi declarada neste rabisco com <b>puxadinho</b>. Passe um argumento por parâmetro, na ordem: o sábio do platô que me desculpe, mas aqui a ordem dos fatores muda o rolê.</descricaoChamada>
    /// </completion>
    /// <example><code>puxadinho dobro(n) { vaza n * 2; }</code></example>
    Puxadinho,
    /// <summary>Com <b>vaza</b>, cê puxa o carro da função declarada com <b>puxadinho</b>, mesmo de dentro de um laço. Se tiver valor, manda o dito-cujo pra quem chamou. Com <c><b>vaza</b>;</c>, sai de mão abanando.</summary>
    /// <completion nome="vaza" categoria="Controle" ordem="11">
    /// <assinatura>vaza valor;</assinatura><insercao>vaza |;</insercao>
    /// </completion>
    /// <example><code>vaza n * 2;</code></example>
    Vaza,
    /// <summary>Tenta rodar o bloco, igual quem desce o barranco de Caranga em dia de chuva. Se pintar um <b>celoko</b> ou erro de execução capturável, o <b>deuRuim</b> assume o volante.</summary>
    /// <remarks>Cancelamento e limite de proteção param a execução sem passar pelo <b>deuRuim</b>. Nem o motor V8 faz milagre, manolo.</remarks>
    /// <completion nome="caiDentro" categoria="Exceção" ordem="12">
    /// <assinatura>caiDentro { ... } deuRuim (erro) { ... }</assinatura><insercao>caiDentro {&#10;    |&#10;} deuRuim (erro) {&#10;    &#10;}</insercao>
    /// </completion>
    /// <example><code>caiDentro { celoko "Faltou café!"; } deuRuim (erro) { Blá(erro); }</code></example>
    CaiDentro,
    /// <summary>O martelinho de ouro do <b>caiDentro</b>: pega <b>celoko</b> e erro de execução capturável. Pra pegar só divisão por zero, use <b>deuRuim</b> (<b>BuracoNegro</b> erro). O recado é um <b>Mimimi</b> que só existe nesse bloco.</summary>
    /// <completion nome="deuRuim" categoria="Exceção" ordem="13">
    /// <assinatura>deuRuim (erro) { ... }</assinatura><insercao>deuRuim (erro) {&#10;    |&#10;}</insercao>
    /// </completion>
    /// <example><code>caiDentro { celoko "Acabou o bolo!"; } deuRuim (erro) { Blá(erro); }</code></example>
    DeuRuim,
    /// <summary>Lança uma exceção com um <b>Mimimi</b> de recado. Se nenhum <b>deuRuim</b> catar esse cavaco, a execução para. É o pote da desgraça no final do arco-iro.</summary>
    /// <completion nome="celoko" categoria="Exceção" ordem="14">
    /// <assinatura>celoko mensagem;</assinatura><insercao>celoko "|";</insercao>
    /// </completion>
    /// <example><code>celoko "Faltou café!";</code></example>
    Celoko,
    /// <summary>Uma <b>Penca</b> junta uma porção de valores num lugar só. Bote a turma entre colchetes, separada por vírgulas. O primeiro da fila é o zero, sô!</summary>
    /// <remarks>Leia ou troque um item com <c>lista[índice]</c>. Pra contar a turma, use <b>tentos</b>; pra botar mais um no fim, chame <b>botaMais</b>.</remarks>
    /// <completion nome="Penca" categoria="Tipo" ordem="20">
    /// <assinatura>Penca nome = [valores];</assinatura><insercao>Penca |</insercao>
    /// </completion>
    /// <example><code>Penca feira = ["café", "bolo"];</code></example>
    Penca,
    AbreColchete,
    FechaColchete,
    /// <summary><b>Trocado</b> guarda número com parte fracionária. Bota ponto, igual em 3.5: vírgula separa argumentos, sô!</summary>
    /// <completion nome="Trocado" categoria="Tipo" ordem="25">
    /// <assinatura>Trocado nome = decimal;</assinatura><insercao>Trocado |</insercao>
    /// </completion>
    /// <example><code><b>Trocado</b> preço = 3.5;</code></example>
    Trocado,
    Decimal,
    /// <summary><b>BuracoNegro</b> é a exceção que abre quando alguém divide por zero. Use <b>deuRuim</b> (<b>BuracoNegro</b> erro) pra pegar só esse causo.</summary>
    /// <completion nome="BuracoNegro" categoria="Exceção" ordem="26">
    /// <assinatura>deuRuim (BuracoNegro erro) { ... }</assinatura><insercao>BuracoNegro |</insercao>
    /// </completion>
    /// <example><code><b>caiDentro</b> { <b>Blá</b>(3.5 / 0); } <b>deuRuim</b> (<b>BuracoNegro</b> erro) { <b>Blá</b>(erro); }</code></example>
    BuracoNegro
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
                        "Trocado" => TipoToken.Trocado,
                        "Sérião" => TipoToken.Sérião,
                        "Penca" => TipoToken.Penca,
                        "éVera" => TipoToken.ÉVera,
                        "migué" => TipoToken.Migué,
                        "sepá" => TipoToken.Sepá,
                        "dalinha" => TipoToken.Dalinha,
                        "tocaOBarco" => TipoToken.TocaOBarco,
                        "contaNoDedo" => TipoToken.ContaNoDedo,
                        "bréca" => TipoToken.Bréca,
                        "pulaEssa" => TipoToken.PulaEssa,
                        "puxadinho" => TipoToken.Puxadinho,
                        "vaza" => TipoToken.Vaza,
                        "caiDentro" => TipoToken.CaiDentro,
                        "deuRuim" => TipoToken.DeuRuim,
                        "celoko" => TipoToken.Celoko,
                        "BuracoNegro" => TipoToken.BuracoNegro,
                        "grudado" => TipoToken.Grudado,
                        "tantoFaz" => TipoToken.TantoFaz,
                        "nem" => TipoToken.Nem,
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
                    var número = TipoToken.Inteiro;
                    if (_cursor + 1 < Texto.Length && Texto[_cursor] == '.' && char.IsAsciiDigit(Texto[_cursor + 1]))
                    {
                        número = TipoToken.Decimal;
                        _cursor++;
                        do
                            _cursor++;
                        while (_cursor < Texto.Length && char.IsAsciiDigit(Texto[_cursor]));
                    }
                    Adicionar(número, início);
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
                    ('[', _) => TipoToken.AbreColchete,
                    (']', _) => TipoToken.FechaColchete,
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
