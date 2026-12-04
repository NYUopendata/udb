using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Domain.Rules;
using IPWeb.Ulist.Infrastructure;
namespace IPWeb.Ulist.UnitTests;

public sealed class ErrorReportPlannerTests
{
    private static (VerifiedImportPackage Package, ErrorReportSnapshot Snapshot) Fixture()
    {
        var schema = new StandardSheetSchema("學校", ["來源單位", "來源列識別碼", "校庫學校唯一識別碼", "學校中文名稱", "學校網址"], ["text", "text", "text", "text", "text"]);
        StandardSourceRow Row(string provider) => new(schema, provider == "HEDB" ? 2 : 3, [provider, provider + "-row", "same-school", "同名學校", "https://failed.test"]);
        var rows = new[] { Row("HEDB"), Row("TVEDB") };
        var scope = new ImportScope(114, 1, "third", "batch");
        var origins = rows.ToDictionary(r => r.SourceRowId, r => new SourceOrigin(r.SourceRowId, r.Provider, "input-" + r.Provider, "Sheet1", 4, "學校", r.RowNumber, "emitted", []));
        var package = new VerifiedImportPackage(scope, "manifest", "fingerprint", "semantic", [new(schema, rows)], origins, new Dictionary<string, string>());
        var sources = origins.Values.Select(o => new ErrorReportSource(o.SourceRowId, o.Provider, o.SourceId, o.SourceSheet, o.SourceRow, o.StandardSheet, o.StandardRow, "Rejected")).ToArray();
        var schools = rows.Select(r => new ErrorReportSchool(r.Provider + "-key", r.Provider, "same-school", "0001", "同名學校", r.Provider == "TVEDB" ? "Tech" : "reg")).ToArray();
        var issues = rows.Select(r => new CandidateIssue(r.SourceRowId, "UL-R26", "學校中文名稱", "文字問題", "Rejected")).ToArray();
        var url = new ImportUrlInspection(1, rows.Select(r => new ImportUrlCheck(r.SourceRowId, "學校網址", r["學校網址"], r["學校網址"], new(UrlCheckStatus.HttpError, r["學校網址"], 503, null, DateTimeOffset.UnixEpoch))).ToArray());
        var data = schools.Select(s => new ErrorReportDataRow(s.Provider, s.Key, "CollegeNotHaveManager", ["same-school", "0001", s.Name, "college", "院", "學院無任何學院主管", "來源"])).ToArray();
        return (package, new(new(scope, "all"), "fingerprint", "archive", ["HEDB", "TVEDB"], schools, sources, issues, data, url, "snapshot"));
    }

    [Fact]
    public void BothProvidersGetSchoolTotalInternalAndSupplementalFilesWithoutCrossingSameSchoolId()
    {
        var (package, snapshot) = Fixture();
        var plan = new ErrorReportPlanner().Build(snapshot, package);
        Assert.Equal(8, plan.Files.Count);
        foreach (var provider in new[] { "hedb", "tvedb" })
        {
            Assert.Contains(plan.Files, f => f.RelativePath == provider + "_total.xlsx");
            Assert.Contains(plan.Files, f => f.RelativePath == "internal/" + provider + ".xlsx");
            var supplement = Assert.Single(plan.Files, f => f.RelativePath == "supplemental/" + provider + ".xlsx");
            Assert.All(supplement.Sheets.SelectMany(s => s.Rows), r => Assert.Equal(provider.ToUpperInvariant(), r[1]));
            Assert.Equal(5, supplement.Sheets.Single(s => s.Definition.Id == "RejectedValues").Rows.Count);
            var external = Assert.Single(plan.Files, f => f.RelativePath.StartsWith(provider + "/", StringComparison.Ordinal));
            Assert.Contains(external.Sheets, s => s.Definition.Id == "UniversityWebAddressError");
            Assert.Contains(external.Sheets, s => s.Definition.Id == "CollegeNotHaveManager");
        }
    }

