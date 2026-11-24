using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.ReportImport.Cli.Configuration;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Teacher;

namespace IPWeb.ReportImport.Cli.CommandLine;

/// <summary>匯入已綁定原件與正規化憑證的當期高教教職資料。</summary>
public static class CurrentTeacherPeriodImportCommand
{
    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        var allowed = new HashSet<string>(["--source", "--file", "--manifest", "--config", "--target", "--output"]);
        var options = new Dictionary<string, string>();
        if (args.Length < 2 || args[1] != "import") return 64;
        for (var i = 2; i < args.Length; i += 2)
            if (i + 1 >= args.Length || !allowed.Contains(args[i]) || args[i + 1].StartsWith("--") || !options.TryAdd(args[i], args[i + 1]))
            { error.WriteLine("Unknown, duplicate, or incomplete option."); return 64; }
        if (!new[] { "--source", "--file", "--manifest", "--config", "--target" }.All(options.ContainsKey)
            || options["--source"] != "hedb" || options["--target"] is not ("json" or "mssql")
            || (options["--target"] == "json") != options.ContainsKey("--output")) return 64;
        var target = options["--target"];
        if (!PersistenceTargetPolicy.TryValidate(target == "json" ? ReportPersistenceTarget.Json : ReportPersistenceTarget.Mssql, out var issue))
        { output.WriteLine(JsonSerializer.Serialize(new { success = false, issue.Code, issue.Message })); return 2; }
        IReadOnlyList<TeacherEmploymentCounselorProcessRow> warnings = [];
        var diagnostics = new List<CurrentTeacherRowDiagnostic>();
        string? diagnosticOutput = null;
        string sourceSheet = "";
        object[] sourceGroups = [];
        IReadOnlyDictionary<int, WorksheetRow> sourceRows = new Dictionary<int, WorksheetRow>();
        try
        {
            var headers = args[0] switch
            {
                "teacher-employment-counselor" => TeacherEmploymentCounselorContractBoundary.Headers,
                "teacher-basic-teach-hours" => TeacherBasicTeachHoursContractBoundary.MoeHeaders,
                "teacher-actual-more-than-basic-hours" => TeacherActualMoreThanBasicHoursContractBoundary.MoeHeaders,
                "teacher-reducing-teaching-hours" => TeacherReducingTeachingHoursContractBoundary.Headers,
                _ => throw new InvalidDataException("Unsupported current teacher command.")
            };
            var book = CurrentTeacherImportCommand.ReadVerified(options["--file"], options["--manifest"], options["--config"], headers);
            sourceSheet = book.SheetName;
            sourceRows = book.Rows.ToDictionary(row => row.RowNumber);
            var directHours = args[0] is "teacher-actual-more-than-basic-hours" or "teacher-reducing-teaching-hours";
            if (directHours) CurrentTeacherDirectHours.CollectDiagnostics(book.Rows, args[0] == "teacher-actual-more-than-basic-hours", diagnostics);
            var cs = CliSettings.LoadDefault().GetConnectionString("Opendata") ?? throw new InvalidOperationException("Opendata connection is required.");
            var factory = new SqlConnectionFactory(cs);
            var schools = new DapperUniversityQueryService(factory);
            var periods = new DapperTeacherClassHourReportMasterQuery(factory);
            var schoolKeys = new Dictionary<string, string>();
            var periodKeys = new Dictionary<(string, string), string>();
            foreach (var row in book.Rows)
            {
                var c = row.Cells;
                if (args[0] == "teacher-actual-more-than-basic-hours" && !TeacherActualMoreThanBasicHoursContractBoundary.IsCollectedRank(c[6])) continue;
                void ReferenceError(string column, string raw, string reason)
                {
                    if (directHours) diagnostics.Add(CurrentTeacherDirectHours.AttachSource(new(row.RowNumber, column, raw, reason, "error", row.Cells), row));
                    throw new InvalidDataException($"{reason} at row {row.RowNumber}.");
                }
                if (!CurrentTeacherPeriod.IsValid(c[0], c[1])) ReferenceError("學年度", c[0] + "/" + c[1], "Invalid period");
                if (!schoolKeys.ContainsKey(c[2])) schoolKeys[c[2]] = schools.GetUniversityKey(c[2])?.UNIVERSITY_KEY?.Trim() ?? "";
                if (schoolKeys[c[2]].Length != 12) ReferenceError("學校代碼", c[2], "Missing school");
                var p = (c[0], CurrentTeacherPeriod.Semester(c[1]));
                if (!periodKeys.ContainsKey(p)) periodKeys[p] = periods.GetReportMasterKey(p.Item1, p.Item2)?.Trim() ?? "";
                if (periodKeys[p].Length != 12) ReferenceError("學年度", c[0] + "/" + c[1], "Missing period");
            }
            string Period(IReadOnlyList<string> c) => periodKeys[(c[0], CurrentTeacherPeriod.Semester(c[1]))];
            var contextFactory = new SqlAccountingDbContextFactory(cs);
            object[] plan;
            var written = 0;
            switch (args[0])
            {
                case "teacher-employment-counselor":
                {
                    var boundary = new TeacherEmploymentCounselorContractBoundary();
                    var input = book.Rows.Select(CurrentTeacherDirectHours.CounselorSource).ToArray();
                    var processed = boundary.ProcessRows(input, currentSource: true);
                    warnings = processed.Where(x => x.錯誤原因.Length > 0).ToArray();
                    CurrentTeacherDirectHours.CollectCounselorDiagnostics(processed, sourceRows, diagnostics);
                    if (processed.Any(x => x.Target is null)) throw new InvalidDataException(string.Join(";", processed.Where(x => x.Target is null).Take(5).Select(x => $"row {x.Original.OriginalRowNumber}: {x.錯誤原因}")));
                    var rows = processed.Select(x => new TeacherEmploymentCounselorPreparedRow(x.Original, x.Target! with
                    { PeriodKey = periodKeys[(x.Original.Year, CurrentTeacherPeriod.Semester(x.Original.Semester))], UniversityKey = schoolKeys[x.Original.UniversityId] })).ToArray();
                    boundary.ValidatePreparedNaturalKeys(rows.Select(x => x.Target).ToArray());
                    plan = rows.Select(x => (object)new { x.Target.OriginalRowNumber, x.Target.DataSource, x.Target.PeriodKey, x.Target.UniversityKey, x.Target.ServiceKind, x.Target.HaveLicense, x.Target.Counselor, x.Target.EmploymentCounselor, Active = "N", HaveData = "Y" }).ToArray();
                    if (target == "mssql") written = new SqlTeacherEmploymentCounselorPersistence(contextFactory, new DapperSysSequenceService(), new TeacherEmploymentCounselorTableGateway(), boundary).Commit(rows).Count(x => x.Status == "written");
                    break;
                }
                case "teacher-basic-teach-hours":
                {
                    var boundary = new TeacherBasicTeachHoursContractBoundary();
                    var rows = book.Rows.SelectMany(r =>
                    {
                        var source = new TeacherBasicTeachHoursSourceRow(r.RowNumber, r.Cells, "HEDB");
                        return boundary.Shape(source, Period(r.Cells), schoolKeys[r.Cells[2]], currentSource: true).Select(t => new TeacherBasicTeachHoursProcessRow(source, t, "ready", ""));
                    }).ToArray();
                    if (rows.Select(x => (x.Target.PeriodKey, x.Target.UniversityKey, x.Target.Class)).Distinct().Count() != rows.Length) throw new InvalidDataException("Duplicate basic-hour business keys.");
                    plan = rows.Select(x => (object)x.Target).ToArray();
                    if (target == "mssql") written = new SqlTeacherBasicTeachHoursPersistence(contextFactory, new TeacherBasicTeachHoursTableGateway()).Commit(rows, boundary).Written;
                    break;
                }
                case "teacher-actual-more-than-basic-hours":
                {
                    var boundary = new TeacherActualMoreThanBasicHoursContractBoundary();
                    var groups = CurrentTeacherDirectHours.Prepare20(book.Rows, Period, schoolKeys, diagnostics);
                    sourceGroups = groups.Select(g => (object)new { sourceRows = g.Originals.Select(x => x.OriginalRowNumber), originals = g.Originals, targets = g.Targets }).ToArray();
                    plan = groups.SelectMany(x => x.Targets).Cast<object>().ToArray();
                    if (target == "mssql") written = new SqlTeacherActualMoreThanBasicHoursPersistence(contextFactory, new TeacherActualMoreThanBasicHoursTableGateway(), null, new IPWeb.ReportImport.Cli.Infrastructure.Batch.SqlReportBatchService(IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchCatalog.LoadDefault()), options["--manifest"]).Commit(groups, boundary).Written;
                    break;
                }
                default:
                {
                    var boundary = new TeacherReducingTeachingHoursContractBoundary();
                    var rows = CurrentTeacherDirectHours.Prepare21(book.Rows, Period, schoolKeys, diagnostics);
                    sourceGroups = rows.GroupBy(x => x.Original.OriginalRowNumber).Select(g => (object)new { sourceRows = g.First().Originals!.Select(x => x.OriginalRowNumber), originals = g.First().Originals, targets = g.Select(x => x.Target) }).ToArray();
                    plan = rows.Select(x => (object)x.Target).ToArray();
                    if (target == "mssql") written = new SqlTeacherReducingTeachingHoursPersistence(contextFactory, new TeacherReducingTeachingHoursTableGateway(), null, new IPWeb.ReportImport.Cli.Infrastructure.Batch.SqlReportBatchService(IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchCatalog.LoadDefault()), options["--manifest"]).Commit(rows, boundary).Written;
                    break;
                }
            }
            if (target == "json")
            {
                using var stream = new FileStream(options["--output"], FileMode.CreateNew);
                JsonSerializer.Serialize(stream, new { schema = "ipweb.teacher.current-source-preview.v1", writePlan = new { Rows = plan }, sourceGroups, warnings, diagnostics }, new JsonSerializerOptions { WriteIndented = true });
            }
            diagnosticOutput = CurrentTeacherDirectHours.ExportDiagnostics(options["--file"], sourceSheet, diagnostics);
            output.WriteLine(JsonSerializer.Serialize(new { success = true, sourceRowCount = book.Rows.Count, preparedRowCount = plan.Length, committedRowCount = written, target, warnings, diagnosticCount = diagnostics.Count, diagnosticOutput, excludedRows = diagnostics.Where(x => x.Disposition == "excluded") })); return 0;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            if (TeacherActualMoreThanBasicHoursValidationError.Issues(ex) is { } t20)
                diagnostics.AddRange(t20.Select(x => new CurrentTeacherRowDiagnostic(x.SourceRow, x.ColumnName, x.RawValue, x.Reason, "error", x.OriginalCells)));
            if (TeacherReducingTeachingHoursValidationError.Issues(ex) is { } t21)
                diagnostics.AddRange(t21.Select(x => new CurrentTeacherRowDiagnostic(x.SourceRow, x.ColumnName, x.RawValue, x.Reason, "error", x.OriginalCells)));
            for (var i = 0; i < diagnostics.Count; i++)
                if (sourceRows.TryGetValue(diagnostics[i].SourceRow, out var original))
                    diagnostics[i] = CurrentTeacherDirectHours.AttachSource(diagnostics[i], original);
            string? diagnosticExportError = null;
            try { diagnosticOutput ??= CurrentTeacherDirectHours.ExportDiagnostics(options["--file"], sourceSheet, diagnostics); }
            catch (Exception exportError) when (exportError is not OutOfMemoryException) { diagnosticExportError = exportError.Message; }
            output.WriteLine(JsonSerializer.Serialize(new { success = false, code = "CurrentTeacherImportFailed", message = ex.Message, warnings,
                diagnosticCount = diagnostics.Count, diagnosticOutput, diagnosticExportError, diagnostics })); return 2;
        }
    }
}
