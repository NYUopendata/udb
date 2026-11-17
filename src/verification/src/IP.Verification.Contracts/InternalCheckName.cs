namespace IP.Verification.Contracts;

public sealed record InternalCheckName
{
    private InternalCheckName(string name, string period, string check)
        => (Name, Period, Check) = (name, period, check);

    public string Name { get; }
    public string Period { get; }
    public string Check { get; }

    public static bool TryParse(string? value, out InternalCheckName? resource)
    {
        resource = null;
        if (value is null) return false;
        var parts = value.Split('/');
        if (parts.Length != 6 || parts[0] != "verificationPeriods" || parts[2] != "stages" ||
            parts[3] != "second" || parts[4] != "internalChecks" ||
            !ResourceIdentifier.IsValid(parts[1]) || !ResourceIdentifier.IsValid(parts[5])) return false;
        resource = new(value, parts[1], parts[5]);
        return true;
    }
}
