namespace IPWeb.Ulist.Domain.Validation;

public enum FieldIssueKind { Parse, Quality }
public sealed record FieldIssue(string Code, string Message, FieldIssueKind Kind);

/// <summary>保留原值與可表示的欄位值；品質問題不自行決定整列是否可匯入。</summary>
public sealed class FieldResult<T> where T : class
{
    public string? Raw { get; }
    public T? Value { get; }
    public IReadOnlyList<FieldIssue> Issues { get; }
    public bool HasValue => Value is not null;
    public bool IsValid => HasValue && Issues.Count == 0;
    private FieldResult(string? raw, T? value, IEnumerable<FieldIssue> issues)
    {
        Raw = raw;
        Value = value;
        Issues = Array.AsReadOnly(issues.ToArray());
    }
    public static FieldResult<T> Parsed(string? raw, T value, params FieldIssue[] issues) => new(raw, value, issues);
    public static FieldResult<T> Unparsed(string? raw, string code, string message) =>
        new(raw, null, [new(code, message, FieldIssueKind.Parse)]);
}

internal static class FieldChecks
{
    internal static FieldIssue Quality(string code, string message) => new(code, message, FieldIssueKind.Quality);
    internal static FieldIssue[] Unless(bool valid, string code, string message) => valid ? [] : [Quality(code, message)];
}
