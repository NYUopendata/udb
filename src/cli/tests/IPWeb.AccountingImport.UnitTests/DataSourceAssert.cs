using IPWeb.ReportImport.Cli.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

/// <summary>契約 shared.data_source_resolution：判斷不出來源時拒絕（DataSourceUnresolved），不回傳空字串。
/// expected 為空字串時斷言 DataSourceUnresolved；以 ! 開頭時斷言該錯誤代碼；其餘斷言相等。</summary>
internal static class DataSourceAssert
{
    public static void Expect(string expected, Func<string> actual)
    {
        if (expected.Length > 0 && expected[0] != '!') { Assert.Equal(expected, actual()); return; }
        var code = expected.Length == 0 ? "DataSourceUnresolved" : expected[1..];
        var ex = Assert.Throws<AccountingImportException>(() => actual());
        Assert.Contains(ex.Issues, i => i.Code == code);
    }
}
