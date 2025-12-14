using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoracoesPeludos.Migrations
{
    /// <inheritdoc />
    public partial class UPDATE_ONG_PHONE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Phones_phoneId",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "phoneId",
                table: "Users",
                newName: "PhoneId");

            migrationBuilder.RenameIndex(
                name: "IX_Users_phoneId",
                table: "Users",
                newName: "IX_Users_PhoneId");

            migrationBuilder.AddColumn<bool>(
                name: "isActive",
                table: "Users",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Phones_PhoneId",
                table: "Users",
                column: "PhoneId",
                principalTable: "Phones",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Phones_PhoneId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "isActive",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "PhoneId",
                table: "Users",
                newName: "phoneId");

            migrationBuilder.RenameIndex(
                name: "IX_Users_PhoneId",
                table: "Users",
                newName: "IX_Users_phoneId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Phones_phoneId",
                table: "Users",
                column: "phoneId",
                principalTable: "Phones",
                principalColumn: "Id");
        }
    }
}
