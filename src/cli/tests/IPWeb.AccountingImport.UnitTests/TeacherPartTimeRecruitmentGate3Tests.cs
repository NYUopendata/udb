using IPWeb.AccountingImport.Cli.CommandLine;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Teacher;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherPartTimeRecruitmentGate3Tests
{
    [Fact]
    public void Sql_table_uses_real_audit_column_and_omits_identity()
    {
        using var data = TeacherPartTimeRecruitmentTableGateway.CreateDataTable(
            [Target(0, 3)], "2026/10/12 11:00:00");
        Assert.Equal("dbo.SIRD_PART_TIME_TEACHER_RECRUITMENT", data.TableName);
        Assert.Equal(["serial_number", "year", "data_source", "university_key", "situation", "major_job",
                "count", "active", "trx_date", "trx_user", "trx_user_serial_key"],
            data.Columns.Cast<System.Data.DataColumn>().Select(c => c.ColumnName));
        Assert.False(data.Columns.Contains("rpt_seq"));
        Assert.False(data.Columns.Contains("TRX_USER_KEY"));
        Assert.Equal("Robot", data.Rows[0]["trx_user"]);
        Assert.Equal("N", data.Rows[0]["active"]);
    }

    [Fact]
    public void Old_key_conflict_collects_source_row_and_both_keys_before_any_write()
    {
        var f = new Fixture();
        f.Table.ReadOldKeyConflicts(f.Context,
            Arg.Any<IReadOnlyList<TeacherPartTimeRecruitmentTargetRow>>())
            .Returns([new() { UniversityId = "0007", OldKey = "0000000A4983", ExistingCount = 6 }]);
        var ex = Assert.Throws<InvalidDataException>(() => f.Writer.Commit(
            [Process(0, 3, school: "0007", key: "00001820B2E6")], f.Boundary));
        var issue = Assert.Single(TeacherPartTimeRecruitmentValidationError.Issues(ex)!);
        Assert.Equal(19, issue.SourceRow);
        Assert.Contains("0000000A4983", issue.Reason);
        Assert.Contains("00001820B2E6", issue.Reason);
        Assert.Contains("6", issue.Reason);
        f.Table.DidNotReceiveWithAnyArgs().ReadExisting(default!, default!);
        f.Table.DidNotReceiveWithAnyArgs().Insert(default!, default!, default!);
        f.Context.DidNotReceive().Commit();
        f.Context.Received(1).Dispose();
    }

    [Fact]
    public void Same_count_keeps_existing_active_y_without_insert()
    {
        var f = new Fixture();
        f.Table.ReadExisting(f.Context,
            Arg.Any<IReadOnlyList<TeacherPartTimeRecruitmentTargetRow>>())
            .Returns([f.Existing(0, 3)]);
        var result = f.Writer.Commit([Process(0, 3)], f.Boundary);
        Assert.Equal(0, result.Written);
        Assert.Equal("ignored", Assert.Single(result.Rows).Status);
        f.Table.DidNotReceiveWithAnyArgs().Insert(default!, default!, default!);
        f.Context.Received(1).Commit();
    }

    [Fact]
    public void Different_existing_count_rejects_whole_batch()
    {
        var f = new Fixture();
        f.Table.ReadExisting(f.Context,
            Arg.Any<IReadOnlyList<TeacherPartTimeRecruitmentTargetRow>>())
            .Returns([f.Existing(0, 4)]);
        var ex = Assert.Throws<InvalidDataException>(() =>
            f.Writer.Commit([Process(0, 3), Process(1, 2)], f.Boundary));
        Assert.Single(TeacherPartTimeRecruitmentValidationError.Issues(ex)!);
        f.Table.DidNotReceiveWithAnyArgs().Insert(default!, default!, default!);
        f.Context.DidNotReceive().Commit();
    }

    [Fact]
    public void Partial_existing_inserts_only_missing_major_job()
    {
        var f = new Fixture();
        f.Table.ReadExisting(f.Context,
            Arg.Any<IReadOnlyList<TeacherPartTimeRecruitmentTargetRow>>())
            .Returns([f.Existing(0, 3)]);
        var result = f.Writer.Commit([Process(0, 3), Process(1, 2)], f.Boundary);
        Assert.Equal(1, result.Written);
        Assert.Equal(["ignored", "written"], result.Rows.Select(x => x.Status));
        f.Table.Received(1).Insert(f.Context,
            Arg.Is<IReadOnlyList<TeacherPartTimeRecruitmentTargetRow>>(
                rows => rows.Count == 1 && rows[0].Situation == "fired"
                    && rows[0].MajorJob == "N" && rows[0].Active == "N"),
            "2026/10/12 11:00:00");
        f.Context.Received(1).Commit();
    }

    [Fact]
    public void Insert_failure_leaves_transaction_uncommitted_for_disposal_rollback()
    {
        var f = new Fixture();
        f.Table.When(x => x.Insert(f.Context,
                Arg.Any<IReadOnlyList<TeacherPartTimeRecruitmentTargetRow>>(), Arg.Any<string>()))
            .Do(_ => throw new InvalidOperationException("injected SQL fault"));
        Assert.Throws<InvalidOperationException>(() => f.Writer.Commit([Process(0, 3)], f.Boundary));
        f.Context.DidNotReceive().Commit();
        f.Context.Received(1).Dispose();
    }

    [Fact]
    public void Csv_escapes_commas_and_quotes_and_stably_orders_issues()
    {
        var csv = new TeacherPartTimeRecruitmentContractBoundary().ProjectIssuesCsv(
            [new(19, "1001", "具本職不予再聘人數", "9", "非整數"),
             new(2, "0007", "學校代碼", "0007", "舊鍵 \"old\", 現行鍵 new")]);
        Assert.Equal("source_row,university_id,column_name,raw_value,reason\n" +
                     "2,0007,學校代碼,0007,\"舊鍵 \"\"old\"\", 現行鍵 new\"\n" +
                     "19,1001,具本職不予再聘人數,9,非整數\n", csv);
    }

    [Fact]
    public void Multiple_bad_numeric_cells_are_all_reported_with_original_columns()
    {
        var row = Source();
        var cells = row.OriginalCells.ToArray();
        cells[5] = "";
        cells[6] = "-1";
        var ex = Assert.Throws<InvalidDataException>(() =>
            new TeacherPartTimeRecruitmentContractBoundary().Shape(
                row with { OriginalCells = cells }, "0000000AD147"));
        var issues = TeacherPartTimeRecruitmentValidationError.Issues(ex)!;
        Assert.Equal(2, issues.Count);
        Assert.Equal(["具本職不予再聘人數", "未具本職不予再聘人數"], issues.Select(x => x.ColumnName));
        Assert.All(issues, issue => Assert.Equal(19, issue.SourceRow));
    }

    [Fact]
    public void Command_exports_all_validation_issues_and_returns_rejected_without_success_json()
    {
        var dir = Path.Combine(Path.GetTempPath(), "teacher15-gate3-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var file = Path.Combine(dir, "source.normalized.xlsx");
            var manifest = Path.Combine(dir, "source.manifest.json");
            var config = Path.Combine(dir, "mapping.json");
            var errors = Path.Combine(dir, "issues.csv");
            File.WriteAllText(file, "fixture");
            File.WriteAllText(manifest, "fixture");
            File.WriteAllText(config, "fixture");
            using var output = new StringWriter();
            using var error = new StringWriter();
            var exit = TeacherPartTimeRecruitmentCommand.Run(
                ["teacher-part-time-recruitment", "import", "--file", file,
                    "--manifest", manifest, "--config", config,
                    "--target", "json", "--error-output", errors],
                output, error, (_, _) => throw TeacherPartTimeRecruitmentValidationError.Create(
                    [new(19, "1001", "具本職不予再聘人數", "9", "非整數"),
                     new(20, "1002", "未具本職不予再聘人數", "-1", "須為非負整數")]));
            Assert.Equal(2, exit);
            Assert.Contains("\"success\":false", output.ToString());
            var csv = File.ReadAllText(errors);
            Assert.Contains("19,1001,具本職不予再聘人數,9,非整數", csv);
            Assert.Contains("20,1002,未具本職不予再聘人數,-1,須為非負整數", csv);
        }
        finally { Directory.Delete(dir, recursive: true); }
    }

    [Fact]
    public void Unwritable_error_output_rejects_before_importer_can_commit()
    {
        var dir = Path.Combine(Path.GetTempPath(), "teacher15-gate3-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var file = Path.Combine(dir, "source.normalized.xlsx");
            var manifest = Path.Combine(dir, "source.manifest.json");
            var config = Path.Combine(dir, "mapping.json");
            var errors = Path.Combine(dir, "issues.csv");
            File.WriteAllText(file, "fixture");
            File.WriteAllText(manifest, "fixture");
            File.WriteAllText(config, "fixture");
            Directory.CreateDirectory(errors);
            var importerCalled = false;
            using var output = new StringWriter();
            using var error = new StringWriter();
            var exit = TeacherPartTimeRecruitmentCommand.Run(
                ["teacher-part-time-recruitment", "import", "--file", file,
                    "--manifest", manifest, "--config", config,
                    "--target", "mssql", "--error-output", errors],
                output, error, (_, _) => { importerCalled = true; return (0, "{}"); });
            Assert.Equal(2, exit);
            Assert.False(importerCalled);
        }
        finally { Directory.Delete(dir, recursive: true); }
    }

    private static TeacherPartTimeRecruitmentSourceRow Source()
    {
        return new(19, ["114", "私立", "一般大學", "1001", "東海大學", "3", "2", "0", "0", "0", "0"]);
    }

    private static TeacherPartTimeRecruitmentTargetRow Target(int column, int count,
        string school = "1001", string key = "0000000AD147")
        => new(1, 114, "MOE", school, key,
            new[] { "fired", "fired", "rehired", "rehired", "new", "new" }[column],
            column % 2 == 0 ? "Y" : "N", count, "N");

    private static TeacherPartTimeRecruitmentProcessRow Process(int column, int count,
        string school = "1001", string key = "0000000AD147")
        => new(Source(), Target(column, count, school, key), "ready", "");

    private sealed class Fixture
    {
        public IAccountingDbContext Context { get; } = Substitute.For<IAccountingDbContext>();
        public IAccountingDbContextFactory Factory { get; } = Substitute.For<IAccountingDbContextFactory>();
        public ITeacherPartTimeRecruitmentTableGateway Table { get; }
            = Substitute.For<ITeacherPartTimeRecruitmentTableGateway>();
        public TeacherPartTimeRecruitmentContractBoundary Boundary { get; } = new();
        public SqlTeacherPartTimeRecruitmentPersistence Writer { get; }

        public Fixture()
        {
            Factory.Create().Returns(Context);
            Table.ReadOldKeyConflicts(Context,
                Arg.Any<IReadOnlyList<TeacherPartTimeRecruitmentTargetRow>>()).Returns([]);
            Table.ReadExisting(Context,
                Arg.Any<IReadOnlyList<TeacherPartTimeRecruitmentTargetRow>>()).Returns([]);
            Writer = new(Factory, Table, () => new DateTime(2026, 10, 12, 11, 0, 0));
        }

        public TeacherPartTimeRecruitmentExistingProjection Existing(int column, int count)
            => new()
            {
                SerialNumber = 1, Year = 114, DataSource = "MOE",
                UniversityKey = "0000000AD147",
                Situation = column < 2 ? "fired" : column < 4 ? "rehired" : "new",
                MajorJob = column % 2 == 0 ? "Y" : "N",
                Count = count, Active = "Y"
            };
    }
}
