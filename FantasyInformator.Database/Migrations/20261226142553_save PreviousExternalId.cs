using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FantasyInformator.Database.Migrations;

/// <inheritdoc />
public partial class _20261226142553_savePreviousExternalId : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Leagues_Name",
            table: "Leagues");

        migrationBuilder.AddColumn<string>(
            name: "ExternalId",
            table: "Leagues",
            type: "nvarchar(64)",
            maxLength: 64,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "PreviousExternalId",
            table: "LeagueInstances",
            type: "nvarchar(64)",
            maxLength: 64,
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Leagues_ExternalId",
            table: "Leagues",
            column: "ExternalId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Leagues_ExternalId",
            table: "Leagues");

        migrationBuilder.DropColumn(
            name: "ExternalId",
            table: "Leagues");

        migrationBuilder.DropColumn(
            name: "PreviousExternalId",
            table: "LeagueInstances");

        migrationBuilder.CreateIndex(
            name: "IX_Leagues_Name",
            table: "Leagues",
            column: "Name",
            unique: true);
    }
}
