namespace IP.Verification.Contracts;

internal static class ResourceIdentifier
{
    public static bool IsValid(string value)
    {
        if (value.Length is < 1 or > 63 || !IsAlphaNumeric(value[0]) || !IsAlphaNumeric(value[^1]))
            return false;
        return value.All(c => IsAlphaNumeric(c) || c == '-');
    }

    private static bool IsAlphaNumeric(char value) => value is >= 'a' and <= 'z' or >= '0' and <= '9';
}
