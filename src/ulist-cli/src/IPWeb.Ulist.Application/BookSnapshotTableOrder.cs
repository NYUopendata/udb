namespace IPWeb.Ulist.Application;

/// <summary>固定跨校預取清單的排列；保留出版選校順序及各校內原SQL順序、重複資料。</summary>
public static class BookSnapshotTableOrder
{
    public const string Version="school-groups.v1";
    public static IReadOnlyList<BookRow> Apply(string table,IReadOnlyList<BookRow> rows)
        =>table=="Universities"?rows:rows.OrderBy(row=>row["UNIVERSITY_KEY"],StringComparer.Ordinal).ToArray();
}
