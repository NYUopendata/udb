using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;

namespace IP.Verification.Api.Tests;

public sealed class PeriodPolicyTests
{
    private static readonly DateTimeOffset Open = new(2026, 11, 18, 8, 0, 0, TimeSpan.FromHours(8));
    private static readonly FixedPeriod Period = new(Open, Open.AddDays(1));

    [Theory]
    [InlineData(-1, PeriodWriteStatus.NotOpen)]
    [InlineData(0, PeriodWriteStatus.Allowed)]
    [InlineData(1, PeriodWriteStatus.Allowed)]
    [InlineData(863999999999L, PeriodWriteStatus.Allowed)]
    [InlineData(864000000000L, PeriodWriteStatus.PeriodClosed)]
    [InlineData(864000000001L, PeriodWriteStatus.PeriodClosed)]
    public void Open_is_inclusive_and_close_is_exclusive(long ticks, PeriodWriteStatus expected)
        => Assert.Equal(expected, PeriodWritePolicy.Evaluate(Period, false, Open.AddTicks(ticks)));

    [Fact]
    public void Offset_changes_do_not_change_the_instant()
        => Assert.Equal(PeriodWriteStatus.Allowed, PeriodWritePolicy.Evaluate(Period, false, Open.ToUniversalTime()));

    [Fact]
    public void Missing_or_invalid_configuration_never_opens_the_period()
    {
        Assert.Equal(PeriodWriteStatus.ConfigurationMissing, PeriodWritePolicy.Evaluate(null, false, Open));
        Assert.Equal(PeriodWriteStatus.ConfigurationMissing, PeriodWritePolicy.Evaluate(new(Open, Open), false, Open));
        Assert.Equal(PeriodWriteStatus.ConfigurationMissing, PeriodWritePolicy.Evaluate(new(Open, Open.AddTicks(-1)), false, Open));
    }

    [Fact]
    public void Closed_report_blocks_writes_before_period_deadline()
        => Assert.Equal(PeriodWriteStatus.ReportClosed, PeriodWritePolicy.Evaluate(Period, true, Open.AddHours(1)));

    [Theory]
    [InlineData("verificationPeriods/p115/reportConfigs/r1", true)]
    [InlineData("verificationPeriods/p115/schoolVerifications/s01", false)]
    [InlineData("verificationPeriods/p115/stages/second/internalChecks/r1", false)]
    [InlineData("verificationPeriods/P115/reportConfigs/r1", false)]
    [InlineData("verificationPeriods/p115/reportConfigs/r1/", false)]
    [InlineData(null, false)]
    public void Config_names_are_exact(string? name, bool valid)
        => Assert.Equal(valid, ReportConfigName.TryParse(name, out _));
}
