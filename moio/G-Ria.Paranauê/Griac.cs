using System.Text;
using G_ria.Xodó.Basicão;

namespace G_ria.Paranauê;

public static class Griac
{
    public const ushort Versão = 3;
    private const ushort VersãoSemFunções = 1;
    private const ushort VersãoComFunções = 2;
    public const string Extensão = ".griac";
    private static ReadOnlySpan<byte> Marca => "GRIA"u8;

    private enum Etiqueta : byte { Mimimi = 1, Pingado = 2, Sérião = 3, Trocado = 4 }

    public static void GraveAtomicamente(Bytecode bytecode, string destino, Action<string>? aoFalharLimpeza = null)
    {
        var destinoCompleto = Path.GetFullPath(destino);
        var caminhoTemporário = Path.Combine(Path.GetDirectoryName(destinoCompleto)!, $".griac-{Guid.NewGuid():N}.tmp");
        string? temporário = null;
        try
        {
            using (var saída = new FileStream(caminhoTemporário, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                temporário = caminhoTemporário;
                Grave(bytecode, saída);
            }
            File.Move(temporário, destinoCompleto, overwrite: true);
            temporário = null;
        }
        finally
        {
            if (temporário is not null)
            {
                try
                {
                    File.Delete(temporário);
                }
                catch (Exception erro) when (erro is IOException or UnauthorizedAccessException)
                {
                    aoFalharLimpeza?.Invoke(temporário);
                }
            }
        }
    }

    public static void Grave(Bytecode bytecode, Stream destino)
    {
        ArgumentNullException.ThrowIfNull(bytecode);
        using var saída = new BinaryWriter(destino, Encoding.UTF8, leaveOpen: true);
        saída.Write(Marca);
        var comOrigens = bytecode.Origens.Count != 0;
        saída.Write(comOrigens ? Versão : VersãoSemFunções);
        saída.Write(bytecode.QuantidadeDeCompartimentos);
        saída.Write(bytecode.Constantes.Count);
        foreach (var constante in bytecode.Constantes)
        {
            switch (constante)
            {
                case string texto:
                    saída.Write((byte)Etiqueta.Mimimi);
                    GraveTexto(saída, texto);
                    break;
                case long inteiro:
                    saída.Write((byte)Etiqueta.Pingado);
                    saída.Write(inteiro);
                    break;
                case bool booleano:
                    saída.Write((byte)Etiqueta.Sérião);
                    saída.Write(booleano);
                    break;
                case decimal trocado:
                    saída.Write((byte)Etiqueta.Trocado);
                    saída.Write(trocado);
                    break;
                default:
                    throw new InvalidOperationException("Uai, esse tipo não cabe num .griac.");
            }
        }

        if (comOrigens)
        {
            saída.Write(bytecode.Início);
            saída.Write(bytecode.Funções.Count);
            foreach (var função in bytecode.Funções)
            {
                saída.Write(função.Início);
                saída.Write(função.Aridade);
                saída.Write(função.QuantidadeDeLocais);
            }

            saída.Write(bytecode.Nomes.Count);
            foreach (var nome in bytecode.Nomes)
                GraveTexto(saída, nome);
        }

        saída.Write(bytecode.Código.Count);
        foreach (var ordem in bytecode.Código)
        {
            saída.Write((byte)ordem.Código);
            saída.Write(ordem.Operando);
        }
        foreach (var origem in bytecode.Origens)
        {
            GravePosição(saída, origem.Trecho.Início);
            GravePosição(saída, origem.Trecho.Fim);
            saída.Write(origem.Nome);
        }
    }

    public static Bytecode Leia(Stream origem)
    {
        using var entrada = new BinaryReader(origem, Encoding.UTF8, leaveOpen: true);
        try
        {
            if (!entrada.ReadBytes(Marca.Length).AsSpan().SequenceEqual(Marca))
                throw new InvalidDataException("Uai, faltou a marca GRIA do artefato.");
            var versão = entrada.ReadUInt16();
            if (versão is not (VersãoSemFunções or VersãoComFunções or Versão))
                throw new InvalidDataException($"Eita, não conheço a versão {versão} do .griac.");

            var compartimentos = LeiaContagem(entrada);
            var quantidadeDeConstantes = LeiaContagem(entrada);
            var constantes = new List<object>();
            for (var i = 0; i < quantidadeDeConstantes; i++)
            {
                constantes.Add((Etiqueta)entrada.ReadByte() switch
                {
                    Etiqueta.Mimimi => LeiaTexto(entrada),
                    Etiqueta.Pingado => entrada.ReadInt64(),
                    Etiqueta.Trocado when versão == Versão => LeiaTrocado(entrada),
                    Etiqueta.Sérião => entrada.ReadByte() switch
                    {
                        0 => false,
                        1 => true,
                        _ => throw new InvalidDataException("Uai, esse Sérião do .griac não é 0 nem 1.")
                    },
                    _ => throw new InvalidDataException("Uai, não conheço esse tipo de constante do .griac.")
                });
            }

            var início = 0;
            var funções = new List<EntradaDeFunção>();
            var nomes = new List<string>();
            if (versão >= VersãoComFunções)
            {
                início = LeiaContagem(entrada);
                var quantidadeDeFunções = LeiaContagem(entrada);
                for (var i = 0; i < quantidadeDeFunções; i++)
                {
                    var função = new EntradaDeFunção(LeiaContagem(entrada), LeiaContagem(entrada), LeiaContagem(entrada));
                    if (função.Início >= início || (i == 0 ? função.Início != 0 : função.Início <= funções[^1].Início)
                        || função.Aridade > função.QuantidadeDeLocais)
                        throw new InvalidDataException("Opa, entrada de função fora de rumo no .griac.");
                    funções.Add(função);
                }
                if (funções.Count == 0 && início != 0)
                    throw new InvalidDataException("Opa, entrada do programa fora de rumo no .griac.");

                var quantidadeDeNomes = LeiaContagem(entrada);
                for (var i = 0; i < quantidadeDeNomes; i++)
                    nomes.Add(LeiaTexto(entrada));
            }

            var quantidadeDeOrdens = LeiaContagem(entrada);
            if (início >= quantidadeDeOrdens)
                throw new InvalidDataException("Opa, entrada do programa fora de rumo no .griac.");
            var código = new List<Ordem>();
            var índiceDaFunção = 0;
            var inícioDoTrecho = 0;
            for (var i = 0; i < quantidadeDeOrdens; i++)
            {
                var op = (OpCódigo)entrada.ReadByte();
                var operando = entrada.ReadInt32();
                if (!Enum.IsDefined(op) || (versão == VersãoSemFunções && op > OpCódigo.ConfiraSérião)
                    || (versão == VersãoComFunções && op > OpCódigo.ViraPingado))
                    throw new InvalidDataException($"Uai, não conheço a ordem {(byte)op} do .griac.");
                var emFunção = i < início;
                var fimDoTrecho = emFunção
                    ? índiceDaFunção + 1 < funções.Count ? funções[índiceDaFunção + 1].Início : início
                    : quantidadeDeOrdens;
                var válido = op switch
                {
                    OpCódigo.Empilhe => operando >= 0 && operando < quantidadeDeConstantes,
                    OpCódigo.Carregue or OpCódigo.Guarde or OpCódigo.GuardeMimimi or OpCódigo.GuardePingado
                        or OpCódigo.GuardeSérião or OpCódigo.GuardePenca or OpCódigo.GuardeTrocado
                        => operando >= 0 && operando < compartimentos,
                    OpCódigo.CarregueLocal or OpCódigo.GuardeLocal or OpCódigo.GuardeMimimiLocal
                        or OpCódigo.GuardePingadoLocal or OpCódigo.GuardeSériãoLocal or OpCódigo.GuardePencaLocal
                        or OpCódigo.GuardeTrocadoLocal
                        => emFunção && operando >= 0 && operando < funções[índiceDaFunção].QuantidadeDeLocais,
                    OpCódigo.Chame or OpCódigo.ChameEDescarte => operando >= 0 && operando < funções.Count,
                    OpCódigo.MontePenca => operando >= 0 && operando < quantidadeDeOrdens,
                    OpCódigo.Tentos or OpCódigo.Desembucha or OpCódigo.ViraPingado => operando is 0 or 1,
                    OpCódigo.Vaza or OpCódigo.VazaSemValor => emFunção && operando == 0,
                    OpCódigo.Pule or OpCódigo.PuleSeFalso or OpCódigo.Grudado or OpCódigo.TantoFaz
                        or OpCódigo.ArmeTratador or OpCódigo.ArmeTratadorBuracoNegro
                        => operando >= inícioDoTrecho && operando < fimDoTrecho,
                    _ => operando == 0
                };
                if (!válido)
                    throw new InvalidDataException($"Opa, operando fora de rumo na ordem {i} do .griac.");
                if ((op == OpCódigo.Fim) != (i == quantidadeDeOrdens - 1))
                    throw new InvalidDataException("Opa, só a última ordem do .griac pode ser Fim.");
                if (emFunção && i + 1 == fimDoTrecho)
                {
                    if (op != OpCódigo.VazaSemValor)
                        throw new InvalidDataException("Opa, função do .griac sem VazaSemValor no fim.");
                    índiceDaFunção++;
                    inícioDoTrecho = i + 1;
                }
                código.Add(new(op, operando));
            }

            var origens = new List<OrigemDaOrdem>();
            if (versão >= VersãoComFunções)
            {
                foreach (var ordem in código)
                {
                    var trecho = new Trecho(LeiaPosição(entrada), LeiaPosição(entrada));
                    var nome = entrada.ReadInt32();
                    var exigeNome = ordem.Código is OpCódigo.Carregue or OpCódigo.CarregueLocal
                        or OpCódigo.Chame or OpCódigo.ChameEDescarte;
                    if (exigeNome ? nome < 0 || nome >= nomes.Count : nome != -1)
                        throw new InvalidDataException("Opa, índice de nome fora de rumo no .griac.");
                    origens.Add(new(trecho, nome));
                }
            }

            if (origem.ReadByte() != -1)
                throw new InvalidDataException("Opa, o código do .griac veio vazio ou com sobra.");
            return new(compartimentos, constantes.AsReadOnly(), código.AsReadOnly(), início,
                funções.AsReadOnly(), nomes.AsReadOnly(), origens.AsReadOnly());
        }
        catch (EndOfStreamException erro)
        {
            throw new InvalidDataException("Vixe, o .griac acabou antes da hora.", erro);
        }
    }

    private static void GravePosição(BinaryWriter saída, Posição posição)
    {
        saída.Write(posição.Deslocamento);
        saída.Write(posição.Linha);
        saída.Write(posição.Coluna);
    }

    private static Posição LeiaPosição(BinaryReader entrada) =>
        new(LeiaContagem(entrada), LeiaContagem(entrada), LeiaContagem(entrada));

    private static void GraveTexto(BinaryWriter saída, string texto)
    {
        saída.Write(texto.Length);
        foreach (var unidade in texto)
            saída.Write((ushort)unidade);
    }

    private static decimal LeiaTrocado(BinaryReader entrada)
    {
        Span<int> partes = [entrada.ReadInt32(), entrada.ReadInt32(), entrada.ReadInt32(), entrada.ReadInt32()];
        try
        {
            return new decimal(partes);
        }
        catch (ArgumentException erro)
        {
            throw new InvalidDataException("Uai, esse Trocado do .griac veio fora de rumo.", erro);
        }
    }

    private static int LeiaContagem(BinaryReader entrada)
    {
        var quantidade = entrada.ReadInt32();
        return quantidade >= 0 ? quantidade : throw new InvalidDataException("Uai, contagem negativa no .griac.");
    }

    private static string LeiaTexto(BinaryReader entrada)
    {
        var tamanho = LeiaContagem(entrada);
        var texto = new StringBuilder();
        for (var i = 0; i < tamanho; i++)
            texto.Append((char)entrada.ReadUInt16());
        return texto.ToString();
    }
}
