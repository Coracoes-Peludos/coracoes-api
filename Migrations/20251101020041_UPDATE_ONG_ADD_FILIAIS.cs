using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoracoesPeludos.Migrations
{
    /// <inheritdoc />
    public partial class UPDATE_ONG_ADD_FILIAIS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OngBranchesId",
                table: "SocialMedias",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OngBranchesId",
                table: "Phones",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Observation",
                table: "Organizations",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OngBranchesId",
                table: "Addresses",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OngBranches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    OngId = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    CreateBy = table.Column<string>(type: "text", nullable: true),
                    UpdateBy = table.Column<string>(type: "text", nullable: true),
                    Created = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Updated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Excluded = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OngBranches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OngBranches_Organizations_OngId",
                        column: x => x.OngId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SocialMedias_OngBranchesId",
                table: "SocialMedias",
                column: "OngBranchesId");

            migrationBuilder.CreateIndex(
                name: "IX_Phones_OngBranchesId",
                table: "Phones",
                column: "OngBranchesId");

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_OngBranchesId",
                table: "Addresses",
                column: "OngBranchesId");

            migrationBuilder.CreateIndex(
                name: "IX_OngBranches_OngId",
                table: "OngBranches",
                column: "OngId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_OngBranches_OngBranchesId",
                table: "Addresses",
                column: "OngBranchesId",
                principalTable: "OngBranches",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Phones_OngBranches_OngBranchesId",
                table: "Phones",
                column: "OngBranchesId",
                principalTable: "OngBranches",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SocialMedias_OngBranches_OngBranchesId",
                table: "SocialMedias",
                column: "OngBranchesId",
                principalTable: "OngBranches",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_OngBranches_OngBranchesId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Phones_OngBranches_OngBranchesId",
                table: "Phones");

            migrationBuilder.DropForeignKey(
                name: "FK_SocialMedias_OngBranches_OngBranchesId",
                table: "SocialMedias");

            migrationBuilder.DropTable(
                name: "OngBranches");

            migrationBuilder.DropIndex(
                name: "IX_SocialMedias_OngBranchesId",
                table: "SocialMedias");

            migrationBuilder.DropIndex(
                name: "IX_Phones_OngBranchesId",
                table: "Phones");

            migrationBuilder.DropIndex(
                name: "IX_Addresses_OngBranchesId",
                table: "Addresses");

            migrationBuilder.DropColumn(
                name: "OngBranchesId",
                table: "SocialMedias");

            migrationBuilder.DropColumn(
                name: "OngBranchesId",
                table: "Phones");

            migrationBuilder.DropColumn(
                name: "Observation",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "OngBranchesId",
                table: "Addresses");
        }
    }
}
