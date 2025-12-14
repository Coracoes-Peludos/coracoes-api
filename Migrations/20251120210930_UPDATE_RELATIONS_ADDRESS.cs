using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoracoesPeludos.Migrations
{
    /// <inheritdoc />
    public partial class UPDATE_RELATIONS_ADDRESS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_LostFoundAnimals_LostFoundAnimalId",
                table: "Addresses");

            migrationBuilder.DropIndex(
                name: "IX_Addresses_LostFoundAnimalId",
                table: "Addresses");

            migrationBuilder.DropColumn(
                name: "LostFoundAnimalId",
                table: "Addresses");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LostFoundAnimalId",
                table: "Addresses",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_LostFoundAnimalId",
                table: "Addresses",
                column: "LostFoundAnimalId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_LostFoundAnimals_LostFoundAnimalId",
                table: "Addresses",
                column: "LostFoundAnimalId",
                principalTable: "LostFoundAnimals",
                principalColumn: "Id");
        }
    }
}
