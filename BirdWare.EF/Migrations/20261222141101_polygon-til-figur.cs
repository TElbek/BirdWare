using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BirdWare.EF.Migrations
{
    /// <inheritdoc />
    public partial class PolygontilfigurMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PolygonKoordinat_Polygon_PolygonId",
                table: "PolygonKoordinat");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PolygonKoordinat",
                table: "PolygonKoordinat");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Polygon",
                table: "Polygon");

            migrationBuilder.RenameTable(
                name: "PolygonKoordinat",
                newName: "FigurKoordinat");

            migrationBuilder.RenameTable(
                name: "Polygon",
                newName: "Figur");

            migrationBuilder.RenameIndex(
                name: "IX_PolygonKoordinat_PolygonId",
                table: "FigurKoordinat",
                newName: "IX_FigurKoordinat_PolygonId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FigurKoordinat",
                table: "FigurKoordinat",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Figur",
                table: "Figur",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FigurKoordinat_Figur_PolygonId",
                table: "FigurKoordinat",
                column: "PolygonId",
                principalTable: "Figur",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FigurKoordinat_Figur_PolygonId",
                table: "FigurKoordinat");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FigurKoordinat",
                table: "FigurKoordinat");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Figur",
                table: "Figur");

            migrationBuilder.RenameTable(
                name: "FigurKoordinat",
                newName: "PolygonKoordinat");

            migrationBuilder.RenameTable(
                name: "Figur",
                newName: "Polygon");

            migrationBuilder.RenameIndex(
                name: "IX_FigurKoordinat_PolygonId",
                table: "PolygonKoordinat",
                newName: "IX_PolygonKoordinat_PolygonId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PolygonKoordinat",
                table: "PolygonKoordinat",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Polygon",
                table: "Polygon",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PolygonKoordinat_Polygon_PolygonId",
                table: "PolygonKoordinat",
                column: "PolygonId",
                principalTable: "Polygon",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
