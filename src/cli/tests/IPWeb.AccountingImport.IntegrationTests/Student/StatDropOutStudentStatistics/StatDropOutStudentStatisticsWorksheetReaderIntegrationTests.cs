using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class StatDropOutStudentStatisticsWorksheetReaderIntegrationTests
{
    /// <summary>
    /// 測試目標：raw `學14` grouped-header block 可被 reader 偵測，且資料列不會被 reader 變形。
    /// </summary>
    [Fact]
    public void Read_detects_raw_grouped_header_block_without_mutating_data_rows()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            ["大專校院及宗教研修學院學生退學人數"],
            ["單位：人"],
            [
                "學年度", "學期", "設立別", "學校類別", "學校名稱", "系所名稱", "學制名稱", "日間/進修", "學制", "性別",
                "學生總人數", "學期間退學人數", "學期間退學人數", "學期間退學人數", "學期間退學人數", "學期間退學人數",
                "學期間退學人數", "學期間退學人數", "學期間退學人數", "學期間退學人數", "學期間退學人數", "學期間退學人數",
                "學期間退學人數", "學期間退學人數", "學期間退學人數", "學期間退學人數", "學校代號", "科系代號(113版)",
            ],
            [
                "", "", "", "", "", "", "", "", "", "",
                "", "總計", "學生自請退學", "學生自請退學", "學生自請退學", "學生自請退學", "學生自請退學", "學生自請退學",
                "學生自請退學", "學生自請退學", "學校勒令退學", "學校勒令退學", "學校勒令退學", "學校勒令退學", "學校勒令退學",
                "學校勒令退學", "", "",
            ],
            [
                "", "", "", "", "", "", "", "", "", "",
                "", "", "小計", "因就讀學校、科系不符期待", "因懷孕", "因育嬰", "因傷病", "因經濟困難",
                "因工作", "其他(不含死亡)", "小計", "因成績不佳或曠課時數過多", "因操行成績低於標準",
                "因逾期未註冊", "因休學逾期未復學", "其他(不含開除學籍及死亡)", "", "",
            ],
            [
                "113", "2", "公立", "一般大學", "國立政治大學", "教育學系", "學士班", "D", "B", "女",
                "49", "8", "7", "0", "0", "1", "0", "0", "6", "0", "1", "1", "0", "0", "0", "0", "0001", "01111001",
            ],
        ], "學14", "統計處學生類學14.xlsx");

        var workbook = new StatDropOutStudentStatisticsWorksheetReader().Read(
            new StatDropOutStudentStatisticsImportRequest(path, "學14", true, "json", OutputPath: "out.json"));

        Assert.Equal("stat_p2_drop_out_student_grouped_header_block", workbook.SourceShape);
        Assert.Equal("學期間退學人數學生自請退學小計", workbook.Headers[12]);
        Assert.Equal("學期間退學人數學生自請退學因就讀學校、科系不符期待", workbook.Headers[13]);
        Assert.Equal("學期間退學人數學校勒令退學因成績不佳或曠課時數過多", workbook.Headers[21]);
        Assert.Single(workbook.Rows);
        Assert.Equal(6, workbook.Rows[0].RowNumber);
        Assert.Equal("2", workbook.Rows[0].Cells[1]);
        Assert.Equal("學士班", workbook.Rows[0].Cells[6]);
        Assert.Equal("01111001", workbook.Rows[0].Cells[27]);
    }

    /// <summary>
    /// 測試目標：Python normalized flat headers 版本的 `學14` 也可直接被 reader 接受。
    /// </summary>
    [Fact]
    public void Read_accepts_python_normalized_flat_headers()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            [
                "學年度", "學期", "設立別", "學校類別", "學校名稱", "科系名稱", "班次", "日夜別", "等級別", "性別",
                "學生總人數", "學期間退學人數總計", "學生自請退學小計", "學生自請退學原因就讀學校、科系不符期待",
                "學生自請退學原因懷孕", "學生自請退學原因育嬰", "學生自請退學原因傷病", "學生自請退學原因經濟困難",
                "學生自請退學原因工作", "學生自請退學原因其他(不含死亡)", "學校勒令退學小計",
                "學校勒令退學原因成績不佳或曠課時數過多", "學校勒令退學原因操行成績低於標準",
                "學校勒令退學原因逾期未註冊", "學校勒令退學原因休學逾期未復學",
                "學校勒令退學原因其他(不含開除學籍及死亡)", "學校代碼", "科系代碼",
            ],
            [
                "113", "2", "公立", "一般大學", "國立政治大學", "教育學系", "學士班", "D", "B", "女",
                "49", "8", "7", "0", "0", "1", "0", "0", "6", "0", "1", "1", "0", "0", "0", "0", "0001", "01111001",
            ],
        ], "學14", "統計處學生類學14.normalized.xlsx");

        var workbook = new StatDropOutStudentStatisticsWorksheetReader().Read(
            new StatDropOutStudentStatisticsImportRequest(path, "學14", true, "json", OutputPath: "out.json"));

        Assert.Equal("importexcel_flat_headers", workbook.SourceShape);
        Assert.Equal("學期間退學人數總計", workbook.Headers[11]);
        Assert.Equal("學生自請退學小計", workbook.Headers[12]);
        Assert.Equal("學校勒令退學原因成績不佳或曠課時數過多", workbook.Headers[21]);
        Assert.Single(workbook.Rows);
        Assert.Equal(2, workbook.Rows[0].RowNumber);
        Assert.Equal("學士班", workbook.Rows[0].Cells[6]);
        Assert.Equal("01111001", workbook.Rows[0].Cells[27]);
    }
}
