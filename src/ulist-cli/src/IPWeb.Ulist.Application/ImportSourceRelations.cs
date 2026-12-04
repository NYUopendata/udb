namespace IPWeb.Ulist.Application;

public sealed record CollegeSourceIdentity(string Provider, string SchoolId, string CollegeId);
public sealed record DerivedCollege(CollegeSourceIdentity Identity, string SchoolSourceRowId,
    string RepresentativeSourceRowId, string Name, IReadOnlyList<string> DepartmentSourceRowIds);
public sealed record SourceRelationResult(StandardSourceRow Source, string? SchoolSourceRowId,
    DerivedCollege? College, string? DepartmentSourceRowId, string? IssueCode)
{
    public bool IsResolved => IssueCode is null;
    public bool ReusesExistingParent => IsResolved && (Source.Schema.Name == "學校" && SchoolSourceRowId != Source.SourceRowId
        || Source.Schema.Name == "學系" && DepartmentSourceRowId != Source.SourceRowId);
}
public sealed record ImportSourceRelationPlan(IReadOnlyList<DerivedCollege> Colleges,
    IReadOnlyList<SourceRelationResult> Rows);

/// <summary>
/// 依來源隔離學校→學系／衍生學院→學制及教師；只計算關聯，不產生資料庫鍵。
/// 行政人員依舊版掛學校，不新增「行政單位必須存在」的拒絕規則。
/// </summary>
public sealed class ImportSourceRelationService
{
    private sealed record SchoolIdentity(string Provider, string SchoolId);
    private sealed record DepartmentIdentity(CollegeSourceIdentity College, string DepartmentId);
    private static SchoolIdentity School(StandardSourceRow row) => new(row.Provider, row.Text("校庫學校唯一識別碼"));
    private static CollegeSourceIdentity College(StandardSourceRow row) => new(row.Provider, row.Text("校庫學校唯一識別碼"), row.Text("校庫學院唯一識別碼"));
    private static DepartmentIdentity Department(StandardSourceRow row) => new(College(row), row.Text("校庫學系唯一識別碼"));

    public ImportSourceRelationPlan Build(IReadOnlyList<StandardSourceTable> tables, IReadOnlySet<string>? rejectedBeforeRelations = null)
    {
        var rows = tables.SelectMany(t => t.Rows).ToArray();
        var rejected = rejectedBeforeRelations ?? new HashSet<string>();
        if (rows.Select(r => r.SourceRowId).Distinct(StringComparer.Ordinal).Count() != rows.Length)
            throw new ArgumentException("DuplicateSourceRowId", nameof(tables));
        var schools = rows.Where(r => r.Schema.Name == "學校" && !rejected.Contains(r.SourceRowId))
            .GroupBy(School).ToDictionary(g => g.Key, g => g.ToArray());
        // UlistAppService.AddUniversity and College.AddDepartment retain the
        // first parent with an external ID. Later source rows remain in the
        // result and point to that representative; this is not teacher dedup.
        StandardSourceRow? FirstSchool(StandardSourceRow row) => schools.TryGetValue(School(row), out var values) ? values[0] : null;
        var departments = rows.Where(r => r.Schema.Name == "學系" && !rejected.Contains(r.SourceRowId) && FirstSchool(r) is not null)
            .GroupBy(Department).ToDictionary(g => g.Key, g => g.ToArray());
        // College is an inferred parent, as in AddDepartment -> AddCollege.
        // Preserve the first department's college name, including empty names;
        // do not infer or rename it from teacher rows.
        var colleges = departments.Values.Select(g => g[0]).GroupBy(College)
            .Select(g => new DerivedCollege(g.Key, FirstSchool(g.First())!.SourceRowId, g.First().SourceRowId,
                g.First().Text("學院名稱"), Array.AsReadOnly(g.Select(r => r.SourceRowId).ToArray())))
            .ToDictionary(c => c.Identity);
        var results = new List<SourceRelationResult>();
        foreach (var row in rows)
        {
            if (rejected.Contains(row.SourceRowId))
            {
                results.Add(new(row, null, null, null, "SourceRowRejectedBeforeRelations"));
                continue;
            }
            var school = FirstSchool(row);
            if (school is null)
            {
                results.Add(new(row, null, null, null, "SchoolNotFound"));
                continue;
            }
            switch (row.Schema.Name)
            {
                case "學校": case "沿革": case "校區": case "行政單位": case "行政主管": case "行政教師":
                    results.Add(new(row, school.SourceRowId, null, null, null));
                    break;
                case "學院主管": case "院聘教師":
                    colleges.TryGetValue(College(row), out var college);
                    results.Add(new(row, school.SourceRowId, college, null, college is null ? "CollegeNotFound" : null));
                    break;
                case "學系": case "學制": case "系所主管": case "系聘教師":
                    departments.TryGetValue(Department(row), out var matches);
                    colleges.TryGetValue(College(row), out var parent);
                    var issue = parent is null ? "CollegeNotFound" : matches is null ? "DepartmentNotFound" : null;
                    results.Add(new(row, school.SourceRowId, parent, issue is null ? matches![0].SourceRowId : null, issue));
                    break;
                default: throw new ArgumentException("UnknownStandardSheet", nameof(tables));
            }
        }
        return new(Array.AsReadOnly(colleges.Values.ToArray()), results.AsReadOnly());
    }
}
