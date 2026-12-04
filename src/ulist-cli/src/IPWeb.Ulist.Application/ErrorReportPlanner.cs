using System.Globalization;
using IPWeb.Ulist.Domain.Rules;
namespace IPWeb.Ulist.Application;

public sealed record ErrorReportFile(string RelativePath, IReadOnlyList<ErrorReportSheet> Sheets);
public sealed record ErrorReportPlan(ErrorReportRequest Request, string SnapshotHash, string InputFingerprint,
    IReadOnlyList<ErrorReportFile> Files, int Issues, int RejectedSources, int FailedUrls);

/// <summary>兩來源各自分校、彙總與內部報表；新版來源問題獨立輸出，不改寫舊16表欄位。</summary>
public sealed class ErrorReportPlanner
{
    private static readonly HashSet<string> Internal = ["CanNotImportManager", "CanNotImportEduSystem", "CanNotImportTeacher", "DepartmentNotHaveManager", "CollegeNotHaveManager"];
    // Rows that could not be imported are kept only in the internal workbook; they are not sent to schools or put in totals.
    private static readonly HashSet<string> InternalOnly = ["CanNotImportManager", "CanNotImportEduSystem", "CanNotImportTeacher"];
    public ErrorReportPlan Build(ErrorReportSnapshot snapshot, VerifiedImportPackage package)
    {
        if (package.Scope != snapshot.Request.Scope || package.ContentFingerprint != snapshot.InputFingerprint)
            throw new ArgumentException("ErrorReportPackageMismatch");
        var selectedProviders = snapshot.Providers.ToHashSet(StringComparer.Ordinal);
        var sources = snapshot.Sources.ToDictionary(s => s.SourceRowId, StringComparer.Ordinal);
        var expectedSources = package.Origins.Values.Where(o => selectedProviders.Contains(o.Provider)).ToArray();
        if (expectedSources.Length != sources.Count || expectedSources.Any(o => !sources.TryGetValue(o.SourceRowId, out var s)
            || o.Provider != s.Provider || o.SourceId != s.SourceId || o.SourceSheet != s.SourceSheet || o.SourceRow != s.SourceRow
            || o.StandardSheet != s.StandardSheet || o.StandardRow != s.StandardRow))
            throw new ArgumentException("ErrorReportSourceMismatch");
        var rows = package.Tables.SelectMany(t => t.Rows).Where(r => selectedProviders.Contains(r.Provider)).ToDictionary(r => r.SourceRowId, StringComparer.Ordinal);
        string Text(StandardSourceRow? row, string column) => row is not null && row.Schema.Headers.Contains(column) ? row.Text(column) : "";
        var schools = snapshot.Schools.ToDictionary(s => (s.Provider, s.SourceId.ToUpperInvariant()));
        ErrorReportSchool? School(StandardSourceRow? row) => row is null ? null : schools.GetValueOrDefault((row.Provider, Text(row, "校庫學校唯一識別碼").ToUpperInvariant()));
        string?[] Prefix(string sourceId)
        {
            var source = sources[sourceId]; rows.TryGetValue(sourceId, out var row);
            return [sourceId, source.Provider, source.SourceId, source.SourceSheet, source.SourceRow.ToString(CultureInfo.InvariantCulture),
                source.StandardSheet, source.StandardRow?.ToString(CultureInfo.InvariantCulture), source.Disposition,
                Text(row, "校庫學校唯一識別碼"), School(row)?.Name ?? Text(row, row?.Schema.Name == "學校" ? "學校中文名稱" : "學校名稱")];
        }
        var reportRows = snapshot.Rows.ToList();
        if (snapshot.UrlInspection is null) throw new ArgumentException("ImportUrlInspectionMissing");
        var urls = snapshot.UrlInspection.Rows.Where(u => sources.ContainsKey(u.SourceRowId)).ToArray();
        var urlReviews = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var review in snapshot.UrlReviews)
        {
            if (!sources.TryGetValue(review.SourceRowId, out var source) || source.Provider != review.Provider
                || review.Active is not ("Y" or "N") || !urlReviews.TryAdd(review.SourceRowId, review.Active))
                throw new ArgumentException("ErrorReportUrlReviewConflict");
        }
        var expectedUrls = package.Tables.SelectMany(t => t.Rows).Where(r => selectedProviders.Contains(r.Provider))
            .SelectMany(r => InspectImportUrls.Fields.Where(f => f.Sheet == r.Schema.Name).Select(f => (r.SourceRowId, f.Column))).ToHashSet();
        if (urls.Length != expectedUrls.Count || !expectedUrls.SetEquals(urls.Select(u => (u.SourceRowId, u.Column))))
            throw new ArgumentException("ImportUrlInspectionIncomplete");
        // URL-check errors are stored in SBR_IMPORT_ERROR (UrlReviews, one per source row). Once a provider has
        // such records for this batch, they are authoritative: export exactly the ACTIVE='Y' rows, regardless of
        // the archived reachability result, because reachability varies with network conditions. A provider
        // without records falls back to the archived failures.
        var reviewedProviders = snapshot.UrlReviews.Select(r => r.Provider).ToHashSet(StringComparer.Ordinal);
        bool Exported(ImportUrlCheck u) => reviewedProviders.Contains(sources[u.SourceRowId].Provider)
            ? urlReviews.GetValueOrDefault(u.SourceRowId) == "Y"
            : IsFailed(u.Result.Status);
        foreach (var url in urls.Where(Exported))
        {
            var row = rows[url.SourceRowId]; var school = School(row);
            if (school is null) continue; // Source is still retained in the supplemental workbook.
            var tech = school.Provider == "TVEDB";
            string[] values; string report;
            switch (row.Schema.Name)
            {
                case "學校":
                    report = "UniversityWebAddressError";
                    values = [school.SourceId, school.Code, school.Name, url.OriginalValue ?? "", "False", "無效連結", tech ? "表13-1.學校基本資料表" : "基本資料1.學校基本資料表"];
                    break;
                case "學系":
                    report = "DepartmentWebAddressError";
                    values = [school.SourceId, school.Code, school.Name, Text(row, "校庫學院唯一識別碼"), Text(row, "學院名稱"), Text(row, "校庫學系唯一識別碼"), Text(row, "學系代碼"), Text(row, "學系名稱"), url.OriginalValue ?? "", "False", "無效連結", tech ? "表13-6.學校系所資料" : "職6.學校「系、所、學位學程、特殊專班、境外專班行政單位及各類中心」聯絡資料表"];
                    break;
                case "行政單位":
                    report = "UnitWebAddressError";
                    values = [school.SourceId, school.Code, school.Name, Text(row, "校庫單位唯一識別碼"), Text(row, "單位名稱"), url.OriginalValue ?? "", "False", "無效連結", tech ? "表13-4.學校行政單位及各類中心基本資料表" : "基本資料7.行政單位及各類中心基本資料表、職6.學校「系、所、學位學程、特殊專班、境外專班行政單位及各類中心」聯絡資料表"];
                    break;
                default: throw new ArgumentException("UnexpectedArchivedUrlSheet");
            }
            reportRows.Add(new(school.Provider, school.Key, report, values));
        }
        var files = new List<ErrorReportFile>();
        IReadOnlyList<ErrorReportSheet> Sheets(IEnumerable<ErrorReportDataRow> data) => data.GroupBy(r => r.ReportId)
            .Select(g => new ErrorReportSheet(g.Key, g.Select(r => r.Values))).ToArray();
        void File(string path, IReadOnlyList<ErrorReportSheet> sheets)
        {
            if (sheets.Any(s => s.Rows.Count > 0)) files.Add(new(path, sheets));
        }
        foreach (var provider in snapshot.Providers)
        {
            var label = provider.ToLowerInvariant();
            var scoped = reportRows.Where(r => r.Provider == provider).ToArray();
            File("internal/" + label + ".xlsx", Sheets(scoped.Where(r => Internal.Contains(r.ReportId))));
            var exported = scoped.Where(r => !InternalOnly.Contains(r.ReportId)).ToArray();
            File(label + "_total.xlsx", Sheets(exported));
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var school in snapshot.Schools.Where(s => s.Provider == provider))
            {
                var name = Safe(school.Code) + "-" + Safe(school.Name);
                var relative = label + "/" + Safe(school.Type) + "/" + name + ".xlsx";
                if (!names.Add(relative)) relative = label + "/" + Safe(school.Type) + "/" + name + "-" + Safe(school.Key) + ".xlsx";
                File(relative, Sheets(exported.Where(r => r.SchoolKey == school.Key)));
            }
            var issueRows = snapshot.Issues.Where(i => sources[i.SourceRowId].Provider == provider).Select(i =>
            {
                rows.TryGetValue(i.SourceRowId, out var row);
                var available = row is not null && row.Schema.Headers.Contains(i.Column);
                return Prefix(i.SourceRowId).Concat(new string?[] { i.Code, i.Column, i.Message, available ? "Available" : "Unavailable", available ? row![i.Column] : null, i.LegacyTable, i.LegacyKind });
            });
            var rejected = snapshot.Sources.Where(s => s.Provider == provider && s.Disposition.StartsWith("Rejected", StringComparison.Ordinal))
                .SelectMany(s => rows.TryGetValue(s.SourceRowId, out var row)
                    ? row.Schema.Headers.Select((column, i) => Prefix(s.SourceRowId).Concat(new string?[] { "Available", column, row.Values[i] }))
                    : [Prefix(s.SourceRowId).Concat(new string?[] { "Unavailable", null, null })]);
            var urlRows = urls.Where(u => sources[u.SourceRowId].Provider == provider).Select(u => Prefix(u.SourceRowId).Concat(new string?[] {
                u.Column, u.OriginalValue, u.RequestUrl, u.Result.Status.ToString(), u.Result.HttpStatus?.ToString(CultureInfo.InvariantCulture),
                u.Result.FinalUrl, u.Result.Error, u.Result.CheckedAtUtc.ToString("O", CultureInfo.InvariantCulture) }));
            File("supplemental/" + label + ".xlsx", [new("SourceIssues", issueRows), new("RejectedValues", rejected), new("ArchivedUrlChecks", urlRows)]);
        }
        if (files.Select(f => f.RelativePath).Distinct(StringComparer.OrdinalIgnoreCase).Count() != files.Count)
            throw new ArgumentException("ErrorReportFileNameCollision");
        return new(snapshot.Request, snapshot.ContentHash, snapshot.InputFingerprint, files, snapshot.Issues.Count,
            snapshot.Sources.Count(s => s.Disposition.StartsWith("Rejected", StringComparison.Ordinal)), urls.Count(u => IsFailed(u.Result.Status)));
    }
    private static bool IsFailed(UrlCheckStatus status) => status is not (UrlCheckStatus.Accessible or UrlCheckStatus.NotProvided);
    private static string Safe(string value)
    {
        var safe = string.Concat(value.Select(c => char.IsControl(c) || "<>:\"/\\|?*".Contains(c) ? '_' : c)).Trim().TrimEnd('.');
        if (safe.Length == 0) return "_";
        if (safe.Length > 100) safe = safe[..100];
        return safe is "." or ".." ? "_" : safe;
    }
}
