using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoracoesPeludos.Migrations
{
    /// <inheritdoc />
    public partial class UPDATE_ADOPTER_ADD_LGPD : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Adopters_Animals_AnimalId",
                table: "Adopters");

            migrationBuilder.DropIndex(
                name: "IX_Adopters_AnimalId",
                table: "Adopters");

            migrationBuilder.AddColumn<bool>(
                name: "LgpdConsent",
                table: "Adopters",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Adopters_AnimalId",
                table: "Adopters",
                column: "AnimalId");

            migrationBuilder.AddForeignKey(
                name: "FK_Adopters_Animals_AnimalId",
                table: "Adopters",
                column: "AnimalId",
                principalTable: "Animals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Adopters_Animals_AnimalId",
                table: "Adopters");

            migrationBuilder.DropIndex(
                name: "IX_Adopters_AnimalId",
                table: "Adopters");

            migrationBuilder.DropColumn(
                name: "LgpdConsent",
                table: "Adopters");

            migrationBuilder.CreateIndex(
                name: "IX_Adopters_AnimalId",
                table: "Adopters",
                column: "AnimalId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Adopters_Animals_AnimalId",
                table: "Adopters",
                column: "AnimalId",
                principalTable: "Animals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
