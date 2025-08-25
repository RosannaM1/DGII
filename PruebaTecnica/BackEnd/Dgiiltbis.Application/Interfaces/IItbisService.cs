using System.Threading;
using System.Threading.Tasks;

namespace DgiiItbis.Application.Interfaces;

public interface IItbisService
{
    Task<decimal> CalcularTotalItbisAsync(string rncCedula, CancellationToken ct);
}
