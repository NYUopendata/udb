using System.Data;
using IPWeb.AccountingImport.Cli.CommandLine;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherPrivateUniversityBackPayGate3Tests
{
    [Fact]
    public void T18_G3_02_new_row_uses_formal_columns_and_commits()
    {
        var context = new RecordingContext(); var gateway = new RecordingGateway();
        var run = Persistence(context, gateway).Commit([Process()], new());
        Assert.Equal(1, run.Written);
        Assert.True(context.Committed);
        Assert.Equal("written", Assert.Single(run.Rows).Status);
        var table = Assert.IsType<DataTable>(context.Inserted);
        Assert.Equal("dbo.sird_private_university_back_pay", table.TableName);
        Assert.Equal(["serial_number", "year", "data_source", "university_key", "back_pay",
            "start_date", "last_date", "improvement_date", "reason", "active",
            "trx_date", "trx_user", "trx_user_serial_key"],
            table.Columns.Cast<DataColumn>().Select(x => x.ColumnName));
        Assert.Equal("N", table.Rows[0]["active"]);
        Assert.Equal("-", table.Rows[0]["reason"]);
    }

    [Fact]
    public void T18_G3_03_same_values_ignore_existing_y_without_insert()
    {
        var context = new RecordingContext();
        var gateway = new RecordingGateway { Existing = [Existing(active: "Y")] };
        var run = Persistence(context, gateway).Commit([Process()], new());
        Assert.Equal(0, run.Written);
        Assert.Equal("ignored", Assert.Single(run.Rows).Status);
        Assert.Null(context.Inserted);
        Assert.True(context.Committed);
    }

    [Theory]
    [InlineData("back_pay", "是否積欠專任教師薪資情形")]
    [InlineData("start_date", "開始積欠時間")]
    [InlineData("last_date", "最後積欠時間")]
    [InlineData("improvement_date", "完成改善時間")]
    [InlineData("reason", "欠薪理由")]
    public void T18_G3_04_existing_business_difference_rejects_complete_source_row(
        string field, string expectedColumn)
    {
        var context = new RecordingContext();
        var old = Existing(active: "Y");
        switch (field)
        {
            case "back_pay": old.BackPay = "Y"; break;
            case "start_date": old.StartDate = "113/1"; break;
            case "last_date": old.LastDate = "113/2"; break;
            case "improvement_date": old.ImprovementDate = "113/3"; break;
            case "reason": old.Reason = "既存原因"; break;
        }
        var ex = Assert.Throws<InvalidDataException>(() => Persistence(context,
            new RecordingGateway { Existing = [old] }).Commit([Process()], new()));
        var issue = Assert.Single(TeacherPrivateUniversityBackPayValidationError.Issues(ex)!);
        Assert.Equal(35, issue.SourceRow);
        Assert.Equal(10, issue.OriginalCells.Count);
        Assert.Equal(expectedColumn, issue.ColumnName);
        Assert.False(context.Committed);
        Assert.True(context.RolledBack);
        Assert.Null(context.Inserted);
    }

    [Fact]
    public void T18_G3_05_old_school_key_rejects_with_current_old_and_values()
    {
        var context = new RecordingContext();
        var gateway = new RecordingGateway { OldKeys = [new()
        { UniversityId = "1036", OldKey = "OLD-1036", SerialNumber = 1,
            BackPay = "N", StartDate = "-", LastDate = "-", ImprovementDate = "-", Reason = "-" }] };
        var ex = Assert.Throws<InvalidDataException>(() => Persistence(context, gateway)
            .Commit([Process()], new()));
        var issue = Assert.Single(TeacherPrivateUniversityBackPayValidationError.Issues(ex)!);
        Assert.Contains("CURRENT-1036", issue.ConflictKey);
        Assert.Contains("OLD-1036", issue.ConflictKey);
        Assert.Contains("back_pay=N", issue.ExistingValue);
        Assert.Equal(10, issue.OriginalCells.Count);
        Assert.True(context.RolledBack);
    }

    [Fact]
    public void T18_G3_06_insert_failure_rolls_back()
    {
        var context = new RecordingContext { FailInsert = true };
        Assert.Throws<InvalidOperationException>(() => Persistence(context, new RecordingGateway())
            .Commit([Process()], new()));
        Assert.False(context.Committed);
        Assert.True(context.RolledBack);
    }

    [Fact]
    public void T18_G3_07_public_command_exports_readable_xlsx_with_complete_source_row()
    {
        var dir = Temp();
        try
        {
            var args = Arguments(dir);
            using var output = new StringWriter(); using var error = new StringWriter();
            var exit = TeacherPrivateUniversityBackPayCommand.Run(args, output, error,
                (_, _) => throw TeacherPrivateUniversityBackPayValidationError.Create(
                    [new(35, Source().OriginalCells, "欠薪理由", "既存異值",
                        "114|MOE|CURRENT-1036", "舊原因")]));
            Assert.Equal(2, exit);
            var worksheet = new TeacherClassHourWorksheetReader().ReadAllRows(
                Path.Combine(dir, "issues.xlsx"), "問題資料列");
            Assert.Equal(2, worksheet.Count);
            Assert.Equal(15, worksheet[0].Cells.Count);
            Assert.Equal("35", worksheet[1].Cells[0]);
            Assert.Equal(Source().OriginalCells, worksheet[1].Cells.Skip(1).Take(10));
            Assert.Equal("欠薪理由", worksheet[1].Cells[11]);
            Assert.Equal("舊原因", worksheet[1].Cells[14]);
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void T18_G3_08_general_issue_has_blank_original_columns()
    {
        var dir = Temp();
        try
        {
            using var output = new StringWriter(); using var error = new StringWriter();
            var exit = TeacherPrivateUniversityBackPayCommand.Run(Arguments(dir), output, error,
                (_, _) => throw new InvalidDataException("manifest 雜湊錯誤"));
            Assert.Equal(2, exit);
            var rows = new TeacherClassHourWorksheetReader().ReadAllRows(
                Path.Combine(dir, "issues.xlsx"), "問題資料列");
            Assert.All(rows[1].Cells.Take(11), x => Assert.Equal("", x));
            Assert.Equal("manifest", rows[1].Cells[11]);
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void T18_G3_09_unwritable_xlsx_path_stops_before_importer()
    {
        var dir = Temp();
        try
        {
            Directory.CreateDirectory(Path.Combine(dir, "issues.xlsx"));
            var called = false;
            using var output = new StringWriter(); using var error = new StringWriter();
            var exit = TeacherPrivateUniversityBackPayCommand.Run(Arguments(dir), output, error,
                (_, _) => { called = true; return (0, "{}"); });
            Assert.Equal(2, exit);
            Assert.False(called);
            Assert.Contains("問題 Excel 無法寫入", error.ToString());
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void T18_G3_10_missing_source_exports_xlsx_and_exit2()
    {
        var dir = Temp();
        try
        {
            var args = Arguments(dir).Where((_, i) => i is not (2 or 3)).ToArray();
            using var output = new StringWriter(); using var error = new StringWriter();
            var called = false;
            var exit = TeacherPrivateUniversityBackPayCommand.Run(args, output, error,
                (_, _) => { called = true; return (0, "{}"); });
            Assert.Equal(2, exit);
            Assert.False(called);
            var rows = new TeacherClassHourWorksheetReader().ReadAllRows(
                Path.Combine(dir, "issues.xlsx"), "問題資料列");
            Assert.Equal("source", rows[1].Cells[11]);
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void T18_G3_11_csv_issue_path_is_usage_error()
    {
        var dir = Temp();
        try
        {
            var args = Arguments(dir);
            args[^1] = Path.Combine(dir, "issues.csv");
            using var output = new StringWriter(); using var error = new StringWriter();
            Assert.Equal(64, TeacherPrivateUniversityBackPayCommand.Run(args, output, error));
            Assert.Contains(".xlsx", error.ToString());
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void T18_G3_12_chinese_reason_over_sql_varchar_400_bytes_is_rejected()
    {
        var source = Source();
        var cells = source.OriginalCells.ToArray();
        cells[9] = new string('中', 201);
        var ex = Assert.Throws<InvalidDataException>(() =>
            new TeacherPrivateUniversityBackPayContractBoundary().Shape(
                source with { OriginalCells = cells }, "CURRENT-1036"));
        Assert.Contains("欠薪理由", ex.Message);
    }

    [Fact]
    public void T18_G4_01_duplicate_source_key_exports_complete_excel_problem_row()
    {
        var first = Source();
        var duplicate = first with { OriginalRowNumber = 36 };
        var boundary = new TeacherPrivateUniversityBackPayContractBoundary();
        var ex = Assert.Throws<InvalidDataException>(() => boundary.ReconcileSources(
            [first, duplicate], new Dictionary<string, string> { ["1036"] = "CURRENT-1036" }));
        var dir = Temp();
        try
        {
            using var output = new StringWriter(); using var error = new StringWriter();
            var exit = TeacherPrivateUniversityBackPayCommand.Run(Arguments(dir), output, error,
                (_, _) => throw ex);
            Assert.Equal(2, exit);
            var rows = new TeacherClassHourWorksheetReader().ReadAllRows(
                Path.Combine(dir, "issues.xlsx"), "問題資料列");
            Assert.Equal(2, rows.Count);
            Assert.Equal("36", rows[1].Cells[0]);
            Assert.Equal(duplicate.OriginalCells, rows[1].Cells.Skip(1).Take(10));
            Assert.Equal("學校代碼", rows[1].Cells[11]);
            Assert.Contains("重複", rows[1].Cells[12]);
            Assert.Contains("35", rows[1].Cells[12]);
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void T18_G4_02_invalid_cells_export_each_problem_with_complete_excel_row()
    {
        var cells = Source().OriginalCells.ToArray();
        cells[5] = "■否";
        cells[6] = new string('x', 20);
        cells[9] = "";
        var source = Source() with { OriginalCells = cells };
        var boundary = new TeacherPrivateUniversityBackPayContractBoundary();
        var ex = Assert.Throws<InvalidDataException>(() => boundary.ReconcileSources(
            [source], new Dictionary<string, string> { ["1036"] = "CURRENT-1036" }));
        var dir = Temp();
        try
        {
            using var output = new StringWriter(); using var error = new StringWriter();
            var exit = TeacherPrivateUniversityBackPayCommand.Run(Arguments(dir), output, error,
                (_, _) => throw ex);
            Assert.Equal(2, exit);
            var rows = new TeacherClassHourWorksheetReader().ReadAllRows(
                Path.Combine(dir, "issues.xlsx"), "問題資料列");
            Assert.Equal(4, rows.Count);
            Assert.All(rows.Skip(1), row =>
            {
                Assert.Equal("35", row.Cells[0]);
                Assert.Equal(cells, row.Cells.Skip(1).Take(10));
            });
            Assert.Equal(new[] { "是否積欠專任教師薪資情形", "開始積欠時間", "欠薪理由" }
                    .Order(StringComparer.Ordinal),
                rows.Skip(1).Select(row => row.Cells[11]).Order(StringComparer.Ordinal));
        }
        finally { Directory.Delete(dir, true); }
    }

    private static string Temp()
    {
        var dir = Path.Combine(Path.GetTempPath(), "teacher18-g3-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "input.normalized.xlsx"), "placeholder");
        File.WriteAllText(Path.Combine(dir, "input.manifest.json"), "{}");
        File.WriteAllText(Path.Combine(dir, "mapping.json"), "{}");
        return dir;
    }
    private static string[] Arguments(string dir) => ["teacher-private-university-back-pay", "import",
        "--file", Path.Combine(dir, "input.normalized.xlsx"),
        "--manifest", Path.Combine(dir, "input.manifest.json"),
        "--config", Path.Combine(dir, "mapping.json"), "--target", "json",
        "--error-output", Path.Combine(dir, "issues.xlsx")];
    private static SqlTeacherPrivateUniversityBackPayPersistence Persistence(
        RecordingContext context, RecordingGateway gateway)
        => new(new RecordingFactory(context), gateway, () => new DateTime(2026, 10, 13, 10, 20, 30));
    private static TeacherPrivateUniversityBackPayProcessRow Process() => new(Source(), Target(), "ready", "");
    private static TeacherPrivateUniversityBackPaySourceRow Source() => new(35,
        ["114", "私立", "一般大學", "1036", "華梵大學", "否", "-", "-", "-", "-"]);
    private static TeacherPrivateUniversityBackPayTargetRow Target() =>
        new(1, 114, "MOE", "1036", "CURRENT-1036", "N", "-", "-", "-", "-", "N");
    private static TeacherPrivateUniversityBackPayExistingProjection Existing(string active) => new()
    { SerialNumber = 1, Year = 114, DataSource = "MOE", UniversityKey = "CURRENT-1036",
        BackPay = "N", StartDate = "-", LastDate = "-", ImprovementDate = "-",
        Reason = "-", Active = active };

    private sealed class RecordingFactory(RecordingContext context) : IAccountingDbContextFactory
    { public IAccountingDbContext Create() => context; }
    private sealed class RecordingContext : IAccountingDbContext
    {
        public IDbConnection Connection => null!;
        public IDbTransaction Transaction => null!;
        public bool Committed { get; private set; }
        public bool RolledBack { get; private set; }
        public bool FailInsert { get; set; }
        public DataTable? Inserted { get; private set; }
        public void BulkInsert(DataTable table)
        { if (FailInsert) throw new InvalidOperationException("forced SQL insert failure"); Inserted = table.Copy(); }
        public void Commit() => Committed = true;
        public void Dispose() { if (!Committed) RolledBack = true; }
    }
    private sealed class RecordingGateway : ITeacherPrivateUniversityBackPayTableGateway
    {
        public IReadOnlyList<TeacherPrivateUniversityBackPayExistingProjection> Existing { get; set; } = [];
        public IReadOnlyList<TeacherPrivateUniversityBackPayOldKeyConflict> OldKeys { get; set; } = [];
        public IReadOnlyList<TeacherPrivateUniversityBackPayOldKeyConflict> ReadOldKeyConflicts(
            IAccountingDbContext _, IReadOnlyList<TeacherPrivateUniversityBackPayTargetRow> __) => OldKeys;
        public IReadOnlyList<TeacherPrivateUniversityBackPayExistingProjection> ReadExisting(
            IAccountingDbContext _, IReadOnlyList<TeacherPrivateUniversityBackPayTargetRow> __) => Existing;
        public void Insert(IAccountingDbContext context,
            IReadOnlyList<TeacherPrivateUniversityBackPayTargetRow> rows, string date)
            => context.BulkInsert(TeacherPrivateUniversityBackPayTableGateway.CreateDataTable(rows, date));
    }
}
