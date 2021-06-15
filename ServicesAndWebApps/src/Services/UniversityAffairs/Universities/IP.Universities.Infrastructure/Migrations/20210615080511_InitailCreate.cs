using Microsoft.EntityFrameworkCore.Migrations;

namespace IP.Universities.Infrastructure.Migrations
{
    public partial class InitailCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "UniversityAffairs");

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
                name: "Universities",
                schema: "UniversityAffairs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UniversityKey = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    ParentId = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    ExternalId = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    StatId = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    ChtName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    EngName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    EducationSystem = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    State = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Universities", x => new { x.Id, x.UniversityKey });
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
                    IsOfficialLetterAddress = table.Column<bool>(type: "bit", nullable: false),
                    UniversityId = table.Column<int>(type: "int", nullable: true),
                    University_universityKey = table.Column<string>(type: "nvarchar(12)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Locations_Universities_UniversityId_University_universityKey",
                        columns: x => new { x.UniversityId, x.University_universityKey },
                        principalSchema: "UniversityAffairs",
                        principalTable: "Universities",
                        principalColumns: new[] { "Id", "UniversityKey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Locations_UniversityId_University_universityKey",
                schema: "UniversityAffairs",
                table: "Locations",
                columns: new[] { "UniversityId", "University_universityKey" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Information",
                schema: "UniversityAffairs");

            migrationBuilder.DropTable(
                name: "Locations",
                schema: "UniversityAffairs");

            migrationBuilder.DropTable(
                name: "Universities",
                schema: "UniversityAffairs");
        }
    }
}
