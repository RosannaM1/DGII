using DgiiItbis.Application.DTOs;
using DgiiItbis.Application.Interfaces;
using DgiiItbis.Application.Services;
using DgiiItbis.Domain.Abstractions;
using DgiiItbis.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(opt =>
{
    opt.ListenAnyIP(5000);
    opt.ListenAnyIP(7159, listen => listen.UseHttps());
});

builder.Services.AddCors(o => o.AddPolicy("AllowWebDev",
    p => p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IContribuyenteRepository, EfContribuyenteRepository>();
builder.Services.AddScoped<IComprobanteRepository, EfComprobanteRepository>();

builder.Services.AddScoped<IItbisService, ItbisService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowWebDev");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.MapGet("/", () => Results.Redirect("/swagger"));

app.MapGet("/api/contribuyentes",
    async (IContribuyenteRepository repo, CancellationToken ct) =>
    {
        var list = await repo.GetAllAsync(ct);
        var dto = list.Select(x => new ContribuyenteDto(x.RncCedula, x.Nombre, x.Tipo, x.Estatus));
        return Results.Ok(dto);
    });

app.MapGet("/api/comprobantes",
    async (IComprobanteRepository repo, CancellationToken ct) =>
    {
        var list = await repo.GetAllAsync(ct);
        var dto = list.Select(x => new ComprobanteDto(x.RncCedula, x.Ncf, x.Monto.ToString("0.00"), x.Itbis18.ToString("0.00")));
        return Results.Ok(dto);
    });

app.MapGet("/api/contribuyentes/{rncCedula}/itbis-total",
    async (string rncCedula, IItbisService svc, CancellationToken ct) =>
    {
        var total = await svc.CalcularTotalItbisAsync(rncCedula, ct);
        return Results.Ok(new { rncCedula, itbisTotal = total.ToString("0.00") });
    });

app.Run();
