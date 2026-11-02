using IPWeb.Ulist.Domain.Primitives;
namespace IPWeb.Ulist.UnitTests;

public sealed class ContactAndExpertiseTests
{
    [Theory]
    [InlineData("02", "12345678", true)] [InlineData("02", "1234567", false)]
    [InlineData("02", "123456789", true)] // Legacy prefix match, no end anchor.
    [InlineData("02", "1234-5678轉999", true)] [InlineData("", "", false)]
    [InlineData("無", "", true)] [InlineData("", "無", true)]
    [InlineData("03", "1234567", true)] [InlineData("037", "123456", true)]
    [InlineData("000", "12345678", false)]
    public void PhoneAndFax_PreserveLegacyFormat(string area, string number, bool valid)
    {
        var result = TelecomNumber.Parse(area, number, "001");
        Assert.Equal(valid, result.IsValid);
        Assert.Equal(ImportExcel.UlistInputModel.Contact.CheckNumber(area, number), result.Value!.IsValidContactNumber);
        Assert.Equal(number, result.Value.Number);
        Assert.Equal("001", result.Value.Extension);
        Assert.Equal(valid, result.Value.IsValidContactNumber);
        Assert.Equal(number, result.Value.Number);
    }

    [Theory]
    [InlineData("", false)] [InlineData("無", true)] [InlineData("user@example.org", true)]
    [InlineData("Display <user@example.org>", true)] [InlineData("invalid", false)]
    public void Email_UsesImportMailAddressRule(string raw, bool valid) => Assert.Equal(valid, EmailAddress.Parse(raw).IsValid);

    [Theory]
    [InlineData("", false)] [InlineData("無", true)] [InlineData("https://example.org", true)]
    [InlineData("ftp://example.org", true)] [InlineData("relative/path", false)]
    public void Website_UsesAbsoluteUriRule(string raw, bool valid) => Assert.Equal(valid, WebAddress.Parse(raw).IsValid);

    [Theory]
    [InlineData("", false)] [InlineData("?", false)] [InlineData("研究", true)] [InlineData("-", true)]
    public void Expertise_ReadabilityMatchesLegacy(string raw, bool valid)
    {
        var result = ExpertiseText.Parse(raw);
        Assert.Equal(valid, !result.Issues.Any(x => x.Code == "Expertise.Unreadable"));
        Assert.Equal(!ImportExcel.UlistInputModel.Expertise.FromString(raw).Validate(), valid);
    }

    [Theory]
    [InlineData(35, 0, "", 35, false)] [InlineData(0, 70, "", 35, false)]
    [InlineData(0, 69, "，", 35.5, true)] [InlineData(34, 2, "", 35, false)]
    [InlineData(34, 0, "😀", 35, false)]
    public void Expertise_WeightsLettersButNeverTruncates(int chinese, int english, string suffix, double length, bool over)
    {
        var raw = new string('中', chinese) + new string('a', english) + suffix;
        var result = ExpertiseText.Parse(raw);
        Assert.Equal((decimal)length, result.Value!.ReportingLength);
        Assert.Equal(over, result.Value.ExceedsReportingLength);
        Assert.Equal(raw, result.Value.Value);
    }

    [Fact]
    public void Expertise_StorageLengthIsSeparate()
    {
        var value = ExpertiseText.Parse(new string('a', 251)).Value!;
        Assert.True(value.ExceedsStorage(250));
        Assert.False(value.ExceedsStorage(450));
        var emoji = ExpertiseText.Parse(string.Concat(Enumerable.Repeat("😀", 126))).Value!;
        Assert.Equal(126m, emoji.ReportingLength);
        Assert.True(emoji.ExceedsStorage(250));
    }

    [Fact]
    public void LegacyNullFailure_BecomesUnparsedNotValid()
    {
        Assert.Throws<NullReferenceException>(() => ImportExcel.UlistInputModel.Expertise.FromString(null!).Validate());
        Assert.False(ExpertiseText.Parse(null).HasValue);
        Assert.Throws<NullReferenceException>(() => ImportExcel.UlistInputModel.Contact.CheckNumber(null!, "123"));
        Assert.False(TelecomNumber.Parse(null, "123", null).HasValue);
    }
}
