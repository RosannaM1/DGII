using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DgiiItbis.Application.Interfaces;
using DgiiItbis.Domain.Abstractions;

namespace DgiiItbis.Application.Services;

public sealed class ItbisService : IItbisService
{
    private readonly IComprobanteRepository _repo;

    public ItbisService(IComprobanteRepository repo)
    {
        _repo = repo;
    }

    public async Task<decimal> CalcularTotalItbisAsync(string rncCedula, CancellationToken ct)
    {
        var items = await _repo.GetByRncCedulaAsync(rncCedula, ct);
        return items.Sum(x => x.Itbis18);
    }
}
