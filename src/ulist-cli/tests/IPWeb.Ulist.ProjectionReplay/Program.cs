using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using IPWeb.Ulist.LegacyOracle;
using IPWeb.Ulist.TestSupport;

// Test-only acceptance harness. No connection arguments, no database IO, no source values on stdout.
if (OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("PrivateUnixAcceptanceRequired");
if (args.Length != 4) throw new ArgumentException("ExpectedPackageReferenceCampusAndNewOutputDirectory");
var output = Path.GetFullPath(args[3]);
if (File.Exists(output) || Directory.Exists(output)) throw new ArgumentException("OutputExists");
Directory.CreateDirectory(output,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(args[0],"manifest.json")));
var m = manifest.RootElement;
var scope = new ImportScope(m.GetProperty("year").GetInt32(),m.GetProperty("semester").GetInt32(),m.GetProperty("section").GetString()!,m.GetProperty("batch_id").GetString()!);
var package = new StandardImportPackageReader().Read(Path.Combine(args[0],"standard.xlsx"),Path.Combine(args[0],"manifest.json"),scope);
using var referenceJson = JsonDocument.Parse(File.ReadAllText(args[1]));
var referenceRoot = referenceJson.RootElement;
var references = new ImportReferenceSnapshot(referenceRoot.GetProperty("PeriodKey").GetString()!,
    referenceRoot.GetProperty("Systems").Deserialize<SchoolSystemReference[]>()!,referenceRoot.GetProperty("Cities").Deserialize<CityReference[]>()!);
var campuses = JsonSerializer.Deserialize<CampusComparison>(File.ReadAllText(args[2]))!;
var campusBySource = campuses.Rows.ToDictionary(r=>r.Input.SourceRowId);
var plan = new ImportCandidatePlanner(new ImportStorageContract()).Build(package,references,campuses,DateTimeOffset.UnixEpoch);
var sourceRows = package.Tables.SelectMany(t=>t.Rows).ToDictionary(r=>r.SourceRowId);
var oracleReferences = new OracleReferences(references.PeriodKey,references.Cities.Select(c=>(c.Name,c.Id)).ToArray(),
    references.Systems.Select(s=>(s.Key,s.HigherEducationCode!,s.TechnicalEducationCode!)).ToArray());
