using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoracoesPeludos.Migrations
{
    /// <inheritdoc />
    public partial class UPDATE_RELATION_BETWEEN_ANIMAL_AND_ADOPTERS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Adopters_Animals_AnimalId",
                table: "Adopters");

            migrationBuilder.AddForeignKey(
                name: "FK_Adopters_Animals_AnimalId",
                table: "Adopters",
                column: "AnimalId",
                principalTable: "Animals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Adopters_Animals_AnimalId",
                table: "Adopters");

            migrationBuilder.AddForeignKey(
                name: "FK_Adopters_Animals_AnimalId",
                table: "Adopters",
                column: "AnimalId",
                principalTable: "Animals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
