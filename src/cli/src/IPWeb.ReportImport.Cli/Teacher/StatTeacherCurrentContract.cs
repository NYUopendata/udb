using System.Globalization;
using System.Text.RegularExpressions;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.ReportImport.Cli.Teacher;

/// <summary>統計處當期路徑的問題列（契約 teacher-stat-current outputs.failure.issues）。</summary>
public sealed record StatCurrentIssue(string Code, int SourceRowNumber, string SchoolId, string Column, string RawValue, string Reason);

public sealed record StatCurrentColumn(string Name, Type Type);

/// <summary>一列待寫入的原始表資料；Values 與 Spec.Columns 同序，null 表示寫入 NULL。</summary>
public sealed record StatCurrentTarget(int SourceRowNumber, IReadOnlyList<object?> Values);

/// <param name="Table">正式庫原始表名。</param>
/// <param name="KeyColumn">以 SEQ_RPT 配號的鍵欄（不在 Columns 內）。</param>
/// <param name="KeyColumns">同檔業務鍵（不含 BATCH_ID），用於重複檢查。</param>
public sealed record StatCurrentSpec(string Command, string Table, string KeyColumn,
    IReadOnlyList<StatCurrentColumn> Columns, IReadOnlyList<string> KeyColumns);

/// <param name="Year">資料學年度。</param>
/// <param name="PeriodKey">教1 的 RPT_MST_KEY；年度型原始表為 null。</param>
public sealed record StatCurrentPlan(StatCurrentSpec Spec, IReadOnlyList<StatCurrentTarget> Rows,
    int? Year, string? PeriodKey, IReadOnlyList<StatCurrentIssue> Issues);

/// <summary>
/// 教1（教師系列）、教5、教6 統計處當期來源的欄位契約（docs/contracts/teacher-stat-current.contract.yaml）。
/// 年度由資料（教6 由表頭）決定；教6 空白與「-」寫 0；未知值、查無校鍵、期別鍵兩庫不一致、業務鍵重複即拒絕；不讀取資料庫。
/// </summary>
public static class StatTeacherCurrentContract
{
    public const string DataSource = "STAT";
    public const string Integration = "teacher-stat-teacher-integration";
    public const string Ratio = "teacher-student-ratio";
    public const string Growth = "teacher-growth-rate";

