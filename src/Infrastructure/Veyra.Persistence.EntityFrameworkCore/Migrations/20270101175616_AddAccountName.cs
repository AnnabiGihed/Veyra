using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Veyra.Persistence.EntityFrameworkCore.Migrations;

/// <inheritdoc />
public partial class _20270101175616_AddAccountName : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Name",
            schema: "accounts",
            table: "accounts",
            type: "character varying(60)",
            maxLength: 60,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Name",
            schema: "accounts",
            table: "accounts");
    }
}
