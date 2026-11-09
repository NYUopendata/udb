using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Research;
using NSubstitute;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class IndustryResearchNegativeWarningTests
{
    private static readonly string[] Headers = ["年度", "學校代碼", "學校名稱", "代表單位", "全校總經費",
        "政府部門資助產學合作計畫", "政府部門資助產學合作基礎/環境建構之補助計畫", "政府部門資助學術研究計畫", "政府部門資助委訓計畫", "政府部門資助其他計畫",
        "企業部門資助產學合作計畫", "企業部門資助產學合作基礎/環境建構之補助計畫", "企業部門資助委訓計畫",
        "其他單位資助產學合作計畫", "其他單位資助產學合作基礎/環境建構之補助計畫", "其他單位資助委訓計畫"];

    [Theory]
    [InlineData("-1.5", -2)]
    [InlineData("(1,234.5)", -1235)]
    public void Negative_metrics_emit_complete_located_warning_rows_and_keep_all_twelve_amounts(string raw, int expected)
    {
        using var fixture = new Fixture(raw);
        var outcome = fixture.Import();
        Assert.True(outcome.Success);
        Assert.Equal(12, outcome.PreparedRowCount);
        Assert.Equal(2, outcome.Warnings.Count);
        var warning = outcome.Warnings[0];
        Assert.Equal("NegativeAmount", warning.Code);
        Assert.Equal(fixture.Path, warning.SourcePath);
        Assert.Equal("原始研1", warning.SourceSheet);
        Assert.Equal(fixture.Path, warning.NormalizedPath);
        Assert.Equal("研1", warning.NormalizedSheet);
        Assert.Equal(2, warning.SourceRow); // Physical normalized row; never claimed to be raw row 7.
        Assert.Equal(new[] { 7 }, warning.DeclaredSourceRows);
        Assert.Equal("manifest-declared", warning.RowMappingEvidence);
        Assert.Equal("0001", warning.UniversityCode);
        Assert.Equal("學校", warning.UniversityName);
        Assert.Equal(114, warning.Year);
        Assert.Equal(Headers[4], warning.Field);
        Assert.Equal(raw, warning.RawValue);
        Assert.Equal(expected, warning.Amount);
        Assert.Equal("T", warning.FundCategory);
        Assert.Equal("N", warning.ProjectCategory);
        Assert.Equal("G", outcome.Warnings[1].FundCategory);
        Assert.Equal("A", outcome.Warnings[1].ProjectCategory);
        Assert.Equal(Headers, warning.NormalizedHeaders);
        Assert.Equal(fixture.Row, warning.NormalizedValues);
        using var artifact = JsonDocument.Parse(File.ReadAllText(fixture.Output));
        var plan = artifact.RootElement.GetProperty("writePlan");
        Assert.Equal(2, plan.GetProperty("Warnings").GetArrayLength());
        Assert.Equal(expected, plan.GetProperty("Rows")[0].GetProperty("NT").GetDecimal());
        Assert.Equal(-3, plan.GetProperty("Rows")[1].GetProperty("NT").GetDecimal());
        Assert.Equal(16, plan.GetProperty("Warnings")[0].GetProperty("NormalizedValues").GetArrayLength());
        var serialized = JsonSerializer.Serialize(outcome, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        using var result = JsonDocument.Parse(serialized);
        Assert.Equal(2, result.RootElement.GetProperty("warnings").GetArrayLength());
        Assert.False(outcome.Persistence!.HasDatabaseSideEffects);
    }

    [Theory]
    [InlineData("shape")]
    [InlineData("commit")]
    public void Already_detected_negative_warnings_survive_later_failure(string failure)
    {
        using var fixture = new Fixture(failure == "shape" ? "-999999999999.5" : "-2");
        var persistence = Substitute.For<IIndustryResearchPersistence>();
        persistence.Commit(Arg.Any<IndustryResearchWritePlan>(), Arg.Any<ImportRequest>())
            .Returns(_ => throw new AccountingImportException([new("CommitRejected", "simulated failure", null, null)]));
        var outcome = fixture.Import(persistence);
        Assert.False(outcome.Success);
        Assert.Null(outcome.Persistence);
        Assert.Equal(2, outcome.Warnings.Count);
        Assert.Equal(failure == "shape" ? "AmountOutOfRange" : "CommitRejected", Assert.Single(outcome.Issues).Code);
        if (failure == "shape") persistence.DidNotReceiveWithAnyArgs().Commit(default!, default!);
    }

    [Fact]
    public void Explicit_declared_mapping_preserves_all_source_row_references()
    {
        using var fixture = new Fixture("-2", new { kind = "explicit", rows = new[] { new { outputRow = 2, sourceRows = new[] { 7, 9 } } } });
        var warning = Assert.Single(fixture.Import().Warnings, w => w.Field == Headers[4]);
        Assert.Equal(new[] { 7, 9 }, warning.DeclaredSourceRows);
        Assert.Equal("manifest-declared", warning.RowMappingEvidence);
    }

    [Fact]
    public void Missing_mapping_does_not_invent_original_source_row()
    {
        using var fixture = new Fixture("-2", new { kind = "unknown" });
        var warning = Assert.Single(fixture.Import().Warnings, w => w.Field == Headers[4]);
        Assert.Empty(warning.DeclaredSourceRows);
        Assert.Equal("unavailable", warning.RowMappingEvidence);
        Assert.Equal(2, warning.SourceRow);
    }

    [Theory]
    [InlineData("-0.4", 0, 0)]
    [InlineData("-0.5", -1, 1)]
    [InlineData("0", 0, 0)]
    [InlineData("2", 2, 0)]
    public void Warning_predicate_uses_legacy_rounded_value(string raw, int expected, int count)
    {
        using var fixture = new Fixture(raw, secondary: "0");
        var outcome = fixture.Import();
        Assert.True(outcome.Success);
        Assert.Equal(count, outcome.Warnings.Count);
        using var artifact = JsonDocument.Parse(File.ReadAllText(fixture.Output));
        Assert.Equal(expected, artifact.RootElement.GetProperty("writePlan").GetProperty("Rows")[0].GetProperty("NT").GetDecimal());
    }

    [Fact]
    public void Reusing_importer_does_not_leak_negative_warnings_into_next_batch()
    {
        using var first = new Fixture("-2");
        using var second = new Fixture("0", secondary: "0");
        var importer = new IndustryResearchImporter(Substitute.For<IUniversityQueryService>(), new JsonIndustryResearchPersistence());
        var negative = importer.Import(first.Request);
        var clean = importer.Import(second.Request);
        Assert.True(negative.Success);
        Assert.Equal(2, negative.Warnings.Count);
        Assert.True(clean.Success);
        Assert.Empty(clean.Warnings);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-7)]
    public void Invalid_declared_original_row_is_rejected_before_reference_lookup(int sourceRow)
    {
        using var fixture = new Fixture("-2", new { kind = "explicit", rows = new[] { new { outputRow = 2, sourceRows = new[] { sourceRow } } } });
        var query = Substitute.For<IUniversityQueryService>();
        var outcome = new IndustryResearchImporter(query, new JsonIndustryResearchPersistence()).Import(fixture.Request);
        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "InvalidSourceManifest");
        query.DidNotReceiveWithAnyArgs().GetUniversityKey(default!);
        Assert.False(File.Exists(fixture.Output));
    }

    private sealed class Fixture : IDisposable
    {
        private readonly CultureInfo previous = CultureInfo.CurrentCulture;
        public string Path { get; }
        public string Output => Path + ".output.json";
        public string[] Row { get; }
        public ImportRequest Request { get; }
        public Fixture(string amount, object? mapping = null, string secondary = "-3")
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("zh-TW");
            Row = ["114", "0001", "學校", "本校", amount, secondary, .. Enumerable.Repeat("0", 10)];
            Path = TestWorkbookFactory.CreateWorkbook("高教-研1.xlsx", "研1", [Headers, Row]);
            var hash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path))).ToLowerInvariant();
            File.WriteAllText(Path + ".manifest.json", JsonSerializer.Serialize(new
            {
                sourcePath = Path, sourceSha256 = hash, outputSha256 = hash, sourceSheet = "原始研1",
                sourceRowMapping = mapping ?? new { kind = "contiguous", outputStartRow = 2, sourceStartRow = 7, count = 1 }
            }));
            Request = new(Path, "研1", true, "json", Path + ".manifest.json", ReportPersistenceTarget.Json, Output);
        }
        public IndustryResearchOutcome Import(IIndustryResearchPersistence? persistence = null)
            => new IndustryResearchImporter(Substitute.For<IUniversityQueryService>(), persistence ?? new JsonIndustryResearchPersistence()).Import(Request);
        public void Dispose()
        {
            CultureInfo.CurrentCulture = previous;
            Directory.Delete(System.IO.Path.GetDirectoryName(Path)!, true);
        }
    }
}
