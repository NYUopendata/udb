namespace IPWeb.Ulist.Domain.Rules;

public enum RuleOutcome { Passed, Violated, NotApplicable, Indeterminate }
public sealed record RuleIssue(string RuleId, string CheckId, string ErrorKind, string Message);
public sealed class RuleResult
{
    public RuleOutcome Outcome { get; }
    public IReadOnlyList<RuleIssue> Issues { get; }
    public RuleResult(RuleOutcome outcome, params RuleIssue[] issues)
    {
        Outcome = outcome;
        Issues = Array.AsReadOnly(issues.ToArray());
    }
}
