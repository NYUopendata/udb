using System.Reflection;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatSuspendStudentStatisticsRoleTests
{
    [Fact]
    public void Rules_preserve_source_department_gender_grain()
        => Assert.Single(Rules(Source()).Rows);

    [Fact]
    public void Shape_batch_owns_derived_university_target_collection()
        => Assert.NotNull(typeof(StatSuspendStudentStatisticsBatch).GetProperty("UniversityRows"));

    [Fact]
    public void Report_only_parser_has_no_extra_public_entry()
        => Assert.Null(typeof(StatSuspendStudentStatisticsImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.StatSuspendStudentStatisticsValueParser"));

    [Fact]
    public void Period_resolver_depends_only_on_query_service()
    {
        var dependency = Assert.Single(Assert.Single(typeof(DapperStatSuspendStudentStatisticsPeriodKeyResolver).GetConstructors()).GetParameters()).ParameterType;
        Assert.True(dependency.IsInterface && dependency.Name.EndsWith("QueryService", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(false, "DEPARTMENT_ID")]
    [InlineData(false, "COUNT")]
    [InlineData(false, "IDENTITY_STATUS")]
    [InlineData(true, "COUNT")]
    public void Persistence_model_expresses_production_nullable_fields(bool university, string field)
    {
        var type = university ? typeof(StatUniversitySuspendStudentStatisticsDataModel) : typeof(StatSuspendStudentStatisticsDataModel);
        Assert.Equal(NullabilityState.Nullable, new NullabilityInfoContext().Create(type.GetProperty(field)!).ReadState);
    }

    [Fact]
    public void Bad_subtotal_still_fails_before_missing_period()
    {
        var source = Source();
        var map = StatSuspendStudentStatisticsHeaderMapBuilder.Build(source.Headers);
        var cells = source.Rows[0].Cells.ToArray();
        cells[map[StatSuspendStudentStatisticsField.SuspendTotal]] = "1";
        source = source with { Rows = [new(6, cells)] };
        var error = Assert.Throws<StatSuspendStudentStatisticsImportException>(() => new StatSuspendStudentStatisticsApplyBusinessRulesStage(new University(), new Period(fail: true)).Execute(
            new StatSuspendStudentStatisticsValidateStage().Execute(source)));
        Assert.Equal("SuspendTotalMismatch", Assert.Single(error.Issues).Code);
    }

    [Fact]
    public void Unknown_school_skips_numeric_after_required_cells_are_read()
    {
        var source = Source();
        var map = StatSuspendStudentStatisticsHeaderMapBuilder.Build(source.Headers);
        var cells = source.Rows[0].Cells.ToArray();
        cells[map[StatSuspendStudentStatisticsField.StudentTotal]] = "invalid";
        source = source with { Rows = [new(6, cells)] };
        var stage = new StatSuspendStudentStatisticsApplyBusinessRulesStage(new University(false), new Period());
        Assert.Empty(stage.Execute(new StatSuspendStudentStatisticsValidateStage().Execute(source)).Rows);
        cells[map[StatSuspendStudentStatisticsField.DepartmentId]] = "";
        source = source with { Rows = [new(6, cells)] };
        Assert.Equal("MissingCellValue", Assert.Single(Assert.Throws<StatSuspendStudentStatisticsImportException>(() => stage.Execute(
            new StatSuspendStudentStatisticsValidateStage().Execute(source))).Issues).Code);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DataTable_count_is_nullable_as_production_DDL(bool university)
    {
        var table = university ? StatSuspendStudentStatisticsDataTables.CreateUniversity([]) : StatSuspendStudentStatisticsDataTables.CreateDetail([]);
        Assert.True(table.Columns["COUNT"]!.AllowDBNull);
    }

    [Fact]
    public void DataTable_detail_identity_is_nullable_as_production_DDL()
        => Assert.True(StatSuspendStudentStatisticsDataTables.CreateDetail([]).Columns["IDENTITY_STATUS"]!.AllowDBNull);

    [Fact]
    public void Subtotal_overflow_is_reported_by_the_original_business_issue()
    {
        var source = Source();
        var map = StatSuspendStudentStatisticsHeaderMapBuilder.Build(source.Headers);
        var cells = source.Rows[0].Cells.ToArray();
        cells[map[StatSuspendStudentStatisticsField.SelfWork]] = int.MaxValue.ToString();
        cells[map[StatSuspendStudentStatisticsField.SelfOther]] = int.MaxValue.ToString();
        cells[map[StatSuspendStudentStatisticsField.SuspendTotal]] = "-2";
        source = source with { Rows = [new(6, cells)] };
        var error = Assert.Throws<StatSuspendStudentStatisticsImportException>(() => Rules(source));
        Assert.Equal("SuspendTotalMismatch", Assert.Single(error.Issues).Code);
    }

    [Fact]
    public void Typed_shape_preserves_every_factor_status_zero_and_source_order()
    {
        StatSuspendStudentStatisticsField[] fields = [StatSuspendStudentStatisticsField.StudentTotal, StatSuspendStudentStatisticsField.SelfInjuries, StatSuspendStudentStatisticsField.SelfEconomy, StatSuspendStudentStatisticsField.SelfExpectation, StatSuspendStudentStatisticsField.SelfStudies, StatSuspendStudentStatisticsField.SelfWork, StatSuspendStudentStatisticsField.SelfPregnant, StatSuspendStudentStatisticsField.SelfParental, StatSuspendStudentStatisticsField.SelfConscript, StatSuspendStudentStatisticsField.SelfAbroad, StatSuspendStudentStatisticsField.SelfDissertation, StatSuspendStudentStatisticsField.SelfEnvironment, StatSuspendStudentStatisticsField.SelfFamily, StatSuspendStudentStatisticsField.SelfExam, StatSuspendStudentStatisticsField.SelfOther, StatSuspendStudentStatisticsField.OrderedViolate, StatSuspendStudentStatisticsField.OrderedOther];
        var first = TypedRow(9, 0, "UNI-Z");
        var measures = first.Measures.ToDictionary(x => x.Key, x => x.Value);
        for (var i = 0; i < fields.Length; i++) measures[fields[i]] = i;
        first = first with { Measures = measures };
        var second = TypedRow(10, 0, "UNI-A");
        var batch = new StatSuspendStudentStatisticsShapeTargetStage().Execute(new([first, second], "Legacy"));
        Assert.Equal(17 * 2, batch.Rows.Count);
        Assert.All(batch.Rows.Take(17), r => Assert.Equal(9, r.SourceRowNumber));
        Assert.All(batch.Rows.Skip(17), r => Assert.Equal(10, r.SourceRowNumber));
        Assert.Equal(new[] { "-", "N001", "N002", "N003", "N004", "N005", "N006", "N007", "N008", "N009", "N010", "N011", "N012", "N013", "N014", "N015", "N014" }, batch.Rows.Take(17).Select(r => r.Factor));
        Assert.Equal(Enumerable.Range(0, 17), batch.Rows.Take(17).Select(r => r.Count));
        Assert.All(batch.Rows.Skip(17), r => Assert.Equal(0, r.Count));
        Assert.Equal("-", batch.Rows[0].Term);
        Assert.All(batch.Rows.Skip(1).Take(16), r => Assert.Equal("TOTAL", r.Term));
        Assert.Equal("Normal", batch.Rows[0].IdentityStatus);
        Assert.Equal("-", batch.Rows[0].SuspendStatus);
        Assert.All(batch.Rows.Skip(1).Take(17 - 1), r => Assert.Equal("Suspend", r.IdentityStatus));
        Assert.All(batch.Rows.Skip(1).Take(14), r => Assert.Equal("StudentInitiatedSuspend", r.SuspendStatus));
        Assert.All(batch.Rows.Skip(14 + 1).Take(17 - 14 - 1), r => Assert.Equal("UniversityOrderedSuspend", r.SuspendStatus));
        Assert.All(batch.UniversityRows.Take(17), r => Assert.Equal("UNI-A", r.UniversityKey));
        Assert.All(batch.UniversityRows.Skip(17), r => Assert.Equal("UNI-Z", r.UniversityKey));
    }

    [Fact]
    public void Shape_aggregates_departments_and_classes_but_keeps_gender_and_period_separate()
    {
        var first = TypedRow(6, 4);
        var second = TypedRow(7, 6) with { DepartmentId = "OTHER", Class = "Other class" };
        var third = TypedRow(8, 20) with { Gender = "Male" };
        var fourth = TypedRow(9, 30) with { PeriodKey = "OTHER-PERIOD" };
        var batch = new StatSuspendStudentStatisticsShapeTargetStage().Execute(new([first, second, third, fourth], "Legacy"));
        Assert.Equal(17 * 4, batch.Rows.Count);
        Assert.Equal(17 * 3, batch.UniversityRows.Count);
        Assert.Equal(10, batch.UniversityRows.Single(r => r.IdentityStatus == "Normal" && r.Gender == "Female" && r.PeriodKey == first.PeriodKey).Count);
        Assert.Equal(20, batch.UniversityRows.Single(r => r.IdentityStatus == "Normal" && r.Gender == "Male").Count);
        Assert.Equal(30, batch.UniversityRows.Single(r => r.IdentityStatus == "Normal" && r.PeriodKey == "OTHER-PERIOD").Count);
    }

    [Theory]
    [InlineData(int.MaxValue, 1)]
    [InlineData(int.MinValue, -1)]
    public void Shape_rejects_both_summary_Int32_bounds(int first, int second)
    {
        var error = Assert.Throws<StatSuspendStudentStatisticsImportException>(() => new StatSuspendStudentStatisticsShapeTargetStage().Execute(new([TypedRow(6, first), TypedRow(7, second)], "Legacy")));
        var issue = Assert.Single(error.Issues);
        Assert.Equal("SummaryCountOutOfRange", issue.Code);
        Assert.Equal("Count", issue.Field);
        Assert.Equal(6, issue.SourceRowNumber);
    }

    [Fact]
    public void Shape_keeps_signed_counts_and_long_cancellation()
    {
        var stage = new StatSuspendStudentStatisticsShapeTargetStage();
        var negative = stage.Execute(new([TypedRow(6, -5)], "Legacy"));
        Assert.Equal(-5, negative.UniversityRows.Single(r => r.IdentityStatus == "Normal").Count);
        var cancelled = stage.Execute(new([TypedRow(6, int.MaxValue), TypedRow(7, int.MaxValue), TypedRow(8, -int.MaxValue)], "Legacy"));
        Assert.Equal(int.MaxValue, cancelled.UniversityRows.Single(r => r.IdentityStatus == "Normal").Count);
    }

    [Fact]
    public void Reason_subtotal_uses_long_and_keeps_legal_cancellation()
    {
        var source = Source();
        var map = StatSuspendStudentStatisticsHeaderMapBuilder.Build(source.Headers);
        var cells = source.Rows[0].Cells.ToArray();
        cells[map[StatSuspendStudentStatisticsField.SelfInjuries]] = int.MaxValue.ToString();
        cells[map[StatSuspendStudentStatisticsField.SelfEconomy]] = int.MaxValue.ToString();
        cells[map[StatSuspendStudentStatisticsField.SelfExpectation]] = (-int.MaxValue).ToString();
        cells[map[StatSuspendStudentStatisticsField.SuspendTotal]] = int.MaxValue.ToString();
        var accepted = Assert.Single(Rules(source with { Rows = [new(6, cells)] }).Rows);
        Assert.Equal(int.MaxValue, accepted.Measures[StatSuspendStudentStatisticsField.SuspendTotal]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Period_missing_key_preserves_row_field_and_issue(string? key)
    {
        var error = Assert.Throws<StatSuspendStudentStatisticsImportException>(() => new DapperStatSuspendStudentStatisticsPeriodKeyResolver(new Query(key)).Resolve("113", "2", 42));
        var issue = Assert.Single(error.Issues);
        Assert.Equal("PeriodLookupNotFound", issue.Code);
        Assert.Equal(42, issue.SourceRowNumber);
        Assert.Equal("Semester", issue.Field);
    }

    [Fact]
    public void Period_query_retains_parameters_padding_and_unavailable_issue()
    {
        var query = new Query("  PERIOD-113-2  ");
        Assert.Equal("PERIOD-113-2", new DapperStatSuspendStudentStatisticsPeriodKeyResolver(query).Resolve("113", "2", 42));
        Assert.Equal(("113", "2"), query.Parameters);
        var error = Assert.Throws<StatSuspendStudentStatisticsImportException>(() => new DapperStatSuspendStudentStatisticsPeriodKeyResolver(new Query(null, true)).Resolve("113", "2", 42));
        Assert.Equal("PeriodLookupUnavailable", Assert.Single(error.Issues).Code);
        Assert.Equal("Semester", error.Issues[0].Field);
        Assert.Equal(42, error.Issues[0].SourceRowNumber);
    }

    private sealed class Query(string? key, bool fail = false) : IStatSuspendStudentStatisticsPeriodQueryService
    {
        public (string, string)? Parameters { get; private set; }
        public StatSuspendStudentStatisticsPeriodKeyDto? GetPeriodKey(string year, string semester)
        {
            Parameters = (year, semester);
            if (fail) throw new InvalidOperationException("Unavailable query");
            return key is null ? null : new(key);
        }
    }

    private static StatSuspendStudentStatisticsRuledRow TypedRow(int number, int count, string university = "UNI-A")
    {
        var measures = Enum.GetValues<StatSuspendStudentStatisticsField>().ToDictionary(f => f, _ => 0);
        measures[StatSuspendStudentStatisticsField.StudentTotal] = count;
        return new(number, "113", "2", "0001", university, "01111001", "教育學系", "B", "D", "Female", null, "PERIOD-113-2", measures);
    }

    private static StatSuspendStudentStatisticsBusinessRulesResult Rules(StatSuspendStudentStatisticsSourceWorkbook source)
        => new StatSuspendStudentStatisticsApplyBusinessRulesStage(new University(), new Period()).Execute(new StatSuspendStudentStatisticsValidateStage().Execute(source));

    private static StatSuspendStudentStatisticsSourceWorkbook Source()
    {
        var headers = Headers();
        var map = StatSuspendStudentStatisticsHeaderMapBuilder.Build(headers);
        var cells = Enumerable.Repeat("0", headers.Length).ToArray();
        cells[map[StatSuspendStudentStatisticsField.Year]] = "113";
        if (map.TryGetValue(StatSuspendStudentStatisticsField.Semester, out var semester)) cells[semester] = "2";
        cells[map[StatSuspendStudentStatisticsField.UniversityId]] = "0001";
        cells[map[StatSuspendStudentStatisticsField.DepartmentId]] = "01111001";
        cells[map[StatSuspendStudentStatisticsField.DepartmentName]] = "統計與數據科學研究所";
        cells[map[StatSuspendStudentStatisticsField.Level]] = "B";
        cells[map[StatSuspendStudentStatisticsField.Dns]] = "D";
        cells[map[StatSuspendStudentStatisticsField.Gender]] = "女";
        cells[map[StatSuspendStudentStatisticsField.StudentTotal]] = "49";
        return new("source.xlsx", "學13", headers, [new(6, cells)], "importexcel_flat_headers");
    }

    private sealed class University(bool found = true) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";
        public string Resolve(string universityId, int sourceRowNumber) => found ? "UNI-" + universityId : "";
    }
    private sealed class Period(bool fail = false) : IStatSuspendStudentStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber)
            => fail ? throw new StatSuspendStudentStatisticsImportException([new("PeriodLookupNotFound", "Missing period", sourceRowNumber, "Semester")]) : $"PERIOD-{year}-{semester}";
    }
    private static string[] Headers()
        =>
        [
            "學年度",
            "設立別",
            "學校類別",
            "學校名稱",
            "科系名稱",
            "日間/進修",
            "等級別",
            "性別",
            "學生總人數",
            "於學期底處於休學狀態之人數總計",
            "學生自請休學原因傷病",
            "學生自請休學原因經濟困難",
            "學生自請休學原因就讀學校、科系不符期待",
            "學生自請休學原因學業成績不佳",
            "學生自請休學原因工作",
            "學生自請休學原因懷孕",
            "學生自請休學原因育嬰",
            "學生自請休學原因兵役",
            "學生自請休學原因出國",
            "學生自請休學原因論文撰寫",
            "學生自請休學原因就學環境",
            "學生自請休學原因家務或家人照顧",
            "學生自請休學原因考試訓練",
            "學生自請休學原因其他",
            "學校勒令休學原因違反校規",
            "學校勒令休學原因其他",
            "學校代碼",
            "科系代碼",
        ];


}
