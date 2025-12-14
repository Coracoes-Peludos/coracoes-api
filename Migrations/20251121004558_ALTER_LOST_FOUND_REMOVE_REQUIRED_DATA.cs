using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoracoesPeludos.Migrations
{
    /// <inheritdoc />
    public partial class ALTER_LOST_FOUND_REMOVE_REQUIRED_DATA : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "LastSeenDate",
                table: "LostFoundAnimals",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "LastSeenDate",
                table: "LostFoundAnimals",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);
        }
    }
}
