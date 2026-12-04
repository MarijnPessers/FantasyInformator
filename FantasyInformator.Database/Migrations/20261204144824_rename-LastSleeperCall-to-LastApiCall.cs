using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FantasyInformator.Database.Migrations;

/// <inheritdoc />
public partial class _20261204144824_renameLastSleeperCalltoLastApiCall : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "LastSleeperCalls");

        migrationBuilder.CreateTable(
            name: "LastApiCalls",
            columns: table => new
            {
                CallName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                CalledAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LastApiCalls", x => x.CallName);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Leagues_Name",
            table: "Leagues",
            column: "Name",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "LastApiCalls");

        migrationBuilder.DropIndex(
            name: "IX_Leagues_Name",
            table: "Leagues");

        migrationBuilder.CreateTable(
            name: "LastSleeperCalls",
            columns: table => new
            {
                CallName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                CalledAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LastSleeperCalls", x => x.CallName);
            });
    }
}
