using DgiiItbis.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DgiiItbis.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Contribuyente> Contribuyentes => Set<Contribuyente>();
        public DbSet<ComprobanteFiscal> Comprobantes => Set<ComprobanteFiscal>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Contribuyente>(e =>
            {
                e.HasKey(x => x.RncCedula);
                e.Property(x => x.RncCedula).HasMaxLength(11).IsRequired();
                e.Property(x => x.Nombre).HasMaxLength(120).IsRequired();
                e.Property(x => x.Tipo).HasMaxLength(30).IsRequired();
                e.Property(x => x.Estatus).HasMaxLength(20).IsRequired();

                e.HasData(
                    new Contribuyente { RncCedula = "10123456789", Nombre = "Acme SRL", Tipo = "PERSONA JURIDICA", Estatus = "ACTIVO" },
                    new Contribuyente { RncCedula = "40234567890", Nombre = "Juan Pérez", Tipo = "PERSONA FISICA", Estatus = "ACTIVO" },
                    new Contribuyente { RncCedula = "13141516171", Nombre = "Tecnologías Quisqueya", Tipo = "PERSONA JURIDICA", Estatus = "INACTIVO" },
                    new Contribuyente { RncCedula = "17283940506", Nombre = "Servicios Caribeños", Tipo = "PERSONA JURIDICA", Estatus = "ACTIVO" },
                    new Contribuyente { RncCedula = "22334455667", Nombre = "María Gómez", Tipo = "PERSONA FISICA", Estatus = "INACTIVO" },
                    new Contribuyente { RncCedula = "99887766554", Nombre = "Construcciones Antillas", Tipo = "PERSONA JURIDICA", Estatus = "ACTIVO" },
                    new Contribuyente { RncCedula = "11022033044", Nombre = "Panadería Doña Ana", Tipo = "PERSONA JURIDICA", Estatus = "ACTIVO" },
                    new Contribuyente { RncCedula = "55004400330", Nombre = "Pedro Núñez", Tipo = "PERSONA FISICA", Estatus = "INACTIVO" },
                    new Contribuyente { RncCedula = "30020010090", Nombre = "Comercial El Sol", Tipo = "PERSONA JURIDICA", Estatus = "ACTIVO" },
                    new Contribuyente { RncCedula = "76543210987", Nombre = "Inversiones Borinquen", Tipo = "PERSONA JURIDICA", Estatus = "INACTIVO" }
                );
            });

            modelBuilder.Entity<ComprobanteFiscal>(e =>
            {
                e.HasKey(x => new { x.RncCedula, x.Ncf });
                e.Property(x => x.RncCedula).HasMaxLength(11).IsRequired();
                e.Property(x => x.Ncf).HasMaxLength(20).IsRequired();
                e.Property(x => x.Monto).HasColumnType("decimal(18,2)");
                e.Property(x => x.Itbis18).HasColumnType("decimal(18,2)");

                e.HasOne<Contribuyente>()
                    .WithMany()
                    .HasForeignKey(x => x.RncCedula)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasData(
                    new ComprobanteFiscal { RncCedula = "10123456789", Ncf = "B0100000001", Monto = 1000.00m, Itbis18 = 180.00m },
                    new ComprobanteFiscal { RncCedula = "10123456789", Ncf = "B0100000002", Monto = 500.00m, Itbis18 = 90.00m },
                    new ComprobanteFiscal { RncCedula = "10123456789", Ncf = "B0100000003", Monto = 7500.00m, Itbis18 = 1350.00m },

                    new ComprobanteFiscal { RncCedula = "40234567890", Ncf = "B0200000001", Monto = 800.00m, Itbis18 = 144.00m },
                    new ComprobanteFiscal { RncCedula = "40234567890", Ncf = "B0200000002", Monto = 1200.00m, Itbis18 = 216.00m },

                    new ComprobanteFiscal { RncCedula = "13141516171", Ncf = "B0300000001", Monto = 2500.00m, Itbis18 = 450.00m },
                    new ComprobanteFiscal { RncCedula = "13141516171", Ncf = "B0300000002", Monto = 3400.00m, Itbis18 = 612.00m },

                    new ComprobanteFiscal { RncCedula = "17283940506", Ncf = "B0400000001", Monto = 9999.99m, Itbis18 = 1800.00m },
                    new ComprobanteFiscal { RncCedula = "17283940506", Ncf = "B0400000002", Monto = 350.50m, Itbis18 = 63.09m },
                    new ComprobanteFiscal { RncCedula = "17283940506", Ncf = "B0400000003", Monto = 2100.00m, Itbis18 = 378.00m },

                    new ComprobanteFiscal { RncCedula = "22334455667", Ncf = "B0500000001", Monto = 150.00m, Itbis18 = 27.00m },

                    new ComprobanteFiscal { RncCedula = "99887766554", Ncf = "B0600000001", Monto = 45000.00m, Itbis18 = 8100.00m },
                    new ComprobanteFiscal { RncCedula = "99887766554", Ncf = "B0600000002", Monto = 3800.00m, Itbis18 = 684.00m },

                    new ComprobanteFiscal { RncCedula = "11022033044", Ncf = "B0700000001", Monto = 300.00m, Itbis18 = 54.00m },
                    new ComprobanteFiscal { RncCedula = "11022033044", Ncf = "B0700000002", Monto = 780.00m, Itbis18 = 140.40m },
                    new ComprobanteFiscal { RncCedula = "11022033044", Ncf = "B0700000003", Monto = 210.00m, Itbis18 = 37.80m },

                    new ComprobanteFiscal { RncCedula = "55004400330", Ncf = "B0800000001", Monto = 999.99m, Itbis18 = 180.00m },

                    new ComprobanteFiscal { RncCedula = "30020010090", Ncf = "B0900000001", Monto = 1250.00m, Itbis18 = 225.00m },
                    new ComprobanteFiscal { RncCedula = "30020010090", Ncf = "B0900000002", Monto = 640.00m, Itbis18 = 115.20m },
                    new ComprobanteFiscal { RncCedula = "30020010090", Ncf = "B0900000003", Monto = 1875.00m, Itbis18 = 337.50m },

                    new ComprobanteFiscal { RncCedula = "76543210987", Ncf = "B1000000001", Monto = 5200.00m, Itbis18 = 936.00m }
                );
            });
        }
    }
}
