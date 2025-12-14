using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoracoesPeludos.Migrations
{
    /// <inheritdoc />
    public partial class CREATE_LOST_FOUND_ANIMAL_CLASS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LostFoundAnimalId",
                table: "Files",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LostFoundAnimalId",
                table: "Addresses",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LostFoundAnimals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Breed = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Species = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Gender = table.Column<char>(type: "character(1)", maxLength: 1, nullable: false),
                    Size = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ApproximateAge = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    MainColor = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    LastSeenDate = table.Column<DateOnly>(type: "date", nullable: false),
                    AddressId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReporterName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ReporterEmail = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ReporterPhone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FoundDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CreateBy = table.Column<string>(type: "text", nullable: true),
                    UpdateBy = table.Column<string>(type: "text", nullable: true),
                    Created = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Updated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Excluded = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LostFoundAnimals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LostFoundAnimals_Addresses_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Addresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Files_LostFoundAnimalId",
                table: "Files",
                column: "LostFoundAnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_LostFoundAnimalId",
                table: "Addresses",
                column: "LostFoundAnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_LostFoundAnimals_AddressId",
                table: "LostFoundAnimals",
                column: "AddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_LostFoundAnimals_LostFoundAnimalId",
                table: "Addresses",
                column: "LostFoundAnimalId",
                principalTable: "LostFoundAnimals",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Files_LostFoundAnimals_LostFoundAnimalId",
                table: "Files",
                column: "LostFoundAnimalId",
                principalTable: "LostFoundAnimals",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_LostFoundAnimals_LostFoundAnimalId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Files_LostFoundAnimals_LostFoundAnimalId",
                table: "Files");

            migrationBuilder.DropTable(
                name: "LostFoundAnimals");

            migrationBuilder.DropIndex(
                name: "IX_Files_LostFoundAnimalId",
                table: "Files");

            migrationBuilder.DropIndex(
                name: "IX_Addresses_LostFoundAnimalId",
                table: "Addresses");

            migrationBuilder.DropColumn(
                name: "LostFoundAnimalId",
                table: "Files");

            migrationBuilder.DropColumn(
                name: "LostFoundAnimalId",
                table: "Addresses");
        }
    }
}
