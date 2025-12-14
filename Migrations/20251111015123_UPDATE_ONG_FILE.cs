using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoracoesPeludos.Migrations
{
    /// <inheritdoc />
    public partial class UPDATE_ONG_FILE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ProfilePictureId",
                table: "Organizations",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_ProfilePictureId",
                table: "Organizations",
                column: "ProfilePictureId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Organizations_Files_ProfilePictureId",
                table: "Organizations",
                column: "ProfilePictureId",
                principalTable: "Files",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Organizations_Files_ProfilePictureId",
                table: "Organizations");

            migrationBuilder.DropIndex(
                name: "IX_Organizations_ProfilePictureId",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "ProfilePictureId",
                table: "Organizations");
        }
    }
}
