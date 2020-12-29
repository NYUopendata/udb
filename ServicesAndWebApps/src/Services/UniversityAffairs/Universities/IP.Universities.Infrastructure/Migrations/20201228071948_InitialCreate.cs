using Microsoft.EntityFrameworkCore.Migrations;

namespace IP.Universities.Infrastructure.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "UniversityAffairs");

            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EducationSystem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationSystem", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Information",
                schema: "UniversityAffairs",
                columns: table => new
                {
                    StatId = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(800)", maxLength: 800, nullable: false),
                    Url = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Information", x => x.StatId);
                });

            migrationBuilder.CreateTable(
                name: "UniversityState",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UniversityState", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Universities",
                schema: "UniversityAffairs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UniversityKey = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    EducationSystemId = table.Column<int>(type: "int", nullable: false),
                    ParentId = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    ExternalId = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    StatId = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    ChtName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    EngName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    _StateId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Universities", x => x.Id);
                    table.UniqueConstraint("AK_Universities_StatId", x => x.StatId);
                    table.ForeignKey(
                        name: "FK_Universities_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Universities_EducationSystem_EducationSystemId",
                        column: x => x.EducationSystemId,
                        principalTable: "EducationSystem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Universities_Information_StatId",
                        column: x => x.StatId,
                        principalSchema: "UniversityAffairs",
                        principalTable: "Information",
                        principalColumn: "StatId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Universities_UniversityState__StateId",
                        column: x => x._StateId,
                        principalTable: "UniversityState",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                schema: "UniversityAffairs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UniversityStatId = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    LocationType = table.Column<int>(type: "int", maxLength: 1, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CityName = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    ZipCode = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Distinct = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DetailAddress = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    IsOfficialLetterAddress = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Locations_Universities_UniversityStatId",
                        column: x => x.UniversityStatId,
                        principalSchema: "UniversityAffairs",
                        principalTable: "Universities",
                        principalColumn: "StatId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Locations_UniversityStatId",
                schema: "UniversityAffairs",
                table: "Locations",
                column: "UniversityStatId");

            migrationBuilder.CreateIndex(
                name: "IX_Universities__StateId",
                schema: "UniversityAffairs",
                table: "Universities",
                column: "_StateId");

            migrationBuilder.CreateIndex(
                name: "IX_Universities_CategoryId",
                schema: "UniversityAffairs",
                table: "Universities",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Universities_EducationSystemId",
                schema: "UniversityAffairs",
                table: "Universities",
                column: "EducationSystemId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Locations",
                schema: "UniversityAffairs");

            migrationBuilder.DropTable(
                name: "Universities",
                schema: "UniversityAffairs");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "EducationSystem");

            migrationBuilder.DropTable(
                name: "Information",
                schema: "UniversityAffairs");

            migrationBuilder.DropTable(
                name: "UniversityState");
        }
    }
}
