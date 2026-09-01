using IPWeb.AccountingImport.Contracts.Evaluation;

namespace IPWeb.AccountingImport.Cli.Evaluation;

internal static class InstitutionalEvaluationImportProfiles
{
    private static readonly InstitutionalEvaluationImportProfileDefinition HedbCycle3_114H2 = new(
        CycleSequence: 3,
        CycleStart: 112,
        CycleEnd: 114,
        DataSource: "HEDB",
        ExpectedRows: 20,
        ExpectedUniversities: 10,
        Categories: SetOf("評鑑認可結果", "備註"),
        EvaluationCategories: SetOf("評鑑認可結果"),
        AllowedEvaluationValues: SetOf("通過-效期六年", "通過-效期三年"),
        AllowedNoteValues: null,
        EnforceTvedb1150626Distribution: false);

    private static readonly InstitutionalEvaluationImportProfileDefinition TvedbCycle2_1150626 = new(
        CycleSequence: 2,
        CycleStart: 113,
        CycleEnd: 117,
        DataSource: "TVEDB",
        ExpectedRows: 100,
        ExpectedUniversities: 20,
        Categories: SetOf(
            "校務治理與發展策略",
            "教師教學品質之確保與支援",
            "學生學習品質之確保與成效提升",
            "自我改善與精進",
            "備註"),
        EvaluationCategories: SetOf(
            "校務治理與發展策略",
            "教師教學品質之確保與支援",
            "學生學習品質之確保與成效提升",
            "自我改善與精進"),
        AllowedEvaluationValues: SetOf("通過", "有條件通過", "未通過", "-"),
        AllowedNoteValues: SetOf("-"),
        EnforceTvedb1150626Distribution: true);

    public static InstitutionalEvaluationImportProfileDefinition Get(InstitutionalEvaluationImportProfile profile)
        => profile switch
        {
            InstitutionalEvaluationImportProfile.HedbCycle3_114H2 => HedbCycle3_114H2,
            InstitutionalEvaluationImportProfile.TvedbCycle2_1150626 => TvedbCycle2_1150626,
            _ => throw new ArgumentOutOfRangeException(nameof(profile), profile, "Unsupported institutional evaluation import profile."),
        };

    private static IReadOnlySet<string> SetOf(params string[] values)
        => new HashSet<string>(values, StringComparer.Ordinal);
}

internal sealed record InstitutionalEvaluationImportProfileDefinition(
    int CycleSequence,
    int CycleStart,
    int CycleEnd,
    string DataSource,
    int ExpectedRows,
    int ExpectedUniversities,
    IReadOnlySet<string> Categories,
    IReadOnlySet<string> EvaluationCategories,
    IReadOnlySet<string> AllowedEvaluationValues,
    IReadOnlySet<string>? AllowedNoteValues,
    bool EnforceTvedb1150626Distribution);
