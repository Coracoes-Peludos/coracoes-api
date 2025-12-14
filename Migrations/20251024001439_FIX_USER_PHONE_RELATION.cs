using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoracoesPeludos.Migrations
{
    /// <inheritdoc />
    public partial class FIX_USER_PHONE_RELATION : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Phones_PhoneId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_PhoneId",
                table: "Users");

            migrationBuilder.CreateIndex(
                name: "IX_Users_PhoneId",
                table: "Users",
                column: "PhoneId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Phones_PhoneId",
                table: "Users",
                column: "PhoneId",
                principalTable: "Phones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Phones_PhoneId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_PhoneId",
                table: "Users");

            migrationBuilder.CreateIndex(
                name: "IX_Users_PhoneId",
                table: "Users",
                column: "PhoneId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Phones_PhoneId",
                table: "Users",
                column: "PhoneId",
                principalTable: "Phones",
                principalColumn: "Id");
        }
    }
}
