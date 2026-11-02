using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Application;
namespace IPWeb.Ulist.Infrastructure;

public sealed class ExpertiseReport
{
    private static readonly HashSet<string> Names=["expertise-diff.xlsx","run-result.json","snapshot.json","qc-receipt.json","qc-row-map.jsonl","expertise-diff.xlsx.sha256"];
    public Task<byte[]> BuildAsync(ExpertisePlan plan,ExpertiseReceipt? receipt,IReadOnlyList<ImportRowMap> mappings,CancellationToken ct=default)
    {
        ct.ThrowIfCancellationRequested();
        var root=Path.Combine(Path.GetTempPath(),"ulist-expertise-report-"+Guid.NewGuid().ToString("N"));
        if(OperatingSystem.IsWindows())Directory.CreateDirectory(root);else Directory.CreateDirectory(root,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        try
        {
            var snapshot=plan.Snapshot;
            var summary=new {SchemaVersion="ulist.expertise-result.v1",plan.OperationId,Committed=receipt is not null,Mode=receipt is null?"report":"commit",
                snapshot.Request,snapshot.CurrentHash,snapshot.BaselineHash,plan.RulesHash,snapshot.Collation,snapshot.PublishedSchools,
                SourceRows=snapshot.Current.Select(r=>r.SourceRowId).Distinct().Count(),CurrentProjections=snapshot.Current.Count,
                HistoricalRows=snapshot.Baseline.Count,ComparisonPairs=plan.Results.Count,QcRows=plan.Candidates.Count,Issues=plan.Issues.Count,
                Dispositions=plan.Results.GroupBy(r=>r.Status).ToDictionary(g=>g.Key,g=>g.Count())};
            void Json(string file,object? value){using var stream=File.Create(Path.Combine(root,file));JsonSerializer.Serialize(stream,value);}
            Json("run-result.json",summary);Json("snapshot.json",snapshot);Json("qc-receipt.json",receipt);
            using(var writer=new StreamWriter(Path.Combine(root,"qc-row-map.jsonl")))foreach(var m in mappings)writer.WriteLine(JsonSerializer.Serialize(m));
            var excel=Path.Combine(root,"expertise-diff.xlsx");
            using(var document=SpreadsheetDocument.Create(excel,SpreadsheetDocumentType.Workbook))
            {
                var workbook=document.AddWorkbookPart();workbook.Workbook=new Workbook(new Sheets());var sheets=workbook.Workbook.Sheets!;uint sheetId=0;
                void Sheet(string name,string[] headers,IEnumerable<string?[]> rows)
                {
                    var part=workbook.AddNewPart<WorksheetPart>();sheets.Append(new Sheet{Name=name,Id=workbook.GetIdOfPart(part),SheetId=++sheetId});
                    using var w=OpenXmlWriter.Create(part);w.WriteStartElement(new Worksheet());w.WriteStartElement(new SheetData());uint index=0;
                    foreach(var values in new[]{headers}.Concat(rows))
                    {
                        if(++index>1_048_576)throw new InvalidOperationException("ExpertiseReportRowLimit");
                        w.WriteStartElement(new Row{RowIndex=index});
                        foreach(var value in values)
                        {
                            if(value?.Length>32767)throw new InvalidOperationException("ExpertiseReportCellLimit");
                            w.WriteElement(new Cell{DataType=CellValues.InlineString,InlineString=new InlineString(new Text(value??""){Space=SpaceProcessingModeValues.Preserve})});
                        }
                        w.WriteEndElement();
                    }
                    w.WriteEndElement();w.WriteEndElement();
                }
                Sheet("Summary",["項目","值"],new string?[][]{["操作",plan.OperationId],["已提交",receipt is null?"false":"true"],
                    ["來源筆數",summary.SourceRows.ToString(CultureInfo.InvariantCulture)],["比較組合",plan.Results.Count.ToString(CultureInfo.InvariantCulture)],
                    ["QC候選",plan.Candidates.Count.ToString(CultureInfo.InvariantCulture)],["問題",plan.Issues.Count.ToString(CultureInfo.InvariantCulture)],
                    ["本期hash",snapshot.CurrentHash],["公開基準hash",snapshot.BaselineHash]});
                var current=snapshot.Current.ToDictionary(r=>r.Id);var baseline=snapshot.Baseline.ToDictionary(r=>r.Id);
                var keys=mappings.ToDictionary(m=>m.Token,m=>m.TargetKey);
                string?[] Row(ExpertiseDisposition result)
                {
                    var c=current[result.CurrentId];var b=result.BaselineId is null?null:baseline[result.BaselineId];
                    return [result.PairId,c.SourceRowId,c.Provider,c.Path,c.UniversityCode,c.UniversityName,c.Unit,c.TeacherKey,c.Name,c.Expertise,
                        b?.TeacherKey,b?.Id,b?.Unit,b?.Expertise,result.Status,result.Reason,keys.GetValueOrDefault(result.PairId)];
                }
                string[] header=["比較組合識別","來源列識別碼","來源單位","路徑","學校代碼","學校名稱","本期單位","本期教師鍵","教師姓名","本期專長",
                    "歷史教師鍵","歷史投影識別","歷史單位","歷史專長","結果","原因","QC鍵"];
                foreach(var status in new[]{"Selected","Excluded","Rejected"})Sheet(status,header,plan.Results.Where(r=>r.Status==status).Select(Row));
                Sheet("Issues",["來源列識別碼","比較組合識別","欄位","規則","說明"],plan.Issues.Select(i=>new[]{i.SourceRowId,i.CheckId,i.Column,i.Code,i.Message}));
                workbook.Workbook.Save();
            }
            File.WriteAllText(Path.Combine(root,"expertise-diff.xlsx.sha256"),Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(excel)))+"\n");
            using var bytes=new MemoryStream();
            using(var zip=new ZipArchive(bytes,ZipArchiveMode.Create,true))foreach(var name in Names.Order(StringComparer.Ordinal))
            {ct.ThrowIfCancellationRequested();zip.CreateEntryFromFile(Path.Combine(root,name),name,CompressionLevel.Optimal);}
            return Task.FromResult(bytes.ToArray());
        }
        finally{Directory.Delete(root,true);}
    }
    public Task PublishAsync(byte[] archive,string hash,string destination,CancellationToken ct=default)
        =>ResultArchivePublisher.PublishAsync(archive,hash,destination,Names,ct);
}
