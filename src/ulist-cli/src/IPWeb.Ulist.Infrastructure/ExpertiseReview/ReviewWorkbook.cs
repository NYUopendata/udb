using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Application.ExpertiseReview;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed class ReviewExportConflictException() : Exception("ExpertiseReview.ExportExists");
public sealed record ReviewExportReceipt(string Sha256,int Cases,bool Replaced,string? Backup);
public sealed class ReviewWorkbook
{
    public void Build(Stream stream,StoredLegacyPythonImport snapshot)=>Build(stream,LegacyPythonReviewPresentation.Workbook(snapshot));
    public Task<ReviewExportReceipt> PublishAsync(StoredLegacyPythonImport snapshot,string path,bool overwrite,CancellationToken ct=default)
        =>PublishAsync(s=>Build(s,snapshot),snapshot.Results.Count,path,overwrite,ct);
    public void Build(Stream stream,ReviewExportSnapshot snapshot)
    {
        var run=snapshot.Run;var states=snapshot.Results.ToDictionary(x=>x.ResultId);
        var settings=ReviewPreparation.ParseSettings(run.Snapshot.SettingsJson);
        var rules=JsonSerializer.Deserialize<ReviewRules>(run.Snapshot.RulesJson,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase})!;
        var frozen=run.Snapshot.Cases.ToDictionary(x=>x.Source.QcRptSeq);
        if(states.Count!=run.Results.Count||run.Results.Any(x=>!states.ContainsKey(x.ResultId)))throw new InvalidDataException("ExpertiseReview.ExportSnapshotMismatch");
        var cases=run.Results.Select(row=>
        {
            var item=frozen[row.QcRptSeq];var state=states[row.ResultId];
            return new ReviewWorkbookCase(item.CaseId,ReviewReportRow.Create(item,item.Source.UnitName,item.Source.UniversityCode,
                state.Classification,state.RemarkAggregate,rules.Options),state.RemarkAggregate);
        }).ToArray();
        Build(stream,new ReviewWorkbookData(run.RunId,run.Snapshot.RunKey,cases,
            settings.Decision.Method+" / "+settings.Decision.Model,settings.Remarks.Method+" / "+settings.Remarks.Model,
            "以RUN凍結案件與原文為準，未讀取歷史人工答案。舊快照未凍結單位或學校代碼時留空，不查現況補值。",[]));
    }
    private static void Build(Stream stream,ReviewWorkbookData data)
    {
        using var doc=SpreadsheetDocument.Create(stream,SpreadsheetDocumentType.Workbook,true);
        var book=doc.AddWorkbookPart();book.Workbook=new Workbook(new Sheets());
        var styles=book.AddNewPart<WorkbookStylesPart>();
        styles.Stylesheet=new Stylesheet(new Fonts(new Font(),new Font(new Bold(),new Color{Rgb="FFFFFFFF"})),
            new Fills(new Fill(new PatternFill{PatternType=PatternValues.None}),new Fill(new PatternFill{PatternType=PatternValues.Gray125}),
                Fill("475569"),Fill("1D4ED8"),Fill("047857"),Fill("FFF2CC")),new Borders(new Border()),
            new CellStyleFormats(new CellFormat()),new CellFormats(Style(0,0),Style(1,2),Style(1,3),Style(1,4),Style(0,5)));
        uint sheetId=0;
        void Sheet(string name,IEnumerable<(IReadOnlyList<string> Values,uint Style)> rows,bool review=false)
        {
            var part=book.AddNewPart<WorksheetPart>();book.Workbook.Sheets!.Append(new Sheet{Name=name,SheetId=++sheetId,Id=book.GetIdOfPart(part)});
            using var w=OpenXmlWriter.Create(part);w.WriteStartElement(new Worksheet());
            w.WriteElement(new SheetViews(new SheetView(new Pane{State=PaneStateValues.Frozen,HorizontalSplit=review?6:0,VerticalSplit=review?2:1,TopLeftCell=review?"G3":"A2",ActivePane=review?PaneValues.BottomRight:PaneValues.BottomLeft}){WorkbookViewId=0,ShowGridLines=false,ZoomScale=85}));
            if(review)
            {
                double[] widths=[26,10,24,14,24,14,42,42,34,28,60,48,16,16,25,24,40,12,48];
                w.WriteElement(new Columns(widths.Select((width,i)=>new Column{Min=(uint)i+1,Max=(uint)i+1,Width=width,CustomWidth=true})));
            }
            uint rowIndex=0;w.WriteStartElement(new SheetData());
            foreach(var row in rows)
            {
                if(++rowIndex>1048576)throw new InvalidDataException("ExpertiseReview.ExcelRowLimit");
                w.WriteStartElement(new Row{RowIndex=rowIndex,Height=review?(rowIndex==1?28:rowIndex==2?32:90):null,CustomHeight=review});
                for(var i=0;i<row.Values.Count;i++)
                {
                    var text=row.Values[i];if(text.Length>32767)throw new InvalidDataException("ExpertiseReview.ExcelCellLimit");XmlConvert.VerifyXmlChars(text);
                    var style=review&&rowIndex<=2?(uint)(i<8?1:i<15?2:3):row.Style;
                    var cell=new Cell{CellReference=Column(i+1)+rowIndex,StyleIndex=style};
                    if(review&&rowIndex>=3&&i==1){cell.DataType=CellValues.Number;cell.CellValue=new CellValue(text);}
                    else{cell.DataType=CellValues.InlineString;cell.InlineString=new InlineString(new Text(text){Space=SpaceProcessingModeValues.Preserve});}
                    w.WriteElement(cell);
                }
                w.WriteEndElement();
            }
            w.WriteEndElement();
            if(review)
            {
                w.WriteElement(new AutoFilter{Reference="A2:S"+Math.Max(2,rowIndex)});
                w.WriteElement(new MergeCells(new MergeCell{Reference="A1:H1"},new MergeCell{Reference="I1:O1"},new MergeCell{Reference="P1:S1"}));
            }
            w.WriteEndElement();
        }
        IEnumerable<(IReadOnlyList<string>,uint)> Rows()
        {
            var groups=Enumerable.Repeat("",19).ToArray();groups[0]="中立資料";groups[8]="AI處理";groups[15]="人工處理";
            yield return(groups,1);yield return(ReviewReportRow.Headers,1);
            foreach(var item in data.Cases)
                yield return(item.Row.Values,item.Row.NeedsReview?4u:0u);
        }
        Sheet("正式檢核",Rows(),true);
        IEnumerable<(IReadOnlyList<string>,uint)> Options()
        {
            yield return(new[]{"案例","選項","狀態","備註","支持分類","需人工確認","引用原文"},1);
            foreach(var row in data.Cases)foreach(var item in row.Remark?.Items??[])
                yield return(new[]{row.CaseId,item.Code,item.Result.Status,item.Result.Note,item.Result.CategorySupported?.ToString()??"未判定",
                    item.Result.NeedsReview.ToString(),string.Join("；",item.Result.Evidence.Select(x=>x.Field+"：「"+x.Quote+"」"))},item.Result.NeedsReview||item.Result.Status!="ok"?4u:0u);
        }
        Sheet("逐選項備註",Options());
        Sheet("閱讀說明",new (IReadOnlyList<string>,uint)[]{(new[]{"項目","說明"},1),
            (new[]{"資料範圍",data.ScopeNote},0),
            (new[]{"人工處理","人工分類與備註留空，供本次後續覆核填寫；既有檔案僅在明示覆寫且備份後替換。"},0),
            (new[]{"字數規則","沿用Python基準：ASCII英文字母0.5，其餘Unicode碼點1；超過35加入K。報表保留基準標示文字。"},0),
            (new[]{"機率","選項機率不是已校準正確率；predicate獨立機率不要求加總為1。"},0)});
        Sheet("執行摘要",new (IReadOnlyList<string>,uint)[]{(new[]{"項目","值"},1),(new[]{"RUN_ID",data.RunId.ToString()},0),
            (new[]{"RUN_KEY",data.RunKey},0),(new[]{"案例數",data.Cases.Count.ToString(CultureInfo.InvariantCulture)},0),
            (new[]{"分類方法／模型",data.Decision},0),(new[]{"備註方法／模型",data.Remarks},0)}.Concat(data.ExtraSummary.Select(x=>((IReadOnlyList<string>)new[]{x.Key,x.Value},0u))));
        book.Workbook.Save();
    }
    private static Fill Fill(string rgb)=>new(new PatternFill(new ForegroundColor{Rgb="FF"+rgb}){PatternType=PatternValues.Solid});
    private static CellFormat Style(uint font,uint fill)=>new(new Alignment{Vertical=VerticalAlignmentValues.Top,WrapText=true}){FontId=font,FillId=fill,BorderId=0,ApplyFill=true,ApplyFont=true,ApplyAlignment=true};
    private static string Column(int n){var s="";while(n>0){n--;s=(char)('A'+n%26)+s;n/=26;}return s;}
    public Task<ReviewExportReceipt> PublishAsync(ReviewExportSnapshot snapshot,string path,bool overwrite,CancellationToken ct=default)
        =>PublishAsync(s=>Build(s,snapshot),snapshot.Results.Count,path,overwrite,ct);
    private static async Task<ReviewExportReceipt> PublishAsync(Action<Stream> build,int count,string path,bool overwrite,CancellationToken ct)
    {
        path=Path.GetFullPath(path);var directory=Path.GetDirectoryName(path)!;
        if(!Directory.Exists(directory)||Directory.Exists(path))throw new ArgumentException("ExpertiseReview.ExportPathInvalid");
        if(File.Exists(path)&&!overwrite)throw new ReviewExportConflictException();
        var temp=Path.Combine(directory,".review-"+Guid.NewGuid().ToString("N")+".tmp");string? backup=null;
        try
        {
            await using(var stream=PrivateFile(temp)){build(stream);await stream.FlushAsync(ct);stream.Flush(true);}
            var hash=Convert.ToHexStringLower(SHA256.HashData(await File.ReadAllBytesAsync(temp,ct)));
            if(File.Exists(path))
            {
                if(!overwrite)throw new ReviewExportConflictException();
                if(new FileInfo(path).LinkTarget is not null)throw new ArgumentException("ExpertiseReview.ExportLinkRejected");
                await using var original=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.None);
                backup=path+".backup-"+Guid.NewGuid().ToString("N");
                await using(var copy=PrivateFile(backup)){await original.CopyToAsync(copy,ct);await copy.FlushAsync(ct);copy.Flush(true);}
            }
            ct.ThrowIfCancellationRequested();
            if(backup is not null)File.Move(temp,path,true);
            else
            {
                try{ReviewFilePublication.PublishNew(temp,path);}
                catch(IOException) when(File.Exists(path)){throw new ReviewExportConflictException();}
            }
            return new(hash,count,backup is not null,backup is null?null:Path.GetFileName(backup));
        }
        finally{if(File.Exists(temp))File.Delete(temp);}
    }
    private static FileStream PrivateFile(string path)
    {
        var options=new FileStreamOptions{Mode=FileMode.CreateNew,Access=FileAccess.ReadWrite,Share=FileShare.None};
        if(!OperatingSystem.IsWindows())options.UnixCreateMode=UnixFileMode.UserRead|UnixFileMode.UserWrite;
        return new(path,options);
    }
}
