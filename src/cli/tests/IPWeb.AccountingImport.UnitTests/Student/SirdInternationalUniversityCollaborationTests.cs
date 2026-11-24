using System.Data;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Student;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

/// <summary>學11／研8 → SIRD_INTERNATIONAL_UNIVERSITY_COLLABORATION（D12；契約 student-sird-international-university-collaboration）。</summary>
public sealed class SirdInternationalUniversityCollaborationTests
{
    private const string Table = SirdInternationalUniversityCollaborationImporter.TableName;

    private static readonly string[] Headers = ["學年度", "學校代碼", "學校名稱", "國別代碼", "國別名稱", "姊妹校數", "雙聯學制學校數", "交流計畫件數", "交流計畫金額"];

    private static SirdInternationalUniversityCooperationValidatedSourceWorkbook Workbook(string path, params string[][] rows)
    {
        var source = new SirdInternationalUniversityCooperationSourceWorkbook(path, "學11", Headers,
            rows.Select((r, i) => new SirdInternationalUniversityCooperationWorksheetRow(i + 2, r)).ToArray(), "flat");
        return new(source, SirdInternationalUniversityCooperationHeaderMapBuilder.Build(Headers));
    }

    private static IUniversityKeyResolver Resolver(string? key = "UK0001")
    {
        var r = Substitute.For<IUniversityKeyResolver>();
        r.Mode.Returns("test");
        r.Resolve(Arg.Any<string>(), Arg.Any<int>()).Returns(key);
        return r;
    }

    private static SirdInternationalUniversityCollaborationRuledRow Ruled(int? partner = 2, int? dual = 1, int? count = 3, string? amount = "2940000.000")
        => new(2, 114, "TVEDB", "0022", "UK0022", "013", partner, dual, count, amount);

    /// <summary>目標：每列固定展開 3 項，項目名與 NT 對照依舊版 Collaboration（姊妹校與雙聯 NT 為 "-"，交流計畫 NT 為金額原文）。</summary>
    [Fact]
    public void Each_source_row_expands_to_three_items_with_legacy_item_names_and_nt()
    {
        var plan = SirdInternationalUniversityCollaborationImporter.PrepareWrite([Ruled(), Ruled(5, 0, 0, "0")], false, "test");
        Assert.Equal(Table, plan.TableName);
        Assert.Equal(6, plan.Rows.Count);
        Assert.Equal(["PartnerUiveristy", "JointDualDegree", "AcademicExchange", "PartnerUiveristy", "JointDualDegree", "AcademicExchange"], plan.Rows.Select(r => r.CollaborationItem));
        Assert.Equal([2, 1, 3, 5, 0, 0], plan.Rows.Select(r => r.Count));
        Assert.Equal(["-", "-", "2940000.000", "-", "-", "0"], plan.Rows.Select(r => r.Nt));
        Assert.Equal(Enumerable.Range(0, 6), plan.Rows.Select(r => r.RptSeq));
    }

    /// <summary>目標（D12）：數字欄空白為 null；小數字串無條件捨去；負數或非數字拒絕。</summary>
    [Theory]
    [InlineData("", null)]
    [InlineData("  ", null)]
    [InlineData("12", 12)]
    [InlineData("1,234", 1234)]
    [InlineData("3.900", 3)]
    public void Count_parser_maps_blank_to_null(string raw, int? expected)
        => Assert.Equal(expected, SirdInternationalUniversityCollaborationImporter.ParseCount(raw, 2, SirdInternationalUniversityCooperationField.PartnerCount));

    [Theory]
    [InlineData("-1")]
    [InlineData("abc")]
    public void Count_parser_rejects_invalid(string raw)
    {
        var ex = Assert.Throws<SirdInternationalUniversityCooperationImportException>(
            () => SirdInternationalUniversityCollaborationImporter.ParseCount(raw, 2, SirdInternationalUniversityCooperationField.PartnerCount));
        Assert.Contains(ex.Issues, i => i.Code == "InvalidCount");
    }

    /// <summary>目標：金額原樣保存、空白為 null、來源依路徑判定；超過 15 字拒絕（不截斷）。</summary>
    [Fact]
    public void Business_rules_keep_amount_text_and_reject_overlong_amount()
    {
        var ok = SirdInternationalUniversityCollaborationImporter.ApplyBusinessRules(
            Workbook("/x/技專/學11.normalized.xlsx", ["114", "22", "臺科大", "013", "日本", "18", "3", "2", "10171170.000"], ["114", "22", "臺科大", "008", "印度", "19", "0", "", ""]), Resolver());
        Assert.Equal("TVEDB", ok[0].DataSource);
        Assert.Equal("0022", ok[0].UniversityId);
        Assert.Equal("10171170.000", ok[0].ExchangeProgrammeAmount);
        Assert.Null(ok[1].ExchangeProgrammeCount);
        Assert.Null(ok[1].ExchangeProgrammeAmount);

        var ex = Assert.Throws<SirdInternationalUniversityCooperationImportException>(() => SirdInternationalUniversityCollaborationImporter.ApplyBusinessRules(
            Workbook("/x/高教/研8.normalized.xlsx", ["114", "1", "政大", "101", "澳洲", "1", "1", "1", "1234567890123456"]), Resolver()));
        Assert.Contains(ex.Issues, i => i.Code == "AmountTooLong");
    }

