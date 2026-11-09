using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatStudentEducationSystemPipelineTests
{
    [Fact]
    public void Graduate_import_uses_unique_education_system_lookup_when_dns_and_level_are_absent()
    {
        string[] headers =
        [
            "學年度", "學校代碼", "科系代碼", "科系名稱", "學制班別",
            "畢業生數-男", "畢業生數-女",
            "畢業生取得輔系資格人數-男", "畢業生取得輔系資格人數-女",
            "畢業生取得雙主修資格人數-男", "畢業生取得雙主修資格人數-女",
        ];
        var source = new StatStudentStatisticsSourceWorkbook(
            "source.xlsx",
            "學2-1",
            headers,
            [new StatStudentStatisticsWorksheetRow(8,
            ["114", "0001", "01111001", "系所", "學制名稱", "2", "3", "0", "0", "0", "0"])],
            "sidecar_flattened");
        var validated = new StatStudentStatisticsValidateStage().Execute(source);
        var lookup = new FakeEducationSystemResolver(new("D", "B"));
        var context = new StatStudentStatisticsSeedPipelineContext(new StatStudentStatisticsImportRequest(
            "source.xlsx",
            "學2-1",
            DryRun: true,
            OutputFormat: "json",
            DataSource: "TVEDB"));

        var result = new StatStudentStatisticsApplyBusinessRulesStage(
            new UniversityResolver(),
            new PeriodResolver(),
            context,
            lookup).Execute(validated);

        var ruled = Assert.Single(result.Rows);
        Assert.Equal("D", ruled.Dns);
        Assert.Equal("B", ruled.Level);
        Assert.Equal("TVEDB", result.DataSource);
        var batch = new StatStudentStatisticsShapeTargetStage().Execute(result);
        Assert.All(batch.Rows, row => Assert.Equal("TVEDB", row.DataSource));
        Assert.Equal(("學制名稱", 8, true, true),
            (lookup.Name, lookup.SourceRowNumber, lookup.RequireDns, lookup.RequireLevel));
    }

    [Theory]
    [InlineData(null, "STAT")]
    [InlineData("", "STAT")]
    [InlineData("stat", "STAT")]
    [InlineData("tvedb", "TVEDB")]
    [InlineData("HEDB", "HEDB")]
    public void Data_source_option_is_normalized_to_supported_values(string? input, string expected)
    {
        Assert.True(StatStudentDataSource.TryNormalize(input, out var actual));
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Unsupported_data_source_is_rejected()
    {
        Assert.False(StatStudentDataSource.TryNormalize("OTHER", out _));
    }

    [Fact]
    public void Suspend_shape_preserves_explicit_data_source()
    {
        var measures = Enum.GetValues<StatSuspendStudentStatisticsField>()
            .ToDictionary(field => field, _ => 0);
        var row = new StatSuspendStudentStatisticsRuledRow(
            8, "114", "2", "0001", "U1", "D1", "部門", "B", "D", "Male", null, "R1", measures);

        var batch = new StatSuspendStudentStatisticsShapeTargetStage().Execute(
            new StatSuspendStudentStatisticsBusinessRulesResult([row], "Test", "TVEDB"));

        Assert.All(batch.Rows, shaped => Assert.Equal("TVEDB", shaped.DataSource));
        Assert.All(batch.UniversityRows, shaped => Assert.Equal("TVEDB", shaped.DataSource));
    }

    [Fact]
    public void Dropout_shape_preserves_explicit_data_source()
    {
        var measures = Enum.GetValues<StatDropOutStudentStatisticsField>()
            .ToDictionary(field => field, _ => 0);
        var row = new StatDropOutStudentStatisticsRuledRow(
            8, "114", "2", "0001", "U1", "D1", "部門", "B", "D", "Male", null, "R1", measures);

        var batch = new StatDropOutStudentStatisticsShapeTargetStage().Execute(
            new StatDropOutStudentStatisticsBusinessRulesResult([row], "Test", "HEDB"));

        Assert.All(batch.Rows, shaped => Assert.Equal("HEDB", shaped.DataSource));
        Assert.All(batch.UniversityRows, shaped => Assert.Equal("HEDB", shaped.DataSource));
    }

    [Fact]
    public void Existing_direct_dns_and_level_values_do_not_call_the_lookup()
    {
        var lookup = new FakeEducationSystemResolver(new("LOOKUP-D", "LOOKUP-L"));

        var dimensions = StatStudentEducationSystemResolverSupport.ResolveDimensions(
            lookup, "DIRECT-D", "DIRECT-L", "學制名稱", 9);

        Assert.Equal(("DIRECT-D", "DIRECT-L"), dimensions);
        Assert.Null(lookup.Name);
    }

    private sealed class UniversityResolver : IUniversityKeyResolver
    {
        public string Mode => "Test";
        public string Resolve(string universityId, int sourceRowNumber) => "UNIVERSITY-KEY";
    }

    private sealed class PeriodResolver : IStatStudentStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber) => "REPORT-MASTER-KEY";
    }

    private sealed class FakeEducationSystemResolver(ResolvedStatStudentEducationSystem result)
        : IStatStudentEducationSystemResolver
    {
        public string Mode => "Test";
        public string? Name { get; private set; }
        public int SourceRowNumber { get; private set; }
        public bool RequireDns { get; private set; }
        public bool RequireLevel { get; private set; }

        public ResolvedStatStudentEducationSystem Resolve(
            string educationSystemName,
            int sourceRowNumber,
            bool requireDns = true,
            bool requireLevel = true)
        {
            Name = educationSystemName;
            SourceRowNumber = sourceRowNumber;
            RequireDns = requireDns;
            RequireLevel = requireLevel;
            return result;
        }
    }
}
