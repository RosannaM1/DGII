namespace DgiiItbis.Domain.Entities;

public sealed class Contribuyente
{
    public string RncCedula { get; init; } = default!;
    public string Nombre { get; init; } = default!;
    public string Tipo { get; init; } = default!;
    public string Estatus { get; init; } = default!;
}
