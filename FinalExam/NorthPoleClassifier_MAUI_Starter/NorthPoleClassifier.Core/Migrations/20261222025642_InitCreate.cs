using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NorthPoleClassifier.Core.Migrations;

/// <inheritdoc />
public partial class _20261222025642_InitCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Children",
            columns: table => new
            {
                ChildId = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Status = table.Column<bool>(type: "INTEGER", nullable: true),
                WasReclassified = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Children", x => x.ChildId);
            });

        migrationBuilder.InsertData(
            table: "Children",
            columns: new[] { "ChildId", "Name", "Status", "WasReclassified" },
            values: new object[,]
            {
                { 1, "Maya", null, false },
                { 2, "Tom", null, false },
                { 3, "Ben", null, false },
                { 4, "Mike", null, false },
                { 5, "Jasmine", null, false },
                { 6, "John", null, false },
                { 7, "Matt", null, false },
                { 8, "Messi", null, false },
                { 9, "Rummenigge", null, false },
                { 10, "Tony", null, false }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Children");
    }
}