var counts = new Dictionary<string,long>();
var differences = new Dictionary<string,long>();
var expectedPath = Path.Combine(output,"expected-business-rows.jsonl");
var mismatchPath = Path.Combine(output,"mismatches.jsonl");
using var expectedWriter = new StreamWriter(new FileStream(expectedPath,FileMode.CreateNew));
using var mismatchWriter = new StreamWriter(new FileStream(mismatchPath,FileMode.CreateNew));
File.SetUnixFileMode(expectedPath,UnixFileMode.UserRead|UnixFileMode.UserWrite);
File.SetUnixFileMode(mismatchPath,UnixFileMode.UserRead|UnixFileMode.UserWrite);
long checkedRows=0, checkedCells=0, mismatchCount=0, oracleErrors=0;
foreach (var candidate in plan.Candidates.Where(c=>c.Table!="SBR_IMPORT_ERROR"))
{
    var row = sourceRows[candidate.SourceRowId];
    var standard = row.Schema.Headers.Select((h,i)=>(h,Value:row.Values[i] ?? "")).ToDictionary(x=>x.h,x=>x.Value);
    try
    {
        var original = LegacyProjection.Project(row.Schema.Name,candidate.Table,standard,row.Provider,scope.Section,oracleReferences,
            campusBySource.GetValueOrDefault(row.SourceRowId)?.DeliveryFlag!);
        var preserveSkippedNull = candidate.Table=="SYS_B_UNIVERSITY_AREA" &&
            campusBySource[row.SourceRowId].Status=="SkippedDataIssue" && campusBySource[row.SourceRowId].DeliveryFlag is null &&
            campuses.SkippedSchools.Contains(new(row.Provider,row.Text("校庫學校唯一識別碼")));
        var expected = ProjectionCompatibility.ExpectedBusinessValues(candidate.Table,standard,original,preserveSkippedNull);
        foreach (var code in expected.CompatibilityDifferences) differences[code]=differences.GetValueOrDefault(code)+1;
        foreach (var column in expected.Values.Keys.Union(candidate.Values.Keys).Where(ProjectionCompatibility.IsBusinessColumn))
        {
            checkedCells++;
            var oldValue=expected.Values.GetValueOrDefault(column);var newValue=candidate.Values.GetValueOrDefault(column);
            if (Value(oldValue)==Value(newValue)) continue;
            mismatchCount++;
            mismatchWriter.WriteLine(JsonSerializer.Serialize(new { row.SourceRowId,candidate.Table,Column=column,Expected=oldValue,Actual=newValue }));
        }
        expectedWriter.WriteLine(JsonSerializer.Serialize(new { row.SourceRowId,candidate.Table,Values=expected.Values }));
        counts[candidate.Table]=counts.GetValueOrDefault(candidate.Table)+1;checkedRows++;
    }
    catch (Exception e) when (e is not OutOfMemoryException)
    {
        oracleErrors++;
        mismatchWriter.WriteLine(JsonSerializer.Serialize(new { row.SourceRowId,candidate.Table,ErrorType=e.GetType().Name }));
    }
}
expectedWriter.Flush();mismatchWriter.Flush();
var quality=QualityComparison.Compare(package,plan,references,campuses);
var qualityExpectedPath=Path.Combine(output,"expected-quality-issues.jsonl");
var qualityMismatchPath=Path.Combine(output,"quality-mismatches.json");
File.WriteAllLines(qualityExpectedPath,quality.ExpectedIssues.Select(i=>JsonSerializer.Serialize(i)));
File.WriteAllText(qualityMismatchPath,JsonSerializer.Serialize(quality.Mismatches,new JsonSerializerOptions{WriteIndented=true}));
File.SetUnixFileMode(qualityExpectedPath,UnixFileMode.UserRead|UnixFileMode.UserWrite);
File.SetUnixFileMode(qualityMismatchPath,UnixFileMode.UserRead|UnixFileMode.UserWrite);
var summary = new { Status=mismatchCount==0&&oracleErrors==0&&quality.Mismatches.Count==0 ? "Passed" : "Failed",DatabaseAccessed=false,
    Scope=scope,package.ContentFingerprint,SourceRows=package.Origins.Count,CheckedRows=checkedRows,CheckedBusinessCells=checkedCells,Tables=counts,
    MismatchCount=mismatchCount,OracleErrors=oracleErrors,CompatibilityDifferences=differences,
    ExcludedIssueRows=plan.Candidates.Count(c=>c.Table=="SBR_IMPORT_ERROR"),
    Quality=new { quality.NormalObjects,quality.OriginalIssueCount,quality.ExpectedIssueCount,quality.ActualIssueCount,
        quality.IndependentTeacherDuplicates,quality.ApprovedDifferences,MismatchCount=quality.Mismatches.Count,
        NormalMembershipSuppliedByCandidatePlan=true,OriginalLoopExecuted=true,OriginalDatabaseOrUiExecuted=false,
        ExpectedIssuesSha256=Hash(qualityExpectedPath),MismatchFileSha256=Hash(qualityMismatchPath) },
    GeneratedAndRelationalKeysCompared=false,RowEligibilityCompared=false,
    ManualCampusValueAndActingNameApplied=true,ExpectedBusinessRowsSha256=Hash(expectedPath),
    ReferenceSha256=Hash(args[1]),CampusSha256=Hash(args[2]),MismatchFileSha256=Hash(mismatchPath) };
var summaryPath=Path.Combine(output,"verification.json");
File.WriteAllText(summaryPath,JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true}));
File.SetUnixFileMode(summaryPath,UnixFileMode.UserRead|UnixFileMode.UserWrite);
Console.WriteLine(JsonSerializer.Serialize(new{summary.Status,summary.CheckedRows,summary.CheckedBusinessCells,summary.MismatchCount,summary.OracleErrors,summary.Quality}));
return summary.Status=="Passed" ? 0 : 1;
static string? Value(object? value)=>value is null ? null : Convert.ToString(value,CultureInfo.InvariantCulture);
static string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
