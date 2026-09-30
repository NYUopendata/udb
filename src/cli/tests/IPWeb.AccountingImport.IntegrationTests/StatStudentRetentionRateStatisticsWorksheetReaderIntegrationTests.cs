using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class StatStudentRetentionRateStatisticsWorksheetReaderIntegrationTests
{
    /// <summary>
    /// 測試目標：Python normalized flat headers 版本的 `學16` 可直接被 reader 接受。
    /// </summary>
    [Fact]
    public void Read_accepts_python_normalized_flat_headers()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            CreateHeaders(),
            [
                "114", "1R04", "一貫道天皇學院", "0.87555", "", "63.454", "", "",
                "16", "", "8", "", "", "14", "", "5", "", "",
            ],
        ], "學16.學士班以下就學穩定率", "學基庫學生類學16.normalized.xlsx");

        var workbook = new StatStudentRetentionRateStatisticsWorksheetReader().Read(
            new StatStudentRetentionRateStatisticsImportRequest(path, "學16.學士班以下就學穩定率", true, "json", OutputPath: "out.json"));

        Assert.Equal("importexcel_flat_headers", workbook.SourceShape);
        Assert.Equal("學校代碼", workbook.Headers[1]);
        Assert.Equal("前一學年度就學穩定率學士班(日間)", workbook.Headers[3]);
        Assert.Single(workbook.Rows);
        Assert.Equal(2, workbook.Rows[0].RowNumber);
        Assert.Equal("0.87555", workbook.Rows[0].Cells[3]);
        Assert.Equal("1R04", workbook.Rows[0].Cells[1]);
    }

    /// <summary>
    /// 測試目標：reader 應在 footer metadata 前停止，不把註解列當資料。
    /// </summary>
    [Fact]
    public void Read_stops_before_footer_metadata_row()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            CreateHeaders(),
            [
                "114", "0001", "國立政治大學", "0.991", "", "", "", "",
                "100", "", "", "", "", "99", "", "", "", "",
            ],
            ["註", "測試說明"],
        ], "學16.學士班以下就學穩定率", "學基庫學生類學16.footer.xlsx");

        var workbook = new StatStudentRetentionRateStatisticsWorksheetReader().Read(
            new StatStudentRetentionRateStatisticsImportRequest(path, "學16.學士班以下就學穩定率", true, "json", OutputPath: "out.json"));

        Assert.Single(workbook.Rows);
        Assert.Equal(2, workbook.Rows[0].RowNumber);
    }

    private static string[] CreateHeaders()
        =>
        [
            "學年度",
            "學校代碼",
            "學校名稱",
            "前一學年度就學穩定率學士班(日間)",
            "前一學年度就學穩定率學士班(進修)",
            "前一學年度就學穩定率二專(日間)",
            "前一學年度就學穩定率二專(進修)",
            "前一學年度就學穩定率五專(含7)",
            "前一學年度1年級學生人數學士班(日間)",
            "前一學年度1年級學生人數學士班(進修)",
            "前一學年度1年級學生人數二專(日間)",
            "前一學年度1年級學生人數二專(進修)",
            "前一學年度1年級學生人數五專(含7)",
            "當學年度2年級學生人數學士班(日間)",
            "當學年度2年級學生人數學士班(進修)",
            "當學年度2年級學生人數二專(日間)",
            "當學年度2年級學生人數二專(進修)",
            "當學年度2年級學生人數五專(含7)",
        ];
}
