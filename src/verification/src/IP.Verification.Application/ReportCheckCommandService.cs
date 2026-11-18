using System.Buffers;
using System.Globalization;
using System.Text;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

public enum ReportCheckCommandOutcome
{
    Success, InvalidRequest, Denied, AccessUnavailable, PersistenceUnavailable,
    NotFound, DataUnavailable, VersionConflict, DataRevisionConflict, RequestIdReused,
    PeriodNotOpen, PeriodClosed, ReportClosed, PostUploadPolicyRequired, CheckNotCompleted
}
public sealed record ReportCheckCommandResult(ReportCheckCommandOutcome Outcome, ReportCheckView? Resource = null);

public sealed class ReportCheckCommandService(ResourceAuthorizer authorizer, IPreUploadCheckRepository repository)
{
    public async Task<ReportCheckCommandResult> ExecuteAsync(VerificationActor actor, PreUploadCheckWrite request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var command = request?.Command;
        if (command is null || !Enum.IsDefined(command.Operation)
            || !VerificationTarget.TryParse(command.Name, out var target) || target!.Kind != VerificationTargetKind.ReportCheck)
            return new(ReportCheckCommandOutcome.InvalidRequest);
        var operation = command.Operation == PreUploadCheckOperation.Respond
            ? VerificationOperation.RespondReportCheck : VerificationOperation.WithdrawReportCheck;
        // Every invocation, including receipt replay, needs its current exact school operation grant.
        var access = await authorizer.AuthorizeAsync(actor, operation, target, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        if (access.Status != AccessStatus.Allowed)
            return new(access.Status == AccessStatus.Unavailable ? ReportCheckCommandOutcome.AccessUnavailable : ReportCheckCommandOutcome.Denied);
        if (!ValidETag(command.ETag) || !ReportConfigCreationWrite.ValidRequestId(request!.RequestId))
            return new(ReportCheckCommandOutcome.InvalidRequest);
        if (command.Operation == PreUploadCheckOperation.Respond)
        {
            if (string.IsNullOrWhiteSpace(command.DataRevision) || !ValidText(command.DataRevision)
                || !ValidText(command.Comment ?? "", 200)) return new(ReportCheckCommandOutcome.InvalidRequest);
            // Omitted problem content is the same quick-check request as an explicitly empty comment.
            // All other characters, whitespace and opaque data versions remain byte-for-byte unchanged.
            command = command with { Comment = command.Comment ?? "" };
        }
        else if (command.DataRevision is not null || command.Comment is not null)
            return new(ReportCheckCommandOutcome.InvalidRequest);
        var write = request! with { Command = command };
        PreUploadCheckWriteResult result;
        try { result = await repository.ExecuteAsync(access.Actor!, write, cancellationToken); }
        catch (VerificationPersistenceUnavailableException)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return new(ReportCheckCommandOutcome.PersistenceUnavailable);
        }
        // Do not turn a known commit into a claimed failure by reauthorizing/cancelling after commit.
        // Fresh transactional policy and replay-before-preconditions belong to the repository.
        return result.Status switch
        {
            PreUploadCheckWriteStatus.Committed or PreUploadCheckWriteStatus.Replayed => Success(result, access.Actor!, command, target),
            PreUploadCheckWriteStatus.NotFound => new(ReportCheckCommandOutcome.NotFound),
            PreUploadCheckWriteStatus.DataUnavailable => new(ReportCheckCommandOutcome.DataUnavailable),
            PreUploadCheckWriteStatus.VersionConflict => new(ReportCheckCommandOutcome.VersionConflict),
            PreUploadCheckWriteStatus.DataRevisionConflict => new(ReportCheckCommandOutcome.DataRevisionConflict),
            PreUploadCheckWriteStatus.RequestIdReused => new(ReportCheckCommandOutcome.RequestIdReused),
            PreUploadCheckWriteStatus.PeriodNotOpen => new(ReportCheckCommandOutcome.PeriodNotOpen),
            PreUploadCheckWriteStatus.PeriodClosed => new(ReportCheckCommandOutcome.PeriodClosed),
            PreUploadCheckWriteStatus.ReportClosed => new(ReportCheckCommandOutcome.ReportClosed),
            PreUploadCheckWriteStatus.PostUploadPolicyRequired => new(ReportCheckCommandOutcome.PostUploadPolicyRequired),
            PreUploadCheckWriteStatus.CheckNotCompleted => new(ReportCheckCommandOutcome.CheckNotCompleted),
            _ => throw new InvalidOperationException("Unknown persisted check command outcome.")
        };
    }

    private static ReportCheckCommandResult Success(PreUploadCheckWriteResult result, VerificationActor actor,
        PreUploadCheckCommand command, VerificationTarget target)
    {
        var receipt = result.Receipt; var resource = receipt?.Resource; var original = receipt?.Actor;
        if (receipt is null || receipt.FormatVersion != 1 || receipt.Operation != command.Operation
            || receipt.RequirementRevision <= 1 || receipt.UpdateTime == default || original is null
            || original.Issuer != actor.Issuer || original.Subject != actor.Subject || string.IsNullOrWhiteSpace(original.LegacyUserKey)
            || (result.Status == PreUploadCheckWriteStatus.Committed && original != actor)
            || resource is null || resource.Name != command.Name || resource.ResponseRevision <= 0
            || string.IsNullOrWhiteSpace(resource.DataRevision) || !ValidText(resource.DataRevision)
            || !ReportConfigName.TryParse(resource.ReportConfig, out var config) || config!.Period != target.Period
            || !ValidETag(resource.ETag) || resource.ETag == command.ETag
            || (command.Operation == PreUploadCheckOperation.Respond
                ? resource.State != CheckProgressState.Completed || resource.DataRevision != command.DataRevision
                    || resource.CurrentResponse != command.Name + "/responses/" + resource.ResponseRevision.ToString(CultureInfo.InvariantCulture)
                : resource.State != CheckProgressState.Pending || resource.CurrentResponse is not null))
            throw new InvalidOperationException("Invalid persisted check command result.");
        // Only the public resource leaves this boundary; receipt actor/audit/requirement metadata stay internal.
        return new(ReportCheckCommandOutcome.Success, resource);
    }

    private static bool ValidText(string value, int maximumScalars = int.MaxValue)
    {
        var remaining = value.AsSpan(); var count = 0;
        while (!remaining.IsEmpty)
        {
            if (Rune.DecodeFromUtf16(remaining, out _, out var consumed) != OperationStatus.Done || ++count > maximumScalars)
                return false;
            remaining = remaining[consumed..];
        }
        return true;
    }
    private static bool ValidETag(string? value)
    {
        if (value is null || value.Length != 14 || value[0] != '"' || value[^1] != '"') return false;
        Span<byte> bytes = stackalloc byte[8];
        return Convert.TryFromBase64String(value[1..^1], bytes, out var count) && count == 8
            && Convert.ToBase64String(bytes) == value[1..^1];
    }
}
