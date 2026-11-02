using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Application;
namespace IPWeb.Ulist.Infrastructure;

public sealed class MaterialReport
{
    private static readonly HashSet<string> Names=["teacher-material.xlsx","run-result.json","snapshot.json","material-receipt.json","material-row-map.jsonl","teacher-material.xlsx.sha256"];
    public Task<byte[]> BuildAsync(MaterialPlan plan,MaterialReceipt? receipt,IReadOnlyList<ImportRowMap> mappings,CancellationToken ct=default)
    {
        ct.ThrowIfCancellationRequested();
        var root=Path.Combine(Path.GetTempPath(),"ulist-material-report-"+Guid.NewGuid().ToString("N"));
        if(OperatingSystem.IsWindows())Directory.CreateDirectory(root);else Directory.CreateDirectory(root,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        try
        {
            var snapshot=plan.Snapshot;
            var summary=new {SchemaVersion="ulist.material-result.v1",plan.OperationId,Committed=receipt is not null,Mode=receipt is null?"preview":"commit",
                snapshot.Request,snapshot.ContentHash,plan.RulesHash,snapshot.Collation,snapshot.Providers,
                SourceRows=snapshot.Rows.Select(r=>r.SourceRowId).Distinct().Count(),Projections=snapshot.Rows.Count,QueryRows=plan.Candidates.Count,Issues=plan.Issues.Count,
                Dispositions=plan.Results.GroupBy(r=>r.Status).ToDictionary(g=>g.Key,g=>g.Count())};
            void Json(string name,object? value){using var stream=File.Create(Path.Combine(root,name));JsonSerializer.Serialize(stream,value);}
            Json("run-result.json",summary);Json("snapshot.json",snapshot);Json("material-receipt.json",receipt);
            using(var writer=new StreamWriter(Path.Combine(root,"material-row-map.jsonl")))foreach(var m in mappings)writer.WriteLine(JsonSerializer.Serialize(m));
            var excel=Path.Combine(root,"teacher-material.xlsx");
            using(var document=SpreadsheetDocument.Create(excel,SpreadsheetDocumentType.Workbook))
            {
                var workbook=document.AddWorkbookPart();workbook.Workbook=new Workbook(new Sheets());var sheets=workbook.Workbook.Sheets!;uint sheetId=0;
                void Sheet(string name,string[] headers,IEnumerable<string?[]> rows)
                {
                    var part=workbook.AddNewPart<WorksheetPart>();sheets.Append(new Sheet{Name=name,Id=workbook.GetIdOfPart(part),SheetId=++sheetId});
                    using var w=OpenXmlWriter.Create(part);w.WriteStartElement(new Worksheet());w.WriteStartElement(new SheetData());uint index=0;
                    foreach(var values in new[]{headers}.Concat(rows))
                    {
                        if(++index>1_048_576)throw new InvalidOperationException("MaterialReportRowLimit");
                        w.WriteStartElement(new Row{RowIndex=index});
                        foreach(var value in values)
                        {
                            if(value?.Length>32767)throw new InvalidOperationException("MaterialReportCellLimit");
                            w.WriteElement(new Cell{DataType=CellValues.InlineString,InlineString=new InlineString(new Text(value??""){Space=SpaceProcessingModeValues.Preserve})});
                        }
                        w.WriteEndElement();
                    }
                    w.WriteEndElement();w.WriteEndElement();
                }
                Sheet("Summary",["項目","值"],new string?[][]{["操作",plan.OperationId],["已提交",receipt is null?"false":"true"],
                    ["來源筆數",summary.SourceRows.ToString(CultureInfo.InvariantCulture)],["投影數",plan.Results.Count.ToString(CultureInfo.InvariantCulture)],
                    ["查詢候選",plan.Candidates.Count.ToString(CultureInfo.InvariantCulture)],["問題",plan.Issues.Count.ToString(CultureInfo.InvariantCulture)],["快照hash",snapshot.ContentHash]});
                var rows=snapshot.Rows.ToDictionary(r=>r.Id);var keys=mappings.ToDictionary(m=>m.Token,m=>m.TargetKey);
                string?[] Row(MaterialDisposition d)
                {
                    var r=rows[d.Id];
                    return new[]{r.Id,r.SourceRowId,r.Provider,r.Facts.Path,d.Status,d.Reason,keys.GetValueOrDefault(r.Id)}.Concat(TeacherMaterialPlanner.TextColumns.Select(c=>r.Fields.GetValueOrDefault(c))).ToArray();
                }
                string[] headers=["投影識別","來源列識別碼","來源單位","路徑","結果","原因","查詢資料鍵",..TeacherMaterialPlanner.TextColumns];
                foreach(var status in new[]{"Selected","Excluded","Rejected"})Sheet(status,headers,plan.Results.Where(r=>r.Status==status).Select(Row));
                Sheet("Issues",["來源列識別碼","投影識別","欄位","規則","說明"],plan.Issues.Select(i=>new[]{i.SourceRowId,i.CheckId,i.Column,i.Code,i.Message}));
                workbook.Workbook.Save();
            }
            File.WriteAllText(Path.Combine(root,"teacher-material.xlsx.sha256"),Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(excel)))+"\n");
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