    /// <summary>目標（審查 2026-11-24）：路徑同時含高教／校庫與技專／技職標記時拒絕，不猜來源。</summary>
    [Fact]
    public void Path_with_both_source_markers_is_rejected()
    {
        var ex = Assert.Throws<SirdInternationalUniversityCooperationImportException>(() => SirdInternationalUniversityCollaborationImporter.ApplyBusinessRules(
            Workbook("/x/技專校庫/學11.normalized.xlsx", ["114", "22", "臺科大", "013", "日本", "1", "1", "1", "0"]), Resolver()));
        Assert.Contains(ex.Issues, i => i.Code == "AmbiguousDataSource");
    }

    [Fact]
    public void Business_rules_reject_unresolved_university()
    {
        var ex = Assert.Throws<SirdInternationalUniversityCooperationImportException>(() => SirdInternationalUniversityCollaborationImporter.ApplyBusinessRules(
            Workbook("/x/高教/研8.normalized.xlsx", ["114", "1", "政大", "101", "澳洲", "1", "1", "1", "0"]), Resolver(null)));
        Assert.Contains(ex.Issues, i => i.Code == "UniversityLookupNotFound");
    }

    /// <summary>目標（D12）：有 null 而欄位不允許 NULL 時列出違規；允許 NULL 時不擋。</summary>
    [Fact]
    public void Null_values_are_rejected_only_when_table_column_is_not_null()
    {
        var plan = SirdInternationalUniversityCollaborationImporter.PrepareWrite([Ruled(count: null, amount: null)], false, "test");
        var strict = SqlSirdInternationalUniversityCollaborationPersistence.NullIssues(plan, new Dictionary<string, bool> { ["COUNT"] = false, ["NT"] = false });
        Assert.Equal(2, strict.Count);
        Assert.All(strict, i => Assert.Equal("NullNotAllowedByTable", i.Code));
        Assert.Empty(SqlSirdInternationalUniversityCollaborationPersistence.NullIssues(plan, new Dictionary<string, bool> { ["COUNT"] = true, ["NT"] = true }));
    }

    /// <summary>目標：已遷移時寫入每列帶同一批號（年度型，學期 NULL）；欄位與常數依契約。</summary>
    [Fact]
    public void Migrated_table_writes_collaboration_rows_with_batch_id()
    {
        var manifest = Path.Combine(Path.GetTempPath(), $"collab-{Guid.NewGuid():N}.manifest.json");
        File.WriteAllText(manifest, """{"sourcePath":"/x/學生類2.xlsx","sourceSha256":"cccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccc"}""");
        try
        {
            var context = Substitute.For<IAccountingDbContext>(); var factory = Substitute.For<IAccountingDbContextFactory>(); var seq = Substitute.For<ISysSequenceService>();
            var connection = Substitute.For<IDbConnection>();
            connection.CreateCommand().Returns(_ => { var c = Substitute.For<IDbCommand>(); c.ExecuteScalar().Returns(0); return c; });
            context.Connection.Returns(connection); factory.Create().Returns(context);
            seq.GetsysKey(context, "SEQ_RPT", Arg.Any<int>()).Returns(c => Enumerable.Range(1, c.ArgAt<int>(2)).Select(i => i.ToString("X12")).ToArray());
            var tables = new List<DataTable>(); context.When(c => c.BulkInsert(Arg.Any<DataTable>())).Do(c => tables.Add(c.Arg<DataTable>().Copy()));
            var batch = Substitute.For<IReportBatchService>();
            batch.HasBatchColumn(context, Table).Returns(true);
            batch.Begin(context, Arg.Any<ReportBatchStart>()).Returns(new ReportBatchHandle(3001, Table, ["0000160EE567"]));
            var plan = SirdInternationalUniversityCollaborationImporter.PrepareWrite([Ruled()], false, "test");
            new SqlSirdInternationalUniversityCollaborationPersistence(factory, seq, () => new DateTime(2026, 11, 24), batch)
                .Commit(plan, new("in.xlsx", "學11", false, "json", SirdInternationalUniversityCooperationPersistenceTarget.Mssql, null, manifest));
            var t = Assert.Single(tables);
            Assert.Equal(3, t.Rows.Count);
            Assert.All(t.Rows.Cast<DataRow>(), r =>
            {
                Assert.Equal(3001L, r["BATCH_ID"]); Assert.Equal("N", r["ACTIVE"]); Assert.Equal("Y", r["HAVE_DATA"]);
                Assert.Equal("Robot", r["TRX_USER_KEY"]); Assert.Equal(114, r["YEAR"]); Assert.Equal("013", r["NATION_ID"]);
            });
            Assert.Equal("2940000.000", t.Rows[2]["NT"]);
            batch.Received(1).Begin(context, Arg.Is<ReportBatchStart>(s => s.Year == 114 && s.Semester == null && s.DataSource == "TVEDB" && s.SourceFileName == "學生類2.xlsx"));
            batch.Received(1).Complete(context, Arg.Any<ReportBatchHandle>(), 3);
        }
        finally { File.Delete(manifest); }
    }
}