    [Fact]
    public void WrongPackageIncompleteUrlsAndMissingSourceCoordinatesFailBeforePublication()
    {
        var (package, snapshot) = Fixture(); var planner = new ErrorReportPlanner();
        Assert.Throws<ArgumentException>(() => planner.Build(snapshot, package with { ContentFingerprint = "other" }));
        Assert.Throws<ArgumentException>(() => planner.Build(snapshot with { Sources = snapshot.Sources.Take(1).ToArray() }, package));
        Assert.Throws<ArgumentException>(() => planner.Build(snapshot with { UrlInspection = null }, package));
        Assert.Throws<ArgumentException>(() => planner.Build(snapshot with { UrlInspection = new(0, []) }, package));
    }

    [Fact]
    public void SourceWithoutStandardRowIsExplicitlyUnavailableAndDoesNotBorrowAnotherRow()
    {
        var (package, snapshot) = Fixture();
        var origin = new SourceOrigin("lost", "TVEDB", "input", "Sheet1", 22, "學校", null, "rejected", []);
        var origins = package.Origins.ToDictionary(); origins.Add(origin.SourceRowId, origin);
        package = package with { Origins = origins };
        snapshot = snapshot with { Sources = [.. snapshot.Sources, new("lost", "TVEDB", "input", "Sheet1", 22, "學校", null, "RejectedNormalization")] };
        var file = new ErrorReportPlanner().Build(snapshot, package).Files.Single(f => f.RelativePath == "supplemental/tvedb.xlsx");
        var missing = Assert.Single(file.Sheets.Single(s => s.Definition.Id == "RejectedValues").Rows, r => r[0] == "lost");
        Assert.Equal("Unavailable", missing[10]); Assert.Null(missing[12]);
    }

