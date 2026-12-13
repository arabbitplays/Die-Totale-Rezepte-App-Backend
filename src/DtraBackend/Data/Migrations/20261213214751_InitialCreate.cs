using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DtraBackend.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "items",
                columns: table => new
                {
                    name = table.Column<string>(type: "text", nullable: false),
                    default_unit = table.Column<string>(type: "text", nullable: false),
                    default_amount = table.Column<double>(type: "double precision", nullable: false),
                    fresh = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_items", x => x.name);
                });

            migrationBuilder.CreateTable(
                name: "recipes",
                columns: table => new
                {
                    name = table.Column<string>(type: "text", nullable: false),
                    ingredients = table.Column<string>(type: "jsonb", nullable: false),
                    prep = table.Column<string>(type: "jsonb", nullable: false),
                    process = table.Column<string>(type: "jsonb", nullable: false),
                    notes = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recipes", x => x.name);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "items");

            migrationBuilder.DropTable(
                name: "recipes");
        }
    }
}
