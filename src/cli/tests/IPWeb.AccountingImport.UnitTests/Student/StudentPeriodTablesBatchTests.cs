using System.Collections;
using System.Data;
using System.Reflection;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

/// <summary>
/// 同一範本的期別型學生類表（學26、學8、學9、學6）批次寫入：以反射建立計畫列，
/// 驗證已遷移時每列蓋同一批號、期別由 RPT_MST_KEY 解析，未遷移時照舊。（2026-11-23）
/// </summary>
public sealed class StudentPeriodTablesBatchTests : IDisposable
{
    public static TheoryData<string> Names => new()
    {
        "SirdDelayGraduationStatistics", "SirdContinuingEducationAndExchangeStudentsStatistics",
        "SirdStudySituationStatistics", "SirdJointDualDegreeStudentsStatistics", "StatStudentStatistics",
    };
    private static readonly Dictionary<string, string> Tables = new()
    {
        ["SirdDelayGraduationStatistics"] = "SIRD_DELAY_GRADUATION_STATISTICS",
        ["SirdContinuingEducationAndExchangeStudentsStatistics"] = "SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS",
        ["SirdStudySituationStatistics"] = "SIRD_STUDY_SITUATION_STATISTICS",
        ["SirdJointDualDegreeStudentsStatistics"] = "SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS",
        ["MoePartTimeStudentAssistant"] = "MOE_PART_TIME_STUDENT_ASSISTANT",
        ["MoePartTimeStudentAssistantImplementation"] = "MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION",
        ["MoePartTimeStudentAssistantAvgSalary"] = "MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY",
        ["SirdInternationalUniversityCooperation"] = "SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION",
        ["StatStudentStatistics"] = "STAT_STUDENT_STATISTICS",
    };
    public static TheoryData<string> YearNames => new() { "MoePartTimeStudentAssistant", "MoePartTimeStudentAssistantImplementation", "MoePartTimeStudentAssistantAvgSalary", "SirdInternationalUniversityCooperation" };
    private readonly string _manifest = Path.Combine(Path.GetTempPath(), $"student-period-{Guid.NewGuid():N}.manifest.json");
    public StudentPeriodTablesBatchTests() => File.WriteAllText(_manifest, """{"sourcePath":"/x/115【校庫】學生類2.xlsx","sourceSha256":"a4cb37ccea355427cc96d320651c710377c9aa23dd961ba88da1e41c3531392f"}""");
    public void Dispose() => File.Delete(_manifest);

