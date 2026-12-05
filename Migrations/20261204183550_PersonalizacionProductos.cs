using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Antojito.Migrations
{
    /// <inheritdoc />
    public partial class PersonalizacionProductos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Combo",
                table: "Productos",
                type: "character varying(180)",
                maxLength: 180,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Descuento",
                table: "Productos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "PrecioAntes",
                table: "Productos",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AdicionesProducto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductoId = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Precio = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    Orden = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdicionesProducto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdicionesProducto_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AdicionesProducto",
                columns: new[] { "Id", "Nombre", "Orden", "Precio", "ProductoId" },
                values: new object[,]
                {
                    { 1, "Queso extra", 1, 2500m, 1 },
                    { 2, "Chorizo", 2, 4000m, 1 },
                    { 3, "Suero costeño", 3, 1500m, 1 },
                    { 4, "Tocineta extra", 1, 3000m, 2 },
                    { 5, "Queso cheddar", 2, 2000m, 2 },
                    { 6, "Champiñones", 3, 2500m, 2 },
                    { 7, "Suero extra", 1, 1500m, 3 },
                    { 8, "Queso costeño", 2, 2000m, 3 },
                    { 9, "Tocineta", 3, 3000m, 3 }
                });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Combo", "Descuento", "PrecioAntes" },
                values: new object[] { null, 0, null });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Combo", "Descuento", "Precio", "PrecioAntes" },
                values: new object[] { "Papas y gaseosa por $7.000", 5, 18900m, 19900m });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Combo", "Descuento", "PrecioAntes" },
                values: new object[] { null, 0, null });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Combo", "Descuento", "PrecioAntes" },
                values: new object[] { null, 0, null });

            migrationBuilder.CreateIndex(
                name: "IX_AdicionesProducto_ProductoId_Orden",
                table: "AdicionesProducto",
                columns: new[] { "ProductoId", "Orden" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdicionesProducto");

            migrationBuilder.DropColumn(
                name: "Combo",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Descuento",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "PrecioAntes",
                table: "Productos");

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2,
                column: "Precio",
                value: 19900m);
        }
    }
}
