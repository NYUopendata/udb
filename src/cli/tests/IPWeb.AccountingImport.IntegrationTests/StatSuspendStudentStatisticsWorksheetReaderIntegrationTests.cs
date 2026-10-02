using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class StatSuspendStudentStatisticsWorksheetReaderIntegrationTests
{
    /// <summary>
    /// 測試目標：raw `學13` grouped-header block 可被 reader 偵測，且資料列不會被 reader 變形。
    /// </summary>
    [Fact]
    public void Read_detects_raw_grouped_header_block_without_mutating_data_rows()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            ["大專校院及宗教研修學院學生休學人數"],
            ["單位：人"],
            [
                "學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "日間/進修", "等級別", "性別", "學生總人數",
                "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數",
                "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數",
                "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數",
                "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數",
                "於學期底處於休學狀態之人數", "學校代號", "科系代號(113版)",
            ],
            [
                "", "", "", "", "", "", "", "", "",
                "總計", "學生自請休學原因", "學生自請休學原因", "學生自請休學原因", "學生自請休學原因", "學生自請休學原因",
                "學生自請休學原因", "學生自請休學原因", "學生自請休學原因", "學生自請休學原因", "學生自請休學原因",
                "學生自請休學原因", "學生自請休學原因", "學生自請休學原因", "學生自請休學原因",
                "學校勒令休學原因", "學校勒令休學原因", "", "",
            ],
            [
                "", "", "", "", "", "", "", "", "",
                "", "傷病", "經濟困難", "就讀學校、科系不符期待", "學業成績不佳", "工作", "懷孕", "育嬰", "兵役", "出國", "論文撰寫",
                "就學環境", "家務或家人照顧", "考試訓練", "其他", "違反校規", "其他", "", "",
            ],
            [
                "114", "公立", "一般大學", "國立政治大學", "教育學系", "D", "D", "女",
                "49", "8", "0", "0", "0", "0", "6", "0", "1", "0", "0", "0", "0", "0", "0", "0", "1", "0", "0001", "01111001",
            ],
        ], "學13", "統計處學生類學13.xlsx");

        var workbook = new StatSuspendStudentStatisticsWorksheetReader().Read(
            new StatSuspendStudentStatisticsImportRequest(path, "學13", true, "json", OutputPath: "out.json"));

        Assert.Equal("stat_p2_suspend_student_grouped_header_block", workbook.SourceShape);
        Assert.Equal("於學期底處於休學狀態之人數總計", workbook.Headers[9]);
        Assert.Equal("於學期底處於休學狀態之人數學生自請休學原因傷病", workbook.Headers[10]);
        Assert.Equal("於學期底處於休學狀態之人數學校勒令休學原因違反校規", workbook.Headers[24]);
        Assert.Single(workbook.Rows);
        Assert.Equal(6, workbook.Rows[0].RowNumber);
        Assert.Equal("49", workbook.Rows[0].Cells[8]);
        Assert.Equal("8", workbook.Rows[0].Cells[9]);
        Assert.Equal("0001", workbook.Rows[0].Cells[26]);
    }

    /// <summary>
    /// 測試目標：Python normalized flat headers 版本的 `學13` 也可直接被 reader 接受。
    /// </summary>
    [Fact]
    public void Read_accepts_python_normalized_flat_headers()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            [
                "學年度", "設立別", "學校類別", "學校名稱", "科系名稱", "日間/進修", "等級別", "性別", "學生總人數",
                "於學期底處於休學狀態之人數總計", "學生自請休學原因傷病", "學生自請休學原因經濟困難", "學生自請休學原因就讀學校、科系不符期待",
                "學生自請休學原因學業成績不佳", "學生自請休學原因工作", "學生自請休學原因懷孕", "學生自請休學原因育嬰",
                "學生自請休學原因兵役", "學生自請休學原因出國", "學生自請休學原因論文撰寫", "學生自請休學原因就學環境",
                "學生自請休學原因家務或家人照顧", "學生自請休學原因考試訓練", "學生自請休學原因其他", "學校勒令休學原因違反校規",
                "學校勒令休學原因其他", "學校代碼", "科系代碼",
            ],
            [
                "114", "公立", "一般大學", "國立政治大學", "教育學系", "D", "D", "女",
                "49", "8", "0", "0", "0", "0", "6", "0", "1", "0", "0", "0", "0", "0", "0", "0", "1", "0", "0001", "01111001",
            ],
        ], "學13", "統計處學生類學13.normalized.xlsx");

        var workbook = new StatSuspendStudentStatisticsWorksheetReader().Read(
            new StatSuspendStudentStatisticsImportRequest(path, "學13", true, "json", OutputPath: "out.json"));

        Assert.Equal("importexcel_flat_headers", workbook.SourceShape);
        Assert.Equal("於學期底處於休學狀態之人數總計", workbook.Headers[9]);
        Assert.Equal("學生自請休學原因傷病", workbook.Headers[10]);
        Assert.Equal("學校勒令休學原因違反校規", workbook.Headers[24]);
        Assert.Single(workbook.Rows);
        Assert.Equal(2, workbook.Rows[0].RowNumber);
        Assert.Equal("8", workbook.Rows[0].Cells[9]);
        Assert.Equal("0001", workbook.Rows[0].Cells[26]);
    }
}
