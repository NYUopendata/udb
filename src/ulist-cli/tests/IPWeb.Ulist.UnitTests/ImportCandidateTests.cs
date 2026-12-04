using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Xunit;

namespace IPWeb.Ulist.UnitTests;

public sealed class ImportCandidateTests
{
    private sealed class AcceptStorage : IImportStorageContract
    {
        public IReadOnlyList<CandidateStorageIssue> Validate(DatabaseCandidate candidate) => [];
    }
    internal static VerifiedImportPackage Fixture()
    {
        var root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "standard-package");
        using var manifest = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "manifest.json")));
        var m = manifest.RootElement;
        return new StandardImportPackageReader().Read(Path.Combine(root, "standard.xlsx"), Path.Combine(root, "manifest.json"),
            new(m.GetProperty("year").GetInt32(), m.GetProperty("semester").GetInt32(), m.GetProperty("section").GetString()!, m.GetProperty("batch_id").GetString()!));
    }
    internal static VerifiedImportPackage Change(VerifiedImportPackage p, string sheet, Dictionary<string, string?> changes)
        => p with { Tables = p.Tables.Select(t => t.Schema.Name != sheet ? t : new StandardSourceTable(t.Schema,
            t.Rows.Select(r => new StandardSourceRow(r.Schema, r.RowNumber,
                r.Schema.Headers.Select((h,i) => changes.TryGetValue(h, out var v) ? v : r.Values[i]))).ToArray())).ToArray() };
    internal static ImportReferenceSnapshot References() => new("000000000001", [new("000000000002", "B", "B")], [new("01", "臺北市")]);
    internal static CampusComparison Campuses(VerifiedImportPackage package)
    {
        var rows = package.Tables.Single(t => t.Schema.Name == "校區").Rows;
        return new(new(114, 1, "second", "000000000001", []), rows.Select(r =>
            new IPWeb.Ulist.Domain.Campuses.CampusDeliveryResult(
                new(r.SourceRowId, r.Provider, r.Text("校庫學校唯一識別碼"), r.Text("校區名稱"), r.Text("地址"), r["公函發送地"]),
                "Matched", "Y", "ExactMatch")).ToArray(), []);
    }
    [Fact]
    public void AllSourcesAreAccountedFor_AndRepeatedTeacherRowsHaveSeparateKeys()
    {
        var p = Fixture();
        var result = new ImportCandidatePlanner(new AcceptStorage()).Build(p, References(), Campuses(p), DateTimeOffset.UnixEpoch);
        Assert.Equal(p.Origins.Count, result.Dispositions.Count);
        var input = p.Tables.Single(t => t.Schema.Name == "系聘教師").Rows;
        var teachers = result.Candidates.Where(c => c.Table == "SYS_B_TEACHER" && input.Any(r => r.SourceRowId == c.SourceRowId)).ToArray();
        Assert.Equal(2, teachers.Length);
        Assert.NotEqual(teachers[0].Key, teachers[1].Key);
        Assert.Equal(teachers[0].Values["CUSTOMIEZ_TEACHER_ID"], teachers[1].Values["CUSTOMIEZ_TEACHER_ID"]);
        Assert.Single(result.Dispositions, d => d.Status == "RejectedNormalization");
        Assert.Contains(result.Candidates, c => c.Table == "SBR_IMPORT_ERROR");
        Assert.All(result.Candidates.Where(c => c.Table == "SBR_IMPORT_ERROR"), c => Assert.Equal("Y", c.Values["ACTIVE"]));
        Assert.All(result.Candidates.Where(c => c.Table != "SBR_IMPORT_ERROR"), c => Assert.Equal("N", c.Values["ACTIVE"]));
    }
    [Fact]
    public void MissingDurationRemainsNullInsteadOfBecomingZero()
    {
        var p = Fixture();
        var source = p.Tables.Single(t => t.Schema.Name == "學制").Rows.Single();
        Assert.Equal("-", source.Text("最高修業年限"));
        var result = new ImportCandidatePlanner(new AcceptStorage()).Build(p, References(), Campuses(p), DateTimeOffset.UnixEpoch);
        Assert.Null(Assert.Single(result.Candidates, c => c.SourceRowId == source.SourceRowId && c.Table == "SYS_B_DEP_DET").Values["MAX_REQUIRED_YEAR"]);
        Assert.DoesNotContain(result.Issues, i => i.SourceRowId == source.SourceRowId && i.Code == "StudyDuration.Format");
    }
    [Fact]
    public void ActingManagerOwnNameIsUsed_WhileSchoolPresidentRoleIsClassifiedBeforeValidation()
    {
        var p = Change(Fixture(), "行政主管", new() { ["是否代理"] = "是", ["職稱"] = "副校長" });
        var result = new ImportCandidatePlanner(new AcceptStorage()).Build(p, References(), Campuses(p), DateTimeOffset.UnixEpoch);
        var manager = p.Tables.Single(t => t.Schema.Name == "行政主管").Rows.Single();
        var row = Assert.Single(result.Candidates, c => c.SourceRowId == manager.SourceRowId && c.Table == "SYS_B_TEACHER");
        Assert.Equal("V_President", row.Values["TEACHER_TYPE"]);
        Assert.Contains(result.Issues, i => i.SourceRowId == manager.SourceRowId && i.LegacyForm == "U_MANAGER");
        Assert.Equal("Y", row.Values["IS_AGENT"]);
        Assert.Equal(row.Values["TEACHER_NAME"], row.Values["AGENT_NAME"]);
    }
}
