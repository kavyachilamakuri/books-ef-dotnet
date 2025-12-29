using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace my_books_dotnet_ef.Migrations
{
    /// <inheritdoc />
    public partial class BookAuthorColumnRemoved1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AuthorIds",
                table: "Books",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AuthorIds",
                table: "Books");
        }
    }
}
