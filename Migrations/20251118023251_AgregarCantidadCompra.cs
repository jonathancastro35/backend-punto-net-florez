using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyecto_florez.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCantidadCompra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Cantidad",
                table: "Compras",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cantidad",
                table: "Compras");
        }
    }
}
