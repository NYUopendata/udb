using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class StatSystemRegistrationRateStatisticsWorksheetReaderIntegrationTests
{
    /// <summary>
    /// 測試目標：raw `學12-2` title/unit/header block 可被 reader 偵測，且資料列不會被 reader 變形。
    /// </summary>
    [Fact]
    public void Read_detects_raw_header_block_without_mutating_data_rows()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            ["大專校院各學制新生註冊率"],
            ["單位：%"],
            [
                "學年度", "設立別", "學校類別", "學校名稱", "日間/進修", "學制",
                "新生註冊率\n(含境外生)", "各學制招生特色說明", "學校代號", "核定總量招生名額",
                "新生保留入學資格人數", "實際註冊人數", "境外新生實際註冊人數", "核定擴充新生招生名額",
            ],
            [
                "114", "公立", "一般大學", "國立政治大學", "D", "B",
                "83.333333333333", "CFP O'Brien", "0001", "24", "0", "20", "1", "0",
            ],
        ], "學12-2", "統計處學生類學12-2.xlsx");

        var workbook = new StatSystemRegistrationRateStatisticsWorksheetReader().Read(
            new StatSystemRegistrationRateStatisticsImportRequest(path, "學12-2", true, "json", OutputPath: "out.json"));

        Assert.Equal("stat_p3_system_registration_rate_header_block", workbook.SourceShape);
        Assert.Equal("日間/進修", workbook.Headers[4]);
        Assert.Equal("新生註冊率\n(含境外生)", workbook.Headers[6]);
        Assert.Single(workbook.Rows);
        Assert.Equal(4, workbook.Rows[0].RowNumber);
        Assert.Equal("83.333333333333", workbook.Rows[0].Cells[6]);
        Assert.Equal("0001", workbook.Rows[0].Cells[8]);
    }

    /// <summary>
    /// 測試目標：Python normalized flat headers 版本的 `學12-2` 也可直接被 reader 接受。
    /// </summary>
    [Fact]
    public void Read_accepts_python_normalized_flat_headers()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            [
                "學年度", "設立別", "學校類別", "學校名稱", "日夜別", "等級別",
                "新生註冊率(含境外生)", "各學制招生特色說明", "學校代碼",
                "核定總量招生名額", "新生保留入學資格人數", "實際註冊人數", "境外新生實際註冊人數",
            ],
            [
                "114", "公立", "一般大學", "國立政治大學", "D", "B",
                "83.333333333333", "CFP O'Brien", "0001", "24", "0", "20", "1",
            ],
        ], "學12-2", "統計處學生類學12-2.normalized.xlsx");

        var workbook = new StatSystemRegistrationRateStatisticsWorksheetReader().Read(
            new StatSystemRegistrationRateStatisticsImportRequest(path, "學12-2", true, "json", OutputPath: "out.json"));

        Assert.Equal("importexcel_flat_headers", workbook.SourceShape);
        Assert.Equal("日夜別", workbook.Headers[4]);
        Assert.Equal("等級別", workbook.Headers[5]);
        Assert.Equal("學校代碼", workbook.Headers[8]);
        Assert.Single(workbook.Rows);
        Assert.Equal(2, workbook.Rows[0].RowNumber);
        Assert.Equal("83.333333333333", workbook.Rows[0].Cells[6]);
        Assert.Equal("0001", workbook.Rows[0].Cells[8]);
    }
}
