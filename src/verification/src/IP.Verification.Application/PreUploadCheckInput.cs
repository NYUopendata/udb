using System.Buffers;
using System.Text;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Application;

public static class PreUploadCheckInput
{
    public static PreUploadCheckWrite? Normalize(PreUploadCheckWrite? request)
    {
        var command = request?.Command;
        if (command is null || !Enum.IsDefined(command.Operation) || !ValidETag(command.ETag)
            || !ReportConfigCreationWrite.ValidRequestId(request!.RequestId)) return null;
        if (command.Operation == PreUploadCheckOperation.Respond)
        {
            if (string.IsNullOrWhiteSpace(command.DataRevision) || !ValidText(command.DataRevision)
                || !ValidText(command.Comment ?? "", 200) || EmojiTextPolicy.ContainsEmoji(command.Comment)) return null;
            command = command with { Comment = command.Comment ?? "" };
        }
        else if (command.DataRevision is not null || command.Comment is not null) return null;
        return request with { Command = command };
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
