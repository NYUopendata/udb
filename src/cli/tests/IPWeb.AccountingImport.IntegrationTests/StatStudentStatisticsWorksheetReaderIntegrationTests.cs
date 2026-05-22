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
}
