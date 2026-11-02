namespace IPWeb.Ulist.Domain.Rules;

public static class BookContactDisplay
{
    public static string Apply(string value, bool faxLineBreak = false)
    {
        if (value.Length == 0 || value.Contains("NULL", StringComparison.Ordinal) || value == "-" || value.Contains('無')) return "無";
        var parts = value.Split('-');
        if (parts[0].Length == 1) parts[0] = parts[0].PadLeft(2, '0');
        var result = string.Join('-', parts.Where(p => p.Length != 0));
        if (!faxLineBreak || !result.Contains('轉')) return result;
        var fax = result.Split('轉');
        return fax[0] + "\n轉" + fax[1];
    }
}

public static class BookJobTitleDisplay
{
    public static string Apply(string value)
    {
        // ExportDoc applies these replacements in this order, including removal of 代理.
        foreach (var title in new[] { "教務長", "學務長", "總務長", "研發長", "主任秘書" })
            if (value.Contains(title, StringComparison.Ordinal)) value = title;
        return value;
    }
}

public sealed record BookCampusContact(string Phone, string Fax);
public static class BookCampusContactDisplay
{
    public static BookCampusContact Apply(string phoneArea, string phone, string extension, string faxArea, string fax)
    {
        var ext = extension.Length != 0 && !extension.Contains('無') ? "#" + extension : "";
        return new($"({phoneArea}){phone}{ext}", faxArea.Contains('無') || fax.Contains('無') ? "無" : $"({faxArea}){fax}");
    }
}
