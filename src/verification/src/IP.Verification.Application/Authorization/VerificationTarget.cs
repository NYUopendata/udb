using IP.Verification.Contracts;

namespace IP.Verification.Application.Authorization;

public enum VerificationTargetKind { SchoolVerification, ReportCheck, InternalCheck, ReportConfig, Period }

public sealed record VerificationTarget
{
    private VerificationTarget(string name, string period, string? school, VerificationTargetKind kind)
        => (Name, Period, School, Kind) = (name, period, school, kind);

    public string Name { get; }
    public string Period { get; }
    public string? School { get; }
    public VerificationTargetKind Kind { get; }

    public static bool TryParse(string? name, out VerificationTarget? target)
    {
        target = null;
        if (VerificationResourceName.TryParse(name, out var first) && first!.School is null)
            target = new(first.Name, first.Period, null, VerificationTargetKind.Period);
        else if (first?.School is not null)
            target = new(first.Name, first.Period, first.School,
                first.Check is null ? VerificationTargetKind.SchoolVerification : VerificationTargetKind.ReportCheck);
        else if (InternalCheckName.TryParse(name, out var second))
            target = new(second!.Name, second.Period, null, VerificationTargetKind.InternalCheck);
        else if (ReportConfigName.TryParse(name, out var config))
            target = new(config!.Name, config.Period, null, VerificationTargetKind.ReportConfig);
        return target is not null;
    }

    public bool Supports(VerificationOperation operation) => operation switch
    {
        VerificationOperation.ReadSchoolProgress or VerificationOperation.DownloadSignatureSummary or VerificationOperation.UploadSignature
            => Kind == VerificationTargetKind.SchoolVerification,
        VerificationOperation.ReadReportCheck or VerificationOperation.RespondReportCheck or VerificationOperation.WithdrawReportCheck
            => Kind == VerificationTargetKind.ReportCheck,
        VerificationOperation.RespondInternalCheck => Kind == VerificationTargetKind.InternalCheck,
        VerificationOperation.CreateReportConfig => Kind == VerificationTargetKind.Period,
        VerificationOperation.CloseReportConfig or VerificationOperation.ReadReportConfig => Kind == VerificationTargetKind.ReportConfig,
        _ => false
    };
}
