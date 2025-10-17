using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Prueba14.Migrations
{
    /// <inheritdoc />
    public partial class Initial9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "mensaje",
                table: "historialCorreos",
                newName: "Mensaje");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Mensaje",
                table: "historialCorreos",
                newName: "mensaje");
        }
    }
}
