using IPWeb.Ulist.Domain.Primitives;
using IPWeb.Ulist.Domain.Rules;

namespace IPWeb.Ulist.Application;

public sealed record UrlProbeResult(UrlCheckStatus Status, string? FinalUrl, int? HttpStatus, string? Error,
    DateTimeOffset CheckedAtUtc);
public interface IUrlAccessibilityProbe
{
    Task<UrlProbeResult> CheckAsync(Uri uri, CancellationToken cancellationToken);
}
public sealed record ImportUrlCheck(string SourceRowId, string Column, string? OriginalValue, string? RequestUrl, UrlProbeResult Result);
public sealed record ImportUrlInspection(int UniqueUrls, IReadOnlyList<ImportUrlCheck> Rows);
public sealed record ImportUrlField(string Sheet, string Column, string Table, string Form);
public sealed record UrlInspectionReuseDecision(string Status, string Reason);
public sealed record UrlInspectionReuseCandidate(ImportUrlInspection? Inspection, UrlInspectionReuseDecision Decision);

/// <summary>整批來源網址先檢查一次，再將結果對應回所有來源欄位；不依匯入成功與否刪除網址。</summary>
public sealed class InspectImportUrls(IUrlAccessibilityProbe probe, int maxConcurrency = 8)
{
    public static IReadOnlyList<ImportUrlField> Fields { get; } = Array.AsReadOnly(new[]
    {
        new ImportUrlField("學校", "學校網址", "SYS_B_UNIVERSITY", "U_DATA"),
        new ImportUrlField("行政單位", "網址", "SYS_B_UNIT", "U_UNIT"),
        new ImportUrlField("學系", "學系網址", "SYS_B_DEPARTMENT", "U_DEPARTMENT")
    });

    private static List<(StandardSourceRow Source, ImportUrlField Field, string? Raw, Uri? Uri, UrlCheckStatus Local)> Inputs(
        VerifiedImportPackage package, CancellationToken ct)
    {
        var inputs = new List<(StandardSourceRow Source, ImportUrlField Field, string? Raw, Uri? Uri, UrlCheckStatus Local)>();
        foreach (var field in Fields)
        foreach (var row in package.Tables.Single(t => t.Schema.Name == field.Sheet).Rows)
        {
            ct.ThrowIfCancellationRequested();
            var raw = row[field.Column];
            var value = raw?.Trim() ?? "";
            var empty = value is "" or "-" or "無" || value.Equals("NULL", StringComparison.OrdinalIgnoreCase);
            // The school URL is stored with the original http:// prefix rule; inspect the same effective URL.
            var request = !empty && field.Sheet == "學校" && !value.Contains("://", StringComparison.Ordinal)
                ? LegacyImportText.UniversityUrl(value) : value;
            var uri = empty ? null : HttpWebsiteAddress.Parse(request)?.Uri;
            inputs.Add((row, field, raw, uri, empty ? UrlCheckStatus.NotProvided : UrlCheckStatus.InvalidUrl));
        }
        return inputs;
    }

    /// <summary>必須完整覆蓋相同來源欄位，且每筆觀察仍有效；不延長原檢查時間。</summary>
    public static bool CanReuse(VerifiedImportPackage package, ImportUrlInspection inspection, DateTimeOffset now, TimeSpan maxAge)
    {
        if (maxAge <= TimeSpan.Zero || inspection.Rows is null) return false;
        var inputs = Inputs(package, CancellationToken.None);
        if (inspection.Rows.Count != inputs.Count || inspection.UniqueUrls != inputs.Where(i => i.Uri is not null)
            .Select(i => i.Uri!.AbsoluteUri).Distinct(StringComparer.Ordinal).Count()) return false;
        var bySource = new Dictionary<(string, string), ImportUrlCheck>();
        var byUrl = new Dictionary<string, UrlProbeResult>(StringComparer.Ordinal);
        foreach (var check in inspection.Rows)
        {
            if (check is null || check.Result is null || !bySource.TryAdd((check.SourceRowId, check.Column), check) ||
                !Enum.IsDefined(check.Result.Status) || check.Result.CheckedAtUtc > now || now - check.Result.CheckedAtUtc > maxAge) return false;
        }
        foreach (var input in inputs)
        {
            if (!bySource.TryGetValue((input.Source.SourceRowId, input.Field.Column), out var check) || check.OriginalValue != input.Raw ||
                check.RequestUrl != input.Uri?.AbsoluteUri) return false;
            if (input.Uri is null)
            {
                if (check.Result.Status != input.Local || check.Result.HttpStatus is not null || check.Result.FinalUrl is not null) return false;
            }
            else
            {
                if (check.Result.Status is UrlCheckStatus.NotProvided or UrlCheckStatus.InvalidUrl ||
                    check.Result.Status == UrlCheckStatus.Accessible && check.Result.HttpStatus is not (>= 200 and < 300)) return false;
                if (byUrl.TryGetValue(check.RequestUrl!, out var previous) && previous != check.Result) return false;
                byUrl[check.RequestUrl!] = check.Result;
            }
        }
        return true;
    }

    public async Task<ImportUrlInspection> ExecuteAsync(VerifiedImportPackage package, CancellationToken ct = default)
    {
        if (maxConcurrency < 1) throw new ArgumentOutOfRangeException(nameof(maxConcurrency));
        var inputs = Inputs(package, ct);
        var urls = inputs.Where(i => i.Uri is not null).Select(i => i.Uri!).DistinctBy(u => u.AbsoluteUri, StringComparer.Ordinal).ToArray();
        using var gate = new SemaphoreSlim(maxConcurrency);
        var results = await Task.WhenAll(urls.Select(async uri =>
        {
            await gate.WaitAsync(ct);
            try { return (uri.AbsoluteUri, Result: await probe.CheckAsync(uri, ct)); }
            finally { gate.Release(); }
        }));
        var byUrl = results.ToDictionary(x => x.AbsoluteUri, x => x.Result, StringComparer.Ordinal);
        ct.ThrowIfCancellationRequested();
        return new(urls.Length, inputs.Select(i => new ImportUrlCheck(i.Source.SourceRowId, i.Field.Column, i.Raw, i.Uri?.AbsoluteUri,
            i.Uri is null ? new(i.Local, null, null, null, DateTimeOffset.UtcNow) : byUrl[i.Uri.AbsoluteUri])).ToArray());
    }
}
