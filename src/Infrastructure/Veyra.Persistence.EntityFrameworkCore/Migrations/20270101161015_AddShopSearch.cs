using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Veyra.Persistence.EntityFrameworkCore.Migrations;

/// <inheritdoc />
public partial class _20270101161015_AddShopSearch : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "SearchText",
            schema: "retail",
            table: "stores",
            type: "text",
            nullable: false,
            defaultValue: "");

        // The rule of StoreSearchText in SQL: no accents, lower case, and everything but letters and digits is a space.
        migrationBuilder.Sql(
            """
            UPDATE retail.stores
            SET "SearchText" = btrim(regexp_replace(
                lower(regexp_replace(normalize("Name" || ' ' || "Address", NFD), '[\u0300-\u036f]', '', 'g')),
                '[^[:alnum:]]+', ' ', 'g'));
            """);

        migrationBuilder.InsertData(
            schema: "retail",
            table: "chains",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { new Guid("0193b000-0000-7000-8000-000000000003"), "Delhaize" },
                { new Guid("0193b000-0000-7000-8000-000000000004"), "Aldi" },
                { new Guid("0193b000-0000-7000-8000-000000000005"), "Lidl" },
                { new Guid("0193b000-0000-7000-8000-000000000006"), "Albert Heijn" },
                { new Guid("0193b000-0000-7000-8000-000000000007"), "Okay" },
                { new Guid("0193b000-0000-7000-8000-000000000008"), "Spar" },
                { new Guid("0193b000-0000-7000-8000-000000000009"), "Intermarché" },
                { new Guid("0193b000-0000-7000-8000-00000000000a"), "Jumbo" },
                { new Guid("0193b000-0000-7000-8000-00000000000b"), "Bio-Planet" },
                { new Guid("0193b000-0000-7000-8000-00000000000c"), "Alvo" },
                { new Guid("0193b000-0000-7000-8000-00000000000d"), "Louis Delhaize" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Works only while no shop or price uses these chains. Once shops are seeded, go forward with a new migration: an
        // earlier release runs on this schema, because the new column has a default.
        migrationBuilder.DeleteData(
            schema: "retail",
            table: "chains",
            keyColumn: "Id",
            keyValue: new Guid("0193b000-0000-7000-8000-000000000003"));

        migrationBuilder.DeleteData(
            schema: "retail",
            table: "chains",
            keyColumn: "Id",
            keyValue: new Guid("0193b000-0000-7000-8000-000000000004"));

        migrationBuilder.DeleteData(
            schema: "retail",
            table: "chains",
            keyColumn: "Id",
            keyValue: new Guid("0193b000-0000-7000-8000-000000000005"));

        migrationBuilder.DeleteData(
            schema: "retail",
            table: "chains",
            keyColumn: "Id",
            keyValue: new Guid("0193b000-0000-7000-8000-000000000006"));

        migrationBuilder.DeleteData(
            schema: "retail",
            table: "chains",
            keyColumn: "Id",
            keyValue: new Guid("0193b000-0000-7000-8000-000000000007"));

        migrationBuilder.DeleteData(
            schema: "retail",
            table: "chains",
            keyColumn: "Id",
            keyValue: new Guid("0193b000-0000-7000-8000-000000000008"));

        migrationBuilder.DeleteData(
            schema: "retail",
            table: "chains",
            keyColumn: "Id",
            keyValue: new Guid("0193b000-0000-7000-8000-000000000009"));

        migrationBuilder.DeleteData(
            schema: "retail",
            table: "chains",
            keyColumn: "Id",
            keyValue: new Guid("0193b000-0000-7000-8000-00000000000a"));

        migrationBuilder.DeleteData(
            schema: "retail",
            table: "chains",
            keyColumn: "Id",
            keyValue: new Guid("0193b000-0000-7000-8000-00000000000b"));

        migrationBuilder.DeleteData(
            schema: "retail",
            table: "chains",
            keyColumn: "Id",
            keyValue: new Guid("0193b000-0000-7000-8000-00000000000c"));

        migrationBuilder.DeleteData(
            schema: "retail",
            table: "chains",
            keyColumn: "Id",
            keyValue: new Guid("0193b000-0000-7000-8000-00000000000d"));

        migrationBuilder.DropColumn(
            name: "SearchText",
            schema: "retail",
            table: "stores");
    }
}
