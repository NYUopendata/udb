namespace IP.Verification.Application;

public enum SignatureUploadLimitFailure
{
    None,
    MissingFiles,
    TooManyFiles,
    EmptyFile,
    FileTooLarge,
    GroupTooLarge
}

public static class SignatureUploadLimits
{
    public const int MaximumFiles = 5;
    // Q05 retains the exact legacy value, including its 90-byte difference from 4 MiB.
    public const int MaximumFileBytes = 4_194_394;
    public const int MaximumGroupBytes = 4_194_394;

    // Whole-group size validation only; callers must also bound input buffering and authorize submission.
    public static SignatureUploadLimitFailure Validate(IReadOnlyList<ReadOnlyMemory<byte>>? contents)
    {
        if (contents is null || contents.Count == 0) return SignatureUploadLimitFailure.MissingFiles;
        if (contents.Count > MaximumFiles) return SignatureUploadLimitFailure.TooManyFiles;

        long totalBytes = 0;
        foreach (var content in contents)
        {
            if (content.IsEmpty) return SignatureUploadLimitFailure.EmptyFile;
            if (content.Length > MaximumFileBytes) return SignatureUploadLimitFailure.FileTooLarge;
            totalBytes += content.Length;
        }

        return totalBytes > MaximumGroupBytes
            ? SignatureUploadLimitFailure.GroupTooLarge
            : SignatureUploadLimitFailure.None;
    }
}
