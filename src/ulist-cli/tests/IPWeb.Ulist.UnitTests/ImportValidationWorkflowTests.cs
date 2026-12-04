using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Validation;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Cli;
using IPWeb.Ulist.Infrastructure;
using NSubstitute;
using Xunit;

namespace IPWeb.Ulist.UnitTests;

public sealed class ImportValidationWorkflowTests
{
    [Fact]
    public async Task PrepareReadsEachSnapshotOnce_AndReportAccountsForEverySource()
    {
        var package = ImportProjectionTests.ValidFixture();
        var baseline = ImportCandidateTests.Campuses(package);
        var campusSource = package.Tables.Single(t => t.Schema.Name == "校區").Rows.Single();
        var query = Substitute.For<IImportReferenceQueryService>();
        query.ReadAsync(package.Scope, Arg.Any<CancellationToken>()).Returns(ImportCandidateTests.References());
        var campusQuery = Substitute.For<ICampusQueryService>();
        campusQuery.ReadPublishedSecondAsync(Arg.Any<CampusQueryScope>(), Arg.Any<CancellationToken>()).Returns(baseline.Baseline with
        {
            Rows = [new("TVEDB", "0001", campusSource["校區名稱"], campusSource["地址"], "Y", "school", "campus")]
        });
        var urls = Substitute.For<IUrlAccessibilityProbe>();
        urls.CheckAsync(Arg.Any<Uri>(), Arg.Any<CancellationToken>()).Returns(
            new UrlProbeResult(IPWeb.Ulist.Domain.Rules.UrlCheckStatus.Accessible, "http://synthetic.test/", 200, null, DateTimeOffset.UnixEpoch));
        var prepared = await new PrepareImportService(query, campusQuery, new ImportStorageContract(), urls)
            .ExecuteAsync(package, DateTimeOffset.UnixEpoch, new(), []);
        await query.Received(1).ReadAsync(package.Scope, Arg.Any<CancellationToken>());
        await campusQuery.Received(1).ReadPublishedSecondAsync(Arg.Any<CampusQueryScope>(), Arg.Any<CancellationToken>());
        Assert.Equal(3, prepared.UrlInspection!.Rows.Count);
        var folder = Path.Combine(Path.GetTempPath(), "ulist-report-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            new ImportResultWriter().WriteValidation(prepared, folder);
            Assert.Throws<IOException>(() => new ImportResultWriter().WriteValidation(prepared, folder));
            using var document = SpreadsheetDocument.Open(Path.Combine(folder, "import-result.xlsx"), false);
            Assert.Empty(new OpenXmlValidator().Validate(document));
            var workbook = document.WorkbookPart!;
            var sheets = workbook.Workbook!.Sheets!.Elements<Sheet>().ToArray();
            Assert.Equal(new[] { "Summary", "Accepted", "Excluded", "Rejected", "Issues", "UrlChecks" }, sheets.Select(s => s.Name!.Value));
            var dispositionRows = sheets.Where(s => s.Name!.Value is "Accepted" or "Excluded" or "Rejected")
                .SelectMany(s => ((WorksheetPart)workbook.GetPartById(s.Id!)).Worksheet!.Descendants<Row>().Skip(1)).ToArray();
            Assert.Equal(package.Origins.Count, dispositionRows.Length);
            Assert.All(workbook.WorksheetParts.SelectMany(p => p.Worksheet!.Descendants<Cell>()), c =>
            { Assert.Equal(CellValues.InlineString, c.DataType!.Value); Assert.Null(c.CellFormula); });
            using var receipt = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "import-result.json")));
            Assert.False(receipt.RootElement.GetProperty("Committed").GetBoolean());
            if (!OperatingSystem.IsWindows()) Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute, File.GetUnixFileMode(folder));
        }
        finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
    }
    [Fact]
    public void WrongInputScopeStopsBeforeDatabaseAccessAndDoesNotLeakConnection()
    {
        var fixture = Path.Combine(AppContext.BaseDirectory, "Fixtures", "standard-package");
        using var output = new StringWriter(); using var error = new StringWriter();
        var result = CliHost.Run(["import", "--mode", "validate", "--input", Path.Combine(fixture, "standard.xlsx"),
            "--manifest", Path.Combine(fixture, "manifest.json"), "--year", "113", "--section", "third", "--source", "TVEDB",
            "--connection-env", "MISSING_TEST_CONNECTION", "--result-dir", Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))], output, error);
        Assert.Equal(3, result);
        Assert.Contains("ImportValidationRejected", output.ToString());
        Assert.DoesNotContain("MISSING_TEST_CONNECTION", output.ToString());
    }
}
