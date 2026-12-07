using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NextVibe.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexesForArtistMoodsAndFavorites : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserFavoriteArtists_UserId",
                table: "UserFavoriteArtists");

            migrationBuilder.DropIndex(
                name: "IX_ArtistMoods_ArtistId",
                table: "ArtistMoods");

            migrationBuilder.CreateIndex(
                name: "IX_UserFavoriteArtists_UserId_ArtistId",
                table: "UserFavoriteArtists",
                columns: new[] { "UserId", "ArtistId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ArtistMoods_ArtistId_MoodId",
                table: "ArtistMoods",
                columns: new[] { "ArtistId", "MoodId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserFavoriteArtists_UserId_ArtistId",
                table: "UserFavoriteArtists");

            migrationBuilder.DropIndex(
                name: "IX_ArtistMoods_ArtistId_MoodId",
                table: "ArtistMoods");

            migrationBuilder.CreateIndex(
                name: "IX_UserFavoriteArtists_UserId",
                table: "UserFavoriteArtists",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ArtistMoods_ArtistId",
                table: "ArtistMoods",
                column: "ArtistId");
        }
    }
}
