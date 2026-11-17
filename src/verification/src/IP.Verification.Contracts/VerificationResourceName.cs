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
            if (!ResourceIdentifier.IsValid(parts[i])) return false;

        resource = new(value, parts[1], parts.Length >= 4 ? parts[3] : null,
            parts.Length == 6 ? parts[5] : null);
        return true;
    }

}
