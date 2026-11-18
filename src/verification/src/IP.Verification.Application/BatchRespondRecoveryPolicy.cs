using System.Buffers;
using System.Globalization;
using System.Text;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

public static class BatchRespondRecoveryPolicy
{
    // Pure planning over a trusted, fenced journal snapshot. This does not authorize execution,
    // certify a database commit, or persist repairs. The caller must enforce ExpectedRevision.
    public static BatchRecoveryDecision Evaluate(BatchRespondJournal journal,
        IReadOnlyList<BatchItemReconciliation> reconciliation)
    {
        if (!ValidJournal(journal) || reconciliation is null) return Corrupt();
        var evidence = new Dictionary<int, BatchItemReconciliation>();
        foreach (var entry in reconciliation)
        {
            if (entry is null || entry.OperationName != journal.Name || entry.Index < 0 || entry.Index >= journal.Items.Count
                || !evidence.TryAdd(entry.Index, entry) || !Enum.IsDefined(entry.Outcome)) return Corrupt();
            var item = journal.Items[entry.Index];
            if (item.State != BatchItemState.Running || entry.AttemptId != item.AttemptId) return Corrupt();
            var valid = entry.Outcome switch
            {
                BatchReconciliationOutcome.Unknown or BatchReconciliationOutcome.NotCommitted => entry.Success is null && entry.Failure is null,
                BatchReconciliationOutcome.Committed => entry.Failure is null && ValidSuccess(journal, item.Index, entry.Success),
                BatchReconciliationOutcome.Failed => entry.Success is null && entry.Failure is { } failure && Enum.IsDefined(failure),
                _ => false
            };
            if (!valid) return Corrupt();
        }
        // Validate the complete snapshot and evidence before returning any executable indices.
        var items = journal.Items.ToArray(); var ready = new List<int>(); var unknown = new List<int>();
        var succeeded = 0; var failed = 0;
        for (var i = 0; i < items.Length; i++)
        {
            var item = items[i];
            if (item.State == BatchItemState.Running && evidence.TryGetValue(i, out var entry))
            {
                item = entry.Outcome switch
                {
                    BatchReconciliationOutcome.Committed => item with { State = BatchItemState.Succeeded, AttemptId = null, Success = entry.Success },
                    BatchReconciliationOutcome.Failed => item with { State = BatchItemState.Failed, AttemptId = null, Failure = entry.Failure },
                    BatchReconciliationOutcome.NotCommitted => item with { State = BatchItemState.Pending, AttemptId = null },
                    _ => item
                };
            }
            items[i] = item;
            switch (item.State)
            {
                case BatchItemState.Pending: ready.Add(i); break;
                case BatchItemState.Running: unknown.Add(i); break;
                case BatchItemState.Succeeded: succeeded++; break;
                case BatchItemState.Failed: failed++; break;
            }
        }
        var pending = items.Length - succeeded - failed;
        return new(BatchRecoveryOutcome.Valid, new(journal.Name, journal.Revision, Array.AsReadOnly(items),
            ready.AsReadOnly(), unknown.AsReadOnly(), succeeded, failed, pending, pending == 0));
    }

    private static bool ValidJournal(BatchRespondJournal journal)
    {
        if (journal is null || journal.FormatVersion != 1 || journal.Revision <= 0 || journal.Actor is null
            || journal.Actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(journal.Actor.Issuer)
            || string.IsNullOrWhiteSpace(journal.Actor.LegacyUserKey) || journal.Request is null
            || !VerificationOperationName.TryParse(journal.Name, out var operation) || operation!.Parent != journal.Request.Parent
            || !ReportConfigCreationWrite.ValidRequestId(journal.Request.RequestId)
            || journal.Items is null || journal.Request.Requests is null || journal.Items.Count == 0
            || journal.Items.Count != journal.Request.Requests.Count) return false;
        var names = new HashSet<string>(StringComparer.Ordinal); var attempts = new HashSet<Guid>();
        for (var i = 0; i < journal.Items.Count; i++)
        {
            var item = journal.Items[i]; var command = journal.Request.Requests[i]?.Command;
            if (item is null || item.Index != i || command is null || command.Operation != PreUploadCheckOperation.Respond
                || item.Name != command.Name || !VerificationResourceName.TryParse(command.Name, out var resource)
                || resource!.Check is null || $"verificationPeriods/{resource.Period}/schoolVerifications/{resource.School}" != operation.Parent
                || !names.Add(command.Name)) return false;
            // Individual malformed command fields belong to per-item failure. Only a success must
            // also prove that its original command and persisted receipt were valid.
            var valid = item.State switch
            {
                BatchItemState.Pending => item.AttemptId is null && item.Success is null && item.Failure is null,
                BatchItemState.Running => item.AttemptId is { } attempt && attempt != Guid.Empty && attempts.Add(attempt)
                    && item.Success is null && item.Failure is null,
                BatchItemState.Succeeded => item.AttemptId is null && item.Failure is null && ValidSuccess(journal, i, item.Success),
                BatchItemState.Failed => item.AttemptId is null && item.Success is null && item.Failure is { } failure && Enum.IsDefined(failure),
                _ => false
            };
            if (!valid) return false;
        }
        return true;
    }

    private static bool ValidSuccess(BatchRespondJournal journal, int index, PersistedCheckMutation? receipt)
    {
        var write = journal.Request.Requests[index]; var command = write.Command; var view = receipt?.Resource; var actor = receipt?.Actor;
        if (!ValidETag(command.ETag) || !ReportConfigCreationWrite.ValidRequestId(write.RequestId)
            || string.IsNullOrWhiteSpace(command.DataRevision) || !ValidText(command.DataRevision)
            || !ValidText(command.Comment ?? "", 200) || receipt is null || receipt.FormatVersion != 1
            || receipt.Operation != PreUploadCheckOperation.Respond || receipt.RequirementRevision <= 1 || receipt.UpdateTime == default
            || actor is null || actor.Issuer != journal.Actor.Issuer || actor.Subject != journal.Actor.Subject
            || string.IsNullOrWhiteSpace(actor.LegacyUserKey) || view is null || view.Name != command.Name
            || !ReportConfigName.TryParse(view.ReportConfig, out var config)
            || !VerificationResourceName.TryParse(journal.Request.Parent, out var parent) || config!.Period != parent!.Period
            || view.State != CheckProgressState.Completed || view.DataRevision != command.DataRevision || view.ResponseRevision <= 0
            || view.CurrentResponse != command.Name + "/responses/" + view.ResponseRevision.ToString(CultureInfo.InvariantCulture)
            || !ValidETag(view.ETag) || view.ETag == command.ETag) return false;
        return true;
    }
    private static bool ValidETag(string? value)
    {
        if (value is null || value.Length != 14 || value[0] != '"' || value[^1] != '"') return false;
        Span<byte> bytes = stackalloc byte[8];
        return Convert.TryFromBase64String(value[1..^1], bytes, out var count) && count == 8 && Convert.ToBase64String(bytes) == value[1..^1];
    }
    private static bool ValidText(string value, int maximum = int.MaxValue)
    {
        var remaining = value.AsSpan(); var count = 0;
        while (!remaining.IsEmpty)
        {
            if (Rune.DecodeFromUtf16(remaining, out _, out var consumed) != OperationStatus.Done || ++count > maximum) return false;
            remaining = remaining[consumed..];
        }
        return true;
    }
    private static BatchRecoveryDecision Corrupt() => new(BatchRecoveryOutcome.JournalCorrupt);
}
