using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoracoesPeludos.Migrations
{
    /// <inheritdoc />
    public partial class UPDATE_ONG_FILE_RELATION : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Organizations_ProfilePictureId",
                table: "Organizations");

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_ProfilePictureId",
                table: "Organizations",
                column: "ProfilePictureId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Organizations_ProfilePictureId",
                table: "Organizations");

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_ProfilePictureId",
                table: "Organizations",
                column: "ProfilePictureId",
                unique: true);
        }
    }
}
