using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FantasyInformator.Database.Migrations;

/// <inheritdoc />
public partial class _20261224005639_addCurrentWeektoseason : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "CurrentWeek",
            table: "Seasons",
            type: "int",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CurrentWeek",
            table: "Seasons");
    }
}
