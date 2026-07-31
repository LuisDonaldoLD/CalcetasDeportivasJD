using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CalcetasDeportivasJD.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Productos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Precio = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Categoria = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Talla = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Stock = table.Column<int>(type: "integer", nullable: false),
                    ImagenUrl = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productos", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "Id", "Activo", "Categoria", "Descripcion", "FechaCreacion", "ImagenUrl", "Nombre", "Precio", "Stock", "Talla" },
                values: new object[,]
                {
                    { 1, true, "Running", "Calceta de alto rendimiento con tecnología de compresión", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "/images/calceta-runner.jpg", "Calceta Deportiva Pro-Runner", 249.99m, 150, "M" },
                    { 2, true, "Fútbol", "Calceta larga antideslizante para máximo rendimiento", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "/images/calceta-futbol.jpg", "Calceta Fútbol Premium", 299.99m, 100, "L" },
                    { 3, true, "Yoga", "Calceta antiderrapante con diseño ergonómico", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "/images/calceta-yoga.jpg", "Calceta Yoga Confort", 189.99m, 200, "S" },
                    { 4, true, "CrossFit", "Máxima resistencia y durabilidad para entrenamientos intensos", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "/images/calceta-crossfit.jpg", "Calceta CrossFit Extreme", 279.99m, 75, "XL" },
                    { 5, true, "Trail Running", "Diseñada para terrenos difíciles con protección adicional", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "/images/calceta-trail.jpg", "Calceta Trail Runner", 319.99m, 60, "M" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Productos");
        }
    }
}
