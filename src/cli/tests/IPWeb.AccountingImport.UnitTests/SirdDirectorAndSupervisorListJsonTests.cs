using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdDirectorAndSupervisorListJsonTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school13-json-" + Guid.NewGuid().ToString("N"));
    private (SirdDirectorAndSupervisorListWritePlan plan, ImportRequest request) Setup(string mode = "")
    { Directory.CreateDirectory(dir); string P(string name) => Path.Combine(dir, name); foreach (var n in new[] { "original.xlsx", "normalized.xlsx", "manifest.json" }) File.WriteAllText(P(n), "unchanged"); var output = mode switch { "original" => P("original.xlsx"), "normalized" => P("normalized.xlsx"), "manifest" => P("manifest.json"), _ => P("new.json") }; if (mode == "existing") File.WriteAllText(output, "keep"); if (mode == "symlink") File.CreateSymbolicLink(output, P("original.xlsx")); return (new(true, P("original.xlsx"), [new(0, "", 1, "114", "HEDB", "U", "法人", "Director", "Male", "姓名", "3", "2022/01/01", "2026/01/01", "Y", "N", "Robot", 1)], []), new(P("normalized.xlsx"), null, true, "json", P("manifest.json"), ReportPersistenceTarget.Json, output)); }
    [Fact]
    public void Json_contains_seventeen_plan_fields_and_no_database_side_effects()
    { var s = Setup(); var result = new JsonSirdDirectorAndSupervisorListPersistence().Commit(s.plan, s.request); Assert.True(File.Exists(s.request.OutputPath)); Assert.False(result.HasDatabaseSideEffects); Assert.Equal(0, result.CommittedRowCount); using var json = JsonDocument.Parse(File.ReadAllText(s.request.OutputPath!)); var row = json.RootElement.GetProperty("writePlan").GetProperty("rows")[0]; Assert.Equal(17, row.EnumerateObject().Count()); Assert.Equal(0, row.GetProperty("rptSeq").GetInt32()); Assert.Equal("Director", row.GetProperty("status").GetString()); Assert.False(row.TryGetProperty("trxDate", out _)); }
    [Theory]
    [InlineData("original")]
    [InlineData("normalized")]
    [InlineData("manifest")]
    [InlineData("existing")]
    [InlineData("symlink")]
    public void Output_input_collisions_and_existing_files_are_preserved(string mode)
    { var s = Setup(mode); var before = File.ReadAllBytes(s.request.OutputPath!); Assert.Throws<AccountingImportException>(() => new JsonSirdDirectorAndSupervisorListPersistence().Commit(s.plan, s.request)); Assert.Equal(before, File.ReadAllBytes(s.request.OutputPath!)); }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Json_requires_preview_and_output(bool preview)
    { var s = Setup(); if (preview) s = s with { request = s.request with { OutputPath = null } }; else s = s with { plan = s.plan with { DryRun = false } }; Assert.Throws<AccountingImportException>(() => new JsonSirdDirectorAndSupervisorListPersistence().Commit(s.plan, s.request)); }
    [Fact] public void Empty_json_plan_has_no_fake_row() { var s = Setup(); s = s with { plan = s.plan with { Rows = [] } }; var result = new JsonSirdDirectorAndSupervisorListPersistence().Commit(s.plan, s.request); Assert.True(File.Exists(s.request.OutputPath)); Assert.Equal(0, result.PreparedRowCount); using var json = JsonDocument.Parse(File.ReadAllText(s.request.OutputPath!)); Assert.Equal(0, json.RootElement.GetProperty("writePlan").GetProperty("rows").GetArrayLength()); }
    public void Dispose() { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
}
