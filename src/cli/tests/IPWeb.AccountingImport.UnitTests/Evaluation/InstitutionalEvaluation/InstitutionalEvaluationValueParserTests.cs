using IPWeb.AccountingImport.Cli.Evaluation;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class InstitutionalEvaluationValueParserTests
{
    [Theory]
    [InlineData("7", "0007")]
    [InlineData(" 007 ", "0007")]
    [InlineData("1R09", "1R09")]
    public void NormalizeUniversityId_returns_a_four_character_code(string rawValue, string expected)
    {
        var universityId = InstitutionalEvaluationValueParser.NormalizeUniversityId(rawValue, rowNumber: 2);

        Assert.Equal(expected, universityId);
    }

    [Theory]
    [InlineData("12345")]
    [InlineData("A0001")]
    public void NormalizeUniversityId_rejects_values_that_are_not_four_characters(string rawValue)
    {
        var exception = Assert.Throws<InstitutionalEvaluationImportException>(
            () => InstitutionalEvaluationValueParser.NormalizeUniversityId(rawValue, rowNumber: 2));

        Assert.Contains(exception.Issues, issue => issue.Code == "InvalidUniversityId");
    }
}
