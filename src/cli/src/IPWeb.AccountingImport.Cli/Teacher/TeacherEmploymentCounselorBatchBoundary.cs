namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherEmploymentCounselorPreparedRow(
    TeacherEmploymentCounselorSourceRow Source,
    TeacherEmploymentCounselorTargetRow Target);

public sealed record TeacherEmploymentCounselorBatchSource(
    string DataSource,
    bool ContractValid,
    IReadOnlyList<TeacherEmploymentCounselorPreparedRow> Rows,
    IReadOnlyList<TeacherEmploymentCounselorProcessRow>? RejectedRows = null);

public sealed record TeacherEmploymentCounselorBatchRunResult(
    int ExitCode,
    string TransactionStatus,
    IReadOnlyList<TeacherEmploymentCounselorProcessRow> Rows);

public sealed class TeacherEmploymentCounselorSqlFaultException(
    string message, IReadOnlyList<TeacherEmploymentCounselorProcessRow> plannedRows,
    Exception innerException) : Exception(message, innerException)
{
    public IReadOnlyList<TeacherEmploymentCounselorProcessRow> PlannedRows { get; } = plannedRows;
}

public sealed class TeacherEmploymentCounselorBatchBoundary
{
    public void ValidatePreparedNaturalKeys(
        IReadOnlyList<TeacherEmploymentCounselorPreparedRow> rows)
    {
        var seen = new Dictionary<string, TeacherEmploymentCounselorPreparedRow>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var target = row.Target;
            var key = string.Join('\u001f', target.DataSource, target.PeriodKey,
                target.UniversityKey, target.ServiceKind, target.HaveLicense);
            if (seen.TryGetValue(key, out var prior))
                throw new InvalidDataException($"教8來源第 {prior.Source.OriginalRowNumber} 列學校 {prior.Source.UniversityId} "
                    + $"與第 {row.Source.OriginalRowNumber} 列學校 {row.Source.UniversityId} 對應同一自然鍵。");
            seen.Add(key, row);
        }
    }

    public TeacherEmploymentCounselorBatchRunResult Run(
        IReadOnlyList<TeacherEmploymentCounselorBatchSource> sources,
        Func<IReadOnlyList<TeacherEmploymentCounselorPreparedRow>,
            IReadOnlyList<TeacherEmploymentCounselorProcessRow>> commit)
    {
        if (sources.Count != 2 || sources[0].DataSource != "TVEDB" || sources[1].DataSource != "HEDB")
            throw new InvalidDataException("教8須同時提交技專與高教來源。");
        foreach (var source in sources)
            if (!source.ContractValid)
                throw new InvalidDataException($"教8 {source.DataSource} 來源契約無效，整批停止。");
        var prepared = sources.SelectMany(x => x.Rows).ToArray();
        var rejected = sources.SelectMany(x => x.RejectedRows ?? []).ToArray();
        if (prepared.Length == 0)
            return new(0, "committed", Merge(sources, rejected));
        ValidatePreparedNaturalKeys(prepared);
        try
        {
            var committed = commit(prepared);
            return new(0, "committed", Merge(sources, committed.Concat(rejected).ToArray()));
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            var planned = error is TeacherEmploymentCounselorSqlFaultException sqlFault
                ? sqlFault.PlannedRows
                : prepared.Select(x => new TeacherEmploymentCounselorProcessRow(
                    x.Source, "ready", "", x.Target)).ToArray();
            var rolledBack = planned.Select(row => row.Status is "ready" or "written"
                ? row with { Status = "rolled_back", 錯誤原因 = $"SQL 故障，已回滾：{error.Message}" }
                : row).Concat(rejected).ToArray();
            return new(2, "rolled_back", Merge(sources, rolledBack));
        }
    }

    private static TeacherEmploymentCounselorProcessRow[] Merge(
        IReadOnlyList<TeacherEmploymentCounselorBatchSource> sources,
        IReadOnlyList<TeacherEmploymentCounselorProcessRow> rows)
    {
        var sourceOrder = sources.Select((x, i) => (x.DataSource, i))
            .ToDictionary(x => x.DataSource, x => x.i, StringComparer.Ordinal);
        return rows.OrderBy(x => sourceOrder[x.Original.DataSource])
            .ThenBy(x => x.Original.OriginalRowNumber).ToArray();
    }
}
