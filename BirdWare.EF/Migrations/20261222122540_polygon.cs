using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BirdWare.EF.Migrations
{
    /// <inheritdoc />
    public partial class PolygonMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SpHvorKanJegFindeResult");

            migrationBuilder.DropTable(
                name: "SpLokaliteterByLatLongResult");

            migrationBuilder.DropTable(
                name: "SpTripAnalysisResult");

            migrationBuilder.CreateTable(
                name: "Polygon",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Navn = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Polygon", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PolygonKoordinat",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PolygonId = table.Column<long>(type: "bigint", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PolygonKoordinat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PolygonKoordinat_Polygon_PolygonId",
                        column: x => x.PolygonId,
                        principalTable: "Polygon",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PolygonKoordinat_PolygonId",
                table: "PolygonKoordinat",
                column: "PolygonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PolygonKoordinat");

            migrationBuilder.DropTable(
                name: "Polygon");

            migrationBuilder.CreateTable(
                name: "SpHvorKanJegFindeResult",
                columns: table => new
                {
                    ArtId = table.Column<long>(type: "bigint", nullable: false),
                    ArtNavn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Distance = table.Column<double>(type: "float", nullable: false),
                    FamilieNavn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GruppeNavn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: true),
                    LokalitetNavn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "SpLokaliteterByLatLongResult",
                columns: table => new
                {
                    AntalTure = table.Column<int>(type: "int", nullable: false),
                    Distance = table.Column<double>(type: "float", nullable: false),
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Navn = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "SpTripAnalysisResult",
                columns: table => new
                {
                    AnalyseType = table.Column<int>(type: "int", nullable: false),
                    ArtId = table.Column<int>(type: "int", nullable: false),
                    ArtNavn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SU = table.Column<bool>(type: "bit", nullable: false),
                    Speciel = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                });
        }
    }
}
