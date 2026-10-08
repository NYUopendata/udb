using System.Text.Json;
using IPWeb.AccountingImport.Cli.Configuration;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;

if (args.Length != 1) throw new ArgumentException("Give the first-import process result path.");
using var sourceJson = JsonDocument.Parse(File.ReadAllText(args[0]));
var originals = sourceJson.RootElement.GetProperty("rows").EnumerateArray().ToArray();
TeacherEmploymentCounselorSourceRow From(JsonElement element, int rowNumber)
{
    var fields = element.GetProperty("originalValues");
    string Value(string name) => fields.GetProperty(name).GetString() ?? "";
    return new(rowNumber, element.GetProperty("source").GetString() ?? "",
        Value("學年度"), Value("學期"), Value("學校代碼"), Value("學校名稱"),
        Value("專兼任"), Value("是否具有專業證照"), Value("輔導人員數"),
        Value("就業輔導人員數"), element.GetProperty("sourceFileSha256").GetString() ?? "",
        element.GetProperty("sourceSheet").GetString() ?? "");
}
var techOriginal = originals.First(x => x.GetProperty("source").GetString() == "TVEDB");
var hedbOriginal = originals.First(x => x.GetProperty("source").GetString() == "HEDB");
var tech = From(techOriginal, 2);
var hedb = From(hedbOriginal, 2);
var fixture = new[]
{
    tech,
    tech with { OriginalRowNumber = 3, ServiceKind = "" },
    tech with { OriginalRowNumber = 4, HaveLicense = "未知" },
    tech with { OriginalRowNumber = 5, Counselor = "1.5" },
    tech with { OriginalRowNumber = 6, EmploymentCounselor = "-1" },
    hedb
};
var boundary = new TeacherEmploymentCounselorContractBoundary();
var processed = boundary.ProcessRows(fixture);
var connection = CliSettings.LoadDefault().GetConnectionString("Opendata")
    ?? throw new InvalidOperationException("Missing isolated connection");
if (!connection.Contains("IPWEB_TEACHER8_INVALID_20261008", StringComparison.Ordinal))
    throw new InvalidOperationException("Refusing a non-fixture database");
var factory = new SqlConnectionFactory(connection);
var periods = new DapperTeacherClassHourReportMasterQuery(factory);
var universities = new DapperUniversityQueryService(factory);
var prepared = processed.Where(x => x.Status == "ready")
    .Select(x =>
    {
        var target = x.Target ?? throw new InvalidDataException("Missing target");
        var period = periods.GetReportMasterKey("113", target.PeriodKey)
            ?? throw new InvalidDataException("Missing period");
        var school = universities.GetUniversityKey(x.Original.UniversityId)?.UNIVERSITY_KEY
            ?? throw new InvalidDataException("Missing school");
        return new TeacherEmploymentCounselorPreparedRow(x.Original,
            target with { PeriodKey = period, UniversityKey = school });
    }).ToArray();
var sources = new[]
{
    new TeacherEmploymentCounselorBatchSource("TVEDB", true,
        prepared.Where(x => x.Source.DataSource == "TVEDB").ToArray(),
        processed.Where(x => x.Status == "rejected" && x.Original.DataSource == "TVEDB").ToArray()),
    new TeacherEmploymentCounselorBatchSource("HEDB", true,
        prepared.Where(x => x.Source.DataSource == "HEDB").ToArray(),
        processed.Where(x => x.Status == "rejected" && x.Original.DataSource == "HEDB").ToArray())
};
var persistence = new SqlTeacherEmploymentCounselorPersistence(
    new SqlAccountingDbContextFactory(connection), new DapperSysSequenceService(),
    new TeacherEmploymentCounselorTableGateway(), boundary);
var run = new TeacherEmploymentCounselorBatchBoundary().Run(sources, persistence.Commit);
var json = boundary.ProjectResultJson(run.Rows, run.TransactionStatus);
Console.WriteLine(json);
if (run.ExitCode != 0 || run.Rows.Count != 6
    || run.Rows.Count(x => x.Status == "written") != 2
    || run.Rows.Count(x => x.Status == "rejected") != 4)
    Environment.ExitCode = 2;
