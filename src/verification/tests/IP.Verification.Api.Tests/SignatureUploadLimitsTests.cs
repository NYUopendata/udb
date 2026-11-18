using IP.Verification.Application;

namespace IP.Verification.Api.Tests;

public sealed class SignatureUploadLimitsTests
{
    [Fact]
    public void Exact_legacy_limit_is_allowed_for_one_file_or_five_files_in_total()
    {
        Assert.Equal(SignatureUploadLimitFailure.None,
            SignatureUploadLimits.Validate([new byte[4_194_394]]));
        Assert.Equal(SignatureUploadLimitFailure.None,
            SignatureUploadLimits.Validate([new byte[4_194_390], new byte[1], new byte[1], new byte[1], new byte[1]]));
    }

    [Fact]
    public void Sixth_file_is_rejected_even_when_total_bytes_are_small()
    {
        Assert.Equal(SignatureUploadLimitFailure.TooManyFiles,
            SignatureUploadLimits.Validate([new byte[1], new byte[1], new byte[1], new byte[1], new byte[1], new byte[1]]));
    }

    [Fact]
    public void Single_file_one_byte_over_legacy_limit_is_rejected()
    {
        Assert.Equal(SignatureUploadLimitFailure.FileTooLarge,
            SignatureUploadLimits.Validate([new byte[4_194_395]]));
    }

    [Fact]
    public void Individually_allowed_files_cannot_exceed_combined_limit()
    {
        // Legacy omitted the incoming file in the sum. Both files are individually below the cap.
        Assert.Equal(SignatureUploadLimitFailure.GroupTooLarge,
            SignatureUploadLimits.Validate([new byte[2_097_197], new byte[2_097_198]]));
    }

    [Fact]
    public void Missing_or_empty_group_is_not_signature_evidence()
    {
        Assert.Equal(SignatureUploadLimitFailure.MissingFiles, SignatureUploadLimits.Validate(null));
        Assert.Equal(SignatureUploadLimitFailure.MissingFiles, SignatureUploadLimits.Validate([]));
    }

    [Fact]
    public void Empty_file_cannot_be_hidden_in_an_otherwise_nonempty_group()
    {
        Assert.Equal(SignatureUploadLimitFailure.EmptyFile,
            SignatureUploadLimits.Validate([new byte[1], ReadOnlyMemory<byte>.Empty]));
    }
}
