using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hajomenetrend.Migrations
{
    /// <inheritdoc />
    public partial class sqlitelocal_migration_815 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "hajok",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Jarat = table.Column<string>(type: "TEXT", nullable: false),
                    Honnan = table.Column<string>(type: "TEXT", nullable: false),
                    Hova = table.Column<string>(type: "TEXT", nullable: false),
                    Indul = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Erkezik = table.Column<DateOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hajok", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "hajok");
        }
    }
}
