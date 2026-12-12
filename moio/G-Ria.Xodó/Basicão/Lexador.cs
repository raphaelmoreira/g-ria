using System.Buffers;
using System.Globalization;
using System.Text;

namespace G_ria.Xodó.Basicão;

public enum TipoToken
{
    Fim,
    Nome,
    Mimimi,
    Texto,
    Igual,
    Mais,
    PontoEVírgula,
    AbreParêntese,
    FechaParêntese,
    Vírgula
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
                    Adicionar(nome == "Mimimi" ? TipoToken.Mimimi : TipoToken.Nome, início, nome);
                    continue;
                }

                _cursor += válido ? tamanho : 1;
                var tipo = caractere switch
                {
                    '=' => TipoToken.Igual,
                    '+' => TipoToken.Mais,
                    ';' => TipoToken.PontoEVírgula,
                    '(' => TipoToken.AbreParêntese,
                    ')' => TipoToken.FechaParêntese,
                    ',' => TipoToken.Vírgula,
                    _ => (TipoToken?)null
                };
                if (tipo is { } pontuação)
                    Adicionar(pontuação, início);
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
