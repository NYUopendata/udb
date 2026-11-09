using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class UniversityRegistrationImportExceptionTests
{
    /// <summary>驗證多筆錯誤標示校級註冊率，單筆錯誤則保留原訊息與問題清單。</summary>
    [Theory]
    [InlineData(1, "Invalid year")]
    [InlineData(2, "2 student university-registration-rate import validation issues occurred.")]
    public void Message_identifies_university_report_or_preserves_single_issue(int count, string expected)
    {
        var issues = Enumerable.Range(0, count)
            .Select(_ => new StatUniversityRegistrationRateStatisticsValidationIssue("InvalidYear", "Invalid year", 2, "Year"))
            .ToArray();
        var exception = new StatUniversityRegistrationRateStatisticsImportException(issues);
        Assert.Equal(expected, exception.Message);
        Assert.Same(issues, exception.Issues);
    }
}
