using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Api.Tests;

public sealed class SignatureUploadPlanValidationTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";

    [Fact]
    public void Valid_supplementary_character_in_filename_is_preserved()
    {
        var plan = Plan("學校\uD83D\uDE00.pdf");
        var copied = SignatureUploadPlanValidation.Copy(Actor(), plan);
        Assert.Equal(plan.Files[0].DisplayName, copied.Files[0].DisplayName);
    }

    [Fact]
    public void Unpaired_surrogate_in_filename_is_rejected_before_reservation()
    {
        var plan = Plan("學校\uD800.pdf");
        Assert.Throws<ArgumentException>(() => SignatureUploadPlanValidation.Copy(Actor(), plan));
    }

    private static VerificationActor Actor() => new("fixture", Guid.NewGuid(), "fixture-user");

    private static SignatureUploadPlan Plan(string name) => new(Guid.NewGuid(), School, 1, "summary-v1",
        [new(name, "application/pdf", 1, new string('a', 64))]);
}
