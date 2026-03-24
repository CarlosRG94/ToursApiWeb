using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ToursApiWeb.Migrations
{
    /// <inheritdoc />
    public partial class TablaUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Tours",
                newName: "FechaPublicacion");

            migrationBuilder.AlterColumn<string>(
                name: "UsuarioId",
                table: "Tours",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "AspNetUsers",
                type: "nvarchar(13)",
                maxLength: 13,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Tours_UsuarioId",
                table: "Tours",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tours_AspNetUsers_UsuarioId",
                table: "Tours",
                column: "UsuarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tours_AspNetUsers_UsuarioId",
                table: "Tours");

            migrationBuilder.DropIndex(
                name: "IX_Tours_UsuarioId",
                table: "Tours");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "FechaPublicacion",
                table: "Tours",
                newName: "CreatedAt");

            migrationBuilder.AlterColumn<string>(
                name: "UsuarioId",
                table: "Tours",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
