using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class OpenXmlWorksheetReaderIntegrationTests
{
    [Fact]
    public void Read_uses_first_multi_column_non_blank_row_as_header_without_cash_flow_aliases()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            [""],
            ["自訂欄A", "自訂欄B", "自訂欄C"],
            ["值1", "值2", "值3"],
            ["備註", "這列不應進入資料列"],
        ]);

        var workbook = new OpenXmlWorksheetReader().Read(
            new ImportRequest(path, "財2-1", true, "json", null));

        Assert.Equal(["自訂欄A", "自訂欄B", "自訂欄C"], workbook.Headers);
        Assert.Single(workbook.Rows);
        Assert.Equal(3, workbook.Rows[0].RowNumber);
        Assert.Equal(["值1", "值2", "值3"], workbook.Rows[0].Cells);
    }
}
