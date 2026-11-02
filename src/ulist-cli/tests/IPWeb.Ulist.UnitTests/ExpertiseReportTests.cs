using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Validation;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Xunit;
namespace IPWeb.Ulist.UnitTests;

public sealed class ExpertiseReportTests
{
    [Fact]
    public async Task ReportPreservesEveryComparisonAndLiteralText_AndCommittedArchiveRecoversActualQcKeys()
    {
        var snapshot=ExpertisePlannerTests.Snapshot([ExpertisePlannerTests.Teacher("a","source","新") with {Name="=1+1"}],
            [ExpertisePlannerTests.Teacher("b",null,"舊"),ExpertisePlannerTests.Teacher("c",null,new string('文',251))],
            [new("a","b",false),new("a","c",false)]);
        var p=new ExpertisePlanner(new ImportStorageContract()).Build(snapshot,"rules",DateTimeOffset.UnixEpoch);
        var receipt=new ExpertiseReceipt(p.OperationId,snapshot.Request,snapshot.CurrentHash,snapshot.BaselineHash,p.RulesHash,
            DateTimeOffset.UnixEpoch.ToString("O"),1,2,1,1,new Dictionary<string,int>{{"Selected",1},{"Rejected",1}});
        var mapping=new ImportRowMap("source","TVEDB","QC_TEACHER_EXPERTISE","QC_TEACHER_KEY","000000000123",p.Candidates.Single().Key.Token);
        var reports=new ExpertiseReport();var archive=await reports.BuildAsync(p,receipt,[mapping]);
        var folder=Path.Combine(Path.GetTempPath(),"ulist-expertise-unit-"+Guid.NewGuid().ToString("N"));
        try
        {
            await reports.PublishAsync(archive,Convert.ToHexStringLower(SHA256.HashData(archive)),folder);
            using var document=SpreadsheetDocument.Open(Path.Combine(folder,"expertise-diff.xlsx"),false);
            Assert.Empty(new OpenXmlValidator().Validate(document));
            var wb=document.WorkbookPart!;var sheets=wb.Workbook!.Sheets!.Elements<Sheet>().ToArray();
            Assert.Equal(new[]{"Summary","Selected","Excluded","Rejected","Issues"},sheets.Select(s=>s.Name!.Value));
            Assert.All(wb.WorksheetParts.SelectMany(w=>w.Worksheet!.Descendants<Cell>()),c=>{Assert.Equal(CellValues.InlineString,c.DataType!.Value);Assert.Null(c.CellFormula);});
            var rows=sheets.Where(s=>s.Name!.Value is "Selected" or "Excluded" or "Rejected").SelectMany(s=>((WorksheetPart)wb.GetPartById(s.Id!)).Worksheet!.Descendants<Row>().Skip(1)).ToArray();
            Assert.Equal(2,rows.Length);Assert.Contains(rows.SelectMany(r=>r.Elements<Cell>()),c=>c.InnerText=="=1+1");
            Assert.Contains(rows.SelectMany(r=>r.Elements<Cell>()),c=>c.InnerText=="000000000123");
            using var summary=JsonDocument.Parse(File.ReadAllText(Path.Combine(folder,"run-result.json")));
            Assert.True(summary.RootElement.GetProperty("Committed").GetBoolean());
            Assert.Equal(1,summary.RootElement.GetProperty("SourceRows").GetInt32());
            Assert.Equal(2,summary.RootElement.GetProperty("ComparisonPairs").GetInt32());
        }
        finally{if(Directory.Exists(folder))Directory.Delete(folder,true);}
    }
}
