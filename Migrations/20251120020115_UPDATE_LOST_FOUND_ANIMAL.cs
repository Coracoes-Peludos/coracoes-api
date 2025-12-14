using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoracoesPeludos.Migrations
{
    /// <inheritdoc />
    public partial class UPDATE_LOST_FOUND_ANIMAL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "LostFoundAnimals",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LostFoundAnimals_UserId",
                table: "LostFoundAnimals",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_LostFoundAnimals_Users_UserId",
                table: "LostFoundAnimals",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LostFoundAnimals_Users_UserId",
                table: "LostFoundAnimals");

            migrationBuilder.DropIndex(
                name: "IX_LostFoundAnimals_UserId",
                table: "LostFoundAnimals");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "LostFoundAnimals");
        }
    }
}
