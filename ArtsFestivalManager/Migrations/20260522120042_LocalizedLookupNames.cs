using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtsFestivalManager.Migrations
{
    /// <inheritdoc />
    public partial class LocalizedLookupNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "FestivalSections",
                newName: "NameRo");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "EventCategories",
                newName: "NameRo");

            migrationBuilder.AddColumn<string>(
                name: "NameEn",
                table: "FestivalSections",
                type: "character varying(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameEn",
                table: "EventCategories",
                type: "character varying(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NameEn",
                table: "FestivalSections");

            migrationBuilder.DropColumn(
                name: "NameEn",
                table: "EventCategories");

            migrationBuilder.RenameColumn(
                name: "NameRo",
                table: "FestivalSections",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "NameRo",
                table: "EventCategories",
                newName: "Name");
        }
    }
}
