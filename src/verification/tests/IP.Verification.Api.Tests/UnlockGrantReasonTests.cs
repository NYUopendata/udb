using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Api.Tests;

// Business rule (2026-11-24): administrator reasons must not contain emoji. Escapes keep emoji characters out of source.
// Input validation runs before authorization and persistence, so neither dependency is reached.
public sealed class UnlockGrantReasonTests
{
    private static readonly VerificationActor Actor = new("https://identity.example.invalid", Guid.NewGuid(), "user");

    [Theory]
    [InlineData("\u91CD\u65B0\u6AA2\u6838\U0001F600")]
    [InlineData("\u2605\uFE0F")]
    public async Task Reason_with_emoji_is_rejected_before_authorization(string reason)
    {
        var access = new CountingAccess();
        var service = new UnlockGrantCreationService(new(access), null!, null!,
            new SchoolProgressReadPolicy(TimeSpan.FromMinutes(1)), TimeProvider.System);

        var result = await service.CreateAsync(Actor, new("verificationPeriods/p115/schoolVerifications/s01", "SCHOOL_PERIOD",
            null, reason, "\"" + new string('a', 64) + "\"", null));

        Assert.Equal((UnlockGrantCreateOutcome.InvalidRequest, 0), (result.Outcome, access.Calls));
    }

    private sealed class CountingAccess : IAccessGrantSource
    {
        public int Calls;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
        { Calls++; return Task.FromResult<AccessSnapshot?>(null); }
    }
}
