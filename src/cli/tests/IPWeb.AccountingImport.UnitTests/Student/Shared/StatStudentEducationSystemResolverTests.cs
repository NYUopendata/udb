using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatStudentEducationSystemResolverTests
{
    [Fact]
    public void Resolves_unique_dimensions_and_trims_the_lookup_name()
    {
        var query = new FakeQuery([new(" D ", " B ")]);

        var result = new DapperStatStudentEducationSystemResolver(query).Resolve(" 名稱 ", 17);

        Assert.Equal(new ResolvedStatStudentEducationSystem("D", "B"), result);
        Assert.Equal(["名稱"], query.Names);
    }

    [Fact]
    public void Missing_name_fails_without_lookup()
    {
        var query = new FakeQuery([]);

        var exception = Assert.Throws<StatStudentEducationSystemResolutionException>(
            () => new DapperStatStudentEducationSystemResolver(query).Resolve(" ", 17));

        Assert.Equal(("EducationSystemNameMissing", 17, "EducationSystemName"),
            (exception.Code, exception.SourceRowNumber, exception.Field));
        Assert.Empty(query.Names);
    }

    [Fact]
    public void Missing_lookup_is_structured()
    {
        var query = new FakeQuery([]);

        var exception = Assert.Throws<StatStudentEducationSystemResolutionException>(
            () => new DapperStatStudentEducationSystemResolver(query).Resolve("未知學制", 23));

        Assert.Equal(("EducationSystemLookupNotFound", 23), (exception.Code, exception.SourceRowNumber));
    }

    [Fact]
    public void Same_dimensions_across_multiple_active_records_resolve()
    {
        var query = new FakeQuery([new("D", "B"), new(" D ", " B ")]);

        var result = new DapperStatStudentEducationSystemResolver(query).Resolve("名稱", 31);

        Assert.Equal(new ResolvedStatStudentEducationSystem("D", "B"), result);
    }

    [Fact]
    public void Different_dimension_pairs_fail_ambiguous()
    {
        var query = new FakeQuery([new("D", "B"), new("E", "M")]);

        var exception = Assert.Throws<StatStudentEducationSystemResolutionException>(
            () => new DapperStatStudentEducationSystemResolver(query).Resolve("名稱", 32));

        Assert.Equal(("EducationSystemLookupAmbiguous", 32), (exception.Code, exception.SourceRowNumber));
    }

    [Fact]
    public void Empty_dimensions_mixed_with_populated_dimensions_fail_incomplete()
    {
        var query = new FakeQuery([new(null, "B"), new("D", "B")]);

        var exception = Assert.Throws<StatStudentEducationSystemResolutionException>(
            () => new DapperStatStudentEducationSystemResolver(query).Resolve("名稱", 42));

        Assert.Equal(("EducationSystemLookupIncomplete", 42), (exception.Code, exception.SourceRowNumber));
    }

    [Fact]
    public void Empty_dimension_values_fail_incomplete()
    {
        var query = new FakeQuery([new("D", " ")]);

        var exception = Assert.Throws<StatStudentEducationSystemResolutionException>(
            () => new DapperStatStudentEducationSystemResolver(query).Resolve("名稱", 43));

        Assert.Equal(("EducationSystemLookupIncomplete", 43), (exception.Code, exception.SourceRowNumber));
    }

    [Fact]
    public void Query_failure_is_structured_and_preserves_row_number()
    {
        var query = new FakeQuery([]) { Failure = new InvalidOperationException("lookup failed") };

        var exception = Assert.Throws<StatStudentEducationSystemResolutionException>(
            () => new DapperStatStudentEducationSystemResolver(query).Resolve("名稱", 52));

        Assert.Equal(("EducationSystemLookupUnavailable", 52), (exception.Code, exception.SourceRowNumber));
        Assert.Equal("lookup failed", exception.InnerException?.Message);
    }

    [Fact]
    public void Schema_mismatch_is_reported_explicitly()
    {
        var query = new FakeQuery([])
        {
            Failure = new StatStudentEducationSystemSchemaUnsupportedException("DNS/LV columns are unavailable."),
        };

        var exception = Assert.Throws<StatStudentEducationSystemResolutionException>(
            () => new DapperStatStudentEducationSystemResolver(query).Resolve("名稱", 53));

        Assert.Equal(("EducationSystemLookupSchemaUnsupported", 53), (exception.Code, exception.SourceRowNumber));
    }

    [Fact]
    public void Cached_lookup_failures_keep_the_current_source_row()
    {
        var query = new FakeQuery([]);
        var resolver = new DapperStatStudentEducationSystemResolver(query);

        var first = Assert.Throws<StatStudentEducationSystemResolutionException>(() => resolver.Resolve("不存在", 61));
        var second = Assert.Throws<StatStudentEducationSystemResolutionException>(() => resolver.Resolve("不存在", 62));

        Assert.Equal(61, first.SourceRowNumber);
        Assert.Equal(62, second.SourceRowNumber);
        Assert.Single(query.Names);
    }

    private sealed class FakeQuery(IReadOnlyList<StatStudentEducationSystemReference> matches)
        : IStatStudentEducationSystemReferenceQueryService
    {
        public Exception? Failure { get; init; }
        public List<string> Names { get; } = [];

        public IReadOnlyList<StatStudentEducationSystemReference> GetActiveByName(string name)
        {
            Names.Add(name);
            if (Failure is not null)
            {
                throw Failure;
            }

            return matches;
        }
    }
}
