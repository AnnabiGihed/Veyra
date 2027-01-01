using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Veyra.Persistence.EntityFrameworkCore.Migrations;

/// <inheritdoc />
public partial class _20270101203657_AddGymExercises : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Exercises",
            schema: "tracking",
            table: "activity_sessions",
            type: "jsonb",
            nullable: false,
            defaultValueSql: "'[]'::jsonb");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Exercises",
            schema: "tracking",
            table: "activity_sessions");
    }
}
