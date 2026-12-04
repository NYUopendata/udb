using IPWeb.Ulist.Application;
using IPWeb.Ulist.Domain.Campuses;
using NSubstitute;
namespace IPWeb.Ulist.UnitTests;

public sealed class CampusDeliveryTests
{
    private static readonly CampusInput Input = new("source-1", "HEDB", "0001", "本校區", "測試路1號", null);
    private static readonly CampusBaselineRow Previous = new("HEDB", "0001", "本校區", "測試路1號", "Y", "old-u", "old-a");

    [Theory]
    [InlineData("Y")] [InlineData("N")]
    public void UniqueMatch_FillsFlagAndKeepsSourceUnchanged(string flag)
    {
        var result = new CampusDeliveryLookup([Previous with { DeliveryFlag = flag }]).Apply(Input);
        Assert.Equal("Filled", result.Status);
        Assert.Equal(flag, result.DeliveryFlag);
        Assert.Equal("old-a", result.BaselineCampusKey);
        Assert.Null(Input.DeliveryFlag);
    }

    [Fact]
    public void DuplicateBaseline_EvenWithSameFlags_DoesNotChooseFirst()
    {
        var result = new CampusDeliveryLookup([Previous, Previous]).Apply(Input);
        Assert.Equal("CampusBaselineAmbiguous", result.IssueCode);
        Assert.Null(result.DeliveryFlag);
    }

    [Fact]
    public void ProviderSchoolNameAndAddress_AllParticipateInExactMatch()
    {
        var lookup = new CampusDeliveryLookup([Previous]);
        foreach (var changed in new[] { Input with { Provider = "TVEDB" }, Input with { SchoolId = "0002" },
            Input with { Name = "新校區" }, Input with { Address = "測試路2號" } })
            Assert.Equal("CampusBaselineNotMatched", lookup.Apply(changed).IssueCode);
    }

    [Theory]
    [InlineData(null)] [InlineData("")] [InlineData("-")] [InlineData("NULL")]
    public void InvalidBaselineFlag_DoesNotInventN(string? flag) =>
        Assert.Equal("CampusBaselineInvalidFlag", new CampusDeliveryLookup([Previous with { DeliveryFlag = flag }]).Apply(Input).IssueCode);

    [Theory]
    [InlineData("Y")] [InlineData("N")] [InlineData("invalid")]
    public void ExistingSourceValue_IsPreservedForSubsequentValidation(string flag) =>
        Assert.Equal(flag, new CampusDeliveryLookup([Previous]).Apply(Input with { DeliveryFlag = flag }).DeliveryFlag);

    [Fact]
    public void MissingAddress_IsUnresolved() =>
        Assert.Equal("CampusMatchKeyMissing", new CampusDeliveryLookup([Previous]).Apply(Input with { Address = "-" }).IssueCode);

    [Fact]
    public async Task WholeBatch_QueriesOnceAndPreservesDuplicateSourceValues()
    {
        var query = Substitute.For<ICampusQueryService>();
        var scope = new CampusQueryScope();
        query.ReadPublishedSecondAsync(scope, Arg.Any<CancellationToken>())
            .Returns(new CampusSnapshot(114, 1, "second", "period", Array.AsReadOnly(new[] { Previous })));
        var inputs = Enumerable.Range(1, 235).Select(i => Input with { SourceRowId = $"row-{i}" }).ToArray();
        var result = await new CompareCampusDeliveryService(query).ExecuteAsync(inputs, scope);
        Assert.Equal(235, result.Rows.Count);
        Assert.All(result.Rows, r => Assert.Equal("SchoolDeliveryCampusMultiple", r.IssueCode));
        Assert.Equal(235, result.Rows.Select(r => r.Input.SourceRowId).Distinct().Count());
        await query.Received(1).ReadPublishedSecondAsync(scope, Arg.Any<CancellationToken>());
        Assert.Single(query.ReceivedCalls());
    }

