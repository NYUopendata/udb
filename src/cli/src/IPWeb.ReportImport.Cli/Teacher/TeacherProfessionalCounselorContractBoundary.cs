using System.Globalization;
using System.Text.RegularExpressions;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed record ProfessionalCounselorTarget(string DataSource, int Year, string UniversityId,
    int FullTimeCount, int PartTimeEquivalentCount, string PeriodKey = "", string UniversityKey = "");

public sealed class ProfessionalCounselorRow(WorksheetRow original)
{
    public WorksheetRow Original { get; } = original;
    public ProfessionalCounselorTarget? Target { get; set; }
    public string Status { get; set; } = "ready";
    public List<CurrentTeacherRowDiagnostic> Diagnostics { get; } = [];

    public void Issue(string field, string value, string reason, bool reject = true)
    {
        if (reject) Status = "rejected";
        Diagnostics.Add(CurrentTeacherDirectHours.AttachSource(
            new(Original.RowNumber, field, value, reason, reject ? "error" : "warning", Original.Cells), Original));
    }
}

/// <summary>教8-1年度標準契約；來源排版及欄名差異由共用 Python 設定處理。</summary>
public sealed class TeacherProfessionalCounselorContractBoundary
{
    public static readonly string[] Headers = ["學年度", "學校代碼", "學校名稱", "專任人數", "兼任折抵人數"];

    public ProfessionalCounselorRow[] Parse(IReadOnlyList<WorksheetRow> source, string dataSource)
    {
        if (dataSource is not ("HEDB" or "TVEDB")) throw new InvalidDataException("Unknown data source.");
        var rows = source.Select(row => Parse(row, dataSource)).ToArray();
        foreach (var group in rows.Where(r => r.Target is not null)
                     .GroupBy(r => (r.Target!.Year, r.Target.UniversityId)).Where(g => g.Count() > 1))
            foreach (var row in group) row.Issue("學校代碼", row.Target!.UniversityId, "同一來源、學年度、學校重複；整組略過");
        return rows;
    }

    private static ProfessionalCounselorRow Parse(WorksheetRow original, string dataSource)
    {
        var result = new ProfessionalCounselorRow(original);
        var cells = original.Cells;
        if (cells.Count != Headers.Length)
        { result.Issue("欄位", cells.Count.ToString(), "教8-1標準格式必須為五欄"); return result; }
        if (!int.TryParse(cells[0], NumberStyles.None, CultureInfo.InvariantCulture, out var year) || year < 114 || year > 999)
            result.Issue(Headers[0], cells[0], "學年度須為114至999；114為學特司歷史資料，115起公開");
        if (string.IsNullOrWhiteSpace(cells[1])) result.Issue(Headers[1], cells[1], "缺少學校代碼");
        var full = Number(result, 3);
        var part = Number(result, 4);
        if (result.Status != "rejected") result.Target = new(dataSource, year, cells[1].Trim(), full, part);
        return result;
    }

    private static int Number(ProfessionalCounselorRow row, int index)
    {
        var value = TeacherSourceText.NullToEmpty(row.Original.Cells[index]).Trim();
        if (int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var count))
        {
            if (count < 0) row.Issue(Headers[index], value, "人數不得為負數；整列略過");
            return count;
        }
        // 數字溢位及小數不得落入缺值補零；包含科學記號及帶千分位的數字。
        if (Regex.IsMatch(value, @"\A[+-]?\d+\z") ||
            double.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out _))
            row.Issue(Headers[index], value, "人數須為非負 Int32 整數；不截斷、不進位");
        else
            row.Issue(Headers[index], row.Original.Cells[index], "TryParse失敗，依核定缺值政策補0", reject: false);
        return 0;
    }
}
