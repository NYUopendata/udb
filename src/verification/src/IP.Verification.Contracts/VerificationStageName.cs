namespace IP.Verification.Contracts;

public sealed record VerificationStageName(string Name, string Period, string Stage)
{
    public static bool TryParse(string? value, out VerificationStageName? resource)
    {
        resource = null;
        if (value is null) return false;
        var parts = value.Split('/');
        if (parts.Length != 4 || parts[0] != "verificationPeriods" || parts[2] != "stages"
            || !ResourceIdentifier.IsValid(parts[1]) || parts[3] is not ("first" or "second")) return false;
        resource = new(value, parts[1], parts[3]);
        return true;
    }
}
