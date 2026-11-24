using System.Collections.Immutable;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IP.Report.Domain.Shared;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Research;

namespace IPWeb.ReportImport.Cli.Research;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class TeacherResearchSponsorReadSourceStage(IUniversityQueryService universities, AccountingSeedPipelineContext context)
    : IReadSourceStage<ImportRequest, TeacherResearchSponsorSource>
{
    public ErrorCollection<TeacherResearchSponsorSource> Execute(ImportRequest input)
        => AccountingSeedStageExecution.Execute("ReadSource", Core, input, context, _ => 1, x => x.Rows.Length, x => context.SetSourceRowCount(x.Rows.Length));
    private TeacherResearchSponsorSource Core(ImportRequest input)
    {
        if(input.Target==ReportPersistenceTarget.Mssql && input.DryRun) throw Failure("DryRunTargetConflict","Dry-run cannot write MSSQL.");
        if(input.Target==ReportPersistenceTarget.Json)
        {
            if(string.IsNullOrWhiteSpace(input.OutputPath)) throw Failure("MissingOutputPath","JSON output path is required.");
            if(File.Exists(input.OutputPath)||Directory.Exists(input.OutputPath)||new FileInfo(input.OutputPath).LinkTarget is not null)
                throw Failure("OutputInputCollision","Output must be a new file.");
        }
        string original;
        Infrastructure.Normalization.VerifiedNormalizedWorkbook? verified = null;
        try
        {
            using var manifest=JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
            var root=manifest.RootElement;original=root.GetProperty("sourcePath").GetString() ?? "";
            if (root.TryGetProperty("validationReportPath", out _) && root.TryGetProperty("configId", out var profile) && profile.GetString() is "teacher-research-sponsor-current" or "research-5-tvedb" or "research-5-hedb")
                verified = Infrastructure.Normalization.NormalizedWorkbookProvenance.Verify(input.FilePath, input.SourceManifestPath!, null, "research");
            if(!Path.IsPathFullyQualified(original)||!Matches(original,root.GetProperty("sourceSha256").GetString())||
                !Matches(input.FilePath,root.GetProperty("outputSha256").GetString())) throw new InvalidDataException();
        }
        catch(Exception ex) when(ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException or JsonException or KeyNotFoundException or InvalidOperationException)
        { throw Failure("InvalidSourceManifest","Original and normalized files must match manifest hashes."); }
        if (verified is not null)
        {
            if (input.SheetName is not null && input.SheetName != verified.OutputSheet) throw Failure("SheetNotFound", "Normalized sheet differs.");
            var currentRows = verified.Rows.Select(row => new TeacherResearchSponsorSourceRow(row.OriginalRows.Single().RowNumber, row.Cells.ToImmutableArray())).ToImmutableArray();
            var currentKeys = ImmutableDictionary.CreateBuilder<string, string?>(StringComparer.Ordinal);
            var schoolColumn = verified.Headers.ToList().IndexOf("學校代碼");
            if (schoolColumn >= 0)
                foreach (var row in currentRows)
                {
                    var code = UniversityCode.FromText(row.Cells[schoolColumn]).Value;
                    if (currentKeys.ContainsKey(code)) continue;
                    try { currentKeys.Add(code, universities.GetUniversityKeyByNormalizedId(code)?.UNIVERSITY_KEY); }
                    catch (InvalidOperationException ex) when (ex.Message.Contains("more than one", StringComparison.OrdinalIgnoreCase))
                    { throw new AccountingImportException([new("UniversityLookupAmbiguous", $"學校 {code} 有多個有效來源key。", row.RowNumber, "學校代碼")]); }
                    catch (Exception ex) when (ex is not OutOfMemoryException) { throw Failure("UniversityLookupUnavailable", "University reference lookup failed."); }
                }
            return new(verified.OriginalPath, verified.Headers.ToImmutableArray(), currentRows, currentKeys.ToImmutable());
        }
        using var doc=SpreadsheetDocument.Open(input.FilePath,false);
        var book=doc.WorkbookPart ?? throw Failure("InvalidWorkbook","Workbook part missing.");
        var selected=book.Workbook?.Sheets?.Elements<Sheet>().FirstOrDefault(s=>input.SheetName is null||s.Name?.Value==input.SheetName);
        if(selected?.Id?.Value is null) throw Failure("SheetNotFound","Worksheet not found.");
        var sheet=(WorksheetPart)book.GetPartById(selected.Id.Value);
        var worksheet=sheet.Worksheet ?? throw Failure("InvalidWorkbook","Worksheet part missing.");
        if(worksheet.Descendants<MergeCell>().Any()) throw Failure("UnsupportedCellRepresentation","Merged cells require a reviewed source profile.");
        var physical=worksheet.Descendants<Row>().ToArray();
        if(physical.Length==0) throw Failure("InvalidHeaders","Header is missing.");
        var shared=book.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().Select(x=>x.InnerText).ToArray() ?? [];
        var headers=Cells(book,physical[0],shared);
        using var originalDocument=SpreadsheetDocument.Open(original,false);
        var originalBook=originalDocument.WorkbookPart ?? throw Failure("InvalidWorkbook","Original workbook part missing.");
        var originalSheet=originalBook.Workbook?.Sheets?.Elements<Sheet>().SingleOrDefault(s=>s.Name?.Value==selected.Name?.Value);
        if(originalSheet?.Id?.Value is null) throw Failure("SourceCellMismatch","Original worksheet does not match normalized worksheet.");
        var originalWorksheet=((WorksheetPart)originalBook.GetPartById(originalSheet.Id.Value)).Worksheet;
        if(originalWorksheet.Descendants<MergeCell>().Any()) throw Failure("UnsupportedCellRepresentation","Original merged cells require a reviewed profile.");
        var originalRows=originalWorksheet.Descendants<Row>().ToArray();
        var originalShared=originalBook.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().Select(x=>x.InnerText).ToArray() ?? [];
        if(originalRows.Length!=physical.Length||!Cells(originalBook,originalRows[0],originalShared).SequenceEqual(headers))
            throw Failure("SourceCellMismatch","Original and normalized row/header coordinates differ.");
        var sourceRows=originalRows.ToDictionary(r=>r.RowIndex?.Value ?? 0);
        var rows=ImmutableArray.CreateBuilder<TeacherResearchSponsorSourceRow>();
        foreach(var row in physical.Skip(1))
        {
            if(row.Elements<Cell>().All(c=>c.CellValue is null&&c.InlineString is null&&c.CellFormula is null)) break;
            if(!sourceRows.TryGetValue(row.RowIndex?.Value ?? 0,out var originalRow)||
                !Cells(book,row,shared).SequenceEqual(Cells(originalBook,originalRow,originalShared)))
                throw Failure("SourceCellMismatch","Original and normalized raw cells differ.");
            var values=Cells(originalBook,originalRow,originalShared,canonicalNumeric:true);
            rows.Add(new(checked((int)(row.RowIndex?.Value ?? 0)),Enumerable.Range(0,Math.Max(values.Length,headers.Length))
                .Select(i=>i<values.Length?values[i]:"").ToImmutableArray()));
        }
        var keys=ImmutableDictionary.CreateBuilder<string,string?>(StringComparer.Ordinal);
        var indices=headers.Select((h,i)=>(h,i)).Where(x=>x.h=="學校代碼").ToArray();
        if(indices.Length==1)
            foreach(var row in rows)
            {
                var code=UniversityCode.FromText(row.Cells[indices[0].i]).Value;
                if(keys.ContainsKey(code)) continue;
                string? key;
                try { key=universities.GetUniversityKeyByNormalizedId(code)?.UNIVERSITY_KEY; }
                catch(InvalidOperationException ex) when(ex.Message.Contains("more than one",StringComparison.OrdinalIgnoreCase))
                { throw new AccountingImportException([new("UniversityLookupAmbiguous",$"學校 {code} 有多個有效來源key。",row.RowNumber,"學校代碼")]); }
                catch(Exception ex) when(ex is not OutOfMemoryException)
                { throw new AccountingImportException([new("UniversityLookupUnavailable",$"學校 {code} 參照查詢失敗。",row.RowNumber,"學校代碼")]); }
                if(string.IsNullOrEmpty(key)) throw new AccountingImportException([new("UniversityNotFound",$"學校 {code} 找不到有效來源key。",row.RowNumber,"學校代碼")]);
                keys.Add(code,key);
            }
        return new(original,headers,rows.ToImmutable(),keys.ToImmutable());
    }
    private static bool Matches(string path,string? expected)
    { using var stream=File.OpenRead(path);return string.Equals(Convert.ToHexString(SHA256.HashData(stream)),expected,StringComparison.OrdinalIgnoreCase); }
    private static ImmutableArray<string> Cells(WorkbookPart book,Row row,string[] shared,bool canonicalNumeric=false)
    {
        var values=new SortedDictionary<int,string>();
        foreach(var cell in row.Elements<Cell>())
        {
            if(cell.CellFormula is not null) throw Failure("UnsupportedCellRepresentation","Formula cells are outside this source profile.");
            var col=0;
            foreach(var ch in (cell.CellReference?.Value ?? "").TakeWhile(char.IsLetter)) col=checked(col*26+char.ToUpperInvariant(ch)-'A'+1);
            if(col==0) throw Failure("InvalidCellReference","Column reference missing.");
            var value=cell.CellValue?.InnerText ?? "";
            if(cell.DataType?.Value==CellValues.SharedString)
                value=shared[int.Parse(value,CultureInfo.InvariantCulture)];
            else if(cell.DataType?.Value==CellValues.InlineString) value=cell.InlineString?.InnerText ?? "";
            else if(cell.DataType is null||cell.DataType.Value==CellValues.Number)
            {
                var format=book.WorkbookStylesPart?.Stylesheet?.CellFormats?.Elements<CellFormat>().ElementAtOrDefault((int)(cell.StyleIndex?.Value ?? 0))?.NumberFormatId?.Value ?? 0;
                if(format is >=14 and <=22 or >=45 and <=47 || format>=164)
                    throw Failure("UnsupportedCellRepresentation","Date or custom numeric formatting requires a reviewed profile.");
                // Only original numeric cells may canonicalize an exact Int32 value.
                if(canonicalNumeric && decimal.TryParse(value,NumberStyles.Float,CultureInfo.InvariantCulture,out var number)
                    && number>=int.MinValue && number<=int.MaxValue && decimal.Truncate(number)==number)
                    value=((int)number).ToString(CultureInfo.InvariantCulture);
            }
            else if(cell.DataType.Value!=CellValues.String) throw Failure("UnsupportedCellRepresentation","Unsupported cell type.");
            if(!values.TryAdd(col-1,value.Trim())) throw Failure("InvalidCellReference","Duplicate column reference.");
        }
        return Enumerable.Range(0,values.Count==0?0:values.Keys.Max()+1).Select(i=>values.GetValueOrDefault(i,"")).ToImmutableArray();
    }
    private static AccountingImportException Failure(string code,string message)=>new([new(code,message,null,null)]);
}


