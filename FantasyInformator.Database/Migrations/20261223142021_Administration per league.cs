using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FantasyInformator.Database.Migrations;

/// <inheritdoc />
public partial class _20261223142021_Administrationperleague : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropPrimaryKey(
            name: "PK_LastApiCalls",
            table: "LastApiCalls");

        migrationBuilder.AddColumn<string>(
            name: "LeagueInstanceExternalId",
            table: "LastApiCalls",
            type: "nvarchar(64)",
            maxLength: 64,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddPrimaryKey(
            name: "PK_LastApiCalls",
            table: "LastApiCalls",
            columns: new[] { "CallerName", "LeagueInstanceExternalId" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropPrimaryKey(
            name: "PK_LastApiCalls",
            table: "LastApiCalls");

        migrationBuilder.DropColumn(
            name: "LeagueInstanceExternalId",
            table: "LastApiCalls");

        migrationBuilder.AddPrimaryKey(
            name: "PK_LastApiCalls",
            table: "LastApiCalls",
            column: "CallerName");
    }
}
