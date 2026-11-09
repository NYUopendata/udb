namespace IPWeb.ReportImport.Cli.Teacher;

public static class TeacherProfessionalCounselorReferences
{
    public static void Resolve(IReadOnlyList<ProfessionalCounselorRow> rows,
        Func<string, string?> university, Func<string, string, string?> period)
    {
        var periods = new Dictionary<int, string>();
        var schools = new Dictionary<string, string?>();
        foreach (var row in rows.Where(r => r.Status == "ready"))
        {
            var target = row.Target!;
            if (!periods.TryGetValue(target.Year, out var periodKey))
            {
                try { periodKey = period(target.Year.ToString(), "0"); }
                catch (InvalidOperationException) { periodKey = null; }
                if (periodKey?.Length != 12)
                {
                    row.Issue("學年度", target.Year.ToString(), "缺少唯一有效的全年期間主檔；整批停止提交");
                    throw new InvalidDataException("Missing or ambiguous annual report master.");
                }
                periods.Add(target.Year, periodKey);
            }
            if (!schools.TryGetValue(target.UniversityId, out var universityKey))
            {
                try { universityKey = university(target.UniversityId)?.Trim(); }
                catch (InvalidOperationException) { universityKey = null; }
                schools.Add(target.UniversityId, universityKey);
            }
            if (universityKey?.Length != 12)
            { row.Issue("學校代碼", target.UniversityId, "查無唯一有效學校；整列略過"); continue; }
            row.Target = target with { PeriodKey = periodKey, UniversityKey = universityKey };
        }
        // 不同代碼若解析為同一學校，仍不可產生重複業務鍵。
        foreach (var group in rows.Where(r => r.Status == "ready")
                     .GroupBy(r => (r.Target!.DataSource, r.Target.PeriodKey, r.Target.UniversityKey)).Where(g => g.Count() > 1))
            foreach (var row in group) row.Issue("學校代碼", row.Target!.UniversityId, "解析後的學校業務鍵重複；整組略過");
    }
}
