using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Evaluation;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class UniversityLookupTests
{
    [Fact]
    public void Legacy_university_key_resolver_uses_queryservice_result()
    {
        var query = new RecordingUniversityQueryService(new UniversityKeyDto("UNI-KEY-1", "測試大學"));
        var resolver = new LegacyUniversityKeyResolver(query);

        var key = resolver.Resolve("0001", sourceRowNumber: 2);

        Assert.Equal("UNI-KEY-1", key);
        Assert.Equal("Legacy", resolver.Mode);
        Assert.Equal("0001", query.LastUniversityId);
    }

    [Fact]
    public void Legacy_university_key_resolver_returns_empty_key_when_legacy_query_has_no_row()
    {
        var query = new RecordingUniversityQueryService(null);
        var resolver = new LegacyUniversityKeyResolver(query);

        var key = resolver.Resolve("0001", sourceRowNumber: 2);

        Assert.Equal(string.Empty, key);
    }

    [Fact]
    public void Dapper_university_query_requires_current_non_old_school_without_join_fanout()
    {
        var sql = DapperUniversityQueryService.CurrentUniversityKeySql;

        Assert.Contains("SELECT DISTINCT u.UNIVERSITY_KEY,u.UNIVERSITY_NAME", sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("FROM SYS_B_UNIVERSITY u", sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(
            NormalizeSql("RIGHT('00'+CAST(u.UNIVERSITY_ID AS VARCHAR),4)=@UniversityId"),
            NormalizeSql(sql),
            StringComparison.OrdinalIgnoreCase);
        Assert.Contains(
            NormalizeSql("AND u.ACTIVE='Y'"),
            NormalizeSql(sql),
            StringComparison.OrdinalIgnoreCase);
        Assert.Contains("u.IS_OLD IS NULL OR u.IS_OLD <> 'Y'", sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("EXISTS", sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("OPENDATA_B_SBRD_UNIVERSITY_MTL", sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("m.STAT_UNIVERSITY_ID=u.UNIVERSITY_ID", sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("UPPER(LTRIM(RTRIM(m.UNIVERSITY_STATE)))='CURRENT'", sql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("JOIN", sql, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Institutional_evaluation_resolver_uses_normalized_university_id_query()
    {
        var query = new RecordingUniversityQueryService(new UniversityKeyDto("UNI-KEY-1", "測試大學"));
        var resolver = new InstitutionalEvaluationUniversityKeyResolver(query);

        var key = resolver.Resolve("0007", sourceRowNumber: 2);

        Assert.Equal("UNI-KEY-1", key);
        Assert.Equal("0007", query.LastNormalizedUniversityId);
        Assert.Null(query.LastUniversityId);
    }

    [Fact]
    public void Dapper_normalized_university_query_sql_requires_one_current_non_old_row()
    {
        var sql = DapperUniversityQueryService.GetUniversityKeyByNormalizedIdSql;

        Assert.Contains("WHERE UNIVERSITY_ID = @UniversityId", sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("ACTIVE = 'Y'", sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("IS_OLD", sql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("RIGHT", sql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("CAST", sql, StringComparison.OrdinalIgnoreCase);
        // Preserve master's separately approved evaluation contract during integration.
        Assert.DoesNotContain("UNIVERSITY_STATE", sql, StringComparison.OrdinalIgnoreCase);
    }

    private static string NormalizeSql(string sql)
        => sql.Replace(" ", string.Empty, StringComparison.Ordinal)
            .Replace("\r", string.Empty, StringComparison.Ordinal)
            .Replace("\n", string.Empty, StringComparison.Ordinal)
            .Replace("\t", string.Empty, StringComparison.Ordinal);

    private sealed class RecordingUniversityQueryService(UniversityKeyDto? result) : IUniversityQueryService
    {
        public string? LastUniversityId { get; private set; }
        public string? LastNormalizedUniversityId { get; private set; }

        public UniversityKeyDto? GetUniversityKey(string universityId)
        {
            LastUniversityId = universityId;
            return result;
        }

        public UniversityKeyDto? GetUniversityKeyByNormalizedId(string universityId)
        {
            LastNormalizedUniversityId = universityId;
            return result;
        }
    }
}
