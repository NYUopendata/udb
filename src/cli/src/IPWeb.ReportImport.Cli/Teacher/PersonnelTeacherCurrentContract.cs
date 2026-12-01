using System.Globalization;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.ReportImport.Cli.Teacher;

/// <summary>人事處當期路徑的問題列（契約 teacher-personnel-current-moe outputs.failure.issues）。</summary>
public sealed record PersonnelCurrentIssue(string Code, int SourceRowNumber, string SchoolId, string SchoolName,
    string Column, string RawValue, string Reason);

public sealed record PersonnelCurrentColumn(string Name, Type Type);

/// <summary>一列待寫入的原始表資料；Values 與 Spec.Columns 同序。</summary>
public sealed record PersonnelCurrentTarget(int SourceRowNumber, IReadOnlyList<object> Values);

/// <param name="Table">正式庫原始表名（大小寫同正式庫）。</param>
/// <param name="KeyColumns">業務鍵欄位（不含 BATCH_ID），用於同檔重複檢查。</param>
/// <param name="CrossYear">教17：「下上」跨相鄰學年合為一批（D9）。</param>
/// <param name="TrxColumns">交易欄名（日期、使用者、使用者序號）；null 為小寫 trx_date／trx_user／trx_user_serial_key。</param>
/// <param name="SequenceKeyColumn">需以 SEQ_RPT 同交易配號的業務鍵欄（教9）；null 表示不需配號。</param>
/// <param name="RowScopeColumn">共用原始表的批次列範圍欄（教9：OFFICIAL_POST，catalog rowScope）；null 表示整表屬本表冊。</param>
public sealed record PersonnelCurrentSpec(string Command, string Table, IReadOnlyList<string> Headers,
    IReadOnlyList<PersonnelCurrentColumn> Columns, IReadOnlyList<string> KeyColumns, bool CrossYear,
    IReadOnlyList<string>? TrxColumns = null, string? SequenceKeyColumn = null, string? RowScopeColumn = null);

/// <param name="Year">年度型原始表的學年度；教17 為 null（改看 PeriodKeys）。</param>
public sealed record PersonnelCurrentPlan(PersonnelCurrentSpec Spec, IReadOnlyList<PersonnelCurrentTarget> Rows,
    int? Year, IReadOnlyList<string> PeriodKeys, IReadOnlyList<PersonnelCurrentIssue> Issues);

/// <summary>
/// 教14～教18 人事處當期來源的欄位契約（docs/contracts/teacher-personnel-current-moe.contract.yaml）。
/// 年度由資料決定；小計、總計、學期與教17一致性規則不符即拒絕；不讀取資料庫。
/// </summary>
public static class PersonnelTeacherCurrentContract
{
    public const string DataSource = "MOE";
    private static readonly string[] School = ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱"];
    private static readonly string[] Reasons =
    [
        "僅規劃單一學期開課", "課程調整無開課需求", "兼任教師專業與課程不符", "原開設課程改由專任教師授課",
        "原開設課程改由其他兼任教師授課", "轉任校內專任教師", "轉任校內其他職務", "無繼續任教意願", "教學滿意度不佳",
        "因學生選課人數未達開課標準", "轉任其他學校(機關或組織)專任職務", "兼任教師本職機關未同意授課",
        "未能配合課程安排時間", "兼任教師個人健康因素", "兼任教師個人生涯規劃", "經學校聘任程序審議後，未通過聘任",
        "死亡", "其他因素"
    ];

    private static PersonnelCurrentColumn I(string name) => new(name, typeof(int));
    private static PersonnelCurrentColumn S(string name) => new(name, typeof(string));

