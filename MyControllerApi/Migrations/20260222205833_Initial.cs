using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyControllerApi.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Author = table.Column<string>(type: "text", nullable: false),
                    YearPublished = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Title", "YearPublished" },
                values: new object[,]
                {
                    { 1, "Maksim Li", "The book 1", 2021 },
                    { 2, "Maksim Li", "The book 2", 2021 },
                    { 3, "Maksim Li", "The book 3", 2021 },
                    { 4, "Maksim Li", "The book 4", 2021 },
                    { 5, "Maksim Li", "The book 5", 2021 },
                    { 6, "Maksim Li", "The book 6", 2021 },
                    { 7, "Maksim Li", "The book 7", 2021 },
                    { 8, "Maksim Li", "The book 8", 2021 },
                    { 9, "Maksim Li", "The book 9", 2021 },
                    { 10, "Maksim Li", "The book 10", 2021 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Books");
        }
    }
}
