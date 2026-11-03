using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherPromotionBatchContractTests
{
    [Fact]
    public void T7B_01_two_sources_are_combined_in_one_commit()
    {
        var commits = 0;
        var rowsSeen = 0;
        var result = new TeacherPromotionBatchBoundary(new TeacherPromotionContractBoundary()).Execute(
            [Source("TVEDB", "0022")], [Source("HEDB", "0001")], rows => {
                commits++;
                rowsSeen = rows.Count;
                return rows.Count;
            });
        Assert.Equal(1, commits);
        Assert.Equal(8, rowsSeen);
        Assert.Equal(8, result);
    }

    [Fact]
    public void T7B_02_invalid_second_source_leaves_first_uncommitted()
    {
        var commits = 0;
        var error = Assert.Throws<InvalidDataException>(() =>
            new TeacherPromotionBatchBoundary(new TeacherPromotionContractBoundary()).Execute(
                [Source("TVEDB", "0022")], [Source("HEDB", "0001") with { PromotionType = "" }],
                rows => { commits++; return rows.Count; }));
        Assert.Contains("第 2 列", error.Message);
        Assert.Equal(0, commits);
    }

    [Fact]
    public void T7B_03_commit_failure_propagates_without_success_result()
    {
        var error = Assert.Throws<InvalidOperationException>(() =>
            new TeacherPromotionBatchBoundary(new TeacherPromotionContractBoundary()).Execute(
                [Source("TVEDB", "0022")], [Source("HEDB", "0001")],
                _ => throw new InvalidOperationException("injected SQL failure")));
        Assert.Contains("injected SQL failure", error.Message);
    }

    private static TeacherPromotionSourceRow Source(string dataSource, string universityId)
        => new(2, "113", dataSource, universityId, "是", "專門著作(學術)", "5", "0", "2", "1");
}
