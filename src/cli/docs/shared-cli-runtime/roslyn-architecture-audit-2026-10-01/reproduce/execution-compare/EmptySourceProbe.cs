using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.AccountingImport.IntegrationTests;
var expectFixed = args.Contains("--expect-fixed");
var path = TestWorkbookFactory.CreateWorkbook(new IReadOnlyList<string>[] {
    new string[] {"學年度","學校代碼","科系代碼","科系名稱","日夜別","等級別","國別代碼","合計","合計男","合計女","外國學生","外國學生男","外國學生女","僑生","僑生男","僑生女","港澳生","港澳生男","港澳生女","大陸地區來臺學位生","大陸地區來臺學位生男","大陸地區來臺學位生女"}
}, "學3-5", "統計處學生類學3-5.empty.xlsx");
try {
    var request = new StatForeignStudentStatisticsImportRequest(path, "學3-5", true, "json");
    var manualPersistence = new RecordingPersistence();
    var manual = StatForeignStudentStatisticsImporter.CreateDefault(manualPersistence, new UniversityResolver(), new MasterResolver()).Import(request);
    var seedPersistence = new RecordingPersistence();
    var seedType = typeof(StatForeignStudentStatisticsImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.StatForeignStudentStatisticsSeedPipeline")!;
    var seed = Activator.CreateInstance(seedType, new object[] {new StatForeignStudentStatisticsWorksheetReader(), new UniversityResolver(), new MasterResolver(), seedPersistence})!;
    var seeded = (StatForeignStudentStatisticsImportOutcome)seedType.GetMethod("Import")!.Invoke(seed, new object[] {request})!;
    Console.WriteLine(JsonSerializer.Serialize(new {
        fixture = "有效學3-5表頭，零筆資料；mock persistence，不連資料庫",
        publicImporter = new {success=manual.Success, sourceRowCount=manual.SourceRowCount, commitCalled=manualPersistence.CommitCalled, issues=manual.Issues},
        existingSeedPipeline = new {success=seeded.Success, sourceRowCount=seeded.SourceRowCount, commitCalled=seedPersistence.CommitCalled, issues=seeded.Issues},
        note = expectFixed ? "修正後入口與 internal Seed 使用相同七階段；mock persistence" : "修正前對照；以 reflection 呼叫 internal Seed；mock persistence"
    }, new JsonSerializerOptions {WriteIndented=true}));
    var seedRejects = !seeded.Success && !seedPersistence.CommitCalled && seeded.Issues.Any(i=>i.Code=="MissingDataRows");
    var publicMatchesExpectation = expectFixed
        ? !manual.Success && !manualPersistence.CommitCalled && manual.Issues.Any(i=>i.Code=="MissingDataRows")
        : manual.Success && manualPersistence.CommitCalled;
    return seedRejects && publicMatchesExpectation ? 0 : 1;
} finally {Directory.Delete(Path.GetDirectoryName(path)!, true);}
sealed class UniversityResolver : IUniversityKeyResolver {public string Mode=>"Legacy"; public string Resolve(string id,int row)=>"UNIVERSITY";}
sealed class MasterResolver : IStatForeignStudentStatisticsRptMstKeyResolver {public string Resolve(string year,string semester,int row)=>"MASTER";}
sealed class RecordingPersistence : IStatForeignStudentStatisticsPersistence {
    public bool CommitCalled {get;private set;}
    public StatForeignStudentStatisticsPersistenceResult Commit(StatForeignStudentStatisticsWritePlan plan,StatForeignStudentStatisticsImportRequest request) {
        CommitCalled=true;
        return new("mock",plan.TableName,plan.Rows.Count,plan.Rows.Count,null,false);
    }
}
