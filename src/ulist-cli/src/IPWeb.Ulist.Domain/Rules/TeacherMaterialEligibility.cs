namespace IPWeb.Ulist.Domain.Rules;

public sealed record TeacherMaterialFacts(string Role, string Path, bool SupportedSchoolType,
    bool HasProgramReference, int KindLabels, int TypeLabels, int RankLabels);
public sealed record TeacherMaterialDecision(string Status, string Reason);

/// <summary>依FrmTeacherQuery三路的字典／學制篩選，明示保留未產製原因；不判斷發布資格。</summary>
public static class TeacherMaterialEligibility
{
    public static TeacherMaterialDecision Apply(TeacherMaterialFacts facts)
    {
        if (facts.Role != "Teacher") return new("Excluded", "NotTeacherRole");
        if (facts.Path == "Wrong") return new("Excluded", "LegacyWrongNotProjected");
        if (facts.Path == "Detached") return new("Excluded", "LegacyRelationMissing");
        if (!facts.SupportedSchoolType) return new("Excluded", "LegacySchoolTypeExcluded");
        if (facts.KindLabels == 0 || facts.TypeLabels == 0) return new("Excluded", "LegacyRequiredDictionaryMissing");
        if (facts.Path == "Department" && !facts.HasProgramReference) return new("Excluded", "LegacyProgramReferenceMissing");
        if (facts.Path != "Department" && facts.RankLabels == 0) return new("Excluded", "LegacyActiveRankMissing");
        if (facts.KindLabels > 1 || facts.TypeLabels > 1 || facts.RankLabels > 1) return new("Selected", "LegacyDictionaryVariants");
        return new("Selected", "Eligible");
    }
}
