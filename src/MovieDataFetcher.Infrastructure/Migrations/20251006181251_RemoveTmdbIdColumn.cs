using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieDataFetcher.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTmdbIdColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Movies_Name",
                table: "Movies",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Movies_Name",
                table: "Movies");
        }
    }
}
