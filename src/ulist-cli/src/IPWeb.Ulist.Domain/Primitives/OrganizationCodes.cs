using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class UniversityKind : CodedTextValue
{
    private UniversityKind(string id, string value) : base(id, value) { }
    public static FieldResult<UniversityKind> Parse(string? raw) => raw is null
        ? FieldResult<UniversityKind>.Unparsed(raw, "UniversityKind.Null", "國私立缺值")
        : FieldResult<UniversityKind>.Parsed(raw, new(raw.ToLowerInvariant() switch
        { "public" or "公立" => "Public", "private" or "私立" => "Private", _ => "" }, raw));
}
public sealed class CampusCategory : CodedTextValue
{
    private CampusCategory(string id, string value) : base(id, value) { }
    public static FieldResult<CampusCategory> Parse(string? raw) => raw is null
        ? FieldResult<CampusCategory>.Unparsed(raw, "CampusCategory.Null", "校區分類缺值")
        : FieldResult<CampusCategory>.Parsed(raw, new(raw switch
        { "本部" or "校本部" => "0", "分部" or "分校" or "分部/分校" => "1", "校外教學" => "2", "校區" => "3", _ => "-1" }, raw));
}
public sealed class OrganizationUnitType : CodedTextValue
{
    private OrganizationUnitType(string id, string value) : base(id, value) { }
    public static FieldResult<OrganizationUnitType> Parse(string? raw) => raw is null
        ? FieldResult<OrganizationUnitType>.Unparsed(raw, "OrganizationUnitType.Null", "單位類型缺值")
        : FieldResult<OrganizationUnitType>.Parsed(raw, new(raw switch
        { "一級學術單位" => "Science", "一級行政單位" => "Admin", "其他單位" => "Other", _ => raw }, raw));
}
public sealed class HistoryMilestone : CodedTextValue
{
    private HistoryMilestone(string id, string value) : base(id, value) { }
    public static FieldResult<HistoryMilestone> Parse(string? raw) => raw is null
        ? FieldResult<HistoryMilestone>.Unparsed(raw, "HistoryMilestone.Null", "沿革缺值")
        : FieldResult<HistoryMilestone>.Parsed(raw, new(raw switch
        { "創校" => "Build", "改名" or "校名變更" => "Modify", "改制" or "改制科大" or "改名科大" => "Reform", _ => raw }, raw));
}
