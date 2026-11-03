using System.Globalization;
using System.Numerics;

namespace IPWeb.Ulist.Domain.Primitives;

/// <summary>保留既有十進位格式接受範圍，但拒絕解析器捨入或下溢後的近似值。</summary>
internal static class ExactDecimal
{
    internal static bool TryParse(string? raw, out decimal value, out bool precisionLoss)
    {
        precisionLoss = false;
        if (!decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out value)) return false;
        // NumberStyles.Number 不接受指數；以整數係數及小數位數比對數學值，避免再次經過浮點轉換。
        var digits = new string(raw!.Where(char.IsAsciiDigit).ToArray());
        var coefficient = BigInteger.Parse(digits, NumberStyles.None, CultureInfo.InvariantCulture);
        var point = raw.IndexOf('.');
        var scale = point < 0 ? 0 : raw[(point + 1)..].Count(char.IsAsciiDigit);
        var bits = decimal.GetBits(value);
        var parsedCoefficient = (BigInteger)(uint)bits[0] | (BigInteger)(uint)bits[1] << 32 | (BigInteger)(uint)bits[2] << 64;
        var parsedScale = (bits[3] >> 16) & 255;
        precisionLoss = coefficient * BigInteger.Pow(10, parsedScale) != parsedCoefficient * BigInteger.Pow(10, scale);
        if (precisionLoss) value = default;
        return !precisionLoss;
    }
}