    [Fact]
    public void MultiFileFailurePublishesNothingAndSuccessfulFilesContainLiteralValues()
    {
        var (package, snapshot) = Fixture(); var plan = new ErrorReportPlanner().Build(snapshot, package);
        var root = Path.Combine(Path.GetTempPath(), "ulist-report-plan-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(root);
        try
        {
            var bad = new ErrorReportFile("bad.xlsx", [new("UniversityWebAddressError", [new string?[] { new string('文', 32768), "", "", "", "", "", "" }])]);
            var destination = Path.Combine(root, "result");
            Assert.Throws<ArgumentException>(() => new ErrorReportArtifactWriter().Write(plan with { Files = [.. plan.Files, bad] }, destination));
            Assert.Empty(Directory.GetFileSystemEntries(root));
            new ErrorReportArtifactWriter().Write(plan, destination);
            Assert.Equal(8, Directory.GetFiles(destination, "*.xlsx", SearchOption.AllDirectories).Length);
            using var doc = SpreadsheetDocument.Open(Path.Combine(destination, "tvedb_total.xlsx"), false);
            Assert.Contains(doc.WorkbookPart!.WorksheetParts.SelectMany(p => p.Worksheet!.Descendants<Cell>()), c => c.InnerText == "同名學校");
            Assert.Throws<ArgumentException>(() => new ErrorReportArtifactWriter().Write(plan, destination));
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void CanNotImportReportsStayInternalWhileMissingManagerReportsReachSchoolAndTotal()
    {
        var (package, snapshot) = Fixture();
        string[] internalOnly = ["CanNotImportManager", "CanNotImportEduSystem", "CanNotImportTeacher"];
        string[] exported = ["DepartmentNotHaveManager", "CollegeNotHaveManager"];
        snapshot = snapshot with { Rows = snapshot.Schools.SelectMany(s => internalOnly.Concat(exported).Select(id =>
            new ErrorReportDataRow(s.Provider, s.Key, id, Enumerable.Repeat<string?>(s.Provider, ErrorReportCatalog.Get(id).Headers.Count).ToArray()))).ToArray() };
        var plan = new ErrorReportPlanner().Build(snapshot, package);
        foreach (var provider in new[] { "hedb", "tvedb" })
        {
            var school = Assert.Single(plan.Files, f => f.RelativePath.StartsWith(provider + "/", StringComparison.Ordinal));
            var total = Assert.Single(plan.Files, f => f.RelativePath == provider + "_total.xlsx");
            var internalFile = Assert.Single(plan.Files, f => f.RelativePath == "internal/" + provider + ".xlsx");
            foreach (var id in exported)
            {
                var row = Assert.Single(Assert.Single(school.Sheets, s => s.Definition.Id == id).Rows);
                Assert.All(row, v => Assert.Equal(provider.ToUpperInvariant(), v));
                Assert.Equal(row, Assert.Single(Assert.Single(total.Sheets, s => s.Definition.Id == id).Rows));
            }
            foreach (var id in internalOnly)
            {
                Assert.DoesNotContain(school.Sheets, s => s.Definition.Id == id);
                Assert.DoesNotContain(total.Sheets, s => s.Definition.Id == id);
                Assert.All(Assert.Single(Assert.Single(internalFile.Sheets, s => s.Definition.Id == id).Rows), v => Assert.Equal(provider.ToUpperInvariant(), v));
            }
        }
    }

    [Fact]
    public void ExcludedUrlDisappearsFromSchoolAndTotalButArchivedEvidenceRemains()
    {
        var (package, snapshot) = Fixture();
        snapshot = snapshot with { UrlReviews = [new("HEDB-row", "HEDB", "N")] };
        var plan = new ErrorReportPlanner().Build(snapshot, package);
        Assert.DoesNotContain(plan.Files.Single(f => f.RelativePath == "hedb_total.xlsx").Sheets, s => s.Definition.Id == "UniversityWebAddressError");
        Assert.DoesNotContain(plan.Files.Single(f => f.RelativePath.StartsWith("hedb/", StringComparison.Ordinal)).Sheets, s => s.Definition.Id == "UniversityWebAddressError");
        Assert.Contains(plan.Files.Single(f => f.RelativePath == "tvedb_total.xlsx").Sheets, s => s.Definition.Id == "UniversityWebAddressError");
        Assert.Single(plan.Files.Single(f => f.RelativePath == "supplemental/hedb.xlsx").Sheets.Single(s => s.Definition.Id == "ArchivedUrlChecks").Rows);
        Assert.Equal(2, plan.FailedUrls); // Historical checks remain unchanged.
    }

    [Fact]
    public void ReviewedProviderExportsExactlyItsYUrlsRegardlessOfArchivedReachability()
    {
        var (package, snapshot) = Fixture();
        // Archived check says the HEDB URL was reachable, but the review confirmed it as an error.
        var checks = snapshot.UrlInspection!.Rows.Select(u => u.SourceRowId == "HEDB-row"
            ? u with { Result = u.Result with { Status = UrlCheckStatus.Accessible, HttpStatus = 200 } } : u).ToArray();
        var reviewed = new ErrorReportPlanner().Build(snapshot with
        {
            UrlInspection = snapshot.UrlInspection with { Rows = checks },
            UrlReviews = [new("HEDB-row", "HEDB", "Y")],
        }, package);
        var hedb = Assert.Single(reviewed.Files.Single(f => f.RelativePath == "hedb_total.xlsx").Sheets, s => s.Definition.Id == "UniversityWebAddressError");
        Assert.Equal("https://failed.test", Assert.Single(hedb.Rows)[3]);
        Assert.Contains(reviewed.Files.Single(f => f.RelativePath == "tvedb_total.xlsx").Sheets, s => s.Definition.Id == "UniversityWebAddressError");

        // Reachable and unreviewed in a reviewed provider: not exported.
        var silent = new ErrorReportPlanner().Build(snapshot with
        {
            UrlInspection = snapshot.UrlInspection with { Rows = checks },
            UrlReviews = [new("HEDB-row", "HEDB", "N")],
        }, package);
        Assert.DoesNotContain(silent.Files.Single(f => f.RelativePath == "hedb_total.xlsx").Sheets, s => s.Definition.Id == "UniversityWebAddressError");
    }

    [Theory]
    [InlineData("HEDB-row", "TVEDB", "N")]
    [InlineData("missing", "HEDB", "N")]
    [InlineData("HEDB-row", "HEDB", "?")]
    public void InvalidOrCrossProviderUrlReviewIsRejected(string row, string provider, string active)
    {
        var (package, snapshot) = Fixture();
        Assert.Throws<ArgumentException>(() => new ErrorReportPlanner().Build(snapshot with { UrlReviews = [new(row, provider, active)] }, package));
        Assert.Throws<ArgumentException>(() => new ErrorReportPlanner().Build(snapshot with { UrlReviews = [new("HEDB-row", "HEDB", "Y"), new("HEDB-row", "HEDB", "N")] }, package));
    }
}
