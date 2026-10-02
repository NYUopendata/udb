using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class StatStudentStatisticsWorksheetReaderIntegrationTests
{
    [Fact]
    public void Read_detects_stat_p3_student_count_header_block_without_mutating_data_rows()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            ["大專校院學生數"],
            ["單位：人"],
            ["學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "日間∕進修別", "等級別", "計", "男", "女", "學校代號", "科系代號"],
            ["114", "公立", "一般", "國立政治大學", "教育學系", "D", "B", "216", "58", "158", "0001", "01111001"],
        ]);

        var workbook = new StatStudentStatisticsWorksheetReader().Read(
            new StatStudentStatisticsImportRequest(path, null, true, "json", OutputPath: "out.json"));

        Assert.Equal("stat_p3_student_count_header_block", workbook.SourceShape);
        Assert.Equal("學年度", workbook.Headers[0]);
        Assert.Single(workbook.Rows);
        Assert.Equal(4, workbook.Rows[0].RowNumber);
        Assert.Equal("日間∕進修別", workbook.Headers[5]);
        Assert.Equal("D", workbook.Rows[0].Cells[5]);
        Assert.Equal("B", workbook.Rows[0].Cells[6]);
        Assert.Equal("216", workbook.Rows[0].Cells[7]);
    }

    [Fact]
    public void Read_accepts_python_normalized_flat_headers_for_student_slice()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            ["學年度", "設立別", "學校類別", "學校名稱", "科系名稱", "日夜別", "等級別", "計", "男", "女", "學校代碼", "科系代碼"],
            ["114", "公立", "一般", "國立政治大學", "教育學系", "D", "B", "216", "58", "158", "0001", "01111001"],
        ], "學1-1", "統計處學生類學1-1.normalized.xlsx");

        var workbook = new StatStudentStatisticsWorksheetReader().Read(
            new StatStudentStatisticsImportRequest(path, "學1-1", true, "json", OutputPath: "out.json"));

        Assert.Equal("importexcel_flat_headers", workbook.SourceShape);
        Assert.Equal("日夜別", workbook.Headers[5]);
        Assert.Equal("學校代碼", workbook.Headers[10]);
        Assert.Single(workbook.Rows);
        Assert.Equal(2, workbook.Rows[0].RowNumber);
        Assert.Equal("216", workbook.Rows[0].Cells[7]);
        Assert.Equal("0001", workbook.Rows[0].Cells[10]);
    }

    [Fact]
    public void Read_detects_stat_p3_graduate_grouped_headers_and_materializes_canonical_headers()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            ["大專校院畢業生"],
            ["單位：人"],
            ["學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "日間∕進修別", "等級別", "總畢業生", "", "", "畢業生取得輔系資格人數", "", "", "畢業生取得雙主修資格人數", "", "", "學校代號", "科系代號"],
            ["", "", "", "", "", "", "", "計", "男", "女", "計", "男", "女", "計", "男", "女", "", ""],
            ["114", "公立", "一般", "國立政治大學", "教育學系", "D", "B", "108", "48", "60", "12", "5", "7", "8", "3", "5", "0001", "01111001"],
        ], "學2-1", "統計處學生類學2-1.raw.xlsx");

        var workbook = new StatStudentStatisticsWorksheetReader().Read(
            new StatStudentStatisticsImportRequest(path, "學2-1", true, "json", OutputPath: "out.json"));

        Assert.Equal("stat_p3_graduate_student_grouped_header_block", workbook.SourceShape);
        Assert.Equal("總畢業生計", workbook.Headers[7]);
        Assert.Equal("總畢業生男", workbook.Headers[8]);
        Assert.Equal("畢業生取得雙主修資格人數女", workbook.Headers[15]);
        Assert.Single(workbook.Rows);
        Assert.Equal(5, workbook.Rows[0].RowNumber);
        Assert.Equal("108", workbook.Rows[0].Cells[7]);
        Assert.Equal("3", workbook.Rows[0].Cells[14]);
    }

    [Fact]
    public void Read_accepts_python_normalized_flat_headers_for_graduate_slice()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            [
                "學年度", "設立別", "學校類別", "學校名稱", "科系名稱", "日夜別", "等級別",
                "畢業生數-小計", "畢業生數-男", "畢業生數-女",
                "畢業生取得輔系資格人數-小計", "畢業生取得輔系資格人數-男", "畢業生取得輔系資格人數-女",
                "畢業生取得雙主修資格人數-小計", "畢業生取得雙主修資格人數-男", "畢業生取得雙主修資格人數-女",
                "學校代碼", "科系代碼",
            ],
            ["114", "公立", "一般", "國立政治大學", "教育學系", "D", "B", "108", "48", "60", "12", "5", "7", "8", "3", "5", "0001", "01111001"],
        ], "學2-1", "統計處學生類學2-1.normalized.xlsx");

        var workbook = new StatStudentStatisticsWorksheetReader().Read(
            new StatStudentStatisticsImportRequest(path, "學2-1", true, "json", OutputPath: "out.json"));

        Assert.Equal("importexcel_flat_headers", workbook.SourceShape);
        Assert.Equal("畢業生數-小計", workbook.Headers[7]);
        Assert.Equal("畢業生取得雙主修資格人數-女", workbook.Headers[15]);
        Assert.Single(workbook.Rows);
        Assert.Equal(2, workbook.Rows[0].RowNumber);
        Assert.Equal("12", workbook.Rows[0].Cells[10]);
        Assert.Equal("0001", workbook.Rows[0].Cells[16]);
    }
}
