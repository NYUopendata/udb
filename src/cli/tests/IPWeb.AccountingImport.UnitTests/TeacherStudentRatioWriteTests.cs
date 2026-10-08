using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherStudentRatioWriteTests
{
    [Fact]
    public void T5_06_prepare_write_resolves_unique_source_master_key()
    {
        var lookup = Substitute.For<IUniversityQueryService>();
        lookup.GetUniversityKey("0001").Returns(new UniversityKeyDto("UT-0001", "測試大學"));
        var plan = new TeacherStudentRatioPrepareWriteStage(lookup).Execute([Row()], new string('a', 64));
        var prepared = Assert.Single(plan.Rows);
        Assert.Equal("UT-0001", prepared.UniversityKey);
        Assert.Equal("0001", prepared.Source.UniversityId);
    }

    [Fact]
    public void T5_06_missing_school_rejects_batch_with_source_row()
    {
        var lookup = Substitute.For<IUniversityQueryService>();
        var error = Assert.Throws<InvalidDataException>(() =>
            new TeacherStudentRatioPrepareWriteStage(lookup).Execute([Row()], new string('a', 64)));
        Assert.Contains("2", error.Message);
    }

    [Fact]
    public void T5_10_bulk_projection_excludes_identity_and_has_thirteen_columns()
    {
        using var data = TeacherStudentRatioTableGateway.CreateDataTable(
            new TeacherStudentRatioWritePlan(new string('a', 64), [new(Row(), "UT-0001")]).Rows,
            ["000000000001"], "2026/10/08 00:00:00");
        Assert.Equal(13, data.Columns.Count);
        Assert.False(data.Columns.Contains("RPT_SEQ"));
        Assert.Equal("STAT", data.Rows[0]["DATA_SOURCE"]);
        Assert.Equal("UT-0001", data.Rows[0]["UNIVERSITY_KEY"]);
    }

    [Fact]
    public void T5_08_existing_year_source_school_rejects_before_sequence_allocation()
    {
        var factory = Substitute.For<IAccountingDbContextFactory>();
        var context = Substitute.For<IAccountingDbContext>();
        factory.Create().Returns(context);
        var sequence = Substitute.For<ISysSequenceService>();
        var table = Substitute.For<ITeacherStudentRatioTableGateway>();
        var plan = new TeacherStudentRatioWritePlan(new string('a', 64), [new(Row(), "UT-0001")]);
        table.AnyExisting(context, plan.Rows).Returns(true);
        Assert.Throws<InvalidDataException>(() =>
            new SqlTeacherStudentRatioPersistence(factory, sequence, table).Commit(plan));
        sequence.DidNotReceive().GetsysKey(Arg.Any<IAccountingDbContext>(), Arg.Any<string>(), Arg.Any<int>());
        context.DidNotReceive().Commit();
    }

    [Fact]
    public void T5_08_different_year_or_source_does_not_match_duplicate_key()
    {
        var incoming = new TeacherStudentRatioPreparedRow(Row(), "UT-0001");
        Assert.False(TeacherStudentRatioDuplicatePolicy.SameBusinessKey(113, "STAT", "UT-0001", incoming));
        Assert.False(TeacherStudentRatioDuplicatePolicy.SameBusinessKey(114, "OTHER", "UT-0001", incoming));
        Assert.False(TeacherStudentRatioDuplicatePolicy.SameBusinessKey(114, "STAT", "UT-0002", incoming));
        Assert.True(TeacherStudentRatioDuplicatePolicy.SameBusinessKey(114, "STAT", "UT-0001", incoming));
    }

    [Fact]
    public void T5_09_success_orders_check_sequence_insert_then_commit_once()
    {
        var events = new List<string>();
        var factory = Substitute.For<IAccountingDbContextFactory>();
        var context = Substitute.For<IAccountingDbContext>();
        factory.Create().Returns(_ => { events.Add("Begin"); return context; });
        var sequence = Substitute.For<ISysSequenceService>();
        var table = Substitute.For<ITeacherStudentRatioTableGateway>();
        var plan = new TeacherStudentRatioWritePlan(new string('a', 64), [new(Row(), "UT-0001")]);
        table.AnyExisting(context, plan.Rows).Returns(_ => { events.Add("Check"); return false; });
        sequence.GetsysKey(context, "SEQ_RPT", 1).Returns(_ => { events.Add("Sequence"); return ["000000000001"]; });
        table.When(t => t.Insert(context, plan.Rows, Arg.Any<string[]>(), Arg.Any<string>()))
            .Do(_ => events.Add("Insert"));
        context.When(c => c.Commit()).Do(_ => events.Add("Commit"));
        var count = new SqlTeacherStudentRatioPersistence(factory, sequence, table,
            () => new DateTime(2026, 10, 8)).Commit(plan);
        Assert.Equal(1, count);
        Assert.Equal(["Begin", "Check", "Sequence", "Insert", "Commit"], events);
    }

    [Fact]
    public void T5_09_insert_failure_disposes_without_commit_and_keeps_existing_state()
    {
        var existing = new List<string> { "old" };
        var factory = Substitute.For<IAccountingDbContextFactory>();
        var context = Substitute.For<IAccountingDbContext>();
        factory.Create().Returns(context);
        context.When(c => c.Dispose()).Do(_ => existing.Remove("new"));
        var sequence = Substitute.For<ISysSequenceService>();
        sequence.GetsysKey(context, "SEQ_RPT", 1).Returns(["000000000001"]);
        var table = Substitute.For<ITeacherStudentRatioTableGateway>();
        var plan = new TeacherStudentRatioWritePlan(new string('a', 64), [new(Row(), "UT-0001")]);
        table.AnyExisting(context, plan.Rows).Returns(false);
        table.When(t => t.Insert(context, plan.Rows, Arg.Any<string[]>(), Arg.Any<string>()))
            .Do(_ => { existing.Add("new"); throw new InvalidOperationException("injected insert failure"); });
        Assert.Throws<InvalidOperationException>(() =>
            new SqlTeacherStudentRatioPersistence(factory, sequence, table).Commit(plan));
        context.DidNotReceive().Commit();
        context.Received(1).Dispose();
        Assert.Equal(["old"], existing);
    }

    private static TeacherStudentRatioTargetRow Row() =>
        new(2, 114, "0001", 100, 5, 20.78m, "STAT", "Y", "N");
}
