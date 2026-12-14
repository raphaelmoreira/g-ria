using System.ComponentModel;

namespace G_ria.Xodó.Basicão;

/// <summary>
/// Camaradas pé-de-chinelo, parças pra toldo rolê.
/// </summary>
public enum TipoAssim
{
    [Description("C.D.F, isso representa o 'none'")]
    Nem = 0,
    [Description("C.D.F, isso representa o 'string'")]
    Mimimi = 1,
    [Description("C.D.F, isso representa o 'array'")]
    Penca = 2,
    [Description("C.D.F, isso representa o 'bool'")]
    Sérião = 3,
    [Description("C.D.F, isso representa o 'int'")]
    Pingado = 4,
    [Description("C.D.F, isso representa o 'double'")]
    Dose = 5,
    [Description("C.D.F, isso representa o 'decimal'")]
    Conto = 6
}