namespace IPWeb.Ulist.Domain.Rules;

public sealed record DepartmentProgram(string? Stop, string? SchoolSystemType);
public static class DepartmentManagerCanNotBeEmpty
{
    public static RuleResult Apply(bool hasManager, IReadOnlyList<DepartmentProgram>? programs)
    {
        if (hasManager) return new(RuleOutcome.Passed);
        if (programs is null) return new(RuleOutcome.Indeterminate);
        // Preserve Enumerable.Any short-circuit order, including the point at which null is reached.
        foreach (var program in programs)
        {
            if (program.Stop is null) return new(RuleOutcome.Indeterminate);
            if (program.Stop == "Y" && program.SchoolSystemType is "一般系所" or "院設班別/學位學程")
                return new(RuleOutcome.Violated, new RuleIssue("UL-R05", "missing-manager", "ERROR_DEP_M", "學系無任何主管"));
        }
        return new(RuleOutcome.NotApplicable);
    }
}
