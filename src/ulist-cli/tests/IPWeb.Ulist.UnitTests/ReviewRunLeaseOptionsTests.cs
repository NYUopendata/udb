using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;

public sealed class ReviewRunLeaseOptionsTests
{
    [Theory]
    [InlineData("zero-heartbeat")]
    [InlineData("huge-heartbeat")]
    [InlineData("zero-probe")]
    [InlineData("huge-probe")]
    [InlineData("expired-before-probe")]
    [InlineData("unbounded-validity")]
    public async Task InvalidPolicyIsRejectedBeforeOpeningDatabase(string variant)
    {
        var policy=variant switch
        {
            "zero-heartbeat"=>ReviewLeaseOptions.Default with {HeartbeatInterval=TimeSpan.Zero},
            "huge-heartbeat"=>ReviewLeaseOptions.Default with {HeartbeatInterval=TimeSpan.MaxValue},
            "zero-probe"=>ReviewLeaseOptions.Default with {ProbeTimeout=TimeSpan.Zero},
            "huge-probe"=>ReviewLeaseOptions.Default with {ProbeTimeout=TimeSpan.FromMinutes(1)},
            "expired-before-probe"=>ReviewLeaseOptions.Default with {Validity=TimeSpan.FromSeconds(7)},
            _=>ReviewLeaseOptions.Default with {Validity=TimeSpan.MaxValue}
        };
        var error=await Assert.ThrowsAsync<ArgumentException>(()=>new SqlReviewRunLeaseProvider("invalid connection string",policy).AcquireAsync(Guid.NewGuid()));
        Assert.Equal("ExpertiseReview.LeaseOptionsInvalid",error.Message);
    }
    [Fact]
    public async Task MissingIdentityIsRejectedBeforeOpeningDatabase()
    {
        var error=await Assert.ThrowsAsync<ArgumentException>(()=>new SqlReviewRunLeaseProvider("invalid connection string").AcquireAsync(Guid.Empty));
        Assert.Equal("ExpertiseReview.RunIdInvalid",error.Message);
    }
}
