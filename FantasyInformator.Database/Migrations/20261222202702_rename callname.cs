using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FantasyInformator.Database.Migrations;

/// <inheritdoc />
public partial class _20261222202702_renamecallname : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "CallName",
            table: "LastApiCalls",
            newName: "CallerName");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "CallerName",
            table: "LastApiCalls",
            newName: "CallName");
    }
}
