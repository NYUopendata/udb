using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

// Python json.dumps(ensure_ascii=False, sort_keys=True, separators=(",", ":")), finite JSON values.
public static class LegacyPythonJson
{
    public static string Canonical(JsonElement value)
    {
        var output=new StringBuilder();Write(value,output);return output.ToString();
    }
    private static void Write(JsonElement value,StringBuilder output)
    {
        switch(value.ValueKind)
        {
            case JsonValueKind.Object:
                var properties=value.EnumerateObject().ToArray();
                if(properties.Select(p=>p.Name).Distinct(StringComparer.Ordinal).Count()!=properties.Length)throw Invalid();
                output.Append('{');var first=true;
                foreach(var p in properties.OrderBy(p=>p.Name,Comparer<string>.Create(CompareUnicode)))
                {if(!first)output.Append(',');first=false;String(p.Name,output);output.Append(':');Write(p.Value,output);}
                output.Append('}');break;
            case JsonValueKind.Array:
                output.Append('[');var next=false;
                foreach(var item in value.EnumerateArray()){if(next)output.Append(',');next=true;Write(item,output);}
                output.Append(']');break;
            case JsonValueKind.String:String(value.GetString()!,output);break;
            case JsonValueKind.Number:
                var raw=value.GetRawText();output.Append(raw.IndexOfAny(['.','e','E'])<0
                    ?BigInteger.Parse(raw,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture):Float(value.GetDouble()));break;
            case JsonValueKind.True:output.Append("true");break;
            case JsonValueKind.False:output.Append("false");break;
            case JsonValueKind.Null:output.Append("null");break;
            default:throw Invalid();
        }
    }
    private static void String(string value,StringBuilder output)
    {
        output.Append('"');
        foreach(var c in value)
            switch(c)
            {
                case '"':output.Append("\\\"");break;case '\\':output.Append("\\\\");break;
                case '\b':output.Append("\\b");break;case '\f':output.Append("\\f");break;
                case '\n':output.Append("\\n");break;case '\r':output.Append("\\r");break;case '\t':output.Append("\\t");break;
                default:if(c<32)output.Append("\\u").Append(((int)c).ToString("x4",CultureInfo.InvariantCulture));else output.Append(c);break;
            }
        output.Append('"');
    }
    private static int CompareUnicode(string? a,string? b)
    {
        var left=a!.EnumerateRunes();var right=b!.EnumerateRunes();
        while(true){var x=left.MoveNext();var y=right.MoveNext();if(!x||!y)return x.CompareTo(y);
            var order=left.Current.Value.CompareTo(right.Current.Value);if(order!=0)return order;}
    }
    private static string Float(double value)
    {
        if(!double.IsFinite(value))throw Invalid();
        var sign=BitConverter.DoubleToInt64Bits(value)<0?"-":"";if(value==0)return sign+"0.0";
        var parts=Math.Abs(value).ToString("R",CultureInfo.InvariantCulture).Split('E');var mantissa=parts[0];
        var exponent=parts.Length==2?int.Parse(parts[1],CultureInfo.InvariantCulture):0;
        var point=mantissa.IndexOf('.');exponent+=(point<0?mantissa.Length:point)-1;
        var digits=mantissa.Replace(".","");var leading=digits.Length-digits.TrimStart('0').Length;
        exponent-=leading;digits=digits.TrimStart('0').TrimEnd('0');
        if(exponent is < -4 or >=16)return sign+digits[0]+(digits.Length>1?"."+digits[1..]:"")+"e"
            +(exponent<0?"-":"+")+Math.Abs(exponent).ToString("D2",CultureInfo.InvariantCulture);
        if(exponent<0)return sign+"0."+new string('0',-exponent-1)+digits;
        var whole=exponent+1;return sign+(digits.Length>whole?digits.Insert(whole,"."):digits.PadRight(whole,'0')+".0");
    }
    private static InvalidDataException Invalid()=>new("ExpertiseReview.LegacyJsonInvalid");
}
