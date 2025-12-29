using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace my_books_dotnet_ef.Migrations
{
    /// <inheritdoc />
    public partial class UpdateColumnName_Rating : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "rating",
                table: "Books",
                newName: "Rating");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Rating",
                table: "Books",
                newName: "rating");
        }
    }
}
