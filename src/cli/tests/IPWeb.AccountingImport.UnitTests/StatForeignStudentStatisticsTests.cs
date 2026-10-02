using System.Data;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatForeignStudentStatisticsTests
{
    /// <summary>
    /// 測試目標：確認 grouped/current workbook 的 alias 可以正確對到 foreign slice 所需欄位。
    /// </summary>
    [Fact]
    public void Header_map_accepts_grouped_current_headers()
    {
        var headers = new[]
        {
            "學年度",
            "學校代碼",
            "科系代碼",
            "科系名稱",
            "日間∕進修別",
            "等級別",
            "計",
            "男",
            "女",
            "總學生數",
            "日間學制境外學位生比例",
            "外生",
            "外生男",
            "外生女",
            "僑生",
            "僑生男",
            "僑生女",
            "港澳生",
            "港澳生男",
            "港澳生女",
            "陸生",
            "陸生男",
            "陸生女",
        };

        var map = new StatForeignStudentStatisticsValidateStage().Execute([new(
            "source.xlsx", "學3-1~4", headers,
            [new(4, headers.Select(static _ => "").ToArray())], "flat")]).Single().HeaderMap;

        Assert.Equal(0, map[StatForeignStudentStatisticsField.Year]);
        Assert.Equal(1, map[StatForeignStudentStatisticsField.UniversityId]);
        Assert.Equal(2, map[StatForeignStudentStatisticsField.DepartmentId]);
        Assert.Equal(4, map[StatForeignStudentStatisticsField.Dns]);
        Assert.Equal(9, map[StatForeignStudentStatisticsField.NormalTotal]);
        Assert.Equal(10, map[StatForeignStudentStatisticsField.ForeignPercent]);
        Assert.Equal(21, map[StatForeignStudentStatisticsField.ChinaMale]);
    }

    /// <summary>
    /// 測試目標：確認學3-1~4 真實 raw header 的 `-計/-男/-女` 身份欄位可映射到 legacy alias。
    /// </summary>
    [Fact]
    public void Header_map_accepts_actual_current_headers_with_hyphenated_identity_columns()
    {
        var headers = new[]
        {
            "學年度",
            "設立別",
            "學校類別",
            "學校名稱",
            "系所名稱",
            "日間∕進修別",
            "等級別",
            "計",
            "男",
            "女",
            "日間學制境外學位生比例",
            "學校代號",
            "科系代號",
            "總學生數",
            "外生-計",
            "外生-男",
            "外生-女",
            "僑生-計",
            "僑生-男",
            "僑生-女",
            "港澳生-計",
            "港澳生-男",
            "港澳生-女",
            "陸生-計",
            "陸生-男",
            "陸生-女",
            "備註",
        };

        var map = new StatForeignStudentStatisticsValidateStage().Execute([new(
            "source.xlsx", "學3-1~4", headers,
            [new(4, headers.Select(static _ => "").ToArray())], "flat")]).Single().HeaderMap;

        Assert.Equal(14, map[StatForeignStudentStatisticsField.Foreign]);
        Assert.Equal(15, map[StatForeignStudentStatisticsField.ForeignMale]);
        Assert.Equal(16, map[StatForeignStudentStatisticsField.ForeignFemale]);
        Assert.Equal(17, map[StatForeignStudentStatisticsField.Overseas]);
        Assert.Equal(20, map[StatForeignStudentStatisticsField.Hk]);
        Assert.Equal(23, map[StatForeignStudentStatisticsField.China]);
        Assert.Equal(25, map[StatForeignStudentStatisticsField.ChinaFemale]);
    }

    /// <summary>
    /// 測試目標：確認學3-1~4 的 scientific-notation 比例值可正常解析。
    /// </summary>
    [Fact]
    public void Parse_optional_percent_accepts_scientific_notation()
    {
        var cells = new[] { "114", "0001", "01111001", "教育學系", "D", "B", "3", "1", "2", "100", "7.0000000000000007E-2", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0" };
        var validated = new StatForeignStudentStatisticsValidateStage().Execute([new(
            "source.xlsx", "學3-1~4", CurrentStudentHeaders, [new(9597, cells)], "flat")]);
        var ruled = new StatForeignStudentStatisticsApplyBusinessRulesStage(new StubUniversityResolver(), new StubReportMasterResolver()).Execute(validated);
        var target = new StatForeignStudentStatisticsShapeTargetStage().Execute(ruled);
        Assert.All(target.Rows, static row => Assert.Equal(0.07m, row.ForeignPercent));
    }

    /// <summary>
    /// 測試目標：確認學3-1~4 會展開成在學總學生、境外總量與四種身份列。
    /// </summary>
    [Fact]
    public void Shape_target_expands_current_student_sheet()
    {
        var validated = new StatForeignStudentStatisticsValidateStage().Execute([new StatForeignStudentStatisticsSourceWorkbook(
            "source.xlsx",
            "學3-1~4",
            CurrentStudentHeaders,
            [
                new StatForeignStudentStatisticsWorksheetRow(
                    4,
                    ["114", "0001", "01111001", "教育學系", "D", "B", "20", "8", "12", "200", "10.50", "10", "4", "6", "5", "2", "3", "3", "1", "2", "2", "1", "1"]),
            ],
            "flat")]);

        var business = new StatForeignStudentStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubReportMasterResolver()).Execute(validated);

        Assert.Single(business.Rows);
        var shaped = new StatForeignStudentStatisticsShapeTargetStage().Execute(business);

        Assert.Equal(15, shaped.Rows.Count);
        Assert.All(shaped.Rows, row =>
        {
            Assert.Equal("STAT", row.DataSource);
            Assert.Equal("RPTMST-114-1", row.ReportMasterKey);
            Assert.Equal("UNI-0001", row.UniversityKey);
            Assert.Equal("PERCENTAGE", row.DataType);
            Assert.Equal("-", row.Grade);
            Assert.Equal(10.50m, row.ForeignPercent);
        });

        var normalTotal = Assert.Single(shaped.Rows.Where(static row => row.IdentityStatus == "NormalTotal"));
        Assert.Equal("-", normalTotal.Gender);
        Assert.Equal(200, normalTotal.Count);

        Assert.Equal(2, shaped.Rows.Count(static row => row.IdentityStatus == "ForeignTotal"));
        Assert.Equal(3, shaped.Rows.Count(static row => row.IdentityStatus == "Foreign"));
        Assert.Equal(3, shaped.Rows.Count(static row => row.IdentityStatus == "Overseas"));
        Assert.Equal(3, shaped.Rows.Count(static row => row.IdentityStatus == "Hk"));
        Assert.Equal(3, shaped.Rows.Count(static row => row.IdentityStatus == "China"));
    }

    /// <summary>測試目標：角色拆分後保留身份欄位可缺省的列展開語意，並在規則階段檢查身份合計。</summary>
    [Theory]
    [InlineData("", "", "", 12)]
    [InlineData("10", "4", "", 14)]
    [InlineData("", "4", "6", 14)]
    [InlineData("11", "4", "6", -1)]
    public void Rules_and_shape_preserve_optional_identity_counts(string total, string male, string female, int expectedCount)
    {
        var validated = new StatForeignStudentStatisticsValidateStage().Execute([new StatForeignStudentStatisticsSourceWorkbook(
            "source.xlsx", "學3-1~4", CurrentStudentHeaders,
            [new StatForeignStudentStatisticsWorksheetRow(4,
                ["114", "0001", "01111001", "教育學系", "D", "B", "20", "8", "12", "200", "10.50",
                 total, male, female, "5", "2", "3", "3", "1", "2", "2", "1", "1"])], "flat")]);
        var rules = new StatForeignStudentStatisticsApplyBusinessRulesStage(new StubUniversityResolver(), new StubReportMasterResolver());
        if (expectedCount < 0)
        {
            var ex = Assert.Throws<StatForeignStudentStatisticsImportException>(() => rules.Execute(validated));
            var issue = Assert.Single(ex.Issues);
            Assert.Equal("TotalMismatch", issue.Code);
            Assert.Equal("Foreign", issue.Field);
            Assert.Equal(4, issue.SourceRowNumber);
            return;
        }
        var ruled = rules.Execute(validated);
        Assert.Single(ruled.Rows);
        Assert.Equal(expectedCount, new StatForeignStudentStatisticsShapeTargetStage().Execute(ruled).Rows.Count);
    }


    /// <summary>
    /// 測試目標：確認學3-5 會固定寫入 GRADE=G、DATA_TYPE=NATION，且只持久化身份別男/女列。
    /// </summary>
    [Fact]
    public void Shape_target_expands_graduate_sheet()
    {
        var validated = new StatForeignStudentStatisticsValidateStage().Execute([new StatForeignStudentStatisticsSourceWorkbook(
            "source.xlsx",
            "學3-5",
            GraduateHeaders,
            [
                new StatForeignStudentStatisticsWorksheetRow(
                    5,
                    ["114", "0001", "01111001", "教育學系", "D", "B", "392", "10", "4", "6", "4", "1", "3", "2", "1", "1", "1", "1", "0", "3", "1", "2"]),
            ],
            "flat")]);

        var business = new StatForeignStudentStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubReportMasterResolver()).Execute(validated);

        Assert.Single(business.Rows);
        var shaped = new StatForeignStudentStatisticsShapeTargetStage().Execute(business);

        Assert.Equal(8, shaped.Rows.Count);
        Assert.All(shaped.Rows, row =>
        {
            Assert.Equal("392", row.Nation);
            Assert.Equal("G", row.Grade);
            Assert.Equal("NATION", row.DataType);
            Assert.Equal(0m, row.ForeignPercent);
            Assert.True(row.Gender is "Male" or "Female");
        });
    }

    /// <summary>
    /// 測試目標：確認學3-7 保留 raw grade text，並寫入 ForeignTotal(男/女) 使 SQL 寫入與 Excel 合計欄對齊。
    /// </summary>
    [Fact]
    public void Shape_target_keeps_raw_grade_for_by_grade_sheet()
    {
        var validated = new StatForeignStudentStatisticsValidateStage().Execute([new StatForeignStudentStatisticsSourceWorkbook(
            "source.xlsx",
            "學3-7",
            ByGradeHeaders,
            [
                new StatForeignStudentStatisticsWorksheetRow(
                    5,
                    ["114", "0001", "01111001", "教育學系", "D", "B", "392", "191", "10", "4", "6", "4", "1", "3", "2", "1", "1", "1", "1", "0", "3", "1", "2"]),
            ],
            "flat")]);

        var business = new StatForeignStudentStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubReportMasterResolver()).Execute(validated);

        Assert.Single(business.Rows);
        var shaped = new StatForeignStudentStatisticsShapeTargetStage().Execute(business);

        Assert.Equal(10, shaped.Rows.Count);
        Assert.All(shaped.Rows, row =>
        {
            Assert.Equal("191", row.Grade);
            Assert.Equal("392", row.Nation);
            Assert.Equal("NATION", row.DataType);
        });

        var foreignTotalRows = shaped.Rows
            .Where(static row => row.IdentityStatus == "ForeignTotal")
            .OrderBy(row => row.Gender)
            .ToArray();
        Assert.Equal(2, foreignTotalRows.Length);
        Assert.Equal(("Female", 6), (foreignTotalRows[0].Gender, foreignTotalRows[0].Count));
        Assert.Equal(("Male", 4), (foreignTotalRows[1].Gender, foreignTotalRows[1].Count));

        var categoryMale = shaped.Rows
            .Where(row => (row.IdentityStatus is "Foreign" or "Overseas" or "Hk" or "China") && row.Gender == "Male")
            .Sum(static row => row.Count);
        var categoryFemale = shaped.Rows
            .Where(row => (row.IdentityStatus is "Foreign" or "Overseas" or "Hk" or "China") && row.Gender == "Female")
            .Sum(static row => row.Count);

        Assert.Equal(4, categoryMale);
        Assert.Equal(6, categoryFemale);
    }

    /// <summary>
    /// 測試目標：確認 total mismatch 仍會被當成 validation error 回報。
    /// </summary>
    [Fact]
    public void Apply_business_rules_rejects_rows_when_total_does_not_match_gender_sum()
    {
        var validated = new StatForeignStudentStatisticsValidateStage().Execute([new StatForeignStudentStatisticsSourceWorkbook(
            "source.xlsx",
            "學3-1~4",
            CurrentStudentHeaders,
            [
                new StatForeignStudentStatisticsWorksheetRow(
                    4,
                    ["114", "0001", "01111001", "教育學系", "D", "B", "21", "8", "12", "200", "10.50", "10", "4", "6", "5", "2", "3", "3", "1", "2", "2", "1", "1"]),
            ],
            "flat")]);

        var ex = Assert.Throws<StatForeignStudentStatisticsImportException>(() => new StatForeignStudentStatisticsApplyBusinessRulesStage(
            new StubUniversityResolver(),
            new StubReportMasterResolver()).Execute(validated));

        Assert.Equal("TotalMismatch", ex.Issues.Single().Code);
    }

    /// <summary>
    /// 測試目標：確認 write plan 會投影到 HEIP foreign table 欄位與 legacy audit defaults。
    /// </summary>
    [Fact]
    public void Prepare_write_projects_heip_columns_and_legacy_audit_defaults()
    {
        var batch = new StatForeignStudentStatisticsBatch(
        [
            new StatForeignStudentStatisticsRow(
                SourceRowNumber: 4,
                Year: "114",
                Semester: "1",
                DataSource: "STAT",
                UniversityId: "0001",
                UniversityKey: "UNI-0001",
                ReportMasterKey: "RPTMST-114-1",
                DepartmentId: "01111001",
                DepartmentName: "教育學系",
                Level: "B",
                Dns: "D",
                Nation: "392",
                AreaName: "日本",
                IdentityStatus: "Foreign",
                Admission: "-",
                Class: null,
                ForeignPercent: 0m,
                Grade: "G",
                Gender: "Male",
                Count: 3,
                DataType: "NATION"),
        ], "Legacy");

        var plan = new StatForeignStudentStatisticsPrepareWriteStage().Execute(new StatForeignStudentStatisticsPrepareWriteInput(batch, true));

        Assert.Equal("STAT_FOREIGN_STUDENT_STATISTICS", plan.TableName);
        Assert.Single(plan.Rows);
        Assert.Equal("FS0000000001", plan.Rows[0].TemporaryForeignStudentKey);
        Assert.Equal(1, plan.Rows[0].ForeignStudentSerialKey);
        Assert.Equal("Y", plan.Rows[0].HaveData);
        Assert.Equal("N", plan.Rows[0].Active);
        Assert.Equal("Robot", plan.Rows[0].TransactionUserKey);
        Assert.Equal("NATION", plan.Rows[0].DataType);
        Assert.Equal("日本", plan.Rows[0].AreaName);
    }

    /// <summary>
    /// 測試目標：確認 data model constructor member names 與 HEIP table columns 一致。
    /// </summary>
    [Fact]
    public void Data_model_member_names_match_heip_columns()
    {
        var parameters = typeof(StatForeignStudentStatisticsDataModel)
            .GetConstructors()
            .Single()
            .GetParameters()
            .Select(static parameter => parameter.Name!)
            .ToArray();

        Assert.Equal(
        [
            "RPT_SEQ",
            "FOREIGN_STUDENT_KEY",
            "FOREIGN_STUDENT_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "DEPARTMENT_ID",
            "DEPARTMENT_NAME",
            "LEVEL",
            "DNS",
            "NATION",
            "AREA_NAME",
            "IDENTITY_STATUS",
            "ADMISSION",
            "CLASS",
            "FOREIGN_PERCENT",
            "GRADE",
            "GENDER",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "DATA_TYPE",
        ], parameters);
    }

    /// <summary>
    /// 測試目標：確認 bulk insert DataTable 的欄位 shape 與 HEIP target schema 一致。
    /// </summary>
    [Fact]
    public void Data_table_uses_heip_target_column_shape()
    {
        var table = StatForeignStudentStatisticsDataTable.Create(
        [
            new StatForeignStudentStatisticsDataModel(
                RPT_SEQ: 0,
                FOREIGN_STUDENT_KEY: "000000000001",
                FOREIGN_STUDENT_SERIAL_KEY: 1,
                RPT_MST_KEY: "PERIOD-114-1",
                DATA_SOURCE: "STAT",
                UNIVERSITY_KEY: "UNI-0001",
                DEPARTMENT_ID: "01111001",
                DEPARTMENT_NAME: "教育學系",
                LEVEL: "B",
                DNS: "D",
                NATION: "392",
                AREA_NAME: "日本",
                IDENTITY_STATUS: "Foreign",
                ADMISSION: "-",
                CLASS: null,
                FOREIGN_PERCENT: 0m,
                GRADE: "G",
                GENDER: "Male",
                COUNT: 3,
                HAVE_DATA: "Y",
                ACTIVE: "N",
                TRX_DATE: "2026/05/22 12:00:00",
                TRX_USER_KEY: "Robot",
                TRX_USER_SERIAL_KEY: 1,
                DATA_TYPE: "NATION"),
        ]);

        Assert.Equal("dbo.STAT_FOREIGN_STUDENT_STATISTICS", table.TableName);
        Assert.Equal(
        [
            "RPT_SEQ",
            "FOREIGN_STUDENT_KEY",
            "FOREIGN_STUDENT_SERIAL_KEY",
            "RPT_MST_KEY",
            "DATA_SOURCE",
            "UNIVERSITY_KEY",
            "DEPARTMENT_ID",
            "DEPARTMENT_NAME",
            "LEVEL",
            "DNS",
            "NATION",
            "AREA_NAME",
            "IDENTITY_STATUS",
            "ADMISSION",
            "CLASS",
            "FOREIGN_PERCENT",
            "GRADE",
            "GENDER",
            "COUNT",
            "HAVE_DATA",
            "ACTIVE",
            "TRX_DATE",
            "TRX_USER_KEY",
            "TRX_USER_SERIAL_KEY",
            "DATA_TYPE",
        ], table.Columns.Cast<DataColumn>().Select(static column => column.ColumnName));
        Assert.False(table.Columns["FOREIGN_STUDENT_KEY"]!.AllowDBNull);
        Assert.Equal(12, table.Columns["FOREIGN_STUDENT_KEY"]!.MaxLength);
        Assert.True(table.Columns["CLASS"]!.AllowDBNull);
        Assert.Equal(DBNull.Value, table.Rows[0]["CLASS"]);
    }

    /// <summary>
    /// 測試目標：確認 JSON persistence 只落 artifact，不產生資料庫 side effect。
    /// </summary>
    [Fact]
    public void Json_persistence_writes_artifact_without_database_side_effects()
    {
        var outputPath = Path.Combine(Path.GetTempPath(), $"stat-foreign-student-statistics-artifact-{Guid.NewGuid():N}.json");
        var persistence = new JsonStatForeignStudentStatisticsPersistence();
        var request = new StatForeignStudentStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學3-5",
            DryRun: true,
            OutputFormat: "json",
            Target: StatForeignStudentStatisticsPersistenceTarget.Json,
            OutputPath: outputPath);

        try
        {
            var result = persistence.Commit(CreateWritePlan(), request);

            Assert.Equal("json", result.Provider);
            Assert.False(result.HasDatabaseSideEffects);
            Assert.True(File.Exists(outputPath));

            using var document = JsonDocument.Parse(File.ReadAllText(outputPath));
            var root = document.RootElement;
            Assert.Equal("ipweb.student.stat-foreign-student-statistics.persistence-artifact.v1", root.GetProperty("schema").GetString());
            Assert.Equal("STAT_FOREIGN_STUDENT_STATISTICS", root.GetProperty("writePlan").GetProperty("tableName").GetString());
            Assert.Equal("FS0000000001", root.GetProperty("writePlan").GetProperty("rows")[0].GetProperty("temporaryForeignStudentKey").GetString());
        }
        finally
        {
            if (File.Exists(outputPath))
            {
                File.Delete(outputPath);
            }
        }
    }

    /// <summary>
    /// 測試目標：確認 SQL persistence 會配置 foreign key、bulk insert 並 commit。
    /// </summary>
    [Fact]
    public void Sql_persistence_allocates_foreign_student_keys_bulk_inserts_and_commits()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStatForeignStudentStatisticsPersistence(
            new RecordingDbContextFactory(context),
            new StubSysSequenceService(),
            () => new DateTime(2026, 5, 22, 12, 0, 0));
        var request = new StatForeignStudentStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學3-5",
            DryRun: false,
            OutputFormat: "json",
            Target: StatForeignStudentStatisticsPersistenceTarget.Mssql);

        var result = persistence.Commit(CreateWritePlan(), request);

        Assert.Equal("mssql", result.Provider);
        Assert.True(result.HasDatabaseSideEffects);
        Assert.True(context.Committed);
        Assert.Single(context.BulkTables);
        Assert.Equal("dbo.STAT_FOREIGN_STUDENT_STATISTICS", context.BulkTables[0].TableName);
        Assert.Equal("000000000001", context.BulkTables[0].Rows[0]["FOREIGN_STUDENT_KEY"]);
        Assert.Equal("2026/05/22 12:00:00", context.BulkTables[0].Rows[0]["TRX_DATE"]);
        Assert.Equal("NATION", context.BulkTables[0].Rows[0]["DATA_TYPE"]);
    }

    /// <summary>
    /// 測試目標：確認 SQL persistence 會把配置到的 SEQ_RPT key range 回推成連續的 RPT_SEQ。
    /// </summary>
    [Fact]
    public void Sql_persistence_derives_rpt_seq_from_allocated_sequence_key_range()
    {
        var context = new RecordingDbContext();
        var persistence = new SqlStatForeignStudentStatisticsPersistence(
            new RecordingDbContextFactory(context),
            new StubSysSequenceService(371),
            () => new DateTime(2026, 5, 22, 12, 0, 0));
        var request = new StatForeignStudentStatisticsImportRequest(
            FilePath: "input.xlsx",
            SheetName: "學3-5",
            DryRun: false,
            OutputFormat: "json",
            Target: StatForeignStudentStatisticsPersistenceTarget.Mssql);

        persistence.Commit(CreateWritePlan(), request);

        Assert.Equal(370, context.BulkTables[0].Rows[0]["RPT_SEQ"]);
        Assert.Equal("000000000173", context.BulkTables[0].Rows[0]["FOREIGN_STUDENT_KEY"]);
    }

    private static readonly string[] CurrentStudentHeaders =
    [
        "學年度",
        "學校代碼",
        "科系代碼",
        "科系名稱",
        "日夜別",
        "等級別",
        "計",
        "男",
        "女",
        "總學生數",
        "日間學制境外學位生比例",
        "外生",
        "外生男",
        "外生女",
        "僑生",
        "僑生男",
        "僑生女",
        "港澳生",
        "港澳生男",
        "港澳生女",
        "陸生",
        "陸生男",
        "陸生女",
    ];

    private static readonly string[] GraduateHeaders =
    [
        "學年度",
        "學校代碼",
        "科系代碼",
        "科系名稱",
        "日夜別",
        "等級別",
        "國別代碼",
        "合計",
        "合計男",
        "合計女",
        "畢業外國學生",
        "畢業外國學生男",
        "畢業外國學生女",
        "畢業僑生",
        "畢業僑生男",
        "畢業僑生女",
        "畢業港澳生",
        "畢業港澳生男",
        "畢業港澳生女",
        "畢業大陸地區來臺學位生",
        "畢業大陸地區來臺學位生男",
        "畢業大陸地區來臺學位生女",
    ];

    private static readonly string[] ByGradeHeaders =
    [
        "學年度",
        "學校代碼",
        "科系代碼",
        "科系名稱",
        "日夜別",
        "等級別",
        "國別代碼",
        "年級別",
        "合計",
        "合計男",
        "合計女",
        "外國學生",
        "外國學生男",
        "外國學生女",
        "僑生",
        "僑生男",
        "僑生女",
        "港澳生",
        "港澳生男",
        "港澳生女",
        "大陸地區來臺學位生",
        "大陸地區來臺學位生男",
        "大陸地區來臺學位生女",
    ];

    private static StatForeignStudentStatisticsWritePlan CreateWritePlan()
        => new(
            TableName: "STAT_FOREIGN_STUDENT_STATISTICS",
            DryRun: false,
            UniversityResolutionMode: "Legacy",
            Rows:
            [
                new StatForeignStudentStatisticsWritePlanRow(
                    RptSeq: 0,
                    TemporaryForeignStudentKey: "FS0000000001",
                    ForeignStudentSerialKey: 1,
                    ReportMasterKey: "RPTMST-114-1",
                    DataSource: "STAT",
                    UniversityKey: "UNI-0001",
                    DepartmentId: "01111001",
                    DepartmentName: "教育學系",
                    Level: "B",
                    Dns: "D",
                    Nation: "392",
                    AreaName: "日本",
                    IdentityStatus: "Foreign",
                    Admission: "-",
                    Class: null,
                    ForeignPercent: 0m,
                    Grade: "G",
                    Gender: "Male",
                    Count: 3,
                    HaveData: "Y",
                    Active: "N",
                    TransactionUserKey: "Robot",
                    TransactionUserSerialKey: 1,
                    DataType: "NATION"),
            ]);

    private sealed class StubUniversityResolver : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => $"UNI-{universityId}";
    }

    private sealed class StubReportMasterResolver : IStatForeignStudentStatisticsRptMstKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber) => $"RPTMST-{year}-{semester}";
    }

    private sealed class StubSysSequenceService(params int[] values) : ISysSequenceService
    {
        public string[] GetsysKey(IAccountingDbContext context, string seqId, int count)
        {
            var allocated = values.Length == 0
                ? Enumerable.Range(1, count).ToArray()
                : values;

            Assert.Equal(count, allocated.Length);
            return allocated.Select(LegacySysSequenceKey.Format).ToArray();
        }
    }

    private sealed class RecordingDbContextFactory(RecordingDbContext context) : IAccountingDbContextFactory
    {
        public IAccountingDbContext Create() => context;
    }

    private sealed class RecordingDbContext : IAccountingDbContext
    {
        public IDbConnection Connection => throw new NotSupportedException();

        public IDbTransaction Transaction => throw new NotSupportedException();

        public List<DataTable> BulkTables { get; } = [];

        public bool Committed { get; private set; }

        public void BulkInsert(DataTable table) => BulkTables.Add(table);

        public void Commit() => Committed = true;

        public void Dispose()
        {
        }
    }
}
