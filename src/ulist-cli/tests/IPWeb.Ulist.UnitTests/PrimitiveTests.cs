using System.Globalization;
using IPWeb.Ulist.Domain.Primitives;
using IPWeb.Ulist.Domain.Validation;
using Legacy = ImportExcel.OpenDataInputModel.Shared;
namespace IPWeb.Ulist.UnitTests;

public sealed class PrimitiveTests
{
    // R17: independent literal expectations plus execution of linked legacy source.
    [Theory]
    [InlineData("是", "Y", true)] [InlineData("否", "N", true)]
    [InlineData("y", "Y", true)] [InlineData("n", "N", true)] [InlineData("-", "-", true)]
    [InlineData(" Y ", " Y ", false)] [InlineData("", "", false)] [InlineData("Yes", "YES", false)]
    public void YesOrNo_PreservesLegacyConversion(string raw, string expected, bool valid)
    {
        var result = YesOrNo.Parse(raw);
        Assert.Equal(expected, result.Value!.Value);
        Assert.Equal(valid, result.IsValid);
        var old = Legacy.YesOrNo.FromString(raw);
        Assert.Equal(old.Value, result.Value.Value);
        Assert.Equal(!old.Validate().Any(), result.IsValid);
    }

    [Theory]
    [InlineData("講師", "Instructor", true)] [InlineData("教授", "Prof", true)]
    [InlineData("副教授", "Associate Prof", true)] [InlineData("助理教授", "Assistant Prof", true)]
    [InlineData("教官", "Military Instructor", true)] [InlineData("護理教師", "Nursing Teacher", true)]
    [InlineData("護理臨床指導教師", "Clinical Preceptors", true)] [InlineData("運動教練", "Coach", true)]
    [InlineData("助教", "Teaching Assistant", true)] [InlineData("86年03月21日前之助教", "Teaching Assistant before 86", true)]
    [InlineData(" 講師", "", false)] [InlineData("Lecturer", "", false)] [InlineData("", "", false)]
    public void ContractRank_UsesExecutionCodeNotConflictingOldSpec(string raw, string id, bool valid)
    {
        var result = ContractRank.Parse(raw);
        Assert.Equal(id, result.Value!.Id);
        Assert.Equal(raw, result.Value.Value);
        Assert.Equal(valid, result.IsValid);
        var old = Legacy.ContractRank.FromValue(raw);
        Assert.Equal(old.Id, result.Value.Id);
        Assert.Equal(!old.Validate().Any(), result.IsValid);
    }

    [Theory]
    [InlineData("男", "Male", true)] [InlineData("女", "Female", true)]
    [InlineData("F", "Female", true)] [InlineData("m", "Male", true)]
    [InlineData("male", "male", true)] [InlineData("FEMALE", "FEMALE", true)]
    [InlineData("unknown", "unknown", false)] [InlineData("male-extra", "male-extra", true)] [InlineData("", "", false)]
    public void Gender_KeepsLegacyCasingAndSubstringRule(string raw, string id, bool valid)
    {
        var result = Gender.Parse(raw);
        Assert.Equal(id, result.Value!.Id);
        Assert.Equal(valid, result.IsValid);
        var old = Legacy.Gender.FromValue(raw);
        Assert.Equal(old.Id, result.Value.Id);
        Assert.Equal(!old.Validate().Any(), result.IsValid);
    }

    [Theory]
    [InlineData("專任", "Full", true)] [InlineData("兼任", "Part", true)]
    [InlineData("full", "full", true)] [InlineData("PART", "PART", true)]
    [InlineData("part-time", "part-time", true)] [InlineData("", "", false)]
    public void EmploymentType_PreservesLegacyCode(string raw, string id, bool valid)
    {
        var result = EmploymentType.Parse(raw);
        Assert.Equal(id, result.Value!.Id);
        Assert.Equal(valid, result.IsValid);
        var old = Legacy.EmploymentType.FromString(raw);
        Assert.Equal(old.Id, result.Value.Id);
        Assert.Equal(!old.Validate().Any(), result.IsValid);
    }

    [Theory]
    [InlineData("0001", true)] [InlineData("1A23", true)] [InlineData("1R23", true)]
    [InlineData("AR23", false)] [InlineData("1a23", false)] [InlineData("001", false)]
    [InlineData("00001", false)] [InlineData("", false)]
    public void UniversityCode_PreservesZerosAndPattern(string raw, bool valid)
    {
        var result = UniversityStatCode.Parse(raw);
        Assert.Equal(raw, result.Value!.Value);
        Assert.Equal(valid, result.IsValid);
        Assert.Equal(!Legacy.StatId.University(raw).Validate().Any(), result.IsValid);
    }

    [Theory]
    [InlineData("001234", true)] [InlineData("0012345", true)] [InlineData("00123456", true)]
    [InlineData("12345", false)] [InlineData("001234567", false)] [InlineData("abcdef", false)]
    public void DepartmentCode_AcceptsSixThroughEightDigits(string raw, bool valid)
    {
        var result = DepartmentStatCode.Parse(raw);
        Assert.Equal(raw, result.Value!.Value);
        Assert.Equal(valid, result.IsValid);
        Assert.Equal(!Legacy.StatId.Department(raw).Validate().Any(), result.IsValid);
    }

