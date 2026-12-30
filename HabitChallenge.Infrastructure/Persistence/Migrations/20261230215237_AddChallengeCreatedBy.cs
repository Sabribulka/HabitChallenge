using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HabitChallenge.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddChallengeCreatedBy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CreatedById",
                table: "Challenges",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Challenges_CreatedById",
                table: "Challenges",
                column: "CreatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Challenges_AspNetUsers_CreatedById",
                table: "Challenges",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Challenges_AspNetUsers_CreatedById",
                table: "Challenges");

            migrationBuilder.DropIndex(
                name: "IX_Challenges_CreatedById",
                table: "Challenges");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Challenges");
        }
    }
}
