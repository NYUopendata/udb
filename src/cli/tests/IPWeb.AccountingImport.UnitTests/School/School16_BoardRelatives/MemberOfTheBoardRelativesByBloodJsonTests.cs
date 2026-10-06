using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class MemberOfTheBoardRelativesByBloodJsonTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school16-json-" + Guid.NewGuid().ToString("N"));
    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public void Json_nine_fields_local_preview_and_empty_plan_are_valid(int count) { Directory.CreateDirectory(dir); var path = Path.Combine(dir, "out.json"); var result = new JsonMemberOfTheBoardRelativesByBloodPersistence().Commit(MemberOfTheBoardRelativesByBloodPersistenceTests.Plan(count) with { DryRun = true }, MemberOfTheBoardRelativesByBloodPersistenceTests.Request() with { Target = ReportPersistenceTarget.Json, DryRun = true, OutputPath = path }); Assert.True(File.Exists(path)); using var d = JsonDocument.Parse(File.ReadAllText(path)); var rows = d.RootElement.GetProperty("writePlan").GetProperty("rows"); Assert.Equal(count, rows.GetArrayLength()); if (count > 0) { Assert.Equal(9, rows[0].EnumerateObject().Count()); Assert.Equal(0, rows[0].GetProperty("rptSeq").GetInt32()); Assert.Equal("MOE", rows[0].GetProperty("dataSource").GetString()); Assert.False(rows[0].TryGetProperty("trxDate", out _)); } Assert.False(result.HasDatabaseSideEffects); }
    [Theory]
    [InlineData("existing")]
    [InlineData("input")]
    [InlineData("manifest")]
    [InlineData("missing")]
    [InlineData("target")]
    public void Json_write_requires_new_noninput_preview_target(string mode) { Directory.CreateDirectory(dir); var path = Path.Combine(dir, "out.json"); var q = MemberOfTheBoardRelativesByBloodPersistenceTests.Request() with { Target = ReportPersistenceTarget.Json, DryRun = true, OutputPath = path }; if (mode == "existing") File.WriteAllText(path, "sentinel"); if (mode == "input") q = q with { FilePath = path }; if (mode == "manifest") q = q with { SourceManifestPath = path }; if (mode == "missing") q = q with { OutputPath = null }; if (mode == "target") q = q with { Target = ReportPersistenceTarget.Mssql }; Assert.Throws<AccountingImportException>(() => new JsonMemberOfTheBoardRelativesByBloodPersistence().Commit(MemberOfTheBoardRelativesByBloodPersistenceTests.Plan() with { DryRun = true }, q)); if (mode == "existing") Assert.Equal("sentinel", File.ReadAllText(path)); }
    public void Dispose() { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
}