    [Theory]
    [InlineData("114", 114)] [InlineData("0114", 114)] [InlineData("0", 0)]
    public void AcademicYear_MatchesLegacy(string raw, int expected)
    {
        var result = AcademicYear.Parse(raw);
        Assert.True(result.IsValid);
        Assert.Equal(expected, result.Value!.Value);
        Assert.Equal(Legacy.AcademicYear.FromValue(raw).Value, result.Value.Value);
    }

    [Theory]
    [InlineData("-1")] [InlineData("114.0")] [InlineData(" 114")] [InlineData("")] [InlineData("999999999999999")]
    public void AcademicYear_InvalidInputRetainsRaw(string raw)
    {
        var result = AcademicYear.Parse(raw);
        Assert.False(result.HasValue);
        Assert.Equal(raw, result.Raw);
        Assert.Equal(FieldIssueKind.Parse, Assert.Single(result.Issues).Kind);
    }

    [Theory]
    [InlineData("上", "1", true)] [InlineData("下", "2", true)]
    [InlineData("1", "1", true)] [InlineData("2", "2", true)] [InlineData("3", "3", false)]
    public void Semester_ConvertsWithoutDatabase(string raw, string expected, bool valid)
    {
        var result = Semester.Parse(raw);
        Assert.Equal(expected, result.Value!.Value);
        Assert.Equal(valid, result.IsValid);
    }

    [Theory]
    [InlineData("first", "FIRST")] [InlineData("second", "SECOND")] [InlineData("third", "THIRD")]
    public void Section_MapsExplicitVersions(string raw, string legacy)
    {
        var result = ImportSection.Parse(raw);
        Assert.True(result.IsValid);
        Assert.Equal(legacy, result.Value!.LegacyValue);
    }

    [Theory]
    [InlineData("FIRST")] [InlineData("latest")] [InlineData("third ")] [InlineData("")] [InlineData(null)]
    public void Section_DoesNotGuess(string? raw) => Assert.False(ImportSection.Parse(raw).HasValue);

    // R15: explicit user change, not legacy equivalence.
    [Theory]
    [InlineData("012345", true)] [InlineData("12345", false)] [InlineData("1234567", false)]
    [InlineData("１２３４５６", false)] [InlineData("123456\n", false)] [InlineData("12A456", false)]
    public void PostalCode_ExactlySixAsciiDigits(string raw, bool valid)
    {
        var result = PostalCode.Parse(raw);
        Assert.Equal(valid, result.IsValid);
        Assert.Equal(raw, result.Value!.Value);
    }

    [Theory]
    [InlineData("正常姓名", true)] [InlineData("Alice", true)] [InlineData("", true)]
    [InlineData("?", false)] [InlineData("&#1234;", false)] [InlineData("&", true)]
    public void PersonName_ReadabilityDoesNotInventRequiredness(string raw, bool valid)
    {
        Assert.Equal(valid, PersonName.Parse(raw).IsValid);
        Assert.Equal(!ImportExcel.UlistInputModel.PersonalInformation.FromString("", raw, "男", "id").ErrorName(), valid);
    }

    [Fact]
    public void QualityFailure_KeepsRepresentableValue()
    {
        var result = PostalCode.Parse("bad");
        Assert.True(result.HasValue);
        Assert.False(result.IsValid);
        Assert.Equal("bad", result.Raw);
        Assert.Equal(FieldIssueKind.Quality, Assert.Single(result.Issues).Kind);
        Assert.False(PostalCode.Parse(null).HasValue);
    }

    [Fact]
    public void ValueObjects_AreImmutableTypeSensitiveClasses()
    {
        var a = PostalCode.Parse("012345").Value!;
        var b = PostalCode.Parse("012345").Value!;
        Assert.NotSame(a, b);
        Assert.Equal(a, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.NotEqual<object>(a, DepartmentStatCode.Parse("012345").Value!);
        Assert.True(typeof(PostalCode).IsClass && typeof(PostalCode).IsSealed);
        Assert.All(typeof(PostalCode).GetProperties(), p => Assert.Null(p.SetMethod));
    }

    [Theory]
    [InlineData("0", "0")] [InlineData("3.5", "3.5")] [InlineData("-1", "-1")]
    public void DecimalValues_RepresentWithoutApplyingRoleRules(string raw, string expected)
    {
        var number = decimal.Parse(expected, CultureInfo.InvariantCulture);
        Assert.Equal(number, StudyDuration.Parse(raw).Value!.Value);
        Assert.Equal(number, CreditValue.Parse(raw).Value!.Value);
    }

    [Theory]
    [InlineData("abc")] [InlineData("")] [InlineData(null)]
    public void DecimalValues_DoNotReplaceFailureWithZero(string? raw)
    {
        Assert.False(StudyDuration.Parse(raw).HasValue);
        Assert.False(CreditValue.Parse(raw).HasValue);
    }
}
