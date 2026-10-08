using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherClassHourDataTableTests
{
    [Fact]
    public void Identity_rpt_seq_is_omitted_from_44_bulk_columns_and_rows_are_not_deduplicated()
    {
        var raw = new TeacherClassHourRow(4, "114", "1", "0001", "某師", "女", "TW", "編制內", "專任", "011", "某系", null, null, "一般教師", "", "教授", "0.5", "續聘", null, "新聘", "學術單位");
        var business = new TeacherClassHourApplyBusinessRulesStage().Execute([raw, raw with { OriginalRowNumber = 5 }], TeacherClassHourSourceKind.Hedb);
        var shaped = new TeacherClassHourShapeTargetStage().Execute(business)
            .Select(row => row with { UniversityKey = "UNI-1", RptMstKey = "RPT-114-1", Columns = new Dictionary<string, object?>(row.Columns!) {
                ["UNIVERSITY_KEY"] = "UNI-1", ["RPT_MST_KEY"] = "RPT-114-1" } }).ToArray();
        using var table = TeacherClassHourTableGateway.CreateDataTable(shaped, ["000000000001", "000000000002"], "2026/10/08 00:00:00");
        Assert.Equal("dbo.SIRD_TEACHER_STATISTICS", table.TableName);
        Assert.Equal(44, table.Columns.Count);
        Assert.Equal(2, table.Rows.Count);
        Assert.Equal(typeof(decimal), table.Columns["CLASS_HOUR"]!.DataType);
        Assert.False(table.Columns.Contains("RPT_SEQ"));
        Assert.Equal(0.5m, table.Rows[0]["CLASS_HOUR"]);
        Assert.Equal("000000000001", table.Rows[0]["TEACHER_KEY"]);
        Assert.Equal("N", table.Rows[0]["ACTIVE"]);
        Assert.Equal(DBNull.Value, table.Rows[0]["HOST_HIRES_ID"]);
    }
}