    private static Type T(string name) => typeof(ISysSequenceService).Assembly.GetTypes().Concat(typeof(IPWeb.AccountingImport.Contracts.Student.SirdParticipationStatisticsImportRequest).Assembly.GetTypes())
        .Single(t => t.Name == name);
    private static object Value(ParameterInfo p, int seq) => p.Name switch
    {
        "RptSeq" => seq, "ReportMasterKey" => "PERIOD-114-1", "RptMstKey" => "PERIOD-114-1",
        "Year" => p.ParameterType == typeof(string) ? "114" : 114, "DataSource" => "HEDB", "DryRun" => false, "Rows" => null!,
        _ when p.ParameterType == typeof(string) => "X",
        _ when p.ParameterType == typeof(int) => 1,
        _ when p.ParameterType == typeof(decimal) => 1m,
        _ when p.ParameterType == typeof(bool) => false,
        _ when p.ParameterType.IsEnum => Enum.GetValues(p.ParameterType).GetValue(1)!,
        _ => p.HasDefaultValue ? p.DefaultValue! : (p.ParameterType.IsValueType ? Activator.CreateInstance(p.ParameterType)! : null!),
    };
    private (object Plan, object Request, string Table) Build(string name, int count)
    {
        var rowType = T(name + "WritePlanRow"); var planType = T(name + "WritePlan"); var reqType = T(name + "ImportRequest");
        var rowCtor = rowType.GetConstructors().Single();
        var rows = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(rowType))!;
        for (var i = 0; i < count; i++) rows.Add(rowCtor.Invoke(rowCtor.GetParameters().Select(p => Value(p, i)).ToArray()));
        var planCtor = planType.GetConstructors().Single();
        var table = Tables[name];
        var plan = planCtor.Invoke(planCtor.GetParameters().Select(p => p.Name == "Rows" ? rows : p.Name == "TableName" ? table : Value(p, 0)).ToArray());
        var reqCtor = reqType.GetConstructors().Single();
        var req = reqCtor.Invoke(reqCtor.GetParameters().Select(p => p.Name switch
        { "FilePath" => "in.xlsx", "SheetName" => null, "OutputFormat" => "json", "OutputPath" => null, "SourceManifestPath" => _manifest, _ => Value(p, 0) }).ToArray());
        return (plan, req, table);
    }
    private static (IAccountingDbContextFactory, IAccountingDbContext, ISysSequenceService, List<DataTable>) Infra()
    {
        var context = Substitute.For<IAccountingDbContext>(); var factory = Substitute.For<IAccountingDbContextFactory>(); var seq = Substitute.For<ISysSequenceService>();
        var connection = Substitute.For<IDbConnection>();
        connection.CreateCommand().Returns(_ => { var c = Substitute.For<IDbCommand>(); c.ExecuteScalar().Returns(0); return c; });
        context.Connection.Returns(connection); factory.Create().Returns(context);
        seq.GetsysKey(context, "SEQ_RPT", Arg.Any<int>()).Returns(c => Enumerable.Range(1, c.ArgAt<int>(2)).Select(i => i.ToString("X12")).ToArray());
        var tables = new List<DataTable>(); context.When(c => c.BulkInsert(Arg.Any<DataTable>())).Do(c => tables.Add(c.Arg<DataTable>().Copy()));
        return (factory, context, seq, tables);
    }
    private static void Commit(string name, IAccountingDbContextFactory f, ISysSequenceService s, IReportBatchService b, object plan, object req)
    {
        var p = Activator.CreateInstance(T("Sql" + name + "Persistence"), f, s, null, b)!;
        try { p.GetType().GetMethod("Commit")!.Invoke(p, [plan, req]); } catch (TargetInvocationException e) { throw e.InnerException!; }
    }

    /// <summary>未設定列範圍的批次服務（NSubstitute 對介面預設回傳空集合，須明確設為 null）。</summary>
    private static IReportBatchService NoScopeBatch()
    {
        var batch = Substitute.For<IReportBatchService>();
        batch.RowScope(Arg.Any<string>()).Returns((IReadOnlyCollection<string>?)null);
        return batch;
    }

    /// <summary>共用原始表（STAT_STUDENT_STATISTICS）：列範圍內走批次、全部在範圍外照舊寫入、混雜則在配號前拒絕。</summary>
    [Theory]
    [InlineData("inside")]
    [InlineData("outside")]
    [InlineData("mixed")]
    public void Shared_raw_table_row_scope_decides_batch_or_legacy(string mode)
    {
        const string name = "StatStudentStatistics";
        var (f, ctx, seq, tables) = Infra(); var batch = Substitute.For<IReportBatchService>();
        var (plan, req, table) = Build(name, 2);
        batch.HasBatchColumn(ctx, table).Returns(true);
        batch.ResolveReportPeriod(ctx, "PERIOD-114-1").Returns((114, (int?)1));
        batch.Begin(ctx, Arg.Any<ReportBatchStart>()).Returns(c => new ReportBatchHandle(2003, table, ["K"]));
        // Build 產生的 STATUS 皆為 "X"
        batch.RowScope(table).Returns(mode switch { "inside" => ["X", "Graduate"], "outside" => ["Graduate"], _ => (IReadOnlyCollection<string>)["X"] });
        if (mode == "mixed")
        {
            var rowsProp = plan.GetType().GetProperty("Rows")!;
            var rows = (IList)rowsProp.GetValue(plan)!;
            var first = rows[0]!; var withStatus = first.GetType().GetMethod("<Clone>$")!.Invoke(first, null)!;
            first.GetType().GetProperty("Status")!.SetValue(withStatus, "Graduate");
            rows.Add(withStatus);
            batch.RowScope(table).Returns(["Graduate"]);
            var ex = Assert.Throws<IPWeb.ReportImport.Cli.Accounting.AccountingImportException>(() => Commit(name, f, seq, batch, plan, req));
            Assert.Contains(ex.Issues, i => i.Code == "BatchScopeMixed");
            Assert.Empty(tables); seq.DidNotReceiveWithAnyArgs().GetsysKey(default!, default!, default);
            return;
        }
        Commit(name, f, seq, batch, plan, req);
        var written = Assert.Single(tables);
        if (mode == "inside") Assert.All(written.Rows.Cast<DataRow>(), r => Assert.Equal(2003L, r["BATCH_ID"]));
        else { Assert.False(written.Columns.Contains("BATCH_ID")); batch.DidNotReceiveWithAnyArgs().Begin(default!, default!); }
    }

    /// <summary>目標（審查 2026-11-24）：未遷移（無 BATCH_ID）時不做列範圍檢查，混雜 STATUS 仍照舊寫入。</summary>
    [Fact]
    public void Unmigrated_shared_raw_table_ignores_row_scope()
    {
        const string name = "StatStudentStatistics";
        var (f, ctx, seq, tables) = Infra(); var batch = Substitute.For<IReportBatchService>();
        var (plan, req, table) = Build(name, 1);
        var rows = (IList)plan.GetType().GetProperty("Rows")!.GetValue(plan)!;
        var first = rows[0]!; var other = first.GetType().GetMethod("<Clone>$")!.Invoke(first, null)!;
        first.GetType().GetProperty("Status")!.SetValue(other, "Graduate"); rows.Add(other);
        batch.RowScope(table).Returns(["Graduate"]);
        Commit(name, f, seq, batch, plan, req);
        Assert.False(Assert.Single(tables).Columns.Contains("BATCH_ID"));
    }

    /// <summary>目標：已遷移時每列蓋同一批號，期別取自 RPT_MST_KEY，Begin 早於寫入、Complete 早於提交。</summary>
    [Theory, MemberData(nameof(Names))]
    public void Migrated_table_stamps_batch_with_report_period(string name)
    {
        var (f, ctx, seq, tables) = Infra(); var batch = NoScopeBatch();
        var (plan, req, table) = Build(name, 2);
        batch.HasBatchColumn(ctx, table).Returns(true);
        batch.ResolveReportPeriod(ctx, "PERIOD-114-1").Returns((114, (int?)1));
        batch.Begin(ctx, Arg.Any<ReportBatchStart>()).Returns(c => new ReportBatchHandle(2001, table, ["K"]));
        Commit(name, f, seq, batch, plan, req);
        Assert.All(Assert.Single(tables).Rows.Cast<DataRow>(), r => Assert.Equal(2001L, r["BATCH_ID"]));
        batch.Received(1).Begin(ctx, Arg.Is<ReportBatchStart>(s => s.RawTable == table && s.Year == 114 && s.Semester == 1 && s.DataSource == "HEDB" && s.SourceFileName == "115【校庫】學生類2.xlsx"));
        Received.InOrder(() => { batch.Begin(ctx, Arg.Any<ReportBatchStart>()); ctx.BulkInsert(Arg.Any<DataTable>()); batch.Complete(ctx, Arg.Any<ReportBatchHandle>(), 2); ctx.Commit(); });
    }

    /// <summary>目標：年度型（MOE 工讀）表已遷移時蓋同一批號，學年取自 Year、學期 NULL。</summary>
    [Theory, MemberData(nameof(YearNames))]
    public void Year_table_stamps_batch_with_year(string name)
    {
        var (f, ctx, seq, tables) = Infra(); var batch = NoScopeBatch();
        var (plan, req, table) = Build(name, 2);
        batch.HasBatchColumn(ctx, table).Returns(true);
        batch.Begin(ctx, Arg.Any<ReportBatchStart>()).Returns(c => new ReportBatchHandle(2002, table, ["K"]));
        Commit(name, f, seq, batch, plan, req);
        Assert.All(Assert.Single(tables).Rows.Cast<DataRow>(), r => Assert.Equal(2002L, r["BATCH_ID"]));
        batch.Received(1).Begin(ctx, Arg.Is<ReportBatchStart>(s => s.RawTable == table && s.Year == 114 && s.Semester == null && s.DataSource == "HEDB"));
    }

    /// <summary>目標：未遷移的表照舊寫入，不加 BATCH_ID。</summary>
    [Theory, MemberData(nameof(Names))]
    public void Unmigrated_table_keeps_legacy_write(string name)
    {
        var (f, ctx, seq, tables) = Infra(); var batch = Substitute.For<IReportBatchService>();
        var (plan, req, _) = Build(name, 1);
        Commit(name, f, seq, batch, plan, req);
        Assert.False(Assert.Single(tables).Columns.Contains("BATCH_ID"));
        batch.DidNotReceiveWithAnyArgs().Begin(default!, default!);
    }
}
