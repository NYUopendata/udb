namespace IP.Verification.Contracts;

public sealed record ReportConfigName(string Name, string Period, string Config)
{
    public static bool TryParse(string? value, out ReportConfigName? resource)
    {
        resource = null;
        if (value is null) return false;
        var parts = value.Split('/');
        if (parts.Length != 4 || parts[0] != "verificationPeriods" || parts[2] != "reportConfigs"
            || !ResourceIdentifier.IsValid(parts[1]) || !ResourceIdentifier.IsValid(parts[3])) return false;
        resource = new(value, parts[1], parts[3]);
        return true;
    }
}
