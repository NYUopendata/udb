using System.Reflection;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatDropOutStudentStatisticsRoleTests
{
    [Fact]
    public void Rules_preserve_source_department_gender_grain()
        => Assert.Single(Rules(Source()).Rows);

    [Fact]
    public void Shape_batch_owns_derived_university_target_collection()
        => Assert.NotNull(typeof(StatDropOutStudentStatisticsBatch).GetProperty("UniversityRows"));

    [Fact]
    public void Report_only_parser_has_no_extra_public_entry()
        => Assert.Null(typeof(StatDropOutStudentStatisticsImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.StatDropOutStudentStatisticsValueParser"));

    [Fact]
    public void Period_resolver_depends_only_on_query_service()
    {
        var dependency = Assert.Single(Assert.Single(typeof(DapperStatDropOutStudentStatisticsPeriodKeyResolver).GetConstructors()).GetParameters()).ParameterType;
        Assert.True(dependency.IsInterface && dependency.Name.EndsWith("QueryService", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(false, "DEPARTMENT_ID")]
    [InlineData(false, "COUNT")]
    [InlineData(false, "IDENTITY_STATUS")]
    [InlineData(true, "COUNT")]
    public void Persistence_model_expresses_production_nullable_fields(bool university, string field)
    {
        var type = university ? typeof(StatUniversityDropOutStudentStatisticsDataModel) : typeof(StatDropOutStudentStatisticsDataModel);
        Assert.Equal(NullabilityState.Nullable, new NullabilityInfoContext().Create(type.GetProperty(field)!).ReadState);
    }

    [Fact]
    public void Bad_subtotal_still_fails_before_missing_period()
    {
        var source = Source();
        var map = StatDropOutStudentStatisticsHeaderMapBuilder.Build(source.Headers);
        var cells = source.Rows[0].Cells.ToArray();
        cells[map[StatDropOutStudentStatisticsField.DropOutTotal]] = "1";
        source = source with { Rows = [new(6, cells)] };
        var error = Assert.Throws<StatDropOutStudentStatisticsImportException>(() => new StatDropOutStudentStatisticsApplyBusinessRulesStage(new University(), new Period(fail: true)).Execute(
            new StatDropOutStudentStatisticsValidateStage().Execute(source)));
        Assert.Equal("DropOutTotalMismatch", Assert.Single(error.Issues).Code);
    }

    [Fact]
    public void Unknown_school_skips_numeric_after_required_cells_are_read()
    {
        var source = Source();
        var map = StatDropOutStudentStatisticsHeaderMapBuilder.Build(source.Headers);
        var cells = source.Rows[0].Cells.ToArray();
        cells[map[StatDropOutStudentStatisticsField.StudentTotal]] = "invalid";
        source = source with { Rows = [new(6, cells)] };
        var stage = new StatDropOutStudentStatisticsApplyBusinessRulesStage(new University(false), new Period());
        Assert.Empty(stage.Execute(new StatDropOutStudentStatisticsValidateStage().Execute(source)).Rows);
        cells[map[StatDropOutStudentStatisticsField.DepartmentId]] = "";
        source = source with { Rows = [new(6, cells)] };
        Assert.Equal("MissingCellValue", Assert.Single(Assert.Throws<StatDropOutStudentStatisticsImportException>(() => stage.Execute(
            new StatDropOutStudentStatisticsValidateStage().Execute(source))).Issues).Code);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DataTable_count_is_nullable_as_production_DDL(bool university)
    {
        var table = university ? StatDropOutStudentStatisticsDataTables.CreateUniversity([]) : StatDropOutStudentStatisticsDataTables.CreateDetail([]);
        Assert.True(table.Columns["COUNT"]!.AllowDBNull);
    }

    [Fact]
    public void DataTable_detail_identity_is_nullable_as_production_DDL()
        => Assert.True(StatDropOutStudentStatisticsDataTables.CreateDetail([]).Columns["IDENTITY_STATUS"]!.AllowDBNull);

    [Fact]
    public void Subtotal_overflow_is_reported_by_the_original_business_issue()
    {
        var source = Source();
        var map = StatDropOutStudentStatisticsHeaderMapBuilder.Build(source.Headers);
        var cells = source.Rows[0].Cells.ToArray();
        cells[map[StatDropOutStudentStatisticsField.SelfWork]] = int.MaxValue.ToString();
        cells[map[StatDropOutStudentStatisticsField.OrderedStudies]] = int.MaxValue.ToString();
        cells[map[StatDropOutStudentStatisticsField.StudentInitiatedSubtotal]] = int.MaxValue.ToString();
        cells[map[StatDropOutStudentStatisticsField.UniversityOrderedSubtotal]] = int.MaxValue.ToString();
        cells[map[StatDropOutStudentStatisticsField.DropOutTotal]] = "-2";
        source = source with { Rows = [new(6, cells)] };
        var error = Assert.Throws<StatDropOutStudentStatisticsImportException>(() => Rules(source));
        Assert.Equal("DropOutTotalMismatch", Assert.Single(error.Issues).Code);
    }

    [Fact]
    public void Typed_shape_preserves_every_factor_status_zero_and_source_order()
    {
        StatDropOutStudentStatisticsField[] fields = [StatDropOutStudentStatisticsField.StudentTotal, StatDropOutStudentStatisticsField.SelfExpectation, StatDropOutStudentStatisticsField.SelfPregnant, StatDropOutStudentStatisticsField.SelfParental, StatDropOutStudentStatisticsField.SelfInjuries, StatDropOutStudentStatisticsField.SelfEconomy, StatDropOutStudentStatisticsField.SelfWork, StatDropOutStudentStatisticsField.SelfOther, StatDropOutStudentStatisticsField.OrderedStudies, StatDropOutStudentStatisticsField.OrderedConduct, StatDropOutStudentStatisticsField.OrderedOverdue, StatDropOutStudentStatisticsField.OrderedResumed, StatDropOutStudentStatisticsField.OrderedOther];
        var first = TypedRow(9, 0, "UNI-Z");
        var measures = first.Measures.ToDictionary(x => x.Key, x => x.Value);
        for (var i = 0; i < fields.Length; i++) measures[fields[i]] = i;
        first = first with { Measures = measures };
        var second = TypedRow(10, 0, "UNI-A");
        var batch = new StatDropOutStudentStatisticsShapeTargetStage().Execute(new([first, second], "Legacy"));
        Assert.Equal(13 * 2, batch.Rows.Count);
        Assert.All(batch.Rows.Take(13), r => Assert.Equal(9, r.SourceRowNumber));
        Assert.All(batch.Rows.Skip(13), r => Assert.Equal(10, r.SourceRowNumber));
        Assert.Equal(new[] { "-", "L001", "L002", "L003", "L004", "L005", "L006", "L007", "L008", "L009", "L010", "L011", "L012" }, batch.Rows.Take(13).Select(r => r.Factor));
        Assert.Equal(Enumerable.Range(0, 13), batch.Rows.Take(13).Select(r => r.Count));
        Assert.All(batch.Rows.Skip(13), r => Assert.Equal(0, r.Count));
        Assert.Equal("Normal", batch.Rows[0].IdentityStatus);
        Assert.Equal("-", batch.Rows[0].DropoutStatus);
        Assert.All(batch.Rows.Skip(1).Take(13 - 1), r => Assert.Equal("DropOut", r.IdentityStatus));
        Assert.All(batch.Rows.Skip(1).Take(7), r => Assert.Equal("StudentInitiatedSuspend", r.DropoutStatus));
        Assert.All(batch.Rows.Skip(7 + 1).Take(13 - 7 - 1), r => Assert.Equal("UniversityOrderedSuspend", r.DropoutStatus));
        Assert.All(batch.UniversityRows.Take(13), r => Assert.Equal("UNI-A", r.UniversityKey));
        Assert.All(batch.UniversityRows.Skip(13), r => Assert.Equal("UNI-Z", r.UniversityKey));
    }

    [Fact]
    public void Shape_aggregates_departments_and_classes_but_keeps_gender_and_period_separate()
    {
        var first = TypedRow(6, 4);
        var second = TypedRow(7, 6) with { DepartmentId = "OTHER", Class = "Other class" };
        var third = TypedRow(8, 20) with { Gender = "Male" };
        var fourth = TypedRow(9, 30) with { PeriodKey = "OTHER-PERIOD" };
        var batch = new StatDropOutStudentStatisticsShapeTargetStage().Execute(new([first, second, third, fourth], "Legacy"));
        Assert.Equal(13 * 4, batch.Rows.Count);
        Assert.Equal(13 * 3, batch.UniversityRows.Count);
        Assert.Equal(10, batch.UniversityRows.Single(r => r.IdentityStatus == "Normal" && r.Gender == "Female" && r.PeriodKey == first.PeriodKey).Count);
        Assert.Equal(20, batch.UniversityRows.Single(r => r.IdentityStatus == "Normal" && r.Gender == "Male").Count);
        Assert.Equal(30, batch.UniversityRows.Single(r => r.IdentityStatus == "Normal" && r.PeriodKey == "OTHER-PERIOD").Count);
    }

    [Theory]
    [InlineData(int.MaxValue, 1)]
    [InlineData(int.MinValue, -1)]
    public void Shape_rejects_both_summary_Int32_bounds(int first, int second)
    {
        var error = Assert.Throws<StatDropOutStudentStatisticsImportException>(() => new StatDropOutStudentStatisticsShapeTargetStage().Execute(new([TypedRow(6, first), TypedRow(7, second)], "Legacy")));
        var issue = Assert.Single(error.Issues);
        Assert.Equal("SummaryCountOutOfRange", issue.Code);
        Assert.Equal("Count", issue.Field);
        Assert.Equal(6, issue.SourceRowNumber);
    }

    [Fact]
    public void Shape_keeps_signed_counts_and_long_cancellation()
    {
        var stage = new StatDropOutStudentStatisticsShapeTargetStage();
        var negative = stage.Execute(new([TypedRow(6, -5)], "Legacy"));
        Assert.Equal(-5, negative.UniversityRows.Single(r => r.IdentityStatus == "Normal").Count);
        var cancelled = stage.Execute(new([TypedRow(6, int.MaxValue), TypedRow(7, int.MaxValue), TypedRow(8, -int.MaxValue)], "Legacy"));
        Assert.Equal(int.MaxValue, cancelled.UniversityRows.Single(r => r.IdentityStatus == "Normal").Count);
    }

    [Fact]
    public void Reason_subtotal_uses_long_and_keeps_legal_cancellation()
    {
        var source = Source();
        var map = StatDropOutStudentStatisticsHeaderMapBuilder.Build(source.Headers);
        var cells = source.Rows[0].Cells.ToArray();
        cells[map[StatDropOutStudentStatisticsField.SelfExpectation]] = int.MaxValue.ToString();
        cells[map[StatDropOutStudentStatisticsField.SelfPregnant]] = int.MaxValue.ToString();
        cells[map[StatDropOutStudentStatisticsField.SelfParental]] = (-int.MaxValue).ToString();
        cells[map[StatDropOutStudentStatisticsField.StudentInitiatedSubtotal]] = int.MaxValue.ToString();
        cells[map[StatDropOutStudentStatisticsField.DropOutTotal]] = int.MaxValue.ToString();
        var accepted = Assert.Single(Rules(source with { Rows = [new(6, cells)] }).Rows);
        Assert.Equal(int.MaxValue, accepted.Measures[StatDropOutStudentStatisticsField.StudentInitiatedSubtotal]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Period_missing_key_preserves_row_field_and_issue(string? key)
    {
        var error = Assert.Throws<StatDropOutStudentStatisticsImportException>(() => new DapperStatDropOutStudentStatisticsPeriodKeyResolver(new Query(key)).Resolve("113", "2", 42));
        var issue = Assert.Single(error.Issues);
        Assert.Equal("PeriodLookupNotFound", issue.Code);
        Assert.Equal(42, issue.SourceRowNumber);
        Assert.Equal("Semester", issue.Field);
    }

    [Fact]
    public void Period_query_retains_parameters_padding_and_unavailable_issue()
    {
        var query = new Query("  PERIOD-113-2  ");
        Assert.Equal("PERIOD-113-2", new DapperStatDropOutStudentStatisticsPeriodKeyResolver(query).Resolve("113", "2", 42));
        Assert.Equal(("113", "2"), query.Parameters);
        var error = Assert.Throws<StatDropOutStudentStatisticsImportException>(() => new DapperStatDropOutStudentStatisticsPeriodKeyResolver(new Query(null, true)).Resolve("113", "2", 42));
        Assert.Equal("PeriodLookupUnavailable", Assert.Single(error.Issues).Code);
        Assert.Equal("Semester", error.Issues[0].Field);
        Assert.Equal(42, error.Issues[0].SourceRowNumber);
    }

    private sealed class Query(string? key, bool fail = false) : IStatDropOutStudentStatisticsPeriodQueryService
    {
        public (string, string)? Parameters { get; private set; }
        public StatDropOutStudentStatisticsPeriodKeyDto? GetPeriodKey(string year, string semester)
        {
            Parameters = (year, semester);
            if (fail) throw new InvalidOperationException("Unavailable query");
            return key is null ? null : new(key);
        }
    }

    private static StatDropOutStudentStatisticsRuledRow TypedRow(int number, int count, string university = "UNI-A")
    {
        var measures = Enum.GetValues<StatDropOutStudentStatisticsField>().ToDictionary(f => f, _ => 0);
        measures[StatDropOutStudentStatisticsField.StudentTotal] = count;
        return new(number, "113", "2", "0001", university, "01111001", "教育學系", "B", "D", "Female", null, "PERIOD-113-2", measures);
    }

    private static StatDropOutStudentStatisticsBusinessRulesResult Rules(StatDropOutStudentStatisticsSourceWorkbook source)
        => new StatDropOutStudentStatisticsApplyBusinessRulesStage(new University(), new Period()).Execute(new StatDropOutStudentStatisticsValidateStage().Execute(source));

    private static StatDropOutStudentStatisticsSourceWorkbook Source()
    {
        var headers = Headers();
        var map = StatDropOutStudentStatisticsHeaderMapBuilder.Build(headers);
        var cells = Enumerable.Repeat("0", headers.Length).ToArray();
        cells[map[StatDropOutStudentStatisticsField.Year]] = "113";
        if (map.TryGetValue(StatDropOutStudentStatisticsField.Semester, out var semester)) cells[semester] = "2";
        cells[map[StatDropOutStudentStatisticsField.UniversityId]] = "0001";
        cells[map[StatDropOutStudentStatisticsField.DepartmentId]] = "01111001";
        cells[map[StatDropOutStudentStatisticsField.DepartmentName]] = "統計與數據科學研究所";
        cells[map[StatDropOutStudentStatisticsField.Level]] = "B";
        cells[map[StatDropOutStudentStatisticsField.Dns]] = "D";
        cells[map[StatDropOutStudentStatisticsField.Gender]] = "女";
        cells[map[StatDropOutStudentStatisticsField.StudentTotal]] = "49";
        return new("source.xlsx", "學14", headers, [new(6, cells)], "importexcel_flat_headers");
    }

    private sealed class University(bool found = true) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";
        public string Resolve(string universityId, int sourceRowNumber) => found ? "UNI-" + universityId : "";
    }
    private sealed class Period(bool fail = false) : IStatDropOutStudentStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber)
            => fail ? throw new StatDropOutStudentStatisticsImportException([new("PeriodLookupNotFound", "Missing period", sourceRowNumber, "Semester")]) : $"PERIOD-{year}-{semester}";
    }
    private static string[] Headers()
        =>
        [
            "學年度",
            "學期",
            "設立別",
            "學校類別",
            "學校名稱",
            "科系名稱",
            "班次",
            "日間/進修",
            "等級別",
            "性別",
            "學生總人數",
            "學期間退學人數總計",
            "學生自請退學小計",
            "學生自請退學原因就讀學校、科系不符期待",
            "學生自請退學原因懷孕",
            "學生自請退學原因育嬰",
            "學生自請退學原因傷病",
            "學生自請退學原因經濟困難",
            "學生自請退學原因工作",
            "學生自請退學原因其他(不含死亡)",
            "學校勒令退學小計",
            "學校勒令退學原因成績不佳或曠課時數過多",
            "學校勒令退學原因操行成績低於標準",
            "學校勒令退學原因逾期未註冊",
            "學校勒令退學原因休學逾期未復學",
            "學校勒令退學原因其他(不含開除學籍及死亡)",
            "學校代碼",
            "科系代碼",
        ];


}