    private static readonly PersonnelCurrentSpec[] Specs =
    [
        new("teacher-working-after-retirement", "SIRD_WORKING_AFTER_RETIREMENT",
            [.. School, "小計", "再任專任教師人數", "再任專任職員人數", "再任專任研究人員人數"],
            [I("serial_number"), I("year"), S("data_source"), S("university_key"), S("position"), I("count"), S("active")],
            ["serial_number", "year", "data_source", "university_key", "position"], false),
        new("teacher-part-time-recruitment", "SIRD_PART_TIME_TEACHER_RECRUITMENT",
            [.. School, .. new[] { "不予再聘", "再聘", "新聘", "聘任總人數" }.SelectMany(a => new[] { a + "小計", a + "具本職", a + "未具本職" })],
            [I("serial_number"), I("year"), S("data_source"), S("university_key"), S("situation"), S("major_job"), I("count"), S("active")],
            ["serial_number", "year", "data_source", "university_key", "situation", "major_job"], false),
        new("teacher-part-time-not-rehire-reasons", "SIRD_PART_TIME_TEACHER_NOT_REHIRE_REASONS",
            ["學年度", "學期", "設立別", "學校類別", "學校代碼", "學校名稱", "總計", .. Reasons],
            [I("serial_number"), I("year"), S("data_source"), S("university_key"), S("reasons"), I("count"), S("active")],
            ["serial_number", "year", "data_source", "university_key", "reasons"], false),
        new("teacher-academic-research-adjustment", "sird_payment_of_academic_research",
            ["學年度", "學期", "設立別", "學校類別", "學校代碼", "學校名稱", "是否調整", "支給數額調整情形", "經與教師協議，並納入聘約"],
            [I("serial_number"), S("period_key"), S("data_source"), S("university_key"), S("adjustment"), S("payment"), S("agreement"), S("active")],
            ["serial_number", "period_key", "data_source", "university_key"], true),
        new("teacher-private-university-back-pay", "sird_private_university_back_pay",
            [.. School, "是否有積欠專任教師薪資情形", "開始積欠薪資時間", "最後積欠薪資時間", "完成改善時間", "欠薪理由"],
            [I("serial_number"), I("year"), S("data_source"), S("university_key"), S("back_pay"), S("start_date"), S("last_date"),
             S("improvement_date"), S("reason"), S("active")],
            ["serial_number", "year", "data_source", "university_key"], false),
        new("teacher-private-inside-salary", "MOE_TEACHER_AVG_SALARY",
            [.. School, .. new[] { "教授", "副教授", "助理教授", "講師" }.SelectMany(r => new[] { r + "平均支給數額", r + "比率" })],
            [S("NON_REGULAR_AVG_SALARY_KEY"), I("NON_REGULAR_AVG_SALARY_SERIAL_KEY"), I("YEAR"), S("DATA_SOURCE"), S("UNIVERSITY_KEY"),
             S("OFFICIAL_POST"), S("TEACHER_KIND"), S("CONTRACT_RANK"), S("AVG_SALARY"), S("AVG_RATIO"), S("HAVE_DATA"), S("ACTIVE")],
            ["YEAR", "DATA_SOURCE", "UNIVERSITY_KEY", "OFFICIAL_POST", "TEACHER_KIND", "CONTRACT_RANK"], false,
            ["TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY"], "NON_REGULAR_AVG_SALARY_KEY", "OFFICIAL_POST"),
    ];

    /// <summary>教9 四職級的正式庫與 view 精確字面（114 核准）。</summary>
    public static readonly string[] InsideSalaryRanks = ["PROF", "AP", "Asst Prof", "INSTRUCTOR"];

    public static IReadOnlyList<string> Commands { get; } = Specs.Select(s => s.Command).ToArray();

    public static PersonnelCurrentSpec Spec(string command)
        => Specs.SingleOrDefault(s => s.Command == command)
           ?? throw new InvalidDataException($"人事處當期路徑不支援命令 {command}。");

