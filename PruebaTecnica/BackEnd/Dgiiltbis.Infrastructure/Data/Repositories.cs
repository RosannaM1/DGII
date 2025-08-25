using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DgiiItbis.Domain.Abstractions;
using DgiiItbis.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DgiiItbis.Infrastructure.Data
{
    public sealed class EfContribuyenteRepository(AppDbContext db) : IContribuyenteRepository
    {
        public async Task<IReadOnlyList<Contribuyente>> GetAllAsync(CancellationToken ct) =>
            await db.Contribuyentes
                    .AsNoTracking()
                    .OrderBy(x => x.Nombre)
                    .ToListAsync(ct);
    }

    public sealed class EfComprobanteRepository(AppDbContext db) : IComprobanteRepository
    {
        public async Task<IReadOnlyList<ComprobanteFiscal>> GetAllAsync(CancellationToken ct) =>
            await db.Comprobantes
                    .AsNoTracking()
                    .ToListAsync(ct);

        public async Task<IReadOnlyList<ComprobanteFiscal>> GetByRncCedulaAsync(string rncCedula, CancellationToken ct) =>
            await db.Comprobantes
                    .AsNoTracking()
                    .Where(x => x.RncCedula == rncCedula)
                    .ToListAsync(ct);
    }
}
