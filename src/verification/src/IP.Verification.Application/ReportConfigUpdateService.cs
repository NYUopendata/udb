using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

public enum ConfigUpdateOutcome { Success, InvalidRequest, Denied, AccessUnavailable, NotFound, VersionConflict, PersistenceUnavailable }
public sealed record ConfigUpdateResponse(ConfigUpdateOutcome Outcome, ReportConfigSnapshot? Resource = null);

public sealed class ReportConfigUpdateService(ResourceAuthorizer authorizer, IReportConfigUpdateRepository repository)
{
    public async Task<ConfigUpdateResponse> UpdateAsync(VerificationActor actor, UpdateReportConfig request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request is null || !VerificationTarget.TryParse(request.Name, out var target)
            || !target!.Supports(VerificationOperation.UpdateReportConfig)) return new(ConfigUpdateOutcome.InvalidRequest);
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.UpdateReportConfig, target, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        if (access.Status != AccessStatus.Allowed)
            return new(access.Status == AccessStatus.Unavailable ? ConfigUpdateOutcome.AccessUnavailable : ConfigUpdateOutcome.Denied);
        if (!ValidETag(request.ETag) || !TryWrite(request, out var write)) return new(ConfigUpdateOutcome.InvalidRequest);
        ConfigUpdateResult result;
        try { result = await repository.UpdateAsync(access.Actor!, write!, cancellationToken); }
        catch (VerificationPersistenceUnavailableException)
        { cancellationToken.ThrowIfCancellationRequested(); return new(ConfigUpdateOutcome.PersistenceUnavailable); }
        // A known committed result is not reversed by late cancellation or an after-commit access check.
        // Atomic current ETag/binding checks and audit belong to the repository transaction.
        return result.Status switch
        {
            ConfigUpdateStatus.Updated or ConfigUpdateStatus.Unchanged => Success(result, write!),
            ConfigUpdateStatus.NotFound => new(ConfigUpdateOutcome.NotFound),
            ConfigUpdateStatus.VersionConflict => new(ConfigUpdateOutcome.VersionConflict),
            ConfigUpdateStatus.ImmutableConflict => new(ConfigUpdateOutcome.InvalidRequest),
            _ => throw new InvalidOperationException("Unknown configuration update result.")
        };
    }

    private static bool TryWrite(UpdateReportConfig request, out ReportConfigUpdateWrite? write)
    {
        write = null;
        var paths = request.UpdateMask?.ToArray() ?? Infer(request);
        var wildcard = paths.Length == 1 && paths[0] == "*";
        if (!wildcard && paths.Any(x => x is not ("displayOrder" or "report" or "section" or "name" or "state" or "etag" or "createTime" or "updateTime")))
            return false;
        var display = wildcard || paths.Contains("displayOrder", StringComparer.Ordinal);
        var report = wildcard ? request.Report is not null : paths.Contains("report", StringComparer.Ordinal);
        var section = wildcard ? request.Section is not null : paths.Contains("section", StringComparer.Ordinal);
        string? reportId = null;
        if (report)
        {
            var parts = request.Report?.Split('/');
            if (parts is not { Length: 2 } || parts[0] != "reports" || !ValidReportId(parts[1])) return false;
            reportId = parts[1];
        }
        if (section && request.Section is not ("first" or "second")) return false;
        // Selecting an absent scalar clears it to its protocol default; absent unselected fields preserve it.
        write = new(request.Name, request.ETag, display ? request.DisplayOrder ?? 0 : null, reportId, section ? request.Section : null);
        return true;
    }
    private static string[] Infer(UpdateReportConfig request)
    {
        var paths = new List<string>();
        if (request.DisplayOrder.HasValue) paths.Add("displayOrder");
        if (request.Report is not null) paths.Add("report");
        if (request.Section is not null) paths.Add("section");
        return paths.ToArray();
    }
    private static ConfigUpdateResponse Success(ConfigUpdateResult result, ReportConfigUpdateWrite write)
    {
        var resource = result.Resource;
        if (resource is null || resource.Name != write.Name || !ValidReportId(resource.ReportId)
            || resource.Stage is not ("first" or "second") || resource.State is not ("OPEN" or "CLOSED")
            || !ValidETag(resource.ETag) || (resource.State == "CLOSED") != resource.ClosedAt.HasValue
            || (write.DisplayOrder.HasValue && resource.DisplayOrder != write.DisplayOrder)
            || (write.ExpectedReportId is not null && resource.ReportId != write.ExpectedReportId)
            || (write.ExpectedSection is not null && resource.Stage != write.ExpectedSection)
            || (result.Status == ConfigUpdateStatus.Unchanged && resource.ETag != write.ETag))
            throw new InvalidOperationException("Invalid persisted configuration update result.");
        return new(ConfigUpdateOutcome.Success, resource);
    }
    private static bool ValidReportId(string? value)
        => ReportConfigName.TryParse("verificationPeriods/validation/reportConfigs/" + value, out _);

    private static bool ValidETag(string? value)
    {
        if (value is null || value.Length != 14 || value[0] != '"' || value[^1] != '"') return false;
        Span<byte> bytes = stackalloc byte[8];
        return Convert.TryFromBase64String(value[1..^1], bytes, out var count) && count == 8
            && Convert.ToBase64String(bytes) == value[1..^1];
    }
}
