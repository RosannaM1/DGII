namespace DgiiItbis.Application.DTOs;

public sealed record ContribuyenteDto(
    string rncCedula,
    string nombre,
    string tipo,
    string estatus
);

public sealed record ComprobanteDto(
    string rncCedula,
    string NCF,
    string monto,
    string itbis18
);
