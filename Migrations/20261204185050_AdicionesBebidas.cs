using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Antojito.Migrations
{
    /// <inheritdoc />
    public partial class AdicionesBebidas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AdicionesProducto",
                columns: new[] { "Id", "Nombre", "Orden", "Precio", "ProductoId" },
                values: new object[,]
                {
                    { 10, "Con leche", 1, 1000m, 4 },
                    { 11, "Poco hielo", 2, 0m, 4 },
                    { 12, "Sin azúcar", 3, 0m, 4 }
                });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1,
                column: "Combo",
                value: "Agrégale jugo por $4.500");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AdicionesProducto",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "AdicionesProducto",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "AdicionesProducto",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1,
                column: "Combo",
                value: null);
        }
    }
}
