using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspNetProject.Migrations
{
    /// <inheritdoc />
    public partial class CreatedBookCategoryImagesTables2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsFeatured",
                table: "Books",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFeatured",
                table: "Books");
        }
    }
}