    [Fact]
    public async Task ExactlyOneY_DeterminesAllOtherCampusesAsN()
    {
        var query = Substitute.For<ICampusQueryService>();
        query.ReadPublishedSecondAsync(Arg.Any<CampusQueryScope>(), Arg.Any<CancellationToken>())
            .Returns(new CampusSnapshot(114, 1, "second", "period", [Previous]));
        var other = Input with { SourceRowId = "new-campus", Name = "新增校區", Address = "新地址" };
        var result = await new CompareCampusDeliveryService(query).ExecuteAsync([Input, other], new());
        Assert.Equal(new[] { "Y", "N" }, result.Rows.Select(r => r.DeliveryFlag));
        Assert.Equal("DerivedNonDelivery", result.Rows[1].Status);
        Assert.Null(result.Rows[1].IssueCode);
        await query.Received(1).ReadPublishedSecondAsync(Arg.Any<CampusQueryScope>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task NoY_RejectsSchoolInsteadOfAcceptingAllN()
    {
        var query = Substitute.For<ICampusQueryService>();
        query.ReadPublishedSecondAsync(Arg.Any<CampusQueryScope>(), Arg.Any<CancellationToken>())
            .Returns(new CampusSnapshot(114, 1, "second", "period", [Previous with { DeliveryFlag = "N" }]));
        var result = await new CompareCampusDeliveryService(query).ExecuteAsync([Input], new());
        Assert.Equal("SchoolDeliveryCampusMissing", result.Rows[0].IssueCode);
        Assert.Equal("Unresolved", result.Rows[0].Status);
        Assert.Null(result.Rows[0].DeliveryFlag);
    }

    [Fact]
    public async Task SchoolRule_DoesNotBorrowYFromAnotherSchoolOrProvider()
    {
        var query = Substitute.For<ICampusQueryService>();
        query.ReadPublishedSecondAsync(Arg.Any<CampusQueryScope>(), Arg.Any<CancellationToken>())
            .Returns(new CampusSnapshot(114, 1, "second", "period", [Previous]));
        var result = await new CompareCampusDeliveryService(query).ExecuteAsync([Input,
            Input with { SourceRowId = "other-school", SchoolId = "0002" },
            Input with { SourceRowId = "other-provider", Provider = "TVEDB" }], new());
        Assert.Equal("Y", result.Rows[0].DeliveryFlag);
        Assert.All(result.Rows.Skip(1), r => Assert.Equal("SchoolDeliveryCampusMissing", r.IssueCode));
    }

    [Fact]
    public async Task WrongScope_IsNotSilentlyAccepted()
    {
        var query = Substitute.For<ICampusQueryService>();
        query.ReadPublishedSecondAsync(Arg.Any<CampusQueryScope>(), Arg.Any<CancellationToken>())
            .Returns(new CampusSnapshot(114, 1, "first", "period", []));
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new CompareCampusDeliveryService(query).ExecuteAsync([Input], new CampusQueryScope(113)));
    }

    [Fact]
    public async Task ApprovedDataIssue_SkipsOnlySpecifiedSchoolsCampusRowsAndPreservesThem()
    {
        var query = Substitute.For<ICampusQueryService>();
        query.ReadPublishedSecondAsync(Arg.Any<CampusQueryScope>(), Arg.Any<CancellationToken>())
            .Returns(new CampusSnapshot(114, 1, "second", "period", [Previous]));
        var badRows = Enumerable.Range(1, 4).Select(i => Input with { SourceRowId = $"bad-{i}", Provider = "TVEDB", SchoolId = "5009" });
        var result = await new CompareCampusDeliveryService(query).ExecuteAsync(new[] { Input }.Concat(badRows), new(),
            skippedSchools: [new("TVEDB", "5009")]);
        Assert.Equal(5, result.Rows.Count);
        Assert.Equal("Y", result.Rows[0].DeliveryFlag);
        Assert.All(result.Rows.Skip(1), row =>
        {
            Assert.Equal("SkippedDataIssue", row.Status);
            Assert.Equal("UserApprovedCampusDataIssue", row.IssueCode);
            Assert.Null(row.DeliveryFlag);
        });
        Assert.Single(result.SkippedSchools);
        await query.Received(1).ReadPublishedSecondAsync(Arg.Any<CampusQueryScope>(), Arg.Any<CancellationToken>());
    }
}
