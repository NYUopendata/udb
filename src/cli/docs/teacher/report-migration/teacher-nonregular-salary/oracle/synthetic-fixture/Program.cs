using System.Text.Json;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;

var connection = Environment.GetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING")
    ?? throw new InvalidOperationException("Isolated connection environment is required.");
if (!connection.Contains("Database=IPWEB_TEACHER10_INVALID_20261008", StringComparison.OrdinalIgnoreCase))
    throw new InvalidOperationException("Synthetic fixture accepts only the named local INVALID database.");
var boundary = new TeacherNonRegularSalaryContractBoundary();
var malformed = new (string Field, string Value)[]
{
    ("salary", ""), ("salary", "-1"), ("salary", "abc"),
    ("ratio", ""), ("ratio", "-1"), ("ratio", "abc")
};
var numericResults = new List<object>();
foreach (var (field, value) in malformed)
{
    var invalid = field == "salary" ? Row(7, "0001", "專案教學人員", value, "100")
        : Row(7, "0001", "專案教學人員", "100", value);
    var prepared = boundary.ProcessRows("TVEDB", [invalid, Row(8, "0002", "專案教學人員", "100", "100")]);
    if (prepared.Count != 2 || prepared.Any(x => x.Status != "rejected" || x.Targets.Count != 0))
        throw new InvalidOperationException($"Numeric batch rejection failed: {field} {value}");
    using var json = JsonDocument.Parse(boundary.ProjectResultJson(prepared, "rejected"));
    var issues = json.RootElement.GetProperty("issues").EnumerateArray().ToArray();
    if (issues.Length != 2 || issues.Any(x => x.GetProperty("ranks").GetArrayLength() != 4))
        throw new InvalidOperationException("Numeric issues did not retain both original rows and four ranks.");
    numericResults.Add(new { field, classOfValue = value.Length == 0 ? "blank"
        : value.StartsWith('-') ? "negative" : "nonNumeric", sourceBatchRejected = true,
        rejectedOriginalRows = issues.Length });
}
var highNumeric = boundary.ProcessRows("HEDB", [
    Row(5, "0001", "專案教學人員", "100", "無", "HEDB"),
    Row(6, "0002", "專案教學人員", "無", "無", "HEDB")]);
if (highNumeric.Any(x => x.Status != "rejected"))
    throw new InvalidOperationException("HEDB non-paired ratio 無 did not reject its source batch.");
if (args.Contains("--numeric-only"))
{
    Console.WriteLine(JsonSerializer.Serialize(new { schema = "teacher10.gate4.numeric-only.v1",
        numericCases = numericResults.Count, numericResults,
        hedbUnpairedWuBatchRejected = true,
        database = "IPWEB_TEACHER10_INVALID_20261008", formalWrites = 0,
        result = "PASS" }));
    return;
}
if (args.Contains("--ambiguity-only"))
{
    var ambiguityFactory = new SqlConnectionFactory(connection);
    var ambiguityQuery = new DapperUniversityQueryService(ambiguityFactory);
    var rows = boundary.ResolveSchools(boundary.ProcessRows("TVEDB", [
        Row(10, "0003", "專案教學人員", "100", "100"),
        Row(11, "0002", "專業技術人員", "100", "100")]),
        id => ambiguityQuery.GetUniversityKey(id)?.UNIVERSITY_KEY);
    if (rows.Count != 2 || rows[0].Status != "rejected"
        || !rows[0].Reason.Contains("歧義", StringComparison.Ordinal)
        || rows[1].Status != "ready")
        throw new InvalidOperationException("Ambiguous source-school reference did not skip one row.");
    var ambiguityPersistence = new SqlTeacherNonRegularSalaryPersistence(
        new SqlAccountingDbContextFactory(connection), new DapperSysSequenceService(),
        new TeacherNonRegularSalaryTableGateway(), boundary);
    var ambiguityRun = boundary.RunSourceBatch(rows, ambiguityPersistence.Commit);
    if (ambiguityRun.ExitCode != 0) throw new InvalidOperationException("Valid row after ambiguity did not commit.");
    using var ambiguityResult = JsonDocument.Parse(boundary.ProjectResultJson(ambiguityRun.Rows, ambiguityRun.TransactionStatus));
    var issue = ambiguityResult.RootElement.GetProperty("issues").EnumerateArray().ToArray();
    if (issue.Length != 1 || issue[0].GetProperty("sourceRowNumber").GetInt32() != 10
        || issue[0].GetProperty("ranks").GetArrayLength() != 4
        || ambiguityResult.RootElement.GetProperty("totals").GetProperty("written").GetInt32() != 4)
        throw new InvalidOperationException("Ambiguous row process result is incorrect.");
    Console.WriteLine(JsonSerializer.Serialize(new { schema = "teacher10.gate4.ambiguity.v1",
        skippedSourceRow = 10, writtenSourceRow = 11, writtenRanks = 4,
        issueCount = 1, database = "IPWEB_TEACHER10_INVALID_20261008",
        formalWrites = 0, result = "PASS" }));
    return;
}

