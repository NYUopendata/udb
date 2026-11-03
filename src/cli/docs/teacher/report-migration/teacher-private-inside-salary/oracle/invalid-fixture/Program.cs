using System.Text.Json;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;

if (args.Length != 4 || args[0] != "--flat" || args[2] != "--result")
    throw new ArgumentException("--flat <approved-normalized.xlsx> --result <local.json>");
var connection = Environment.GetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING")
    ?? throw new InvalidOperationException("Explicit isolated SQL connection required.");
if (!connection.Contains("Database=IPWEB_TEACHER9_INVALID_20261008", StringComparison.Ordinal))
    throw new InvalidOperationException("Only the dedicated isolated invalid-case database is writable.");
var reader = new TeacherClassHourWorksheetReader();
var workbook = reader.Read(args[1], "工作表1");
if (workbook.Rows.Count != 100) throw new InvalidDataException("Approved flat row count changed.");
var source = workbook.Rows.Select(x =>
{
    var original = x.Cells.ToArray();
    var normalized = x.Cells.ToArray();
    if (x.RowNumber == 2) normalized[8] = "無效比率";
    return new TeacherPrivateInsideSalarySourceRow(x.RowNumber,
        TeacherPrivateInsideSalaryContractBoundary.ApprovedSourceSha256,
        "工作表1", original, normalized);
}).ToArray();
var boundary = new TeacherPrivateInsideSalaryContractBoundary();
var shaped = boundary.ProcessRows(source);
var factory = new SqlConnectionFactory(connection);
var universities = new DapperUniversityQueryService(factory);
var prepared = boundary.ResolveSchools(shaped, id => universities.GetUniversityKey(id)?.UNIVERSITY_KEY);
boundary.ValidatePreparedNaturalKeys(prepared);
var persistence = new SqlTeacherPrivateInsideSalaryPersistence(
    new SqlAccountingDbContextFactory(connection), new DapperSysSequenceService(),
    new TeacherPrivateInsideSalaryTableGateway(), boundary);
var run = new TeacherPrivateInsideSalaryBatchBoundary().Run(prepared, persistence.Commit);
if (run.ExitCode != 0 || run.Rows.Count != 100)
    throw new InvalidDataException("Isolated SQL invalid-case import failed.");
var json = boundary.ProjectResultJson(run.Rows, run.TransactionStatus);
File.WriteAllText(args[3], json);
using var doc = JsonDocument.Parse(json);
var root = doc.RootElement;
var totals = root.GetProperty("totals");
var issues = root.GetProperty("issues");
if (totals.GetProperty("written").GetInt32() != 396
    || totals.GetProperty("rejected").GetInt32() != 4 || issues.GetArrayLength() != 1
    || issues[0].GetProperty("sourceRowNumber").GetInt32() != 2
    || issues[0].GetProperty("ranks").GetArrayLength() != 4
    || issues[0].GetProperty("ranks").EnumerateArray().Any(x => x.GetProperty("status").GetString() != "rejected"))
    throw new InvalidDataException("Invalid original row did not reject four ranks only.");
Console.WriteLine(JsonSerializer.Serialize(new { schema = "teacher9.invalid-fixture.v1",
    originalRows = 100, written = 396, rejected = 4, issueCount = 1,
    transactionStatus = run.TransactionStatus, result = "PASS" }));
