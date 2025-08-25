using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DgiiItbis.Domain.Entities;

namespace DgiiItbis.Domain.Abstractions;

public interface IContribuyenteRepository
{
    Task<IReadOnlyList<Contribuyente>> GetAllAsync(CancellationToken ct);
}

public interface IComprobanteRepository
{
    Task<IReadOnlyList<ComprobanteFiscal>> GetAllAsync(CancellationToken ct);
    Task<IReadOnlyList<ComprobanteFiscal>> GetByRncCedulaAsync(string rncCedula, CancellationToken ct);
}
