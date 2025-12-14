using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoracoesPeludos.Migrations
{
    /// <inheritdoc />
    public partial class UPDATE_ADD_DATE_ADOTED : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "AdoptedDate",
                table: "Animals",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdoptedDate",
                table: "Animals");
        }
    }
}
