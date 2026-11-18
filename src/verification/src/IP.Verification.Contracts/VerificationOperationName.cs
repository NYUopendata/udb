namespace IP.Verification.Contracts;

public sealed record VerificationOperationName(string Name, string Parent, string OperationId)
{
    public static bool TryParse(string? value, out VerificationOperationName? resource)
    {
        resource = null;
        if (value is null) return false;
        var parts = value.Split('/');
        if (parts.Length != 6 || parts[4] != "operations" || !ResourceIdentifier.IsValid(parts[5])) return false;
        var parent = string.Join('/', parts.Take(4));
        if (!VerificationResourceName.TryParse(parent, out var school) || school!.School is null || school.Check is not null) return false;
        resource = new(value, parent, parts[5]); return true;
    }
}
