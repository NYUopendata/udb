using System.Text.Json;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherClassHourJsonTests
{
    [Fact]
    public void Json_preview_records_source_hash_and_both_original_rows_without_database_write()
    {
        var folder = Directory.CreateTempSubdirectory("teacher-class-hour-json-").FullName;
        try
        {
            var path = Path.Combine(folder, "preview.json");
            var plan = Plan();
            Assert.Equal(0, new JsonTeacherClassHourPersistence(path).Commit(plan));
            Assert.True(File.Exists(path), "JSON preview artifact must be created.");
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            Assert.Equal(plan.SourceSha256, document.RootElement.GetProperty("sourceSha256").GetString());
            Assert.Equal(2, document.RootElement.GetProperty("rows").GetArrayLength());
            Assert.Equal(4935, document.RootElement.GetProperty("rows")[0].GetProperty("originalRowNumber").GetInt32());
            Assert.Equal(4943, document.RootElement.GetProperty("rows")[1].GetProperty("originalRowNumber").GetInt32());
        }
        finally { Directory.Delete(folder, true); }
    }

    [Fact]
    public void Existing_json_artifact_is_never_overwritten()
    {
        var folder = Directory.CreateTempSubdirectory("teacher-class-hour-json-").FullName;
        try
        {
            var path = Path.Combine(folder, "preview.json");
            File.WriteAllText(path, "keep");
            Assert.Throws<IOException>(() => new JsonTeacherClassHourPersistence(path).Commit(Plan()));
            Assert.Equal("keep", File.ReadAllText(path));
        }
        finally { Directory.Delete(folder, true); }
    }

    private static TeacherClassHourWritePlan Plan() => new("SIRD_TEACHER_STATISTICS", "114", "1", "HEDB", new string('a', 64),
        [new(4935, "114", "1", "HEDB", "0001", "某師", 0m, "N", "Newhire", "N"),
         new(4943, "114", "1", "HEDB", "0001", "某師", 0m, "N", "Newhire", "N")]);
}
