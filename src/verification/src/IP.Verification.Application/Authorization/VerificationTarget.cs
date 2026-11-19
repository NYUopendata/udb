using IP.Verification.Contracts;

namespace IP.Verification.Application.Authorization;

public enum VerificationTargetKind { SchoolVerification, ReportCheck, InternalCheck, ReportConfig, Period, Stage }

public sealed record VerificationTarget
{
    private VerificationTarget(string name, string period, string? school, VerificationTargetKind kind, string? stage = null)
        => (Name, Period, School, Kind, Stage) = (name, period, school, kind, stage);

    public string Name { get; }
    public string Period { get; }
    public string? School { get; }
    public VerificationTargetKind Kind { get; }
    public string? Stage { get; }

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
        else if (VerificationStageName.TryParse(name, out var stage))
            target = new(stage!.Name, stage.Period, null, VerificationTargetKind.Stage, stage.Stage);
        return target is not null;
    }

    public bool Supports(VerificationOperation operation) => operation switch
    {
        VerificationOperation.BatchRespondReportChecks or VerificationOperation.ReadBatchOperation or VerificationOperation.ListReportChecks or VerificationOperation.ReadSchoolProgress or VerificationOperation.DownloadSignatureSummary or VerificationOperation.UploadSignature or VerificationOperation.DeleteSignatureAttachment or VerificationOperation.ReadSignatureAttachment or VerificationOperation.CreateUnlockGrant or VerificationOperation.ReadUnlockGrant or VerificationOperation.ListUnlockGrants or VerificationOperation.CreateReminder or VerificationOperation.ReadReminder or VerificationOperation.ChangeSchoolApplicability
            => Kind == VerificationTargetKind.SchoolVerification,
        VerificationOperation.ReadReportCheck or VerificationOperation.ReadCheckResponseHistory or VerificationOperation.RespondReportCheck or VerificationOperation.WithdrawReportCheck
            => Kind == VerificationTargetKind.ReportCheck,
        VerificationOperation.RespondInternalCheck => Kind == VerificationTargetKind.InternalCheck,
        VerificationOperation.CreateReportConfig or VerificationOperation.CreateVerificationStage
            or VerificationOperation.ListVerificationStages or VerificationOperation.ListReportConfigs or VerificationOperation.ListSchoolVerifications
            or VerificationOperation.InitializeSchoolAssignments => Kind == VerificationTargetKind.Period,
        VerificationOperation.ReadVerificationStage => Kind == VerificationTargetKind.Stage,
        VerificationOperation.UpdateReportConfig or VerificationOperation.CloseReportConfig or VerificationOperation.ReadReportConfig => Kind == VerificationTargetKind.ReportConfig,
        _ => false
    };
}
