using IPWeb.AccountingImport.Contracts.School;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.CommandLine;
using IPWeb.ReportImport.Cli.School;

namespace IPWeb.AccountingImport.UnitTests;

/// <summary>校12 校庫格式（--source-profile schooldb，D13）：CLI 彙總規則與格式必填。</summary>
public sealed class MoeTuitionAndMiscellaneousFeesExemptionSchoolDbTests
{
    // 欄序：學年度,學期,學校代碼,名稱,性別, 身障學生重/中/輕, 身障人士子女重/中/輕, 低收, 中低收, 原住民, 特殊境遇
    private static (int, IReadOnlyList<string>) Row(int n, string sem, string code, string gender, params int[] counts)
        => (n, new[] { "114", sem, code, "某大學", gender }.Concat(counts.Select(c => c.ToString())).ToArray());

    private static Dictionary<string, string> Cells(MoeTuitionAndMiscellaneousFeesExemptionSourceRow r)
    {
        string[] h = ["學年度", "學期", "學校代碼", "名稱", "低收", "中低收", "身障", "特殊", "原住民"];
        return r.Cells.ToDictionary(c => h[c.Column], c => c.Value);
    }

    /// <summary>目標：男女相加；身心障礙＝兩類各三級合計；其他類別各自一欄；只取人次。</summary>
    [Fact]
    public void Aggregates_genders_and_disability_levels()
    {
        var rows = MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage.AggregateSchoolDb([
            Row(5, "1", "0001", "男", 1, 2, 3, 4, 5, 6, 10, 20, 30, 40),
            Row(6, "1", "0001", "女", 1, 1, 1, 1, 1, 1, 1, 2, 3, 4)]);
        var c = Cells(Assert.Single(rows));
        Assert.Equal(5, rows[0].RowNumber);
        Assert.Equal(("0001", "1"), (c["學校代碼"], c["學期"]));
        Assert.Equal("11", c["低收"]); Assert.Equal("22", c["中低收"]); Assert.Equal("27", c["身障"]);
        Assert.Equal("33", c["原住民"]); Assert.Equal("44", c["特殊"]);
    }

    /// <summary>目標：只有單一性別列的學校照實加總（去年 1R02、1R09 即此情形，與 113 年資料相符）。</summary>
    [Fact]
    public void Single_gender_school_is_summed_as_is()
    {
        var c = Cells(Assert.Single(MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage.AggregateSchoolDb([Row(7, "2", "1R02", "女", 0, 0, 1, 0, 0, 0, 2, 0, 0, 0)])));
        Assert.Equal(("1", "2"), (c["身障"], c["低收"]));
    }

    [Fact]
    public void Duplicate_gender_rows_are_rejected()
    {
        var ex = Assert.Throws<AccountingImportException>(() => MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage.AggregateSchoolDb([
            Row(5, "1", "0001", "男", 0, 0, 0, 0, 0, 0, 0, 0, 0, 0), Row(6, "1", "0001", "男", 0, 0, 0, 0, 0, 0, 0, 0, 0, 0)]));
        Assert.Contains(ex.Issues, i => i.Code == "DuplicateGenderRow");
    }

    /// <summary>目標：空白人次拒絕，不補 0。</summary>
    [Fact]
    public void Blank_count_is_rejected_without_zero_fill()
    {
        var (n, v) = Row(5, "1", "0001", "男", 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
        var values = v.ToArray(); values[11] = "";
        var ex = Assert.Throws<AccountingImportException>(() => MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage.AggregateSchoolDb([(n, values)]));
        Assert.Contains(ex.Issues, i => i.Code == "InvalidInteger");
    }

    /// <summary>目標（審查 2026-11-24）：校庫格式人次不得為負數。</summary>
    [Fact]
    public void Negative_count_is_rejected()
    {
        var (n, v) = Row(5, "1", "0001", "男", 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
        var values = v.ToArray(); values[11] = "-1";
        var ex = Assert.Throws<AccountingImportException>(() => MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage.AggregateSchoolDb([(n, values)]));
        Assert.Contains(ex.Issues, i => i.Code == "InvalidInteger");
    }

    /// <summary>目標：--source-profile 必填（同一表冊有兩種格式不同的來源）。</summary>
    [Theory]
    [InlineData(null)]
    [InlineData("other")]
    public void Command_requires_explicit_source_profile(string? profile)
    {
        using var output = new StringWriter(); using var error = new StringWriter();
        string[] args = [MoeTuitionAndMiscellaneousFeesExemptionCommand.Name, "import", "--file", "/x/a.normalized.xlsx", "--manifest", "/x/a.manifest.json", "--target", "json", "--output", "/x/o.json"];
        if (profile is not null) args = [.. args, "--source-profile", profile];
        Assert.Equal(2, MoeTuitionAndMiscellaneousFeesExemptionCommand.Run(args, output, error));
        Assert.Contains("SourceProfileRequired", output.ToString());
    }
}