    public static readonly string[] IntegrationHeaders =
        ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "科系代號", "系所名稱", "專兼任", "國籍代碼", "國籍",
         "編制內外", "年齡組", "學歷別", "教師類別", "聘書職級", "性別", "人數"];
    public static readonly string[] RatioHeaders =
        ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "日間學生數", "日間專任教師(含助教)", "日間生師比"];

    private static StatCurrentColumn I(string name) => new(name, typeof(int));
    private static StatCurrentColumn S(string name) => new(name, typeof(string));
    private static StatCurrentColumn D(string name) => new(name, typeof(decimal));

    private static readonly StatCurrentSpec[] Specs =
    [
        new(Integration, "STAT_TEACHER_INTEGATION_STATISTICS", "STAT_TEACHER_KEY",
            [I("STAT_TEACHER_SERIAL_KEY"), S("RPT_MST_KEY"), S("DATA_SOURCE"), S("UNIVERSITY_KEY"), S("DEPARTMENT_ID"), S("DEPARTMENT_NAME"),
             S("NATION_ID"), S("OFFICIAL_POST"), I("AGE"), S("REGULAR"), S("EDUCATION"), S("TEACHER_KIND"), S("CONTRACT_RANK"), S("GENDER"),
             I("COUNT"), S("HAVE_DATA"), S("ACTIVE")],
            ["RPT_MST_KEY", "DATA_SOURCE", "UNIVERSITY_KEY", "DEPARTMENT_ID", "DEPARTMENT_NAME", "NATION_ID", "OFFICIAL_POST", "AGE",
             "REGULAR", "EDUCATION", "TEACHER_KIND", "CONTRACT_RANK", "GENDER"]),
        new(Ratio, "STAT_UNIVERSITY_TEACHER_STUDENT_RATIO", "TEACHER_STUDENT_RATIO_KEY",
            [I("TEACHER_STUDENT_RATIO_SERIAL_KEY"), I("YEAR"), S("DATA_SOURCE"), S("UNIVERSITY_KEY"), I("STUDENT_COUNT"), I("TEACHER_COUNT"),
             D("RATIO"), S("HAVE_DATA"), S("ACTIVE")],
            ["YEAR", "DATA_SOURCE", "UNIVERSITY_KEY"]),
        new(Growth, "STAT_REGULAR_TEACHER_GROWTH_RATE", "TEACHER_GROWTH_RATE_KEY",
            [I("TEACHER_GROWTH_RATE_SERIAL_KEY"), I("YEAR"), S("DATA_SOURCE"), S("UNIVERSITY_KEY"), S("REGULAR"),
             I("CURRENT_TEACHER_COUNT"), I("NEARLY_1_TEACHER_COUNT"), I("NEARLY_2_TEACHER_COUNT"), I("NEARLY_3_TEACHER_COUNT"),
             D("CURRENT_GROWTH_RATE"), D("NEARLY_1_GROWTH_RATE"), D("NEARLY_2_GROWTH_RATE"), S("HAVE_DATA"), S("ACTIVE")],
            ["YEAR", "DATA_SOURCE", "UNIVERSITY_KEY", "REGULAR"]),
    ];

    public static IReadOnlyList<string> Commands { get; } = Specs.Select(s => s.Command).ToArray();

    public static StatCurrentSpec Spec(string command)
        => Specs.SingleOrDefault(s => s.Command == command)
           ?? throw new InvalidDataException($"統計處當期路徑不支援命令 {command}。");

    /// <summary>教6 表頭：年度 Y 由表頭取得，人數 Y～Y-3、比率 Y～Y-2 必須連續遞減。</summary>
    public static string[] GrowthHeaders(int year) =>
    [
        "設立別", "學校類別", "學校名稱",
        .. Enumerable.Range(0, 4).Select(i => $"專任教師數{year - i}學年"),
        .. Enumerable.Range(0, 3).Select(i => $"專任教師增減比率{year - i}學年"),
        "學校代碼"
    ];

    /// <summary>由教6 標準化表頭取得年度；不符合連續年度格式時回傳 null。</summary>
    public static int? GrowthYear(IReadOnlyList<string> headers)
    {
        if (headers.Count != 11) return null;
        var match = Regex.Match(headers[3], @"\A專任教師數(\d{2,4})學年\z");
        if (!match.Success || !int.TryParse(match.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var year)) return null;
        return GrowthHeaders(year).SequenceEqual(headers, StringComparer.Ordinal) ? year : null;
    }

    /// <summary>命令應有的標準化表頭；教6 依表頭年度決定，格式不符回傳 null。</summary>
    public static string[]? ExpectedHeaders(string command, IReadOnlyList<string> declared) => command switch
    {
        Integration => IntegrationHeaders,
        Ratio => RatioHeaders,
        Growth => GrowthYear(declared) is { } y ? GrowthHeaders(y) : null,
        _ => throw new InvalidDataException($"統計處當期路徑不支援命令 {command}。")
    };

    /// <param name="headers">標準化表頭（已經 ExpectedHeaders 核對）。</param>
    /// <param name="schoolKey">學校代碼 → 唯一校鍵；查無回傳 null，歧義丟 InvalidOperationException。</param>
    /// <param name="ulistPeriodKey">教1：學年度 → Ulist SYS_B_PERIOD 第1學期唯一期別鍵；查無回傳 null，歧義丟 InvalidOperationException。</param>
    /// <param name="heipPeriodKey">教1：學年度 → Opendata（HEIP）SYS_RPT_MST（ACTIVE=Y）第1學期唯一期別鍵；兩者必須相同。</param>
    public static StatCurrentPlan Prepare(string command, IReadOnlyList<string> headers, IReadOnlyList<WorksheetRow> rows,
        Func<string, string?> schoolKey, Func<string, string?>? ulistPeriodKey = null, Func<string, string?>? heipPeriodKey = null)
    {
        var spec = Spec(command);
        var expected = ExpectedHeaders(command, headers);
        if (expected is null || !expected.SequenceEqual(headers, StringComparer.Ordinal))
            return new(spec, [], null, null, [new("HeaderMismatch", 0, "", "", string.Join("|", headers), "標準化表頭與契約不符（教6 年度須連續）")]);
        if (rows.Count == 0)
            return new(spec, [], null, null, [new("NoRows", 0, "", "", "", "來源沒有資料列")]);
        var schoolColumn = Array.IndexOf(expected, "學校代碼");
        var growthYear = command == Growth ? GrowthYear(headers) : null;
        var issues = new List<StatCurrentIssue>();
        var targets = new List<StatCurrentTarget>();
        var schoolKeys = new Dictionary<string, string?>(StringComparer.Ordinal);
        var periodKeys = new Dictionary<string, string?>(StringComparer.Ordinal);
        var years = new HashSet<int>();
        foreach (var row in rows)
        {
            var c = row.Cells.Select(x => x ?? "").ToArray();
            var id = c.Length > schoolColumn ? c[schoolColumn].Trim() : "";
            var rowIssues = new List<StatCurrentIssue>();
            void Add(string code, int column, string reason) => rowIssues.Add(new(code, row.RowNumber, id,
                column >= 0 && column < expected.Length ? expected[column] : "", column >= 0 && column < c.Length ? c[column] : "", reason));
            if (c.Length != expected.Length)
            {
                Add("SourceShape", -1, $"欄數須為 {expected.Length}，實得 {c.Length}");
                issues.AddRange(rowIssues);
                continue;
            }
            var year = growthYear ?? 0;
            if (growthYear is null && (!int.TryParse(c[0].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out year) || year <= 0))
                Add("YearInvalid", 0, "學年度須為正整數");
            if (id.Length != 4 || id.Any(ch => !char.IsAsciiLetterOrDigit(ch)))
                Add("SchoolCodeInvalid", schoolColumn, "學校代碼須為四碼英數");
            string? university = null;
            if (rowIssues.All(x => x.Code != "SchoolCodeInvalid"))
            {
                try
                {
                    if (!schoolKeys.TryGetValue(id, out university)) schoolKeys[id] = university = schoolKey(id)?.Trim();
                    if (university is null || university.Length != 12) Add("SchoolNotFound", schoolColumn, "查無唯一校鍵");
                }
                catch (InvalidOperationException ex) { schoolKeys[id] = null; Add("SchoolAmbiguous", schoolColumn, "校參照歧義：" + ex.Message); }
            }
            string? period = null;
            if (command == Integration && year > 0)
            {
                var text = year.ToString(CultureInfo.InvariantCulture);
                if (!periodKeys.TryGetValue(text, out period))
                {
                    try
                    {
                        var ulist = (ulistPeriodKey ?? throw new InvalidOperationException("缺少 Ulist 期別查詢"))(text)?.Trim();
                        var heip = (heipPeriodKey ?? throw new InvalidOperationException("缺少 Opendata 期別查詢"))(text)?.Trim();
                        if (ulist is null || ulist.Length != 12) { period = null; Add("PeriodNotFound", 0, $"{text}/1 在 SYS_B_PERIOD 查無唯一期別鍵"); }
                        else if (heip != ulist) { period = null; Add("PeriodKeyMismatch", 0, $"{text}/1 SYS_B_PERIOD 鍵 {ulist} 與 SYS_RPT_MST 鍵 {heip ?? "（查無）"} 不同"); }
                        else period = ulist;
                    }
                    catch (InvalidOperationException ex) { period = null; Add("PeriodNotFound", 0, "期別參照歧義或不可用：" + ex.Message); }
                    periodKeys[text] = period;
                }
                else if (period is null) Add("PeriodNotFound", 0, $"{text}/1 期別鍵不可用");
            }
            if (year > 0) years.Add(year);
            var values = command switch
            {
                Integration => IntegrationRow(c, Add),
                Ratio => RatioRow(c, Add),
                _ => GrowthRow(c, Add)
            };
            if (rowIssues.Count > 0) { issues.AddRange(rowIssues); continue; }
            object?[] full = command switch
            {
                Integration => [1, period!, DataSource, university!, .. values, "Y", "N"],
                Ratio => [1, year, DataSource, university!, .. values, "Y", "N"],
                _ => [1, year, DataSource, university!, "Full", .. values, "Y", "N"]
            };
            targets.Add(new(row.RowNumber, full));
        }
        if (years.Count > 1)
            issues.Add(new("YearMixed", 0, "", "學年度", string.Join(",", years.Order()), "一次匯入只能有單一學年度"));
        var keyIndexes = spec.KeyColumns.Select(k => spec.Columns.ToList().FindIndex(c => c.Name == k)).ToArray();
        var seen = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var target in targets)
        {
            var key = string.Join("|", keyIndexes.Select(i => Convert.ToString(target.Values[i], CultureInfo.InvariantCulture)));
            if (!seen.TryAdd(key, target.SourceRowNumber))
                issues.Add(new("DuplicateKey", target.SourceRowNumber, "", "業務鍵", key, $"業務鍵重複，首次出現於原列 {seen[key]}"));
        }
        if (issues.Count > 0) return new(spec, [], null, null, issues);
        var single = years.Single();
        return new(spec, targets, single, command == Integration ? (string)targets[0].Values[1]! : null, []);
    }

    private delegate void AddIssue(string code, int column, string reason);

    private static bool NonNegativeInt(string value, out int result)
        => int.TryParse(value.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out result);

    private static object?[] IntegrationRow(string[] c, AddIssue add)
    {
        var departmentId = c[5].Trim();
        if (departmentId.Length == 0) departmentId = "N/A";
        if (!TeacherPrivateUniversityBackPayContractBoundary.FitsSqlVarchar(departmentId, 12)) add("ValueInvalid", 5, "科系代號超出 varchar(12) 或字元無法編碼");
        var departmentName = c[6].Trim();
        if (!TeacherPrivateUniversityBackPayContractBoundary.FitsSqlVarchar(departmentName, 150)) add("ValueInvalid", 6, "系所名稱超出 varchar(150) 或字元無法編碼");
        var nation = c[8].Trim();
        if (nation.Length == 0 || !TeacherPrivateUniversityBackPayContractBoundary.FitsSqlVarchar(nation, 5)) add("ValueInvalid", 8, "國籍代碼須為 1～5 碼");
        string? Map(int column, IReadOnlyDictionary<string, string> map, string label)
        {
            if (map.TryGetValue(c[column].Trim(), out var v)) return v;
            add("ValueInvalid", column, $"{label}不在契約對照內");
            return null;
        }
        var regular = Map(7, Regular, "專兼任");
        var post = Map(10, OfficialPost, "編制內外");
        var age = Map(11, Age, "年齡組");
        var education = Map(12, Education, "學歷別");
        var kind = Map(13, TeacherKind, "教師類別");
        var rank = Map(14, ContractRank, "聘書職級");
        var gender = Map(15, Gender, "性別");
        if (!NonNegativeInt(c[16], out var count)) add("NumberInvalid", 16, "人數須為 SQL int 範圍的非負整數");
        return [departmentId, departmentName, nation, post, age is null ? 0 : int.Parse(age, CultureInfo.InvariantCulture), regular, education, kind, rank, gender, count];
    }

    /// <summary>
    /// 契約 decimal_rounding（使用者核准 2026-12-01）：標準化檔保留 Excel 儲存值（最多 17 位，例 9.5749999999999993），
    /// 先轉為 15 位有效數字（同 Excel 顯示精度，double 的 G15；例 9.575），再由呼叫端做 AwayFromZero 捨入。
    /// </summary>
    public static decimal ExcelDisplayPrecision(decimal raw)
        => decimal.Parse(((double)raw).ToString("G15", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture);

    private static object?[] RatioRow(string[] c, AddIssue add)
    {
        if (!NonNegativeInt(c[5], out var students)) add("NumberInvalid", 5, "日間學生數須為非負整數");
        if (!NonNegativeInt(c[6], out var teachers)) add("NumberInvalid", 6, "日間專任教師須為非負整數");
        decimal ratio = 0;
        if (!decimal.TryParse(c[7].Trim(), NumberStyles.Number | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out var raw)
            || raw < 0m || (ratio = decimal.Round(ExcelDisplayPrecision(raw), 2, MidpointRounding.AwayFromZero)) > 99999999.99m)
            add("NumberInvalid", 7, "日間生師比須為 0～99999999.99 的十進位數");
        return [students, teachers, ratio];
    }

    private static object?[] GrowthRow(string[] c, AddIssue add)
    {
        // 使用者決定（2026-12-01）：「db null 如果會錯就是0」。網站 EF 實體 NEARLY_*_TEACHER_COUNT 為 int（不可 NULL），
        // 正式庫欄位亦為 NOT NULL，故空白與「-」一律寫 0（人數與比率皆同），不做結構變更。
        static bool Empty(string v) => v.Trim() is "" or "-";
        var values = new object?[7];
        for (var i = 0; i < 4; i++)
        {
            if (Empty(c[3 + i])) { values[i] = 0; continue; }
            if (NonNegativeInt(c[3 + i], out var n)) values[i] = n;
            else add("NumberInvalid", 3 + i, "專任教師數須為非負整數、空白或-");
        }
        for (var i = 0; i < 3; i++)
        {
            if (Empty(c[7 + i])) { values[4 + i] = 0m; continue; }
            if (decimal.TryParse(c[7 + i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var raw)
                && decimal.Round(ExcelDisplayPrecision(raw), 4, MidpointRounding.AwayFromZero) is var rate && rate is >= -999999.9999m and <= 999999.9999m)
                values[4 + i] = rate;
            else add("NumberInvalid", 7 + i, "增減比率須為 ±999999.9999 內的十進位數、空白或-");
        }
        return values;
    }

    private static readonly IReadOnlyDictionary<string, string> Regular = new Dictionary<string, string> { ["專任"] = "Full", ["兼任"] = "Part" };
    private static readonly IReadOnlyDictionary<string, string> OfficialPost = new Dictionary<string, string> { ["編制內"] = "In", ["編制外"] = "Out" };
    private static readonly IReadOnlyDictionary<string, string> Age = new Dictionary<string, string>
    {
        ["未滿25歲"] = "2500", ["25歲至未滿30歲"] = "2530", ["30歲至未滿35歲"] = "3035", ["35歲至未滿40歲"] = "3540",
        ["40歲至未滿45歲"] = "4045", ["45歲至未滿50歲"] = "4550", ["50歲至未滿55歲"] = "5055", ["55歲至未滿60歲"] = "5560",
        ["60歲至未滿65歲"] = "6065", ["65歲以上"] = "6500"
    };
    private static readonly IReadOnlyDictionary<string, string> Education = new Dictionary<string, string>
    { ["博士"] = "D", ["碩士"] = "M", ["學士"] = "B", ["副學士"] = "B1", ["其他"] = "O" };
    private static readonly IReadOnlyDictionary<string, string> TeacherKind = new Dictionary<string, string>
    {
        ["一般教師"] = "Normal", ["專業技術人員"] = "Technical", ["專業技術教師"] = "TechnicalTeacher",
        ["專案教學人員"] = "Project", ["其他教師"] = "Other"
    };
    private static readonly IReadOnlyDictionary<string, string> ContractRank = new Dictionary<string, string>
    {
        ["教授"] = "Prof", ["副教授"] = "AP", ["助理教授"] = "Asst Prof", ["講師"] = "Instructor", ["教官"] = "Military Instructor",
        ["護理教師"] = "Nursing Teacher", ["護理臨床指導教師"] = "Clinical Preceptors", ["運動教練"] = "Coach",
        ["助教"] = "Teaching Assistant", ["86年03月21日前之助教"] = "Teaching Assistant before 86"
    };
    private static readonly IReadOnlyDictionary<string, string> Gender = new Dictionary<string, string>
    { ["男"] = "Male", ["M"] = "Male", ["女"] = "Female", ["F"] = "Female" };
}
