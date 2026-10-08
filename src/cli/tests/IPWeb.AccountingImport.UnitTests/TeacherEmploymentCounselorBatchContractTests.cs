using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherEmploymentCounselorBatchContractTests
{
    private readonly TeacherEmploymentCounselorBatchBoundary _boundary = new();

    [Fact]
    public void T8B_01_invalid_second_source_prevents_any_commit_callback()
    {
        var calls = 0;
        var error = Assert.Throws<InvalidDataException>(() => _boundary.Run(
            [Batch("TVEDB", 25), Batch("HEDB", 35) with { ContractValid = false }],
            rows => { calls++; return ReadyResults(rows); }));
        Assert.Contains("HEDB", error.Message);
        Assert.Equal(0, calls);
    }

    [Fact]
    public void T8B_02_two_valid_sources_commit_once_as_combined_batch()
    {
        var calls = 0;
        var seenSources = new List<string>();
        var result = _boundary.Run([Batch("TVEDB", 25), Batch("HEDB", 35)], rows =>
        {
            calls++;
            seenSources.AddRange(rows.Select(x => x.Source.DataSource));
            return ReadyResults(rows);
        });
        Assert.Equal(1, calls);
        Assert.Equal(["TVEDB", "HEDB"], seenSources);
        Assert.Equal(2, result.Rows.Count);
    }

    [Fact]
    public void T8B_03_alias_school_codes_same_resolved_key_reject_before_commit()
    {
        var first = Prepared("TVEDB", 25, "0022", "000000000001");
        var second = Prepared("TVEDB", 26, "9999", "000000000001");
        var error = Assert.Throws<InvalidDataException>(() =>
            _boundary.ValidatePreparedNaturalKeys([first, second]));
        Assert.Contains("25", error.Message);
        Assert.Contains("26", error.Message);
        Assert.Contains("0022", error.Message);
        Assert.Contains("9999", error.Message);
    }

    [Fact]
    public void T8B_04_sql_fault_returns_rolled_back_rows_and_nonzero_exit()
    {
        var calls = 0;
        var result = _boundary.Run([Batch("TVEDB", 25), Batch("HEDB", 35)], rows =>
        {
            calls++;
            throw new InvalidOperationException("simulated SQL fault");
        });
        Assert.Equal(1, calls);
        Assert.NotEqual(0, result.ExitCode);
        Assert.Equal("rolled_back", result.TransactionStatus);
        Assert.Equal(2, result.Rows.Count);
        Assert.All(result.Rows, row =>
        {
            Assert.Equal("rolled_back", row.Status);
            Assert.Contains("SQL", row.錯誤原因);
        });
    }

    [Fact]
    public void T8B_05_rejected_source_row_is_preserved_when_other_rows_commit()
    {
        var rejected = new TeacherEmploymentCounselorProcessRow(
            Prepared("TVEDB", 26, "0022", "000000000001").Source with { ServiceKind = "未知" },
            "rejected", "專兼任無效", null);
        var sources = new[]
        {
            Batch("TVEDB", 25) with { RejectedRows = [rejected] },
            Batch("HEDB", 35)
        };
        var result = _boundary.Run(sources, ReadyResults);
        Assert.Equal(3, result.Rows.Count);
        Assert.Equal(["written", "rejected", "written"], result.Rows.Select(x => x.Status));
        Assert.Equal("專兼任無效", result.Rows[1].錯誤原因);
    }

    [Fact]
    public void T8B_06_sql_fault_preserves_ignored_and_rejected_while_rolling_back_pending()
    {
        var rejected = new TeacherEmploymentCounselorProcessRow(
            Prepared("TVEDB", 26, "0022", "000000000001").Source with { Counselor = "-1" },
            "rejected", "輔導人員數無效", null);
        var sources = new[]
        {
            Batch("TVEDB", 25) with { RejectedRows = [rejected] },
            Batch("HEDB", 35)
        };
        var result = _boundary.Run(sources, rows =>
        {
            var planned = new[]
            {
                new TeacherEmploymentCounselorProcessRow(rows[0].Source, "ignored", "自然鍵已存在，忽略", rows[0].Target),
                new TeacherEmploymentCounselorProcessRow(rows[1].Source, "written", "", rows[1].Target)
            };
            throw new TeacherEmploymentCounselorSqlFaultException(
                "SQL 寫入失敗", planned, new InvalidOperationException("fault"));
        });
        Assert.NotEqual(0, result.ExitCode);
        Assert.Equal(["ignored", "rejected", "rolled_back"], result.Rows.Select(x => x.Status));
        Assert.Contains("忽略", result.Rows[0].錯誤原因);
        Assert.Equal("輔導人員數無效", result.Rows[1].錯誤原因);
        Assert.Contains("SQL", result.Rows[2].錯誤原因);
    }

    private static TeacherEmploymentCounselorBatchSource Batch(string source, int row) =>
        new(source, true, [Prepared(source, row, source == "TVEDB" ? "0022" : "0001",
            source == "TVEDB" ? "000000000001" : "000000000002")]);

    private static TeacherEmploymentCounselorPreparedRow Prepared(
        string source, int row, string schoolCode, string key)
    {
        var original = new TeacherEmploymentCounselorSourceRow(
            row, source, "113", "1", schoolCode, "測試大學", "Full", "Y", "5", "2");
        var target = new TeacherEmploymentCounselorTargetRow(
            row, source, "00001F02B420", key, "Full", "Y", 5, 2);
        return new(original, target);
    }

    private static IReadOnlyList<TeacherEmploymentCounselorProcessRow> ReadyResults(
        IReadOnlyList<TeacherEmploymentCounselorPreparedRow> rows) =>
        rows.Select(x => new TeacherEmploymentCounselorProcessRow(
            x.Source, "written", "", x.Target)).ToArray();
}