var sourceRows = boundary.ProcessRows("TVEDB", [
    Row(7, "0001", "未知教師類別", "100", "100"),
    Row(8, "ZZZZ", "專案教學人員", "100", "100"),
    Row(9, "0002", "專案教學人員", "100", "100")]);
var factory = new SqlConnectionFactory(connection);
var query = new DapperUniversityQueryService(factory);
var preparedRows = boundary.ResolveSchools(sourceRows,
    id => query.GetUniversityKey(id)?.UNIVERSITY_KEY);
if (preparedRows.Select(x => x.Status).Where(x => x == "rejected").Count() != 2
    || preparedRows.Count(x => x.Status == "ready") != 1)
    throw new InvalidOperationException("Unknown category/reference row skip failed.");
var persistence = new SqlTeacherNonRegularSalaryPersistence(
    new SqlAccountingDbContextFactory(connection), new DapperSysSequenceService(),
    new TeacherNonRegularSalaryTableGateway(), boundary);
var run = boundary.RunSourceBatch(preparedRows, persistence.Commit);
if (run.ExitCode != 0 || run.TransactionStatus != "committed")
    throw new InvalidOperationException("Valid synthetic source row did not commit.");
using var result = JsonDocument.Parse(boundary.ProjectResultJson(run.Rows, run.TransactionStatus));
var totals = result.RootElement.GetProperty("totals");
var issuesResult = result.RootElement.GetProperty("issues").EnumerateArray().ToArray();
if (totals.GetProperty("written").GetInt32() != 4
    || totals.GetProperty("rejected").GetInt32() != 8
    || issuesResult.Select(x => x.GetProperty("sourceRowNumber").GetInt32()).SequenceEqual([7, 8]) is false
    || issuesResult.Any(x => x.GetProperty("ranks").GetArrayLength() != 4))
    throw new InvalidOperationException("Synthetic issue grouping/write counts are wrong.");
Console.WriteLine(JsonSerializer.Serialize(new
{
    schema = "teacher10.gate4.synthetic.v1", numericCases = numericResults.Count,
    numericResults, hedbUnpairedWuBatchRejected = true,
    skippedSourceRows = new[] { 7, 8 }, writtenRanks = 4,
    issueCount = issuesResult.Length, database = "IPWEB_TEACHER10_INVALID_20261008",
    formalWrites = 0, result = "PASS"
}));

static TeacherNonRegularSalarySourceRow Row(int line, string id, string kind,
    string salary, string ratio, string source = "TVEDB")
{
    string[] cells = ["114", "公立", "一般大學", id, "合成測資", kind,
        salary, ratio, "100", "100", "100", "100", "100", "100"];
    return new(line, source == "TVEDB" ? TeacherNonRegularSalaryContractBoundary.TvedbSourceSha256
        : TeacherNonRegularSalaryContractBoundary.HedbSourceSha256,
        source == "TVEDB" ? "教10" : "★教10-給校庫 (修正)", cells, cells);
}
