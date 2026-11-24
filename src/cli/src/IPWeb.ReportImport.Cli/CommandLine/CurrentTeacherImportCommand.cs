using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.ReportImport.Cli.Configuration;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Teacher;

namespace IPWeb.ReportImport.Cli.CommandLine;

/// <summary>以單一來源及來源年度匯入教7、教13，保留既有交易與資料列檢查。</summary>
public static class CurrentTeacherImportCommand
{
    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        var allowed = new HashSet<string>(["--source", "--file", "--manifest", "--config", "--target", "--output"]);
        var options = new Dictionary<string, string>();
        if (args.Length < 2 || args[1] != "import") return 64;
        for (var i=2;i<args.Length;i+=2)
            if (i+1>=args.Length || !allowed.Contains(args[i]) || args[i+1].StartsWith("--") || !options.TryAdd(args[i],args[i+1]))
            { error.WriteLine("Unknown, duplicate, or incomplete option."); return 64; }
        if (!new[]{"--source","--file","--manifest","--config","--target"}.All(options.ContainsKey)
            || options["--source"] is not ("tvedb" or "hedb") || options["--target"] is not ("json" or "mssql")
            || (options["--target"]=="json") != options.ContainsKey("--output"))
        { error.WriteLine("Use --source tvedb|hedb --file --manifest --config --target json|mssql; JSON requires --output."); return 64; }
        var target=options["--target"];
        if (!PersistenceTargetPolicy.TryValidate(target=="json"?ReportPersistenceTarget.Json:ReportPersistenceTarget.Mssql,out var issue))
        { output.WriteLine(JsonSerializer.Serialize(new{success=false,issue.Code,issue.Message}));return 2; }
        try
        {
            var promotion=args[0]=="teacher-promotion";
            if (!promotion && args[0]!="teacher-part-time-hourly-fare") throw new InvalidDataException("Unsupported current teacher command.");
            var headers=promotion?TeacherPromotionContractBoundary.Headers:TeacherPartTimeHourlyFareContractBoundary.Headers;
            var workbook=ReadVerified(options["--file"],options["--manifest"],options["--config"],headers);
            var cs=CliSettings.LoadDefault().GetConnectionString("Opendata") ?? throw new InvalidOperationException("Opendata reference connection is required.");
            var factory=new SqlConnectionFactory(cs);
            var universities=new DapperUniversityQueryService(factory);
            var source=options["--source"].ToUpperInvariant();
            var keys=new Dictionary<string,string>();
            foreach(var r in workbook.Rows)
            {
                var id=r.Cells[promotion?1:2];
                if(!keys.ContainsKey(id)) keys[id]=universities.GetUniversityKey(id)?.UNIVERSITY_KEY?.Trim() ?? throw new InvalidDataException($"Unknown school at source row {r.RowNumber}.");
                if(keys[id].Length!=12)throw new InvalidDataException("School key is incomplete.");
            }
            object[] plan;
            int written=0;
            if(promotion)
            {
                var boundary=new TeacherPromotionContractBoundary();
                var input=workbook.Rows.Select(r=>new TeacherPromotionSourceRow(r.RowNumber,r.Cells[0],source,r.Cells[1],r.Cells[3],r.Cells[4],r.Cells[5],r.Cells[6],r.Cells[7],r.Cells[8])).ToArray();
                var rows=boundary.Expand(input).Select(r=>new TeacherPromotionPreparedRow(r,keys[r.UniversityId])).ToArray();
                boundary.ValidatePreparedNaturalKeys(rows);
                plan=rows.Select(r=>(object)new{r.Source.OriginalRowNumber,r.Source.Year,r.Source.DataSource,r.UniversityKey,r.Source.MoeAuthorize,r.Source.PromotionType,r.Source.PromotionStatus,r.Source.Rank,r.Source.Count,Active="N",HaveData="Y",TeacherPromotionSerialKey=1,TrxUserKey="Robot",TrxUserSerialKey=1}).ToArray();
                if(target=="mssql")
                {
                    var result=new SqlTeacherPromotionPersistence(new SqlAccountingDbContextFactory(cs),new DapperSysSequenceService(),new TeacherPromotionTableGateway(),boundary,null,new IPWeb.ReportImport.Cli.Infrastructure.Batch.SqlReportBatchService(IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchCatalog.LoadDefault()),new Dictionary<string,string>{[source]=options["--manifest"]}).Commit(rows);
                    if(result.IgnoredCountDifferences!=0)throw new InvalidDataException("Existing promotion values differ; inspect persisted outcome.");
                    written=result.InsertedRows;
                }
            }
            else
            {
                var periods=workbook.Rows.Select(r=>(Year:r.Cells[0],Semester:r.Cells[1] switch{"上"=>"1","下"=>"2",var s=>s})).Distinct().ToArray();
                if(periods.Length!=1 || !int.TryParse(periods[0].Year,NumberStyles.None,CultureInfo.InvariantCulture,out var year) || year<=0 || periods[0].Semester is not("1" or "2"))throw new InvalidDataException("One valid year/semester is required.");
                var key=new DapperTeacherClassHourReportMasterQuery(factory).GetReportMasterKey(periods[0].Year,periods[0].Semester);
                if(string.IsNullOrWhiteSpace(key))throw new InvalidDataException("Report period is missing.");
                var rows=workbook.Rows.SelectMany(r=>CurrentHourlyFareRows(r,options["--source"],key,keys[r.Cells[2]])).ToArray();
                if(rows.Select(r=>(r.Target.PeriodKey,r.Target.UniversityKey,r.Target.Timings,r.Target.Rank)).Distinct().Count()!=rows.Length)throw new InvalidDataException("Duplicate hourly fare business keys.");
                plan=rows.Select(r=>(object)r.Target).ToArray();
                if(target=="mssql")
                {
                    var result=new SqlTeacherPartTimeHourlyFarePersistence(new SqlAccountingDbContextFactory(cs),new DapperSysSequenceService(),new TeacherPartTimeHourlyFareTableGateway(),null,new IPWeb.ReportImport.Cli.Infrastructure.Batch.SqlReportBatchService(IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchCatalog.LoadDefault()),options["--manifest"]).Commit(rows,new TeacherPartTimeHourlyFareContractBoundary());
                    if(result.ExitCode!=0){output.WriteLine(JsonSerializer.Serialize(result));return result.ExitCode;}
                    written=result.Written;
                }
            }
            if(target=="json")
            {
                using var stream=new FileStream(options["--output"],FileMode.CreateNew);
                JsonSerializer.Serialize(stream,new{schema="ipweb.teacher.current-source-preview.v1",writePlan=new{Rows=plan}},new JsonSerializerOptions{WriteIndented=true});
            }
            output.WriteLine(JsonSerializer.Serialize(new{success=true,sourceRowCount=workbook.Rows.Count,preparedRowCount=plan.Length,committedRowCount=written,target}));return 0;
        }
        catch(Exception ex) when(ex is not OutOfMemoryException)
        { output.WriteLine(JsonSerializer.Serialize(new{success=false,code="CurrentTeacherImportFailed",message=ex.Message}));return 2; }
    }

    public static SourceWorkbook ReadVerified(string file,string manifest,string config,string[] headers)
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(manifest));var m=doc.RootElement;
        if (m.TryGetProperty("validationReportPath", out _))
        {
            var verified = Infrastructure.Normalization.NormalizedWorkbookProvenance.Verify(file, manifest, config, "teacher", headers);
            return new SourceWorkbook(verified.OriginalPath, verified.OutputSheet, verified.Headers,
                verified.Rows.Select(row =>
                {
                    var original = row.OriginalRows.Single();
                    return new WorksheetRow(original.RowNumber, row.Cells)
                    {
                        OriginalSourcePath = verified.OriginalPath, OriginalSourceSheet = verified.OriginalSheet,
                        OriginalSourceSha256 = m.GetProperty("sourceSha256").GetString(),
                        OriginalSourceRowNumber = original.RowNumber, OriginalSourceCells = original.Cells
                    };
                }).ToArray(), manifest);
        }
        var source=m.GetProperty("sourcePath").GetString()!;var sheet=m.GetProperty("sourceSheet").GetString()!;
        string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
        if(!Path.IsPathFullyQualified(source)||Path.GetFullPath(source)==Path.GetFullPath(file)
            ||m.GetProperty("schema").GetString()!="ipweb.teacher.normalized-sheet.v1"
            ||!Hash(source).Equals(m.GetProperty("sourceSha256").GetString(),StringComparison.OrdinalIgnoreCase)
            ||!Hash(file).Equals(m.GetProperty("outputSha256").GetString(),StringComparison.OrdinalIgnoreCase)
            ||!Hash(config).Equals(m.GetProperty("configSha256").GetString(),StringComparison.OrdinalIgnoreCase)
            ||Path.GetFullPath(file)!=m.GetProperty("outputPath").GetString())throw new InvalidDataException("Source/config/normalized binding differs.");
        var reader=new TeacherClassHourWorksheetReader();var original=reader.Read(source,sheet);var flat=reader.Read(file,sheet);
        if(!original.Headers.SequenceEqual(headers)||!flat.Headers.SequenceEqual(headers)||original.Rows.Count!=flat.Rows.Count
            ||flat.Rows.Count!=m.GetProperty("dataRowCount").GetInt32() ||flat.Rows.Count==0)throw new InvalidDataException("Header/row-count binding differs.");
        for(var i=0;i<flat.Rows.Count;i++)
            if(original.Rows[i].RowNumber!=i+2||flat.Rows[i].RowNumber!=i+2||flat.Rows[i].Cells.Count!=headers.Length||!original.Rows[i].Cells.SequenceEqual(flat.Rows[i].Cells))throw new InvalidDataException($"Original source cells differ at row {i+2}.");
        return flat;
    }

    public static IEnumerable<TeacherPartTimeHourlyFareProcessRow> CurrentHourlyFareRows(WorksheetRow row,string source,string period,string university)
    {
        var c=row.Cells;if(c.Count!=11)throw new InvalidDataException("Expected eleven hourly fare columns.");
        var timing=c[4] switch{"日間"=>"Day","夜間"=>"Night",_=>throw new InvalidDataException("Invalid teaching time.")};
        var same=c[5] switch{"是-相同" or "是"=>"Y","否-不同" or "否"=>"N","-"=>"-",_=>throw new InvalidDataException("Invalid same-as-public flag.")};
        var date=c[6].Split('/');
        if(date.Length!=3||!int.TryParse(date[0],out var y)||!int.TryParse(date[1],out var m)||!int.TryParse(date[2],out var d)||y<=0)throw new InvalidDataException("Invalid ROC date.");
        _=new DateTime(y<1912?y+1911:y,m,d);
        var roc=(y>=1912?y-1911:y).ToString(CultureInfo.InvariantCulture)+"/"+m.ToString("00")+"/"+d.ToString("00");
        string[] ranks=["Prof.","A.P.","Asst.Prof.","lecturer"];
        for(var i=0;i<4;i++)
        {
            if(!int.TryParse(c[7+i],NumberStyles.None,CultureInfo.InvariantCulture,out var amount))throw new InvalidDataException($"Invalid salary at source row {row.RowNumber}.");
            yield return new(new(source,row.RowNumber,c),new(period,source.ToUpperInvariant(),c[2],university,timing,same,roc,ranks[i],amount,"Y","N",1),"ready","");
        }
    }
}
