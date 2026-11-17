using IP.Verification.Contracts;

namespace IP.Verification.Api.Tests;

public sealed class ResourceNameTests
{
    [Theory]
    [InlineData("verificationPeriods/p115", "p115", null, null)]
    [InlineData("verificationPeriods/p115/schoolVerifications/s01", "p115", "s01", null)]
    [InlineData("verificationPeriods/p115/schoolVerifications/s01/reportChecks/r1", "p115", "s01", "r1")]
    [InlineData("verificationPeriods/115-1/schoolVerifications/s-01/reportChecks/a-b", "115-1", "s-01", "a-b")]
    public void Parses_exact_scope_without_decoding_or_normalizing(string name, string period, string? school, string? check)
    {
        Assert.True(VerificationResourceName.TryParse(name, out var resource));
        Assert.NotNull(resource);
        Assert.Equal(name, resource.Name);
        Assert.Equal(period, resource.Period);
        Assert.Equal(school, resource.School);
        Assert.Equal(check, resource.Check);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("/verificationPeriods/p115")]
    [InlineData("v1/verificationPeriods/p115")]
    [InlineData("https://example.invalid/verificationPeriods/p115")]
    [InlineData("verificationPeriods/P115")]
    [InlineData("verificationPeriods/ p115")]
    [InlineData("verificationPeriods/p115/")]
    [InlineData("verificationPeriods/p115//s01")]
    [InlineData("verificationPeriods/p115/schoolVerifications/../reportChecks/r1")]
    [InlineData("verificationPeriods/p115/schoolVerifications/s01%2fs02/reportChecks/r1")]
    [InlineData("verificationPeriods/p115/schoolVerifications/s01/reportChecks/r1?school=s02")]
    [InlineData("verificationPeriods/p115/stages/second/internalChecks/r1")]
    [InlineData("verificationPeriods/p115/schoolVerifications/s01/reportChecks/r1/responses/x")]
    [InlineData("verificationPeriods/-p115")]
    [InlineData("verificationPeriods/p115-")]
    public void Rejects_ambiguous_or_other_resource_shapes(string? name)
    {
        Assert.False(VerificationResourceName.TryParse(name, out var resource));
        Assert.Null(resource);
    }

    [Fact]
    public void Enforces_documented_identifier_length_boundary()
    {
        Assert.True(VerificationResourceName.TryParse("verificationPeriods/" + new string('a', 63), out _));
        Assert.False(VerificationResourceName.TryParse("verificationPeriods/" + new string('a', 64), out _));
    }
}
