using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Dgiiltbis.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Contribuyentes",
                columns: table => new
                {
                    RncCedula = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Estatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contribuyentes", x => x.RncCedula);
                });

            migrationBuilder.CreateTable(
                name: "Comprobantes",
                columns: table => new
                {
                    RncCedula = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    Ncf = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Itbis18 = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comprobantes", x => new { x.RncCedula, x.Ncf });
                    table.ForeignKey(
                        name: "FK_Comprobantes_Contribuyentes_RncCedula",
                        column: x => x.RncCedula,
                        principalTable: "Contribuyentes",
                        principalColumn: "RncCedula",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Contribuyentes",
                columns: new[] { "RncCedula", "Estatus", "Nombre", "Tipo" },
                values: new object[,]
                {
                    { "10123456789", "ACTIVO", "Acme SRL", "PERSONA JURIDICA" },
                    { "11022033044", "ACTIVO", "Panadería Doña Ana", "PERSONA JURIDICA" },
                    { "13141516171", "INACTIVO", "Tecnologías Quisqueya", "PERSONA JURIDICA" },
                    { "17283940506", "ACTIVO", "Servicios Caribeños", "PERSONA JURIDICA" },
                    { "22334455667", "INACTIVO", "María Gómez", "PERSONA FISICA" },
                    { "30020010090", "ACTIVO", "Comercial El Sol", "PERSONA JURIDICA" },
                    { "40234567890", "ACTIVO", "Juan Pérez", "PERSONA FISICA" },
                    { "55004400330", "INACTIVO", "Pedro Núñez", "PERSONA FISICA" },
                    { "76543210987", "INACTIVO", "Inversiones Borinquen", "PERSONA JURIDICA" },
                    { "99887766554", "ACTIVO", "Construcciones Antillas", "PERSONA JURIDICA" }
                });

            migrationBuilder.InsertData(
                table: "Comprobantes",
                columns: new[] { "Ncf", "RncCedula", "Itbis18", "Monto" },
                values: new object[,]
                {
                    { "B0100000001", "10123456789", 180.00m, 1000.00m },
                    { "B0100000002", "10123456789", 90.00m, 500.00m },
                    { "B0100000003", "10123456789", 1350.00m, 7500.00m },
                    { "B0700000001", "11022033044", 54.00m, 300.00m },
                    { "B0700000002", "11022033044", 140.40m, 780.00m },
                    { "B0700000003", "11022033044", 37.80m, 210.00m },
                    { "B0300000001", "13141516171", 450.00m, 2500.00m },
                    { "B0300000002", "13141516171", 612.00m, 3400.00m },
                    { "B0400000001", "17283940506", 1800.00m, 9999.99m },
                    { "B0400000002", "17283940506", 63.09m, 350.50m },
                    { "B0400000003", "17283940506", 378.00m, 2100.00m },
                    { "B0500000001", "22334455667", 27.00m, 150.00m },
                    { "B0900000001", "30020010090", 225.00m, 1250.00m },
                    { "B0900000002", "30020010090", 115.20m, 640.00m },
                    { "B0900000003", "30020010090", 337.50m, 1875.00m },
                    { "B0200000001", "40234567890", 144.00m, 800.00m },
                    { "B0200000002", "40234567890", 216.00m, 1200.00m },
                    { "B0800000001", "55004400330", 180.00m, 999.99m },
                    { "B1000000001", "76543210987", 936.00m, 5200.00m },
                    { "B0600000001", "99887766554", 8100.00m, 45000.00m },
                    { "B0600000002", "99887766554", 684.00m, 3800.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comprobantes");

            migrationBuilder.DropTable(
                name: "Contribuyentes");
        }
    }
}
