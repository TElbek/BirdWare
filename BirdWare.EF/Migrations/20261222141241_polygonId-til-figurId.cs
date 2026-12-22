using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BirdWare.EF.Migrations
{
    /// <inheritdoc />
    public partial class polygonIdtilfigurId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FigurKoordinat_Figur_PolygonId",
                table: "FigurKoordinat");

            migrationBuilder.RenameColumn(
                name: "PolygonId",
                table: "FigurKoordinat",
                newName: "FigurId");

            migrationBuilder.RenameIndex(
                name: "IX_FigurKoordinat_PolygonId",
                table: "FigurKoordinat",
                newName: "IX_FigurKoordinat_FigurId");

            migrationBuilder.AddForeignKey(
                name: "FK_FigurKoordinat_Figur_FigurId",
                table: "FigurKoordinat",
                column: "FigurId",
                principalTable: "Figur",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FigurKoordinat_Figur_FigurId",
                table: "FigurKoordinat");

            migrationBuilder.RenameColumn(
                name: "FigurId",
                table: "FigurKoordinat",
                newName: "PolygonId");

            migrationBuilder.RenameIndex(
                name: "IX_FigurKoordinat_FigurId",
                table: "FigurKoordinat",
                newName: "IX_FigurKoordinat_PolygonId");

            migrationBuilder.AddForeignKey(
                name: "FK_FigurKoordinat_Figur_PolygonId",
                table: "FigurKoordinat",
                column: "PolygonId",
                principalTable: "Figur",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
