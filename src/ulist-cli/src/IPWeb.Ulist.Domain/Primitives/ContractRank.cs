using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

public sealed class ContractRank : CodedTextValue
{
    private ContractRank(string id, string value) : base(id, value) { }
    public static FieldResult<ContractRank> Parse(string? raw)
    {
        if (raw is null) return FieldResult<ContractRank>.Unparsed(raw, "ContractRank.Null", "聘書職級缺值");
        var id = raw switch
        {
            "教授" => "Prof", "副教授" => "Associate Prof", "助理教授" => "Assistant Prof",
            "講師" => "Instructor", "教官" => "Military Instructor", "護理教師" => "Nursing Teacher",
            "護理臨床指導教師" => "Clinical Preceptors", "運動教練" => "Coach", "助教" => "Teaching Assistant",
            "86年03月21日前之助教" => "Teaching Assistant before 86", _ => ""
        };
        return FieldResult<ContractRank>.Parsed(raw, new(id, raw), FieldChecks.Unless(
            id.Length != 0, "ContractRank.Format", "聘書職級不可為空且須能轉換為正確代碼"));
    }
}
