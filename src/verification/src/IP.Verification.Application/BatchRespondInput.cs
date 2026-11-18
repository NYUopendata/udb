using System.Buffers;
using System.Text;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;

namespace IP.Verification.Application;

// Structural validation only: per-item business fields remain individual execution failures.
public static class BatchRespondInput
{
    public static BatchRespondRequest? Normalize(BatchRespondRequest? request)
    {
        if (request is null || !VerificationResourceName.TryParse(request.Parent, out var parent) || parent!.School is null || parent.Check is not null
            || !ReportConfigCreationWrite.ValidRequestId(request.RequestId) || request.Requests is null || request.Requests.Count == 0) return null;
        var names = new HashSet<string>(StringComparer.Ordinal); var items = new List<PreUploadCheckWrite>();
        foreach (var write in request.Requests)
        {
            var command = write?.Command;
            if (command is null || command.Operation != PreUploadCheckOperation.Respond || !VerificationResourceName.TryParse(command.Name, out var check)
                || check!.Check is null || check.Period != parent.Period || check.School != parent.School || !names.Add(command.Name)
                || !ValidText(command.ETag) || !ValidText(command.DataRevision) || !ValidText(command.Comment)) return null;
            items.Add(write! with { Command = command with { Comment = command.Comment ?? "" } });
        }
        return request with { Requests = items.AsReadOnly() };
    }
    private static bool ValidText(string? value)
    {
        if (value is null) return true; var remaining = value.AsSpan();
        while (!remaining.IsEmpty) { if (Rune.DecodeFromUtf16(remaining, out _, out var consumed) != OperationStatus.Done) return false; remaining = remaining[consumed..]; }
        return true;
    }
}
