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
                name: "Contactos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Telefono = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Asunto = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Mensaje = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    FechaEnvio = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Leido = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contactos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pedidos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Cliente = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Telefono = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    FechaPedido = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Total = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Notas = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pedidos", x => x.Id);
                });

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
                    FechaCreacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CarritoItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductoId = table.Column<int>(type: "integer", nullable: false),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    SessionId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    FechaAgregado = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarritoItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CarritoItems_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PedidoItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PedidoId = table.Column<int>(type: "integer", nullable: false),
                    ProductoId = table.Column<int>(type: "integer", nullable: false),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "numeric(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PedidoItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PedidoItems_Pedidos_PedidoId",
                        column: x => x.PedidoId,
                        principalTable: "Pedidos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PedidoItems_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "Id", "Activo", "Categoria", "Descripcion", "FechaCreacion", "ImagenUrl", "Nombre", "Precio", "Stock", "Talla" },
                values: new object[,]
                {
                    { 1, true, "Running", "Calceta de alto rendimiento con tecnología de compresión y control de humedad. Ideal para corredores de larga distancia.", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "/images/productos/calceta-runner.jpg", "Calceta Runner", 249.99m, 150, "M" },
                    { 2, true, "Fútbol", "Calceta larga antideslizante con refuerzo en talón y puntera para máximo rendimiento en la cancha.", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "/images/productos/calceta-futbol.jpg", "Calceta Fútbol", 299.99m, 100, "L" },
                    { 3, true, "Yoga", "Calceta antiderrapante con diseño ergonómico y suela de silicona para mayor estabilidad en tus posturas.", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "/images/productos/calceta-yoga.jpg", "Calceta Yoga", 189.99m, 200, "S" },
                    { 4, true, "CrossFit", "Máxima resistencia y durabilidad para entrenamientos intensos. Costuras reforzadas y secado rápido.", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "/images/productos/calceta-crossfit.jpg", "Calceta CrossFit", 279.99m, 75, "XL" },
                    { 5, true, "Trail Running", "Diseñada para terrenos difíciles con protección adicional contra piedras y escombros. Acolchado extra.", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "/images/productos/calceta-trail.jpg", "Calceta Trail Runner", 319.99m, 60, "M" },
                    { 6, true, "Basquetbol", "Calceta acolchada de alto rendimiento para jugadores de basquetbol.", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "/images/productos/calceta-basquetbol.jpg", "Calceta Basquetbol", 269.99m, 90, "L" },
                    { 7, true, "Beisbol", "Calceta larga con refuerzo en talón y puntera, ideal para beisbol.", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "/images/productos/calceta-beisbol.jpg", "Calceta Beisbol", 289.99m, 80, "M" },
                    { 8, true, "Ciclismo", "Calceta ultraligera con compresión graduada para ciclistas.", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "/images/productos/calceta-ciclismo.jpg", "Calceta Ciclismo", 329.99m, 70, "S" },
                    { 9, true, "Personalizadas", "Diseña tu propia calceta con tus colores y logotipo.", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "/images/productos/calceta-personalizada.jpg", "Calceta Personalizada JD", 199.99m, 999, "Única" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CarritoItems_ProductoId",
                table: "CarritoItems",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_PedidoItems_PedidoId",
                table: "PedidoItems",
                column: "PedidoId");

            migrationBuilder.CreateIndex(
                name: "IX_PedidoItems_ProductoId",
                table: "PedidoItems",
                column: "ProductoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarritoItems");

            migrationBuilder.DropTable(
                name: "Contactos");

            migrationBuilder.DropTable(
                name: "PedidoItems");

            migrationBuilder.DropTable(
                name: "Pedidos");

            migrationBuilder.DropTable(
                name: "Productos");
        }
    }
}
