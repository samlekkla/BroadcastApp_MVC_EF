using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Broadcast_Socialmedia.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddedBroadcasts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Publised",
                table: "Broadcasts",
                newName: "Published");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Published",
                table: "Broadcasts",
                newName: "Publised");
        }
    }
}
