using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Application;

public enum ConfigurationCommandStatus
{
    Success, Denied, AccessUnavailable, InvalidRequest, NotFound, VersionConflict,
    AlreadyClosed, RequestIdReused, PersistenceUnavailable
}
public sealed record ConfigurationCommandResult(ConfigurationCommandStatus Status, ReportConfigSnapshot? Resource = null);
public sealed class VerificationPersistenceUnavailableException : Exception
{
    public VerificationPersistenceUnavailableException() : base("Verification persistence is unavailable.") { }
}

public sealed class ReportConfigurationService(ResourceAuthorizer authorizer, IReportConfigRepository repository)
{
    public async Task<ConfigurationCommandResult> GetAsync(VerificationActor actor, string name,
        CancellationToken cancellationToken = default)
    {
        if (!VerificationTarget.TryParse(name, out var target) || !target!.Supports(VerificationOperation.ReadReportConfig))
            return new(ConfigurationCommandStatus.InvalidRequest);
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.ReadReportConfig, target, cancellationToken);
        if (access.Status != AccessStatus.Allowed)
            return new(access.Status == AccessStatus.Unavailable ? ConfigurationCommandStatus.AccessUnavailable : ConfigurationCommandStatus.Denied);
        ReportConfigSnapshot? resource;
        try { resource = await repository.ReadAsync(target.Name, cancellationToken); }
        catch (VerificationPersistenceUnavailableException) { return new(ConfigurationCommandStatus.PersistenceUnavailable); }
        return resource is null ? new(ConfigurationCommandStatus.NotFound) : new(ConfigurationCommandStatus.Success, resource);
    }

    public async Task<ConfigurationCommandResult> CloseAsync(VerificationActor actor, CloseReportConfig request,
        CancellationToken cancellationToken = default)
    {
        if (request is null || !VerificationTarget.TryParse(request.Name, out var target)
            || !target!.Supports(VerificationOperation.CloseReportConfig)) return new(ConfigurationCommandStatus.InvalidRequest);
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.CloseReportConfig, target, cancellationToken);
        if (access.Status != AccessStatus.Allowed)
            return new(access.Status == AccessStatus.Unavailable ? ConfigurationCommandStatus.AccessUnavailable : ConfigurationCommandStatus.Denied);
        if (!ValidETag(request.ETag) || string.IsNullOrWhiteSpace(request.Reason) || EmojiTextPolicy.ContainsEmoji(request.Reason))
            return new(ConfigurationCommandStatus.InvalidRequest);
        if (request.RequestId is Guid id)
        {
            var value = id.ToString("D");
            if (value[14] != '4' || !"89ab".Contains(value[19])) return new(ConfigurationCommandStatus.InvalidRequest);
        }
        ConfigCloseResult result;
        try { result = await repository.CloseAsync(access.Actor!, request, cancellationToken); }
        catch (VerificationPersistenceUnavailableException) { return new(ConfigurationCommandStatus.PersistenceUnavailable); }
        return result.Status switch
        {
            ConfigCloseStatus.Committed or ConfigCloseStatus.Replayed => new(ConfigurationCommandStatus.Success,
                result.Response?.Config ?? throw new InvalidOperationException("Missing configuration result.")),
            ConfigCloseStatus.NotFound => new(ConfigurationCommandStatus.NotFound),
            ConfigCloseStatus.VersionConflict => new(ConfigurationCommandStatus.VersionConflict),
            ConfigCloseStatus.AlreadyClosed => new(ConfigurationCommandStatus.AlreadyClosed),
            ConfigCloseStatus.RequestIdReused => new(ConfigurationCommandStatus.RequestIdReused),
            _ => throw new InvalidOperationException("Unknown configuration command result.")
        };
    }

    private static bool ValidETag(string? value)
    {
        if (value is null || value.Length != 14 || value[0] != '"' || value[^1] != '"') return false;
        Span<byte> bytes = stackalloc byte[8];
        return Convert.TryFromBase64String(value[1..^1], bytes, out var count) && count == 8
            && Convert.ToBase64String(bytes) == value[1..^1];
    }
}
