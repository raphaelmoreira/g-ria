using System.Collections;

namespace G_ria.Xodó.Basicão;

internal sealed class Penca(IEnumerable<object> itens) : IReadOnlyList<object>
{
    private readonly List<object> _itens = new(itens);

    public int Count => _itens.Count;
    public object this[int índice] => _itens[índice];
    public IEnumerator<object> GetEnumerator() => _itens.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public bool TemÍndice(long índice) => índice >= 0 && índice < Count;

    public void Trocar(int índice, object valor) => _itens[índice] = valor;
    public void Adicionar(object valor) => _itens.Add(valor);

    public static string RecadoDeÍndice(long índice) => $"Uai, o índice {índice} tá fora da Penca.";

    public static void CopiarMemória(object?[] origem, object?[] destino)
    {
        var cópias = new Dictionary<Penca, Penca>();
        var pendentes = new Queue<Penca>();
        for (var i = 0; i < origem.Length; i++)
            destino[i] = origem[i] is { } valor ? Copiar(valor) : null;

        while (pendentes.TryDequeue(out var lista))
            foreach (var item in lista)
                cópias[lista].Adicionar(Copiar(item));

        object Copiar(object valor)
        {
            if (valor is not Penca lista)
                return valor;
            if (!cópias.TryGetValue(lista, out var cópia))
            {
                cópia = new Penca([]);
                cópias.Add(lista, cópia);
                pendentes.Enqueue(lista);
            }
            return cópia;
        }
    }
}

internal sealed class OrçamentoDePencas(int limite)
{
    private const int CustoDaLista = 64;
    private const int CustoDoItem = 16;
    private int _restante = limite;

    public bool ReserveLista(int itens) => Reserve(CustoDaLista + (long)itens * CustoDoItem);
    public bool ReserveItem() => Reserve(CustoDoItem);
    public bool ReserveTexto(int caracteres) => Reserve((long)caracteres * sizeof(char));

    public static Diagnóstico Estouro(Trecho trecho) =>
        new("GR311", "Vixe, as Pencas passaram do limite de memória.", trecho);

    private bool Reserve(long custo)
    {
        if (custo > _restante)
            return false;
        _restante -= (int)custo;
        return true;
    }
}
