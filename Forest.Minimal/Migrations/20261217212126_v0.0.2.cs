using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Forest.Minimal.Migrations;

/// <inheritdoc />
public partial class _20261217212126_v002 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "movies",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                photo = table.Column<string>(type: "text", nullable: false),
                description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                state = table.Column<int>(type: "integer", nullable: false),
                register = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                enable = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_movies", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_movies_register",
            table: "movies",
            column: "register");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "movies");
    }
}
