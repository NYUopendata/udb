using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class ForeignLanguageTeacherAndStudentJsonTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school15-json-" + Guid.NewGuid().ToString("N"));
    private (ForeignLanguageTeacherAndStudentWritePlan plan, ImportRequest request) Setup(string mode = "")
    { Directory.CreateDirectory(dir); string P(string name) => Path.Combine(dir, name); foreach (var n in new[] { "original.xlsx", "normalized.xlsx", "manifest.json" }) File.WriteAllText(P(n), "unchanged"); var output = mode switch { "original" => P("original.xlsx"), "normalized" => P("normalized.xlsx"), "manifest" => P("manifest.json"), _ => P("new.json") }; if (mode == "existing") File.WriteAllText(output, "keep"); if (mode == "symlink") File.CreateSymbolicLink(output, P("original.xlsx")); return (new(true, P("original.xlsx"), [new(0, "HEDB", "M", "U", "理工大數據", "03143040", "SYS", "英語", 1, 2, 3, 4, 5, 6, "Y", "N", "Robot", 1)], []), new(P("normalized.xlsx"), null, true, "json", P("manifest.json"), ReportPersistenceTarget.Json, output)); }
    [Fact]
    public void Json_contains_eighteen_plan_fields_and_no_database_side_effects()
    { var s = Setup(); var result = new JsonForeignLanguageTeacherAndStudentPersistence().Commit(s.plan, s.request); Assert.True(File.Exists(s.request.OutputPath)); Assert.False(result.HasDatabaseSideEffects); Assert.Equal(0, result.CommittedRowCount); using var json = JsonDocument.Parse(File.ReadAllText(s.request.OutputPath!)); var row = json.RootElement.GetProperty("writePlan").GetProperty("rows")[0]; Assert.Equal(18, row.EnumerateObject().Count()); Assert.Equal(0, row.GetProperty("rptSeq").GetInt32()); Assert.Equal("理工大數據", row.GetProperty("teachingUnitChineseName").GetString()); Assert.False(row.TryGetProperty("businessKey", out _)); Assert.False(row.TryGetProperty("trxDate", out _)); }
    [Theory]
    [InlineData("original")]
    [InlineData("normalized")]
    [InlineData("manifest")]
    [InlineData("existing")]
    [InlineData("symlink")]
    public void Output_input_collisions_and_existing_files_are_preserved(string mode)
    { var s = Setup(mode); var before = File.ReadAllBytes(s.request.OutputPath!); Assert.Throws<AccountingImportException>(() => new JsonForeignLanguageTeacherAndStudentPersistence().Commit(s.plan, s.request)); Assert.Equal(before, File.ReadAllBytes(s.request.OutputPath!)); }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Json_requires_preview_and_output(bool preview)
    { var s = Setup(); if (preview) s = s with { request = s.request with { OutputPath = null } }; else s = s with { plan = s.plan with { DryRun = false } }; Assert.Throws<AccountingImportException>(() => new JsonForeignLanguageTeacherAndStudentPersistence().Commit(s.plan, s.request)); }
    public void Dispose() { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
}