    /// <param name="schoolKey">學校代碼 → 唯一現行校鍵；查無回傳 null，歧義丟 InvalidOperationException。</param>
    /// <param name="periodKey">（學年度, 學期數字 1/2）→ SYS_RPT_MST 唯一有效期別鍵；查無回傳 null，歧義丟 InvalidOperationException。</param>
    public static PersonnelCurrentPlan Prepare(string command, IReadOnlyList<WorksheetRow> rows,
        Func<string, string?> schoolKey, Func<string, string, string?> periodKey)
    {
        var spec = Spec(command);
        var issues = new List<PersonnelCurrentIssue>();
        var targets = new List<PersonnelCurrentTarget>();
        if (rows.Count == 0)
            return new(spec, [], null, [], [new("NoRows", 0, "", "", "", "", "來源沒有資料列")]);
        var schoolColumn = Array.IndexOf(spec.Headers.ToArray(), "學校代碼");
        var schoolKeys = new Dictionary<string, string?>(StringComparer.Ordinal);
        var periodKeys = new Dictionary<(string, string), string?>();
        var years = new HashSet<int>();
        var periods = new HashSet<(int Year, string Semester)>();
        foreach (var row in rows)
        {
            var c = row.Cells;
            var id = c.Count > schoolColumn ? c[schoolColumn].Trim() : "";
            var name = c.Count > schoolColumn + 1 ? c[schoolColumn + 1].Replace("\r", "").Replace("\n", "") : "";
            var rowIssues = new List<PersonnelCurrentIssue>();
            void Add(string code, int column, string reason) => rowIssues.Add(new(code, row.RowNumber, id, name,
                column >= 0 && column < spec.Headers.Count ? spec.Headers[column] : "", column >= 0 && column < c.Count ? c[column] : "", reason));
            if (c.Count != spec.Headers.Count)
            {
                Add("SourceShape", -1, $"欄數須為 {spec.Headers.Count}，實得 {c.Count}");
                issues.AddRange(rowIssues);
                continue;
            }
            if (!int.TryParse(c[0], NumberStyles.None, CultureInfo.InvariantCulture, out var year) || year <= 0)
                Add("YearInvalid", 0, "學年度須為正整數");
            if (id.Length != 4 || id.Any(ch => !char.IsAsciiLetterOrDigit(ch)))
                Add("SchoolCodeInvalid", schoolColumn, "學校代碼須為四碼英數");
            string? university = null;
            if (rowIssues.All(x => x.Code != "SchoolCodeInvalid"))
            {
                try
                {
                    if (!schoolKeys.TryGetValue(id, out university)) schoolKeys[id] = university = schoolKey(id)?.Trim();
                    if (university is null || university.Length != 12) Add("SchoolNotFound", schoolColumn, "查無唯一現行校鍵");
                }
                catch (InvalidOperationException ex) { schoolKeys[id] = null; Add("SchoolAmbiguous", schoolColumn, "現行校參照歧義：" + ex.Message); }
            }
            var shaped = spec.Command switch
            {
                "teacher-working-after-retirement" => Retire(c, Add),
                "teacher-part-time-recruitment" => Recruit(c, Add),
                "teacher-part-time-not-rehire-reasons" => NotRehire(c, Add),
                "teacher-academic-research-adjustment" => Academic(c, Add),
                "teacher-private-inside-salary" => InsideSalary(c, Add),
                _ => BackPay(c, Add)
            };
            string? period = null;
            if (spec.CrossYear && year > 0)
            {
                var semester = c[1] switch { "上" => "1", "下" => "2", _ => "" };
                if (semester == "") Add("SemesterInvalid", 1, "學期須為上或下");
                else
                {
                    try
                    {
                        if (!periodKeys.TryGetValue((c[0], semester), out period)) periodKeys[(c[0], semester)] = period = periodKey(c[0], semester)?.Trim();
                        if (period is null || period.Length != 12) Add("PeriodNotFound", 0, $"{c[0]}/{c[1]} 查無唯一有效期別鍵");
                        else periods.Add((year, c[1]));
                    }
                    catch (InvalidOperationException ex) { periodKeys[(c[0], semester)] = null; Add("PeriodNotFound", 0, "期別參照歧義：" + ex.Message); }
                }
            }
            else if (year > 0) years.Add(year);
            if (rowIssues.Count > 0) { issues.AddRange(rowIssues); continue; }
            foreach (var values in shaped)
            {
                object first = spec.CrossYear ? period! : year;
                targets.Add(new(row.RowNumber, spec.Command == "teacher-private-inside-salary"
                    // 教9：業務鍵於寫入時以 SEQ_RPT 配號；115 原件無編制內/外、教師類別欄，依表名與 114 核准值固定 In／Normal
                    ? ["", 1, year, DataSource, university!, "In", "Normal", .. values, "Y", "N"]
                    : [1, first, DataSource, university!, .. values, "N"]));
            }
        }
        if (!spec.CrossYear && years.Count > 1)
            issues.Add(new("YearMixed", 0, "", "", "學年度", string.Join(",", years.Order()), "一次匯入只能有單一學年度"));
        if (spec.CrossYear && periods.Count > 0 && !IsSingleOrDownUp(periods))
            issues.Add(new("PeriodShape", 0, "", "", "學年度", string.Join(",", periods.Order().Select(p => $"{p.Year}{p.Semester}")),
                "期別須為單一學期，或「Y 下＋Y+1 上」（D9）"));
        var keyIndexes = spec.KeyColumns.Select(k => spec.Columns.ToList().FindIndex(c => c.Name == k)).ToArray();
        var seen = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var target in targets)
        {
            var key = string.Join("|", keyIndexes.Select(i => Convert.ToString(target.Values[i], CultureInfo.InvariantCulture)));
            if (!seen.TryAdd(key, target.SourceRowNumber))
                issues.Add(new("DuplicateKey", target.SourceRowNumber, "", "", "學校代碼", key, $"業務鍵重複，首次出現於原列 {seen[key]}"));
        }
        if (issues.Count > 0) return new(spec, [], null, [], issues);
        return new(spec, targets, spec.CrossYear ? null : years.Single(),
            spec.CrossYear ? targets.Select(t => (string)t.Values[1]).Distinct(StringComparer.Ordinal).ToArray() : [], []);
    }

    private static bool IsSingleOrDownUp(HashSet<(int Year, string Semester)> periods)
    {
        if (periods.Count == 1) return true;
        if (periods.Count != 2) return false;
        var down = periods.SingleOrDefault(p => p.Semester == "下");
        var up = periods.SingleOrDefault(p => p.Semester == "上");
        return down.Semester is not null && up.Semester is not null && up.Year == down.Year + 1;
    }

    private delegate void AddIssue(string code, int column, string reason);

    private static int[] Numbers(IReadOnlyList<string> c, int from, int count, AddIssue add)
    {
        var result = new int[count];
        for (var i = 0; i < count; i++)
            if (!int.TryParse(c[from + i], NumberStyles.None, CultureInfo.InvariantCulture, out result[i]))
                add("NumberInvalid", from + i, "須為 SQL int 範圍的非負整數");
        return result;
    }

    private static IEnumerable<object[]> Retire(IReadOnlyList<string> c, AddIssue add)
    {
        var bad = false;
        var n = Numbers(c, 5, 4, (code, col, reason) => { bad = true; add(code, col, reason); });
        if (!bad && (long)n[1] + n[2] + n[3] != n[0]) add("SubtotalMismatch", 5, "小計不等於三分項合計");
        return new[] { ("regular", n[1]), ("vocational", n[2]), ("research", n[3]) }.Select(x => new object[] { x.Item1, x.Item2 }).ToArray();
    }

    private static IEnumerable<object[]> Recruit(IReadOnlyList<string> c, AddIssue add)
    {
        var bad = false;
        var n = Numbers(c, 5, 12, (code, col, reason) => { bad = true; add(code, col, reason); });
        if (!bad)
        {
            for (var g = 0; g < 4; g++)
                if ((long)n[g * 3 + 1] + n[g * 3 + 2] != n[g * 3]) add("SubtotalMismatch", 5 + g * 3, "小計不等於具本職＋未具本職");
            for (var k = 0; k < 3; k++)
                if ((long)n[3 + k] + n[6 + k] != n[9 + k]) add("SubtotalMismatch", 14 + k, "聘任總人數(D)不等於再聘(B)＋新聘(C)");
        }
        return new[] { ("fired", "Y", n[1]), ("fired", "N", n[2]), ("rehired", "Y", n[4]), ("rehired", "N", n[5]), ("new", "Y", n[7]), ("new", "N", n[8]) }
            .Select(x => new object[] { x.Item1, x.Item2, x.Item3 }).ToArray();
    }

    private static IEnumerable<object[]> NotRehire(IReadOnlyList<string> c, AddIssue add)
    {
        if (c[1] != "1") add("SemesterInvalid", 1, "學期須為 1（不寫入，只核對）");
        var bad = false;
        var n = Numbers(c, 6, 19, (code, col, reason) => { bad = true; add(code, col, reason); });
        if (!bad && n.Skip(1).Sum(x => (long)x) != n[0]) add("SubtotalMismatch", 6, "總計不等於 18 個理由合計");
        return Enumerable.Range(1, 18).Select(r => new object[] { r.ToString(CultureInfo.InvariantCulture), n[r] }).ToArray();
    }

    private static IEnumerable<object[]> Academic(IReadOnlyList<string> c, AddIssue add)
    {
        static string Dash(string v) => string.IsNullOrWhiteSpace(v) ? "-" : v.Trim();
        var adjustment = c[6].Trim() switch { "否" => "N", "是" or "是(包括配合軍公教員工待遇調整者)" => "Y", _ => "" };
        var payment = Dash(c[7]) switch { "調高" => "h", "調低" => "l", "-" => "-", _ => "" };
        var agreement = Dash(c[8]) switch { "全部完成" => "finished", "部分完成" => "partially_finished", "-" => "-", _ => "" };
        if (adjustment == "") add("ValueInvalid", 6, "是否調整只接受是、是(包括配合軍公教員工待遇調整者)、否");
        if (payment == "") add("ValueInvalid", 7, "支給數額調整情形只接受調高、調低、-或空白");
        if (agreement == "") add("ValueInvalid", 8, "協議欄只接受全部完成、部分完成、-或空白");
        if (adjustment == "Y" && payment == "-") add("ValueInvalid", 7, "已調整須為調高或調低");
        if (adjustment == "Y" && agreement == "-") add("ValueInvalid", 8, "已調整須有完成狀態");
        if (adjustment == "N" && payment is "h" or "l") add("ValueInvalid", 7, "未調整須為-或空白");
        if (adjustment == "N" && agreement is "finished" or "partially_finished") add("ValueInvalid", 8, "未調整須為-或空白");
        return [[adjustment, payment, agreement]];
    }

    /// <summary>教9：金額為非負整數元（寫千分位字串），比率為標準化後百分點（整數或恰兩位小數）；任一無效即拒絕整個原列。</summary>
    private static IEnumerable<object[]> InsideSalary(IReadOnlyList<string> c, AddIssue add)
    {
        var result = new List<object[]>(4);
        for (var i = 0; i < 4; i++)
        {
            string? salary = null, ratio = null;
            var s = c[5 + i * 2].Trim(); var r = c[6 + i * 2].Trim();
            if (System.Text.RegularExpressions.Regex.IsMatch(s, @"\A(0|[1-9]\d*)\z")
                && long.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out var amount)
                && amount.ToString("#,0", CultureInfo.InvariantCulture) is { Length: <= 10 } formatted) salary = formatted;
            else add("ValueInvalid", 5 + i * 2, "平均支給數額須為非負整數元且不超過 varchar(10)");
            if (r.Length <= 10 && System.Text.RegularExpressions.Regex.IsMatch(r, @"\A(0|[1-9]\d*)(\.\d{2})?\z")) ratio = r;
            else add("ValueInvalid", 6 + i * 2, "比率須為標準化後的非負百分點（整數或恰兩位小數）");
            result.Add([InsideSalaryRanks[i], salary ?? "", ratio ?? ""]);
        }
        return result;
    }

    private static IEnumerable<object[]> BackPay(IReadOnlyList<string> c, AddIssue add)
    {
        var flag = c[5].Trim() switch { "否" => "N", "是" => "Y", _ => "" };
        if (flag == "") add("ValueInvalid", 5, "是否積欠只接受是、否（■否／■是須先經標準化轉換）");
        for (var j = 6; j < 10; j++)
        {
            if (string.IsNullOrWhiteSpace(c[j])) add("ValueInvalid", j, "不可空白");
            else if (!TeacherPrivateUniversityBackPayContractBoundary.FitsSqlVarchar(c[j], j == 9 ? 400 : 19))
                add("ValueInvalid", j, "超出正式欄位長度或字元無法編碼");
        }
        return [[flag, c[6], c[7], c[8], c[9]]];
    }
}
