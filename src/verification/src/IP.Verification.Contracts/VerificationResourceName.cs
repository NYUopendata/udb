namespace IP.Verification.Contracts;

public sealed record VerificationResourceName
{
    private VerificationResourceName(string name, string period, string? school, string? check)
        => (Name, Period, School, Check) = (name, period, school, check);

    public string Name { get; }
    public string Period { get; }
    public string? School { get; }
    public string? Check { get; }

    public static bool TryParse(string? value, out VerificationResourceName? resource)
    {
        resource = null;
        if (value is null) return false;
        var parts = value.Split('/');
        if (parts.Length is not (2 or 4 or 6) || parts[0] != "verificationPeriods") return false;
        if (parts.Length >= 4 && parts[2] != "schoolVerifications") return false;
        if (parts.Length == 6 && parts[4] != "reportChecks") return false;
        for (var i = 1; i < parts.Length; i += 2)
            if (!IsIdentifier(parts[i])) return false;

        resource = new(value, parts[1], parts.Length >= 4 ? parts[3] : null,
            parts.Length == 6 ? parts[5] : null);
        return true;
    }

    private static bool IsIdentifier(string value)
    {
        if (value.Length is < 1 or > 63 || !IsAlphaNumeric(value[0]) || !IsAlphaNumeric(value[^1]))
            return false;
        return value.All(c => IsAlphaNumeric(c) || c == '-');
    }

    private static bool IsAlphaNumeric(char value) => value is >= 'a' and <= 'z' or >= '0' and <= '9';
}
