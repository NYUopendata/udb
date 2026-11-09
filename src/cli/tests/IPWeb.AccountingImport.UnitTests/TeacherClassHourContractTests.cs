using IPWeb.ReportImport.Cli.Teacher;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherClassHourContractTests
{
    [Theory]
    [InlineData("114")]
    [InlineData("115")]
    [InlineData("116")]
    public void Source_year_is_preserved_for_each_import_period(string year)
    {
        var row = new TeacherClassHourRow(2, year, "上", "0001", "某師", "男", "TW", "編制內", "專任", "011", "某系", null, null, "一般教師", "", "教授", "0", "在職", "T-1", null, null);
        var target = Assert.Single(new TeacherClassHourApplyBusinessRulesStage().Execute([row], TeacherClassHourSourceKind.Tvedb));
        Assert.Equal(year, target.Year);
        Assert.Equal("N", target.Active);
    }

    [Fact]
    public void Tvedb_normalized_rows_retain_zero_hours_and_original_row_number()
    {
        var source = new TeacherClassHourNormalizedSource(TeacherClassHourSourceKind.Tvedb,
            Workbook(TvedbHeaders, Row(2, TvedbHeaders.Length, "0", "T-1")), "/original/tvedb.xlsx", new string('a', 64), [2]);
        var row = Assert.Single(new TeacherClassHourValidateStage().Execute(source));
        Assert.Equal(2, row.OriginalRowNumber);
        Assert.Equal("0", row.ClassHour);
        Assert.Equal("T-1", row.ExternalTeacherId);
    }

    [Fact]
    public void Hedb_identical_values_remain_two_distinct_original_rows()
    {
        var values = Row(2, HedbHeaders.Length, "0", "聘任").Cells.ToArray();
        values[1] = "1";
        var source = new TeacherClassHourNormalizedSource(TeacherClassHourSourceKind.Hedb,
            Workbook(HedbHeaders, "教1", new WorksheetRow(2, values), new WorksheetRow(3, values)), "/original/hedb.xls", new string('b', 64), [4935, 4943]);
        var rows = new TeacherClassHourValidateStage().Execute(source);
        Assert.Equal([4935, 4943], rows.Select(r => r.OriginalRowNumber));
        Assert.All(rows, r => Assert.Equal("聘任", r.AppointmentStatus));
    }

    [Fact]
    public void Source_profile_must_reject_wrong_header_even_when_width_matches()
    {
        var wrong = TvedbHeaders.ToArray();
        wrong[2] = "學校代碼";
        var source = new TeacherClassHourNormalizedSource(TeacherClassHourSourceKind.Tvedb,
            Workbook(wrong, Row(2, wrong.Length, "1", "T-1")), "/original/tvedb.xlsx", new string('a', 64), [2]);
        Assert.ThrowsAny<Exception>(() => new TeacherClassHourValidateStage().Execute(source));
    }

    [Fact]
    public void Business_rules_preserve_zero_and_set_active_n()
    {
        var row = new TeacherClassHourRow(2, "114", "上", "0001", "某師", "男", "TW", "編制內", "專任", "011", "某系", null, null, "一般教師", "", "教授", "0", "在職", "T-1", null, null);
        var target = Assert.Single(new TeacherClassHourApplyBusinessRulesStage().Execute([row], TeacherClassHourSourceKind.Tvedb));
        Assert.Equal(0m, target.ClassHour);
        Assert.Equal("N", target.Active);
        Assert.Equal("1", target.Semester);
    }

    private static SourceWorkbook Workbook(IReadOnlyList<string> headers, params WorksheetRow[] rows)
        => Workbook(headers, "教4-1", rows);
    private static SourceWorkbook Workbook(IReadOnlyList<string> headers, string sheet, params WorksheetRow[] rows)
        => new("/normalized.xlsx", sheet, headers, rows, "/manifest.json");

    private static WorksheetRow Row(int rowNumber, int width, string hours, string last)
    {
        var values = Enumerable.Repeat("", width).ToArray();
        values[0] = "114"; values[1] = "上"; values[2] = "0001";
        values[4] = "某師"; values[17] = hours; values[19] = last;
        return new WorksheetRow(rowNumber, values);
    }

    private static readonly string[] TvedbHeaders = ["學年度", "學期", "學校代碼(統計處)", "學校名稱", "姓名", "性別", "國籍/地區代碼", "國籍/地區", "編制內/編制外", "專兼任", "主聘單位代碼(統計處)", "主聘單位", "合聘單位代碼(統計處)", "合聘單位", "教師分類", "借調", "聘書職級", "每周授課時數", "任職狀態", "資料庫教師識別碼"];
    private static readonly string[] HedbHeaders = ["學年度", "學期", "學校代碼(統計處)", "學校名稱", "姓名", "性別", "國籍/地區代碼", "國籍/地區", "編制內/外", "專兼任", "主聘單位代碼(統計處)", "主聘單位", "合聘單位代碼(統計處)", "合聘單位", "教師分類", "借調", "聘書職級", "每周授課時數", "任職狀態", "教師聘任情形", "主聘單位類別"];
}
