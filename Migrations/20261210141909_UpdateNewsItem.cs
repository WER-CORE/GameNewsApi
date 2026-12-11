using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameNewsApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNewsItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NameServer",
                table: "News",
                newName: "Category");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Category",
                table: "News",
                newName: "NameServer");
        }
    }
}
