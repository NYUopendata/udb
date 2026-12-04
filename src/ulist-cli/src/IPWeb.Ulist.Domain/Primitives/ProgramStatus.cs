using IPWeb.Ulist.Domain.Validation;
namespace IPWeb.Ulist.Domain.Primitives;

/// <summary>學制狀態。高教來源填Y／N；技專來源填「正常」／「已停招」，往年由人工整合檔改成Y／N，
/// 現改由匯入轉碼（U25，2026-12-01）。其他值原文保留，不在此拒絕，交由既有檢核規則處理。</summary>
public sealed class ProgramStatus : TextValue
{
    private ProgramStatus(string value) : base(value) { }
    public static FieldResult<ProgramStatus> Parse(string? raw)
    {
        if (raw is null) return FieldResult<ProgramStatus>.Unparsed(raw, "ProgramStatus.Null", "學制狀態缺值");
        var value = raw.Trim() switch { "正常" => "Y", "已停招" => "N", "y" => "Y", "n" => "N", var other => other };
        return FieldResult<ProgramStatus>.Parsed(raw, new(value));
    }
}
