using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ToursApiWeb.Migrations
{
    /// <inheritdoc />
    public partial class ColumnaCarpetas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "WebGlUrl",
                table: "Tours",
                newName: "CarpetaS3");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CarpetaS3",
                table: "Tours",
                newName: "WebGlUrl");
        }
    }
}
