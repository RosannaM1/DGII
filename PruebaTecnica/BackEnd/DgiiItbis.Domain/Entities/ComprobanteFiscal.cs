namespace DgiiItbis.Domain.Entities;

public sealed class ComprobanteFiscal
{
    public string RncCedula { get; init; } = default!;
    public string Ncf { get; init; } = default!;
    public decimal Monto { get; init; }
    public decimal Itbis18 { get; init; }
}