[Stage("Validate")]
public sealed class TeacherResearchSponsorValidateStage(AccountingSeedPipelineContext context) : IValidateStage<TeacherResearchSponsorSource,TeacherResearchSponsorValidated>
{
    public ErrorCollection<TeacherResearchSponsorValidated> Execute(TeacherResearchSponsorSource input)
        => AccountingSeedStageExecution.Execute("Validate",Core,input,context,x=>x.Rows.Length,x=>x.Source.Rows.Length);
    private TeacherResearchSponsorValidated Core(TeacherResearchSponsorSource input)
    {
        string[] expected=["年度","學校代碼","學校名稱","學系代碼","學系名稱","計畫主持人類別","計畫名稱","教育部","科技部","經濟部","勞動部","農委會","其他政府部門","企業資助金額(B)","其他單位資助金額(C)","學校自籌金額(D)"];
        if(input.Headers.Length!=16 || input.Headers.Distinct(StringComparer.Ordinal).Count()!=16 || !expected.All(input.Headers.Contains))
            throw new AccountingImportException([new("InvalidHeaders","Sixteen unique declared headers required.",null,null)]);
        if(input.Rows.IsEmpty)throw new AccountingImportException([new("EmptySource","At least one source row required.",null,null)]);
        foreach(var row in input.Rows)if(row.Cells.Length!=16)throw new AccountingImportException([new("InvalidRowWidth","Expected sixteen cells.",row.RowNumber,null)]);
        return new(input);
    }
}
[Stage("ApplyBusinessRules")]
public sealed class TeacherResearchSponsorApplyBusinessRulesStage(AccountingSeedPipelineContext context,TeacherResearchSponsorWarningState warnings) : IApplyBusinessRulesStage<TeacherResearchSponsorValidated,TeacherResearchSponsorRuled>
{
    public ErrorCollection<TeacherResearchSponsorRuled> Execute(TeacherResearchSponsorValidated input)
        => AccountingSeedStageExecution.Execute("ApplyBusinessRules",Core,input,context,x=>x.Source.Rows.Length,x=>x.Projects.Length,x=>warnings.Capture(x.Warnings));
    private TeacherResearchSponsorRuled Core(TeacherResearchSponsorValidated input)
    {
        var source=input.Source;
        var positions=source.Headers.Select((h,i)=>(h,i)).ToDictionary(x=>x.h,x=>x.i,StringComparer.Ordinal);
        string[] names=["教育部","科技部","經濟部","勞動部","農委會","其他政府部門","企業資助金額(B)","其他單位資助金額(C)","學校自籌金額(D)"];
        string[] codes=["G1","G2","G3","G4","G5","G6","E","O","S"];
        var projects=ImmutableArray.CreateBuilder<TeacherResearchSponsorProject>();
        var notes=ImmutableArray.CreateBuilder<TeacherResearchSponsorWarning>();
        foreach(var row in source.Rows)
        {
            string Cell(string name)=>row.Cells[positions[name]].Trim();
            if(!int.TryParse(Cell("年度"),NumberStyles.Integer,CultureInfo.CurrentCulture,out var year))
                throw new AccountingImportException([new("InvalidYear","Year must be Int32.",row.RowNumber,"年度")]);
            var code=UniversityCode.FromText(Cell("學校代碼")).Value;
            if(!source.UniversityKeys.TryGetValue(code,out var key)||string.IsNullOrWhiteSpace(key))
                throw new AccountingImportException([new("UniversityNotFound",$"學校 {code} 找不到有效來源key。",row.RowNumber,"學校代碼")]);
            var project=Cell("計畫名稱");
            var sponsors=ImmutableArray.CreateBuilder<TeacherResearchSponsorSponsor>();
            for(var i=0;i<names.Length;i++)
            {
                if(!int.TryParse(Cell(names[i]),NumberStyles.Integer,CultureInfo.CurrentCulture,out var value))
                    notes.Add(new("InvalidAmountZeroed","無效整數金額依舊流程轉0。",row.RowNumber,year,code,project,names[i]));
                sponsors.Add(new(codes[i],value));
            }
            if(sponsors.Any(x=>x.Amount<0))notes.Add(new("NegativeAmount","計畫含負金額，保留原值繼續匯入。",row.RowNumber,year,code,project,string.Join(",",sponsors.Where(x=>x.Amount<0).Select(x=>x.Code))));
            var director=Cell("計畫主持人類別") switch {"專任教師"=>"A","其他專任教師"=>"B","行政人員"=>"C","學校"=>"D","研究人員"=>"E",var other=>other};
            projects.Add(new(year,key,Cell("學系代碼"),Cell("學系名稱"),director,project,sponsors.ToImmutable()));
        }
        var origin="";
        if(source.OriginalPath.Contains("高教",StringComparison.Ordinal))origin="HEDB";
        if(source.OriginalPath.Contains("技專",StringComparison.Ordinal))origin="TVEDB";
        if(source.OriginalPath.Contains("統計處",StringComparison.Ordinal))origin="STAT";
        origin=IPWeb.ReportImport.Cli.Infrastructure.Normalization.DataSourceResolver.Resolve(context.Request.FilePath,source.OriginalPath,origin);
        return new(origin,projects.ToImmutable(),notes.ToImmutable());
    }
}
[Stage("ShapeTarget")]
public sealed class TeacherResearchSponsorShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<TeacherResearchSponsorRuled,TeacherResearchSponsorShaped>
{
    public ErrorCollection<TeacherResearchSponsorShaped> Execute(TeacherResearchSponsorRuled input)
        => AccountingSeedStageExecution.Execute("ShapeTarget",Core,input,context,x=>x.Projects.Length,x=>x.Rows.Length);
    private TeacherResearchSponsorShaped Core(TeacherResearchSponsorRuled input)
        => new(input.Projects.SelectMany(p=>p.Sponsors.Select(s=>new TeacherResearchSponsorTargetRow(p.Year,input.DataSource,p.UniversityKey,p.DepartmentId,p.DepartmentName,p.DirectorType,p.ProjectName,s.Code,s.Amount))).ToImmutableArray(),input.Warnings);
}
[Stage("PrepareWrite",StageBoundary.Effect)]
public sealed class TeacherResearchSponsorPrepareWriteStage(AccountingSeedPipelineContext context,Func<DateTime> clock) : IPrepareWriteStage<TeacherResearchSponsorShaped,TeacherResearchSponsorWritePlan>
{
    public ErrorCollection<TeacherResearchSponsorWritePlan> Execute(TeacherResearchSponsorShaped input)
        => AccountingSeedStageExecution.Execute("PrepareWrite",Core,input,context,x=>x.Rows.Length,x=>x.Rows.Length);
    private TeacherResearchSponsorWritePlan Core(TeacherResearchSponsorShaped input)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding=Encoding.GetEncoding(950,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        var time=clock().ToString("yyyy/MM/dd HH:mm:ss",CultureInfo.InvariantCulture);
        var rows=ImmutableArray.CreateBuilder<TeacherResearchSponsorDataModel>();
        foreach(var r in input.Rows)
        {
            foreach(var (text,length,field) in new[]{(r.DataSource,12,"DATA_SOURCE"),(r.UniversityKey,12,"UNIVERSITY_KEY"),(r.DepartmentId,12,"DEPARTMENT_ID"),(r.DepartmentId,12,"ISCED_ID"),(r.DepartmentName,150,"DEPARTMENT_NAME"),(r.ProjectName,800,"PROJECT_NAME")})
                if(text.Length>length)throw new AccountingImportException([new("TextCapacityExceeded","Text exceeds SQL nvarchar capacity.",null,field)]);
            foreach(var (text,length,field) in new[]{(r.DirectorType,20,"DIRECTOR_TYPE"),(r.Sponsor,12,"SPONSOR")})
            {
                try {if(encoding.GetByteCount(text)>length)throw new AccountingImportException([new("TextCapacityExceeded","Text exceeds SQL varchar capacity.",null,field)]);}
                catch(EncoderFallbackException){throw new AccountingImportException([new("UnrepresentableText","Text cannot be represented in target code page.",null,field)]);}
            }
            rows.Add(new(0,"000000000000",1,r.Year,r.DataSource,r.UniversityKey,r.DepartmentId,r.DepartmentId,r.DepartmentName,r.DirectorType,"-","-",r.ProjectName,r.Sponsor,r.Amount,"Y","N",time,"Robot",1));
        }
        return new(context.Request.Target==ReportPersistenceTarget.Json,rows.ToImmutable(),input.Warnings);
    }
}
[Stage("Commit", StageBoundary.Effect)]
public sealed class TeacherResearchSponsorCommitStage(AccountingSeedPipelineContext context, ITeacherResearchSponsorPersistence persistence)
    : ICommitStage<TeacherResearchSponsorWritePlan, TeacherResearchSponsorCommitResult>
{
    public ErrorCollection<TeacherResearchSponsorCommitResult> Execute(TeacherResearchSponsorWritePlan input)
        => AccountingSeedStageExecution.Execute("Commit", Core, input, context, x => x.Rows.Length, x => x.Persistence.PreparedRowCount);
    private TeacherResearchSponsorCommitResult Core(TeacherResearchSponsorWritePlan input)
        => new(persistence.Commit(input,context.Request),input.Warnings);
}

[Stage("ProjectResult")]
public sealed class TeacherResearchSponsorProjectResultStage(AccountingSeedPipelineContext context)
    : IProjectResultStage<TeacherResearchSponsorCommitResult, TeacherResearchSponsorOutcome>
{
    public TeacherResearchSponsorOutcome Execute(TeacherResearchSponsorCommitResult input)
    {
        context.RecordSuccess("ProjectResult",input.Persistence.PreparedRowCount,input.Persistence.PreparedRowCount);
        return new(true,context.SourceRowCount,input.Persistence.PreparedRowCount,[],input.Warnings,context.SnapshotStageTraces(),input.Persistence);
    }
}
