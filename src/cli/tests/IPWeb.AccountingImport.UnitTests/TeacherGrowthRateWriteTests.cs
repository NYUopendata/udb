using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherGrowthRateWriteTests
{
    [Fact]
    public void T6_07_prepare_write_resolves_unique_source_master_key()
    {
        var lookup = Substitute.For<IUniversityQueryService>();
        lookup.GetUniversityKey("1R10").Returns(new UniversityKeyDto("UT-1R10", "測試學院"));
        var plan = new TeacherGrowthRatePrepareWriteStage(lookup).Execute([Row()], new string('a', 64));
        var prepared = Assert.Single(plan.Rows);
        Assert.Equal("UT-1R10", prepared.UniversityKey);
        Assert.Equal("1R10", prepared.Source.UniversityId);
    }

    [Fact]
    public void T6_08_missing_school_rejects_with_source_row()
    {
        var lookup = Substitute.For<IUniversityQueryService>();
        var error = Assert.Throws<InvalidDataException>(() =>
            new TeacherGrowthRatePrepareWriteStage(lookup).Execute([Row()], new string('a', 64)));
        Assert.Contains("2", error.Message);
    }

    [Fact]
    public void T6_09_bulk_projection_excludes_identity_and_has_eighteen_columns()
    {
        var plan = new TeacherGrowthRateWritePlan(new string('a', 64), [new(Row(), "UT-1R10")]);
        using var data = TeacherGrowthRateTableGateway.CreateDataTable(
            plan.Rows, ["000000000001"], "2026/10/08 00:00:00");
        Assert.Equal(18, data.Columns.Count);
        Assert.False(data.Columns.Contains("RPT_SEQ"));
        Assert.Equal("Full", data.Rows[0]["REGULAR"]);
        Assert.Equal(0, data.Rows[0]["NEARLY_2_TEACHER_COUNT"]);
        Assert.Equal(133.33m, data.Rows[0]["CURRENT_GROWTH_RATE"]);
    }

    [Fact]
    public void T6_10_duplicate_rejects_before_sequence_allocation()
    {
        var factory = Substitute.For<IAccountingDbContextFactory>();
        var context = Substitute.For<IAccountingDbContext>();
        factory.Create().Returns(context);
        var sequence = Substitute.For<ISysSequenceService>();
        var table = Substitute.For<ITeacherGrowthRateTableGateway>();
        var plan = new TeacherGrowthRateWritePlan(new string('a', 64), [new(Row(), "UT-1R10")]);
        table.AnyExisting(context, plan.Rows).Returns(true);
        Assert.Throws<InvalidDataException>(() =>
            new SqlTeacherGrowthRatePersistence(factory, sequence, table).Commit(plan));
        sequence.DidNotReceive().GetsysKey(Arg.Any<IAccountingDbContext>(), Arg.Any<string>(), Arg.Any<int>());
        context.DidNotReceive().Commit();
    }

    [Fact]
    public void T6_11_insert_failure_disposes_without_commit()
    {
        var factory = Substitute.For<IAccountingDbContextFactory>();
        var context = Substitute.For<IAccountingDbContext>();
        factory.Create().Returns(context);
        var sequence = Substitute.For<ISysSequenceService>();
        sequence.GetsysKey(context, "SEQ_RPT", 1).Returns(["000000000001"]);
        var table = Substitute.For<ITeacherGrowthRateTableGateway>();
        var plan = new TeacherGrowthRateWritePlan(new string('a', 64), [new(Row(), "UT-1R10")]);
        table.AnyExisting(context, plan.Rows).Returns(false);
        table.When(t => t.Insert(context, plan.Rows, Arg.Any<string[]>(), Arg.Any<string>()))
            .Do(_ => throw new InvalidOperationException("injected insert failure"));
        Assert.Throws<InvalidOperationException>(() =>
            new SqlTeacherGrowthRatePersistence(factory, sequence, table).Commit(plan));
        context.DidNotReceive().Commit();
        context.Received(1).Dispose();
    }

    [Fact]
    public void T6_12_duplicate_query_serializes_check_without_natural_unique_index()
    {
        Assert.Contains("TABLOCKX", TeacherGrowthRateTableGateway.AnyExistingSql);
        Assert.Contains("REGULAR = @Regular", TeacherGrowthRateTableGateway.AnyExistingSql);
    }

    private static TeacherGrowthRateTargetRow Row() =>
        new(2, 114, "1R10", 7, 3, 0, 0, 133.33m, 0m, 0m, "STAT", "Full", "Y", "N");
}
