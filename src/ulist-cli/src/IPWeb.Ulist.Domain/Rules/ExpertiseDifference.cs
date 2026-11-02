namespace IPWeb.Ulist.Domain.Rules;

public sealed record ExpertiseDifferenceDecision(bool Selected, string Reason);
/// <summary>保留原SQL的三值邏輯；字串是否相等由查詢端依資料庫collation提供，不改用Ordinal冒充SQL比較。</summary>
public static class ExpertiseDifference
{
    public static ExpertiseDifferenceDecision Apply(string? current, string? previous, bool? equalUnderDatabaseCollation)
    {
        if (previous is null) return new(true, "HistoricalNullOrUnmatched");
        if (current is null) return new(false, "CurrentNullSqlUnknown");
        if (equalUnderDatabaseCollation is null) throw new ArgumentException("DatabaseEqualityRequired");
        return equalUnderDatabaseCollation.Value ? new(false, "Equal") : new(true, "Changed");
    }
}
