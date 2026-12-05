using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Antojito.Migrations
{
    /// <inheritdoc />
    public partial class AjustesCatalogoZip : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Descuento", "Precio", "PrecioAntes" },
                values: new object[] { 10, 19900m, null });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 4,
                column: "Disponible",
                value: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Descuento", "Precio", "PrecioAntes" },
                values: new object[] { 5, 18900m, 19900m });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 4,
                column: "Disponible",
                value: true);
        }
    }
}
