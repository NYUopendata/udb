using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Validation;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Domain.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;
public sealed class ReviewWorkbookTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"review-workbook-"+Guid.NewGuid().ToString("N"));
    public ReviewWorkbookTests()=>Directory.CreateDirectory(root);
    public void Dispose()=>Directory.Delete(root,true);
    private static ReviewExportSnapshot Snapshot(string text="=1+1")
    {
        var row=new ReviewCase(1,"batch","HEDB","SYS_B_TEACHER",115,"first","p115","u1","t1","合成姓名",null,"合成學校","舊專長",text,"Y","N",UnitName:"=HYPERLINK(\"https://invalid\")",UniversityCode:"001");
        var settings=new ReviewSettings(1,new("choice","test"),new("per-option","test"),new());
        var rules=new ReviewRules(1,"合成規則",new Dictionary<string,string>{{"A","無誤"}},new Dictionary<string,string>{{"A","無誤"},{"REVIEW","複核"}});
        var prepared=ReviewPreparation.Prepare(new(115,"first","all",["batch"],1),[row],settings,rules);
        var run=new StoredReviewRun(Guid.NewGuid(),"Prepared",prepared,[new(1,1,"pending","pending",new byte[8])]);
        return new(run,[new(1,new(1,null,[],[]),null,null,true,new byte[8])]);
    }
    [Fact]
    public void WorkbookHasCanonicalColumnsAndFormulaTextAndValidOpenXml()
    {
        using var stream=new MemoryStream();new ReviewWorkbook().Build(stream,Snapshot());stream.Position=0;
        using var doc=SpreadsheetDocument.Open(stream,false);
        Assert.Empty(new OpenXmlValidator().Validate(doc));
        var sheets=doc.WorkbookPart!.Workbook!.Sheets!.Elements<Sheet>().ToArray();
        Assert.Equal(new[]{"正式檢核","逐選項備註","閱讀說明","執行摘要"},sheets.Select(s=>s.Name!.Value));
        var sheet=((WorksheetPart)doc.WorkbookPart.GetPartById(sheets[0].Id!)).Worksheet!;
        var rows=sheet.Descendants<Row>().ToArray();
        Assert.Equal(ReviewReportRow.Headers,rows[1].Elements<Cell>().Select(x=>x.InnerText));
        var cells=rows[2].Elements<Cell>().ToArray();Assert.Equal("001",cells[3].InnerText);Assert.Equal("=1+1",cells[7].InnerText);
        Assert.All(cells,c=>{Assert.Null(c.CellFormula);Assert.Equal(c==cells[1]?CellValues.Number:CellValues.InlineString,c.DataType!.Value);Assert.Equal(4u,c.StyleIndex!.Value);});
        Assert.Equal("",cells[15].InnerText);Assert.Equal("",cells[16].InnerText);
        Assert.Equal("G3",sheet.Descendants<Pane>().Single().TopLeftCell!.Value);Assert.Equal("A2:S3",sheet.GetFirstChild<AutoFilter>()!.Reference!.Value);
    }
    [Fact]
    public async Task ExistingManualWorkbookRequiresExplicitOverwriteAndExactBackup()
    {
        var path=Path.Combine(root,"review.xlsx");byte[] original=[1,2,3,4,5];await File.WriteAllBytesAsync(path,original);
        var writer=new ReviewWorkbook();
        await Assert.ThrowsAsync<ReviewExportConflictException>(()=>writer.PublishAsync(Snapshot(),path,false));Assert.Equal(original,await File.ReadAllBytesAsync(path));
        var receipt=await writer.PublishAsync(Snapshot(),path,true);
        Assert.True(receipt.Replaced);Assert.Equal(original,await File.ReadAllBytesAsync(Path.Combine(root,receipt.Backup!)));
        using var doc=SpreadsheetDocument.Open(path,false);Assert.Empty(new OpenXmlValidator().Validate(doc));
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task InvalidExcelTextNeverReplacesOriginalOrLeavesTemporaryFile(bool oversized)
    {
        var path=Path.Combine(root,"review.xlsx");await File.WriteAllTextAsync(path,"manual data");
        var text=oversized?new string('文',32768):"text\u0001";
        await Assert.ThrowsAnyAsync<Exception>(()=>new ReviewWorkbook().PublishAsync(Snapshot(text),path,true));
        Assert.Equal("manual data",await File.ReadAllTextAsync(path));Assert.Single(Directory.GetFiles(root));
    }
    [Fact]
    public async Task ConcurrentExportsWithoutOverwritePublishExactlyOnce()
    {
        var path=Path.Combine(root,"race.xlsx");var snapshot=Snapshot();
        async Task<bool> Publish()
        {
            try{await new ReviewWorkbook().PublishAsync(snapshot,path,false);return true;}
            catch(ReviewExportConflictException){return false;}
        }
        var results=await Task.WhenAll(Enumerable.Range(0,12).Select(_=>Task.Run(Publish)));
        Assert.Single(results,x=>x);Assert.Single(Directory.GetFiles(root));
        using var doc=SpreadsheetDocument.Open(path,false);Assert.Empty(new OpenXmlValidator().Validate(doc));
    }

    [Fact]
    public void MultipleOptionRemarksRemainSeparateRows()
    {
        var snapshot=Snapshot(new string('文',36));var current=snapshot.Results[0];
        var items=new[]{new OptionRemark("D",new("ok","第一項",true,false,[])),new OptionRemark("K",new("ok","第二項",true,false,[]))};
        var aggregate=new RemarkAggregate("case-000001","ok",items,"D：第一項\nK：第二項",true,false,[],"","",0,"");
        var state=current with{Classification=new("ok",["D","K"],new Dictionary<string,double>(),null,null,"",LengthCheck:ExpertiseReviewRules.CheckLength(new string('文',36))),RemarkAggregate=aggregate};
        using var stream=new MemoryStream();new ReviewWorkbook().Build(stream,snapshot with{Results=[state]});stream.Position=0;
        using var doc=SpreadsheetDocument.Open(stream,false);
        var book=doc.WorkbookPart!;var sheet=book.Workbook!.Sheets!.Elements<Sheet>().Single(x=>x.Name=="逐選項備註");
        var rows=((WorksheetPart)book.GetPartById(sheet.Id!)).Worksheet!.Descendants<Row>().Skip(1).ToArray();
        Assert.Equal(2,rows.Length);Assert.Equal(new[]{"D","K"},rows.Select(x=>x.Elements<Cell>().ElementAt(1).InnerText));
        Assert.Equal(new[]{"第一項","第二項"},rows.Select(x=>x.Elements<Cell>().ElementAt(3).InnerText));
        Assert.Equal("FFFFF2CC",book.WorkbookStylesPart!.Stylesheet!.Fills!.Elements<Fill>().ElementAt(5).PatternFill!.ForegroundColor!.Rgb!.Value);
    }

}
