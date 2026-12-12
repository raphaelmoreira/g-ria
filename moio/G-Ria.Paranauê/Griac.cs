using System.Text;

namespace G_ria.Paranauê;

public static class Griac
{
    public const ushort Versão = 1;
    public const string Extensão = ".griac";
    private static ReadOnlySpan<byte> Marca => "GRIA"u8;

    private enum Etiqueta : byte { Mimimi = 1, Pingado = 2, Bão = 3 }

    public static void Grave(Bytecode bytecode, Stream destino)
    {
        ArgumentNullException.ThrowIfNull(bytecode);
        using var saída = new BinaryWriter(destino, Encoding.UTF8, leaveOpen: true);
        saída.Write(Marca);
        saída.Write(Versão);
        saída.Write(bytecode.QuantidadeDeCompartimentos);
        saída.Write(bytecode.Constantes.Count);
        foreach (var constante in bytecode.Constantes)
        {
            switch (constante)
            {
                case string texto:
                    saída.Write((byte)Etiqueta.Mimimi);
                    saída.Write(texto.Length);
                    foreach (var unidade in texto)
                        saída.Write((ushort)unidade);
                    break;
                case long inteiro:
                    saída.Write((byte)Etiqueta.Pingado);
                    saída.Write(inteiro);
                    break;
                case bool booleano:
                    saída.Write((byte)Etiqueta.Bão);
                    saída.Write(booleano);
                    break;
                default:
                    throw new InvalidOperationException("Uai, esse tipo não cabe num .griac.");
            }
        }

        saída.Write(bytecode.Código.Count);
        foreach (var ordem in bytecode.Código)
        {
            saída.Write((byte)ordem.Código);
            saída.Write(ordem.Operando);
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
            if (versão != Versão)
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
                    Etiqueta.Bão => entrada.ReadByte() switch
                    {
                        0 => false,
                        1 => true,
                        _ => throw new InvalidDataException("Uai, esse Bão do .griac não é 0 nem 1.")
                    },
                    _ => throw new InvalidDataException("Uai, não conheço esse tipo de constante do .griac.")
                });
            }

            var quantidadeDeOrdens = LeiaContagem(entrada);
            var código = new List<Ordem>();
            for (var i = 0; i < quantidadeDeOrdens; i++)
            {
                var op = (OpCódigo)entrada.ReadByte();
                var operando = entrada.ReadInt32();
                if (!Enum.IsDefined(op))
                    throw new InvalidDataException($"Uai, não conheço a ordem {(byte)op} do .griac.");
                var válido = op switch
                {
                    OpCódigo.Empilhe => operando >= 0 && operando < quantidadeDeConstantes,
                    OpCódigo.Carregue or OpCódigo.Guarde or OpCódigo.GuardeMimimi or OpCódigo.GuardePingado
                        or OpCódigo.GuardeBão => operando >= 0 && operando < compartimentos,
                    OpCódigo.Pule or OpCódigo.PuleSeFalso or OpCódigo.CurtoSeFalso or OpCódigo.CurtoSeVerdadeiro
                        => operando >= 0 && operando < quantidadeDeOrdens,
                    _ => operando == 0
                };
                if (!válido)
                    throw new InvalidDataException($"Opa, operando fora de rumo na ordem {i} do .griac.");
                if ((op == OpCódigo.Fim) != (i == quantidadeDeOrdens - 1))
                    throw new InvalidDataException("Opa, só a última ordem do .griac pode ser Fim.");
                código.Add(new(op, operando));
            }

            if (código.Count == 0 || origem.ReadByte() != -1)
                throw new InvalidDataException("Opa, o código do .griac veio vazio ou com sobra.");
            return new(compartimentos, constantes.AsReadOnly(), código.AsReadOnly());
        }
        catch (EndOfStreamException erro)
        {
            throw new InvalidDataException("Vixe, o .griac acabou antes da hora.", erro);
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
