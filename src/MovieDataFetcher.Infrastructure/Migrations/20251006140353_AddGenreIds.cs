using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieDataFetcher.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGenreIds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GenreIds",
                table: "Movies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GenreIds",
                table: "Movies");
        }
    }
}
