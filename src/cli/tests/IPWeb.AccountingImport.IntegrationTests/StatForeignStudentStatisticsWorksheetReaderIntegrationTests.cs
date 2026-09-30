using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class StatForeignStudentStatisticsWorksheetReaderIntegrationTests
{
    /// <summary>
    /// 測試目標：確認 reader 能從 raw grouped 學3-1~4 讀出合併後 headers 與資料列。
    /// </summary>
    [Fact]
    public void Read_detects_grouped_current_sheet_headers()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            ["大專校院境外學生統計"],
            ["學年度", "學校代碼", "科系代碼", "科系名稱", "日間∕進修別", "等級別", "", "", "", "總學生數", "日間學制境外學位生比例", "外生", "", "", "僑生", "", "", "港澳生", "", "", "陸生", "", ""],
            ["", "", "", "", "", "", "計", "男", "女", "", "", "計", "男", "女", "計", "男", "女", "計", "男", "女", "計", "男", "女"],
            ["114", "0001", "01111001", "教育學系", "D", "B", "20", "8", "12", "200", "10.50", "10", "4", "6", "5", "2", "3", "3", "1", "2", "2", "1", "1"],
        ], "學3-1~4", "統計處學生類學3-1~4.raw.xlsx");

        var workbook = new StatForeignStudentStatisticsWorksheetReader().Read(
            new StatForeignStudentStatisticsImportRequest(path, "學3-1~4", true, "json", OutputPath: "out.json"));

        Assert.Equal("raw-grouped", workbook.SourceShape);
        Assert.Equal("外生男", workbook.Headers[12]);
        Assert.Equal("陸生女", workbook.Headers[22]);
        Assert.Single(workbook.Rows);
        Assert.Equal(4, workbook.Rows[0].RowNumber);
        Assert.Equal("10.50", workbook.Rows[0].Cells[10]);
        Assert.Equal("4", workbook.Rows[0].Cells[12]);
    }

    /// <summary>
    /// 測試目標：確認 reader 能接受 normalized 學3-1~4 flat headers，包含 canonicalized identity 欄位。
    /// </summary>
    [Fact]
    public void Read_accepts_normalized_current_sheet_flat_headers()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            [
                "學年度", "設立別", "學校類別", "學校名稱", "科系名稱", "日夜別", "等級別",
                "合計", "合計男", "合計女", "日間學制境外學位生比例", "學校代碼", "科系代碼", "在學總學生",
                "外籍生", "外籍生男", "外籍生女", "僑生", "僑生男", "僑生女",
                "港澳生", "港澳生男", "港澳生女",
                "大陸地區來臺學位生", "大陸地區來臺學位生男", "大陸地區來臺學位生女",
                "備註",
            ],
            [
                "114", "公立", "一般", "國立政治大學", "教育學系", "D", "B",
                "20", "8", "12", "10.50", "0001", "01111001", "200",
                "10", "4", "6", "5", "2", "3",
                "3", "1", "2",
                "2", "1", "1",
                "",
            ],
        ], "學3-1~4", "統計處學生類學3-1~4.normalized.xlsx");

        var workbook = new StatForeignStudentStatisticsWorksheetReader().Read(
            new StatForeignStudentStatisticsImportRequest(path, "學3-1~4", true, "json", OutputPath: "out.json"));

        Assert.Equal("flat", workbook.SourceShape);
        Assert.Equal("大陸地區來臺學位生女", workbook.Headers[25]);
        Assert.Single(workbook.Rows);
        Assert.Equal(2, workbook.Rows[0].RowNumber);
        Assert.Equal("10.50", workbook.Rows[0].Cells[10]);
        Assert.Equal("2", workbook.Rows[0].Cells[23]);
    }

    /// <summary>
    /// 測試目標：確認 reader 能接受 normalized 學3-5 flat headers。
    /// </summary>
    [Fact]
    public void Read_accepts_normalized_graduate_flat_headers()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            ["學年度", "學校代碼", "科系代碼", "科系名稱", "日夜別", "等級別", "國別代碼", "合計", "合計男", "合計女", "外國學生", "外國學生男", "外國學生女", "僑生", "僑生男", "僑生女", "港澳生", "港澳生男", "港澳生女", "大陸地區來臺學位生", "大陸地區來臺學位生男", "大陸地區來臺學位生女"],
            ["114", "0001", "01111001", "教育學系", "D", "B", "392", "10", "4", "6", "4", "1", "3", "2", "1", "1", "1", "1", "0", "3", "1", "2"],
        ], "學3-5", "統計處學生類學3-5.normalized.xlsx");

        var workbook = new StatForeignStudentStatisticsWorksheetReader().Read(
            new StatForeignStudentStatisticsImportRequest(path, "學3-5", true, "json", OutputPath: "out.json"));

        Assert.Equal("flat", workbook.SourceShape);
        Assert.Equal("國別代碼", workbook.Headers[6]);
        Assert.Single(workbook.Rows);
        Assert.Equal(2, workbook.Rows[0].RowNumber);
        Assert.Equal("392", workbook.Rows[0].Cells[6]);
        Assert.Equal("3", workbook.Rows[0].Cells[19]);
    }

    /// <summary>
    /// 測試目標：確認 reader 能接受 normalized 學3-7 flat headers。
    /// </summary>
    [Fact]
    public void Read_accepts_normalized_by_grade_flat_headers()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            ["學年度", "學校代碼", "科系代碼", "科系名稱", "日夜別", "等級別", "國別代碼", "年級別", "合計", "合計男", "合計女", "外國學生", "外國學生男", "外國學生女", "僑生", "僑生男", "僑生女", "港澳生", "港澳生男", "港澳生女", "大陸地區來臺學位生", "大陸地區來臺學位生男", "大陸地區來臺學位生女"],
            ["114", "0001", "01111001", "教育學系", "D", "B", "392", "191", "10", "4", "6", "4", "1", "3", "2", "1", "1", "1", "1", "0", "3", "1", "2"],
        ], "學3-7", "統計處學生類學3-7.normalized.xlsx");

        var workbook = new StatForeignStudentStatisticsWorksheetReader().Read(
            new StatForeignStudentStatisticsImportRequest(path, "學3-7", true, "json", OutputPath: "out.json"));

        Assert.Equal("flat", workbook.SourceShape);
        Assert.Equal("年級別", workbook.Headers[7]);
        Assert.Single(workbook.Rows);
        Assert.Equal(2, workbook.Rows[0].RowNumber);
        Assert.Equal("191", workbook.Rows[0].Cells[7]);
        Assert.Equal("1", workbook.Rows[0].Cells[21]);
    }
}
