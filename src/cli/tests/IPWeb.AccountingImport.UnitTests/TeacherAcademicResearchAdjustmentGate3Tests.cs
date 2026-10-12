using System.Data;
using IPWeb.AccountingImport.Cli.CommandLine;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherAcademicResearchAdjustmentGate3Tests
{
    [Fact]
    public void T17_G3_01_new_row_writes_formal_columns_and_commits()
    {
        var context = new RecordingContext(); var gateway = new RecordingGateway();
        var run = Persistence(context, gateway).Commit([Process()], new());
        Assert.Equal(1, run.Written);
        Assert.True(context.Committed);
        Assert.Equal("written", Assert.Single(run.Rows).Status);
        var data = Assert.IsType<DataTable>(context.Inserted);
        Assert.Equal("dbo.sird_payment_of_academic_research", data.TableName);
        Assert.Equal(["serial_number", "period_key", "data_source", "university_key",
            "adjustment", "payment", "agreement", "active", "trx_date", "trx_user",
            "trx_user_serial_key"], data.Columns.Cast<DataColumn>().Select(x => x.ColumnName));
        Assert.Equal("N", data.Rows[0]["active"]);
        Assert.Equal("partially_finished", data.Rows[0]["agreement"]);
    }

    [Fact]
    public void T17_G3_02_same_values_ignore_existing_y_without_insert()
    {
        var context = new RecordingContext();
        var gateway = new RecordingGateway { Existing = [Existing("partially_finished", "Y")] };
        var run = Persistence(context, gateway).Commit([Process()], new());
        Assert.Equal(0, run.Written);
        Assert.Equal("ignored", Assert.Single(run.Rows).Status);
        Assert.Null(context.Inserted);
        Assert.True(context.Committed);
    }

    [Fact]
    public void T17_G3_03_different_agreement_rejects_with_original_and_existing_value()
    {
        var context = new RecordingContext();
        var gateway = new RecordingGateway { Existing = [Existing("part", "Y")] };
        var ex = Assert.Throws<InvalidDataException>(() => Persistence(context, gateway)
            .Commit([Process()], new()));
        var issue = Assert.Single(TeacherAcademicResearchAdjustmentValidationError.Issues(ex)!);
        Assert.Equal(59, issue.SourceRow);
        Assert.Equal("經教師協議同意調整", issue.ColumnName);
        Assert.Equal("部分完成", issue.RawValue);
        Assert.Equal("part", issue.ExistingValue);
        Assert.False(context.Committed);
        Assert.True(context.RolledBack);
        Assert.Null(context.Inserted);
    }

    [Fact]
    public void T17_G3_04_old_school_key_rejects_with_conflict_key_and_count()
    {
        var context = new RecordingContext();
        var gateway = new RecordingGateway { OldKeys = [new()
        { UniversityId = "1049", PeriodKey = "00002090C5F2", OldKey = "OLD-1049", ExistingCount = 1 }] };
        var ex = Assert.Throws<InvalidDataException>(() => Persistence(context, gateway)
            .Commit([Process()], new()));
        var issue = Assert.Single(TeacherAcademicResearchAdjustmentValidationError.Issues(ex)!);
        Assert.Contains("OLD-1049", issue.ConflictKey);
        Assert.Contains("count=1", issue.ExistingValue);
        Assert.False(context.Committed);
        Assert.True(context.RolledBack);
    }

    [Fact]
    public void T17_G3_05_actual_insert_error_rolls_back()
    {
        var context = new RecordingContext { FailInsert = true };
        Assert.Throws<InvalidOperationException>(() => Persistence(context, new RecordingGateway())
            .Commit([Process()], new()));
        Assert.False(context.Committed);
        Assert.True(context.RolledBack);
    }

    [Fact]
    public void T17_G3_06_public_command_exports_original_and_existing_conflict()
    {
        var dir = Path.Combine(Path.GetTempPath(), "teacher17-g3-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var file = Path.Combine(dir, "input.normalized.xlsx");
            var manifest = Path.Combine(dir, "input.manifest.json");
            var config = Path.Combine(dir, "mapping.json");
            var errors = Path.Combine(dir, "issues.csv");
            File.WriteAllText(file, "placeholder"); File.WriteAllText(manifest, "{}");
            File.WriteAllText(config, "{}");
            using var output = new StringWriter(); using var error = new StringWriter();
            var exit = TeacherAcademicResearchAdjustmentCommand.Run(
                ["teacher-academic-research-adjustment", "import", "--file", file,
                    "--manifest", manifest, "--config", config, "--target", "json",
                    "--error-output", errors], output, error,
                (_, _) => throw TeacherAcademicResearchAdjustmentValidationError.Create(
                    [new(59, "1049", "經教師協議同意調整", "部分完成", "既存異值",
                        "00002090C5F2|MOE|0000000B9593", "part")]));
            Assert.Equal(2, exit);
            var csv = File.ReadAllText(errors);
            Assert.Contains("59,1049,經教師協議同意調整,部分完成,既存異值,00002090C5F2|MOE|0000000B9593,part", csv);
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void T17_G3_07_unwritable_issue_path_rejects_before_importer()
    {
        var dir = Path.Combine(Path.GetTempPath(), "teacher17-g3-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var file = Path.Combine(dir, "input.normalized.xlsx");
            var manifest = Path.Combine(dir, "input.manifest.json");
            var config = Path.Combine(dir, "mapping.json");
            File.WriteAllText(file, "placeholder"); File.WriteAllText(manifest, "{}");
            File.WriteAllText(config, "{}");
            Directory.CreateDirectory(Path.Combine(dir, "issues.csv"));
            using var output = new StringWriter(); using var error = new StringWriter();
            var called = false;
            var exit = TeacherAcademicResearchAdjustmentCommand.Run(
                ["teacher-academic-research-adjustment", "import", "--file", file,
                    "--manifest", manifest, "--config", config, "--target", "json",
                    "--error-output", Path.Combine(dir, "issues.csv")], output, error,
                (_, _) => { called = true; return (0, "{}"); });
            Assert.Equal(2, exit);
            Assert.False(called);
            Assert.Contains("問題清單無法寫入", error.ToString());
        }
        finally { Directory.Delete(dir, true); }
    }

    [Theory]
    [InlineData("file_missing", "source")]
    [InlineData("file_wrong_extension", "source")]
    [InlineData("file_not_found", "source")]
    [InlineData("manifest_missing", "manifest")]
    [InlineData("manifest_wrong_extension", "manifest")]
    [InlineData("config_missing", "config")]
    [InlineData("config_wrong_extension", "config")]
    public void T17_G3_08_source_path_fault_exports_csv_and_exit2(string defect, string column)
    {
        var dir = Path.Combine(Path.GetTempPath(), "teacher17-g3-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var file = Path.Combine(dir, "input.normalized.xlsx");
            var manifest = Path.Combine(dir, "input.manifest.json");
            var config = Path.Combine(dir, "mapping.json");
            var errors = Path.Combine(dir, "issues.csv");
            File.WriteAllText(file, "placeholder"); File.WriteAllText(manifest, "{}");
            File.WriteAllText(config, "{}");
            var options = new List<string> { "teacher-academic-research-adjustment", "import",
                "--target", "json", "--error-output", errors };
            if (defect != "file_missing") options.AddRange(["--file", defect switch
            { "file_wrong_extension" => config, "file_not_found" => Path.Combine(dir, "absent.normalized.xlsx"), _ => file }]);
            if (defect != "manifest_missing") options.AddRange(["--manifest",
                defect == "manifest_wrong_extension" ? config : manifest]);
            if (defect != "config_missing") options.AddRange(["--config",
                defect == "config_wrong_extension" ? file : config]);
            using var output = new StringWriter(); using var error = new StringWriter();
            var called = false;
            var exit = TeacherAcademicResearchAdjustmentCommand.Run(options.ToArray(), output, error,
                (_, _) => { called = true; return (0, "{}"); });
            Assert.Equal(2, exit);
            Assert.False(called);
            Assert.Contains(",," + column + ",", File.ReadAllText(errors));
            Assert.Contains("\"issueCount\":1", output.ToString());
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void T17_G3_09_missing_error_output_is_usage_error()
    {
        using var output = new StringWriter(); using var error = new StringWriter();
        var exit = TeacherAcademicResearchAdjustmentCommand.Run(
            ["teacher-academic-research-adjustment", "import", "--target", "json"], output, error);
        Assert.Equal(64, exit);
        Assert.Contains("--error-output", error.ToString());
    }

    [Fact]
    public void T17_G3_10_missing_references_still_reports_bad_business_cell()
    {
        var row = new TeacherAcademicResearchAdjustmentSourceRow(88,
            ["114", "上", "私立", "一般大學", "1049", "開南大學", "未知", "調高", "全部完成"]);
        var ex = Assert.Throws<InvalidDataException>(() =>
            new TeacherAcademicResearchAdjustmentContractBoundary().ReconcileSources(
                [row], new Dictionary<string, string>(), new Dictionary<string, string>()));
        var issues = TeacherAcademicResearchAdjustmentValidationError.Issues(ex)!;
        Assert.Contains(issues, x => x.ColumnName == "學年度" && x.SourceRow == 88);
        Assert.Contains(issues, x => x.ColumnName == "學校代碼" && x.SourceRow == 88);
        Assert.Contains(issues, x => x.ColumnName == "是否調整" && x.RawValue == "未知" && x.SourceRow == 88);
    }

    [Theory]
    [InlineData("manifest", "manifest")]
    [InlineData("database", "database")]
    [InlineData("source", "source")]
    public void T17_G4_01_public_command_classifies_general_issue_column(string fault, string column)
    {
        var dir = Path.Combine(Path.GetTempPath(), "teacher17-g4-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var file = Path.Combine(dir, "input.normalized.xlsx");
            var manifest = Path.Combine(dir, "input.manifest.json");
            var config = Path.Combine(dir, "mapping.json");
            var errors = Path.Combine(dir, "issues.csv");
            File.WriteAllText(file, "placeholder"); File.WriteAllText(manifest, "{}");
            File.WriteAllText(config, "{}");
            using var output = new StringWriter(); using var error = new StringWriter();
            var exit = TeacherAcademicResearchAdjustmentCommand.Run(
                ["teacher-academic-research-adjustment", "import", "--file", file,
                    "--manifest", manifest, "--config", config, "--target", "json",
                    "--error-output", errors], output, error,
                (_, _) => fault switch
                {
                    "manifest" => throw new InvalidDataException("教17 manifest 雜湊不符"),
                    "database" => throw new InvalidOperationException("SQL connection failed"),
                    _ => throw new InvalidDataException("教17來源值無效")
                });
            Assert.Equal(2, exit);
            Assert.Contains($",,{column},", File.ReadAllText(errors));
        }
        finally { Directory.Delete(dir, true); }
    }

    private static SqlTeacherAcademicResearchAdjustmentPersistence Persistence(
        RecordingContext context, RecordingGateway gateway)
        => new(new RecordingFactory(context), gateway, () => new DateTime(2026, 10, 12, 10, 20, 30));

    private static TeacherAcademicResearchAdjustmentProcessRow Process() => new(
        new(59, ["114", "上", "私立", "一般大學", "1049", "開南大學", "是", "調低", "部分完成"]),
        new(1, "00002090C5F2", "MOE", "1049", "0000000B9593", "Y", "l", "partially_finished", "N"),
        "ready", "");

    private static TeacherAcademicResearchAdjustmentExistingProjection Existing(string agreement, string active)
        => new() { SerialNumber = 1, PeriodKey = "00002090C5F2", DataSource = "MOE",
            UniversityKey = "0000000B9593", Adjustment = "Y", Payment = "l",
            Agreement = agreement, Active = active };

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

    private sealed class RecordingGateway : ITeacherAcademicResearchAdjustmentTableGateway
    {
        public IReadOnlyList<TeacherAcademicResearchAdjustmentExistingProjection> Existing { get; set; } = [];
        public IReadOnlyList<TeacherAcademicResearchAdjustmentOldKeyConflict> OldKeys { get; set; } = [];
        public IReadOnlyList<TeacherAcademicResearchAdjustmentOldKeyConflict> ReadOldKeyConflicts(
            IAccountingDbContext _, IReadOnlyList<TeacherAcademicResearchAdjustmentTargetRow> __) => OldKeys;
        public IReadOnlyList<TeacherAcademicResearchAdjustmentExistingProjection> ReadExisting(
            IAccountingDbContext _, IReadOnlyList<TeacherAcademicResearchAdjustmentTargetRow> __) => Existing;
        public void Insert(IAccountingDbContext context,
            IReadOnlyList<TeacherAcademicResearchAdjustmentTargetRow> rows, string trxDate)
            => context.BulkInsert(TeacherAcademicResearchAdjustmentTableGateway.CreateDataTable(rows, trxDate));
    }
}
