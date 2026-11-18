using System.Globalization;

namespace IP.Verification.Contracts;

public sealed record CheckResponseName(string Name, string Parent, long Revision)
{
    public static bool TryParse(string? value, out CheckResponseName? resource)
    {
        resource = null;
        if (value is null) return false;
        var marker = value.LastIndexOf("/responses/", StringComparison.Ordinal);
        if (marker < 0) return false;
        var parent = value[..marker]; var segment = value[(marker + 11)..];
        if (!VerificationResourceName.TryParse(parent, out var check) || check!.Check is null
            || !long.TryParse(segment, NumberStyles.None, CultureInfo.InvariantCulture, out var revision) || revision <= 0
            || segment != revision.ToString(CultureInfo.InvariantCulture)) return false;
        resource = new(value, parent, revision); return true;
    }
}
