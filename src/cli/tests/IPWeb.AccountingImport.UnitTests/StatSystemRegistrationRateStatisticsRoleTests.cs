using System.Data;
using System.Reflection;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatSystemRegistrationRateStatisticsRoleTests
{
    [Fact]
    public void Report_parser_is_private_to_Rules()
        => Assert.Null(typeof(StatSystemRegistrationRateStatisticsImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.StatSystemRegistrationRateStatisticsValueParser"));

    [Fact]
    public void Resolver_accepts_readonly_period_query_port()
    {
        var assembly = typeof(StatSystemRegistrationRateStatisticsImporter).Assembly;
        var port = assembly.GetType("IPWeb.AccountingImport.Cli.Queries.IStatSystemRegistrationRateStatisticsPeriodQueryService");
        Assert.NotNull(port);
        Assert.Contains(typeof(DapperStatSystemRegistrationRateStatisticsPeriodKeyResolver).GetConstructors().SelectMany(c => c.GetParameters()), p => p.ParameterType == port);
        foreach (var method in port.GetMethods())
        {
            Assert.Equal(port.Namespace, method.ReturnType.Namespace);
            Assert.All(method.ReturnType.GetProperties(), p => Assert.True(p.SetMethod is null || p.SetMethod.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(System.Runtime.CompilerServices.IsExternalInit))));
        }
    }

    [Fact]
    public void Rules_and_Shape_remain_legitimate_identity()
    {
        var rules = Rules();
        var batch = new StatSystemRegistrationRateStatisticsShapeTargetStage().Execute(rules);
        Assert.Single(rules.Rows);
        Assert.Same(rules.Rows, batch.Rows);
        Assert.Equal("UNI-0001", batch.Rows[0].UniversityKey);
    }

    [Theory]
    [InlineData("0", 0)] [InlineData("+0", 0)] [InlineData("0-", 0)]
    [InlineData("1.0", 1)] [InlineData("1+", 1)] [InlineData("1,%", 1)]
    [InlineData("2147483647.0", 2147483647)] [InlineData("", 0)]
    public void Original_count_forms_remain_valid(string raw, int expected)
        => Assert.Equal(expected, Rules(StatSystemRegistrationRateStatisticsField.AllowedStudent, raw).Rows[0].NewStudentAllowedCount);

    [Theory]
    [InlineData("2147483648")] [InlineData("2147483648.0")]
    [InlineData("-1")] [InlineData("1.1")] [InlineData("1e1")]
    public void Invalid_count_is_structured_with_original_row_field(string raw)
    {
        var issue = Assert.Single(Assert.Throws<StatSystemRegistrationRateStatisticsImportException>(() => Rules(StatSystemRegistrationRateStatisticsField.AllowedStudent, raw)).Issues);
        Assert.Equal(("InvalidCount", 17, "AllowedStudent"), (issue.Code, issue.SourceRowNumber, issue.Field));
    }

    [Theory]
    [InlineData("1000000")] [InlineData("1000000%")] [InlineData("1e6")]
    public void Percent_outside_decimal_capacity_is_structured(string raw)
    {
        var issue = Assert.Single(Assert.Throws<StatSystemRegistrationRateStatisticsImportException>(() => Rules(StatSystemRegistrationRateStatisticsField.RegisterPercent, raw)).Issues);
        Assert.Equal(("InvalidPercent", 17, "RegisterPercent"), (issue.Code, issue.SourceRowNumber, issue.Field));
    }

    [Fact]
    public void Original_percent_rounding_scientific_and_over_100_remain()
    {
        Assert.Equal(83.3333m, Rules(StatSystemRegistrationRateStatisticsField.RegisterPercent, "83.333333").Rows[0].RegisterPercent);
        Assert.Equal(120m, Rules(StatSystemRegistrationRateStatisticsField.RegisterPercent, "1.2e2%").Rows[0].RegisterPercent);
        Assert.Equal(999999.9999m, Rules(StatSystemRegistrationRateStatisticsField.RegisterPercent, "999999.9999").Rows[0].RegisterPercent);
    }

    [Fact]
    public void Rounded_boundary_carry_is_rejected()
        => Assert.Equal("InvalidPercent", Assert.Single(Assert.Throws<StatSystemRegistrationRateStatisticsImportException>(() => Rules(StatSystemRegistrationRateStatisticsField.RegisterPercent, "999999.99995")).Issues).Code);

    [Fact]
    public void Legal_rounded_boundary_is_accepted()
        => Assert.Equal(999999.9999m, Rules(StatSystemRegistrationRateStatisticsField.RegisterPercent, "999999.99994").Rows[0].RegisterPercent);

    [Theory]
    [InlineData("&#0;", "\0")] [InlineData("&#128;", "\u0080")]
    [InlineData("&#55296;", "&#55296;")] [InlineData("&#1114112;", "&#1114112;")]
    [InlineData("&#x1F600;", "😀")] [InlineData("&#X41;", "A")]
    public void Numeric_entity_decode_matches_original_scalar_policy(string raw, string expected)
        => Assert.Equal(expected, Rules(StatSystemRegistrationRateStatisticsField.Features, raw).Rows[0].Features);

    [Fact]
    public void Features_raw_limit_and_post_conversion_limit_are_distinct()
    {
        Assert.Equal(new string('X', 600), Rules(StatSystemRegistrationRateStatisticsField.Features, new string('X', 600)).Rows[0].Features);
        Assert.Equal("FieldTooLong", Assert.Single(Assert.Throws<StatSystemRegistrationRateStatisticsImportException>(() => Rules(StatSystemRegistrationRateStatisticsField.Features, new string('X', 600+1))).Issues).Code);
    }

    [Fact]
    public void Features_decode_numeric_entities_keep_named_and_original_quote_doubling()
        => Assert.Equal("數&reg; O''Brien", Rules(StatSystemRegistrationRateStatisticsField.Features, "&#x6578;&reg; O&#39;Brien").Rows[0].Features);

    [Fact]
    public void Features_validate_length_after_original_quote_doubling()
    {
        var issue = Assert.Single(Assert.Throws<StatSystemRegistrationRateStatisticsImportException>(() => Rules(StatSystemRegistrationRateStatisticsField.Features, new string('\'', 600))).Issues);
        Assert.Equal(("FieldTooLong", 17, "Features"), (issue.Code, issue.SourceRowNumber, issue.Field));
    }

    [Fact]
    public void School_skip_precedes_bad_numeric_value()
        => Assert.Empty(new StatSystemRegistrationRateStatisticsApplyBusinessRulesStage(new University(false), new Period()).Execute(Source(StatSystemRegistrationRateStatisticsField.RegisterPercent, "bad")).Rows);

    [Fact]
    public void Prepare_keeps_already_typed_percent_and_local_sequence()
    {
        var rules = Rules();
        var rows = new[] { rules.Rows[0] with { RegisterPercent = 83.333333m } };
        var plan = new StatSystemRegistrationRateStatisticsPrepareWriteStage().Execute(new(new(rows, "Legacy"), true));
        Assert.Equal(83.333333m, plan.Rows[0].RegisterPercent);
        Assert.Equal(0, plan.Rows[0].RptSeq);
    }

    [Fact]
    public void Persistence_derives_sequence_from_allocated_key_instead_of_batch_local_index()
    {
        var context = new Context();
        new SqlStatSystemRegistrationRateStatisticsPersistence(new Factory(context), new Sequence(101)).Commit(Plan(), new("in.xlsx", null, false, "json", StatSystemRegistrationRateStatisticsPersistenceTarget.Mssql));
        Assert.Equal(100, Assert.Single(context.Tables).Rows[0]["RPT_SEQ"]);
        Assert.Equal("000000000065", context.Tables[0].Rows[0]["SYSTEM_REGISTRATION_KEY"]);
        Assert.True(context.Committed);
    }

    [Theory]
    [InlineData(0L)] [InlineData(2147483649L)]
    public void Invalid_allocated_sequence_never_reaches_Bulk(long start)
    {
        var context = new Context();
        Action action = () => new SqlStatSystemRegistrationRateStatisticsPersistence(new Factory(context), new Sequence(start)).Commit(Plan(), new("in.xlsx", null, false, "json", StatSystemRegistrationRateStatisticsPersistenceTarget.Mssql));
        if (start == 0) Assert.Throws<InvalidOperationException>(action); else Assert.Throws<OverflowException>(action);
        Assert.Empty(context.Tables);
        Assert.False(context.Committed);
    }

    [Fact]
    public void Late_sequence_overflow_never_reaches_Bulk()
    {
        var context = new Context();
        var plan = Plan(); plan = plan with { Rows = [plan.Rows[0], plan.Rows[0] with { RptSeq = 1 }] };
        Assert.Throws<OverflowException>(() => new SqlStatSystemRegistrationRateStatisticsPersistence(new Factory(context), new Sequence(2147483648)).Commit(plan, new("in.xlsx", null, false, "json", StatSystemRegistrationRateStatisticsPersistenceTarget.Mssql)));
        Assert.Empty(context.Tables);
        Assert.False(context.Committed);
    }

    [Fact]
    public void Maximum_legal_sequence_and_late_materialization_guard()
    {
        var context = new Context();
        var plan = Plan();
        new SqlStatSystemRegistrationRateStatisticsPersistence(new Factory(context), new Sequence(2147483648)).Commit(plan, new("in.xlsx", null, false, "json", StatSystemRegistrationRateStatisticsPersistenceTarget.Mssql));
        Assert.Equal(int.MaxValue, context.Tables[0].Rows[0]["RPT_SEQ"]);
        context = new Context();
        plan = plan with { Rows = [plan.Rows[0], plan.Rows[0] with { RptSeq = 1, Features = new string('X', 600 + 1) }] };
        Assert.Throws<ArgumentException>(() => new SqlStatSystemRegistrationRateStatisticsPersistence(new Factory(context), new Sequence(1)).Commit(plan, new("in.xlsx", null, false, "json", StatSystemRegistrationRateStatisticsPersistenceTarget.Mssql)));
        Assert.Empty(context.Tables);
    }

    [Fact]
    public void Nullable_foreign_model_and_DBNull_match_DDL()
    {
        Assert.NotNull(Nullable.GetUnderlyingType(typeof(StatSystemRegistrationRateStatisticsDataModel).GetProperty("FOREIGN_REGISTER_COUNT")!.PropertyType));
        var args = typeof(StatSystemRegistrationRateStatisticsDataModel).GetConstructors()[0].GetParameters().Select(p => p.Name == "FOREIGN_REGISTER_COUNT" ? null : p.ParameterType == typeof(int) ? (object)0 : p.ParameterType == typeof(decimal) ? (object)0m : "X").ToArray();
        var model = (StatSystemRegistrationRateStatisticsDataModel)Activator.CreateInstance(typeof(StatSystemRegistrationRateStatisticsDataModel), args)!;
        Assert.Equal(DBNull.Value, StatSystemRegistrationRateStatisticsDataTable.Create([model]).Rows[0]["FOREIGN_REGISTER_COUNT"]);
    }

    internal static StatSystemRegistrationRateStatisticsBusinessRulesResult Rules(StatSystemRegistrationRateStatisticsField? field = null, string? value = null)
        => new StatSystemRegistrationRateStatisticsApplyBusinessRulesStage(new University(), new Period()).Execute(Source(field, value));
    private static StatSystemRegistrationRateStatisticsWritePlan Plan()
        => new StatSystemRegistrationRateStatisticsPrepareWriteStage().Execute(new(new StatSystemRegistrationRateStatisticsShapeTargetStage().Execute(Rules()), false));
    private static StatSystemRegistrationRateStatisticsValidatedSourceWorkbook Source(StatSystemRegistrationRateStatisticsField? changed = null, string? value = null)
    {
        var fields = Enum.GetValues<StatSystemRegistrationRateStatisticsField>();
        var cells = fields.Select(f => f.ToString() switch {
            "Year" => "114", "Semester" => "", "UniversityId" => "0001", "DepartmentId" => "D1", "DepartmentName" => "Ａ學系",
            "Dns" => "D", "Level" => "B", "Features" => "Feature", "Website" => "https://example.test", "Published" => "1", "RegisterPercent" => "83.333333", _ => "1" }).ToArray();
        if (changed is not null) cells[Array.IndexOf(fields, changed.Value)] = value!;
        return new(new("in.xlsx", "Sheet1", fields.Select(f => f.ToString()).ToArray(), [new(17, cells)], "flat"), fields.Select((f,i) => (f,i)).ToDictionary(x => x.f, x => x.i));
    }
    private sealed class University(bool found = true) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";
        public string Resolve(string id, int row) => found ? "UNI-" + id : string.Empty;
    }
    private sealed class Period : IStatSystemRegistrationRateStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int row) => "PERIOD-" + year + "-" + semester;
    }
    private sealed class Sequence(long start) : ISysSequenceService
    {
        public string[] GetsysKey(IAccountingDbContext context, string id, int count)
            => Enumerable.Range(0, count).Select(i => (start + i).ToString("X12")).ToArray();
    }
    private sealed class Factory(Context context) : IAccountingDbContextFactory
    {
        public IAccountingDbContext Create() => context;
    }
    private sealed class Context : IAccountingDbContext
    {
        public IDbConnection Connection => throw new NotSupportedException();
        public IDbTransaction Transaction => throw new NotSupportedException();
        public List<DataTable> Tables { get; } = [];
        public bool Committed { get; private set; }
        public void BulkInsert(DataTable table) => Tables.Add(table);
        public void Commit() => Committed = true;
        public void Dispose() { }
    }
}
