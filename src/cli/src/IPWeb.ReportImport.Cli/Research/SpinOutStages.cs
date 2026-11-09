using System.Collections.Immutable;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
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
public sealed class SpinOutReadSourceStage(ISpinOutUniversityQueryService universities, AccountingSeedPipelineContext context)
    : IReadSourceStage<ImportRequest, SpinOutSource>
{
    public ErrorCollection<SpinOutSource> Execute(ImportRequest input)
        => AccountingSeedStageExecution.Execute("ReadSource", Core, input, context, _ => 1, x => x.Rows.Length, x => context.SetSourceRowCount(x.Rows.Length));
    private SpinOutSource Core(ImportRequest input)
    {
        if(input.Target==ReportPersistenceTarget.Mssql && input.DryRun) throw Failure("DryRunTargetConflict","Dry-run cannot write MSSQL.");
        if(input.Target==ReportPersistenceTarget.Json)
        {
            if(string.IsNullOrWhiteSpace(input.OutputPath)) throw Failure("MissingOutputPath","JSON output path is required.");
            if(File.Exists(input.OutputPath)||Directory.Exists(input.OutputPath)||new FileInfo(input.OutputPath).LinkTarget is not null)
                throw Failure("OutputInputCollision","Output must be a new file.");
        }
        string original;
        var supplementMissingUniversities = true;
        try
        {
            using var manifest=JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
            var root=manifest.RootElement;original=root.GetProperty("sourcePath").GetString() ?? "";
            if(root.TryGetProperty("configId",out var configId) && configId.GetString() is "spin-out-current" or "cooperative-current")
                supplementMissingUniversities = false;
            if (!supplementMissingUniversities && root.TryGetProperty("validationReportPath", out _))
            {
                var verified = Infrastructure.Normalization.NormalizedWorkbookProvenance.Verify(input.FilePath, input.SourceManifestPath!, null, "research");
                if (input.SheetName is not null && input.SheetName != verified.OutputSheet) throw new InvalidDataException("Output sheet differs.");
                ImmutableArray<SpinOutUniversity> currentSnapshot;
                try { currentSnapshot = universities.LoadSnapshot(); }
                catch (Exception ex) when (ex is not OutOfMemoryException) { throw Failure("UniversityLookupUnavailable", "School snapshot could not be materialized."); }
                return new(verified.OriginalPath, verified.Headers.ToImmutableArray(),
                    verified.Rows.Select(row => new SpinOutSourceRow(row.OriginalRows.Count == 1 ? row.OriginalRows[0].RowNumber : row.RowNumber, row.Cells.ToImmutableArray()) { OriginalSourceSheet = verified.OriginalSheet, OriginalSourceCells = row.OriginalRows.Single().Cells.ToImmutableArray() }).ToImmutableArray(),
                    currentSnapshot, false);
            }
            if(!Path.IsPathFullyQualified(original)||!Matches(original,root.GetProperty("sourceSha256").GetString())||
                !Matches(input.FilePath,root.GetProperty("outputSha256").GetString())) throw new InvalidDataException();
        }
        catch(Exception ex) when(ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException or JsonException or KeyNotFoundException or InvalidOperationException)
        { throw Failure("InvalidSourceManifest","Original and normalized files must match manifest hashes."); }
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
        var rows=ImmutableArray.CreateBuilder<SpinOutSourceRow>();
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
        System.Collections.Immutable.ImmutableArray<SpinOutUniversity> snapshot;
        try { snapshot=universities.LoadSnapshot(); }
        catch(Exception ex) when(ex is not OutOfMemoryException)
        { throw Failure("UniversityLookupUnavailable","School snapshot could not be materialized."); }
        return new(original,headers,rows.ToImmutable(),snapshot,supplementMissingUniversities);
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
                if(format is not (0 or 49))
                    throw Failure("UnsupportedCellRepresentation","Date or custom numeric formatting requires a reviewed profile.");
                // Only original numeric cells canonicalize their exact decimal value; text is unchanged.
                if(canonicalNumeric && decimal.TryParse(value,NumberStyles.Float,CultureInfo.InvariantCulture,out var number))
                    value=number.ToString("G29",CultureInfo.InvariantCulture);
            }
            else if(cell.DataType.Value!=CellValues.String) throw Failure("UnsupportedCellRepresentation","Unsupported cell type.");
            if(!values.TryAdd(col-1,value.Trim())) throw Failure("InvalidCellReference","Duplicate column reference.");
        }
        return Enumerable.Range(0,values.Count==0?0:values.Keys.Max()+1).Select(i=>values.GetValueOrDefault(i,"")).ToImmutableArray();
    }
    private static AccountingImportException Failure(string code,string message)=>new([new(code,message,null,null)]);
}


[Stage("Validate")]
public sealed class SpinOutValidateStage(AccountingSeedPipelineContext context) : IValidateStage<SpinOutSource,SpinOutValidated>
{
 public ErrorCollection<SpinOutValidated> Execute(SpinOutSource input)=>AccountingSeedStageExecution.Execute("Validate",Core,input,context,x=>x.Rows.Length,x=>x.Source.Rows.Length);
 private SpinOutValidated Core(SpinOutSource input)
 {
  string[] names=["年度","學校代碼","學校名稱","衍生企業數","衍生企業資本額組成之學校資源投入總金額","衍生企業回饋學校之總金額","專任教師兼職","專任教師借調","在學學生","畢業學生"];
  if(input.Headers.Length!=10||input.Headers.Distinct(StringComparer.Ordinal).Count()!=10||!names.All(input.Headers.Contains))throw new AccountingImportException([new("InvalidHeaders","Ten unique declared headers required.",null,null)]);
  var investment=input.Headers.IndexOf(names[4]);
  foreach(var row in input.Rows)
  {
   if(row.Cells.Length!=10)throw new AccountingImportException([new("InvalidRowWidth","Expected ten cells.",row.RowNumber,null)]);
   if(string.IsNullOrEmpty(row.Cells[investment]) && (input.SupplementMissingUniversities || !input.OriginalPath.Contains("高教",StringComparison.Ordinal)))throw new AccountingImportException([new("UnsupportedCategory","研6不接受investment空白而落入研7的資料。",row.RowNumber,names[4])]);
  }
  return new(input);
 }
}
[Stage("ApplyBusinessRules")]
public sealed class SpinOutApplyBusinessRulesStage(AccountingSeedPipelineContext context,SpinOutWarningState warnings) : IApplyBusinessRulesStage<SpinOutValidated,SpinOutRuled>
{
 public ErrorCollection<SpinOutRuled> Execute(SpinOutValidated input)=>AccountingSeedStageExecution.Execute("ApplyBusinessRules",Core,input,context,x=>x.Source.Rows.Length,x=>x.Companies.Length);
 private SpinOutRuled Core(SpinOutValidated input)
 {
  var source=input.Source;var positions=source.Headers.Select((h,i)=>(h,i)).ToDictionary(x=>x.h,x=>x.i,StringComparer.Ordinal);
  var companies=ImmutableArray.CreateBuilder<SpinOutCompany>();var notes=ImmutableArray.CreateBuilder<SpinOutWarning>();
  var origin="MOE";
  foreach(var pair in new[]{("教.*育.*部","MOE"),("高.*教","HEDB"),("技.*專","TVEDB"),("統.*計.*處","STAT"),("會.*計.*處","ACCOUNTING")})
   if(Regex.IsMatch(source.OriginalPath,pair.Item1))origin=pair.Item2;
  foreach(var row in source.Rows)
  {
   string Cell(string name)=>row.Cells[positions[name]].Trim();
   var code=Cell("學校代碼").PadLeft(4,'0');
   if(!Regex.IsMatch(Cell("年度"),@"^\d+$")||!int.TryParse(Cell("年度"),NumberStyles.None,CultureInfo.InvariantCulture,out var year))throw new AccountingImportException([new("InvalidYear","年度必須為非負Int32數字。",row.RowNumber,"年度")]);
   var candidates=source.Universities.Where(x=>x.UniversityId==code);
   if(!source.SupplementMissingUniversities && origin=="HEDB")
   {
    candidates=candidates.Where(x=>!x.IsOld && !string.IsNullOrEmpty(x.UniversityKey)).GroupBy(x=>x.UniversityKey,StringComparer.Ordinal).Select(x=>x.First()).ToArray();
    if(candidates.Count()>1)throw new AccountingImportException([new("UniversityLookupNotUnique",$"學校 {code} 有多個非舊制有效key。",row.RowNumber,"學校代碼")]);
   }
   var school=candidates.FirstOrDefault();
   if(school is null||string.IsNullOrEmpty(school.UniversityKey))throw new AccountingImportException([new("UniversityNotFound",$"學校 {code} 找不到active來源key。",row.RowNumber,"學校代碼")]);
   void Warn(string type,string field,string raw)
   {notes.Add(new(type,"保留舊流程數值語意。",row.RowNumber,year,code,field,raw) { OriginalCells = row.Cells, OriginalSourcePath = source.OriginalPath, OriginalSourceSheet = row.OriginalSourceSheet, OriginalSourceRowNumber = row.RowNumber, OriginalSourceCells = row.OriginalSourceCells.IsEmpty ? row.Cells : row.OriginalSourceCells });warnings.Capture(notes.ToImmutable());}
   int Count(string field)
   {var raw=Cell(field);if(!int.TryParse(raw,NumberStyles.Integer,CultureInfo.InvariantCulture,out var value))Warn("InvalidCountZeroed",field,raw);else if(value<0)Warn("NegativeCount",field,raw);return value;}
   decimal Money(string field)
   {
    var raw=Cell(field);
    if(!decimal.TryParse(raw,NumberStyles.AllowParentheses|NumberStyles.AllowThousands|NumberStyles.AllowDecimalPoint|NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out var value))
    {
     if(!source.SupplementMissingUniversities && (origin=="HEDB" || (origin=="TVEDB" && raw=="--"))) { Warn("InvalidMoneyZeroed",field,raw);return 0m; }
     throw new AccountingImportException([new("InvalidMoney","金額格式無法轉為decimal。",row.RowNumber,field)]);
    }
    if((source.SupplementMissingUniversities || origin!="HEDB") && !Regex.IsMatch(raw,@"^-?[0-9]+([.,][0-9]+)?$"))throw new AccountingImportException([new("InvalidMoney","金額格式無法轉為decimal。",row.RowNumber,field)]);
    if(value<0)Warn("NegativeMoney",field,raw);
    if(value>9999999999999.99m||value< -9999999999999.99m||decimal.Round(value,2)!=value)throw new AccountingImportException([new("MoneyPrecisionExceeded","金額無法精確表示為decimal(15,2)，不進行捨入。",row.RowNumber,field)]);
    return value;
   }
   var count=Count("衍生企業數");var investment=Money("衍生企業資本額組成之學校資源投入總金額");var feedback=Money("衍生企業回饋學校之總金額");
   companies.Add(new(row.RowNumber,year,school.UniversityId,school.UniversityKey,count,investment,feedback,[Count("專任教師兼職"),Count("專任教師借調"),Count("在學學生"),Count("畢業學生")],false));
  }
  foreach(var school in source.Universities.Where(_ => source.SupplementMissingUniversities))
  {
   var eligible=origin=="HEDB"?school.EducationSystem!="技專校院":school.EducationSystem=="技專校院";
   if(!eligible||companies.Any(x=>x.UniversityId==school.UniversityId))continue;
   // Legacy re-resolves the ID through Find(false), even if the cohort row was a later join match.
   var first=source.Universities.First(x=>x.UniversityId==school.UniversityId);
   if(string.IsNullOrEmpty(first.UniversityKey))throw new AccountingImportException([new("UniversityNotFound",$"補零學校 {school.UniversityId} 無來源key。",null,"學校代碼")]);
   companies.Add(new(0,113,first.UniversityId,first.UniversityKey,0,0m,0m,[0,0,0,0],true));
  }
  return new(origin,companies.ToImmutable(),notes.ToImmutable(),source.OriginalPath);
 }
}
[Stage("ShapeTarget")]
public sealed class SpinOutShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<SpinOutRuled,SpinOutShaped>
{
 public ErrorCollection<SpinOutShaped> Execute(SpinOutRuled input)=>AccountingSeedStageExecution.Execute("ShapeTarget",Core,input,context,x=>x.Companies.Length,x=>x.Main.Length+x.Employees.Length);
 private SpinOutShaped Core(SpinOutRuled input)
 {
  var main=ImmutableArray.CreateBuilder<SpinOutMainRow>();var employees=ImmutableArray.CreateBuilder<SpinOutEmployeeRow>();string[] kinds=["part-time","secondment","undergraduate","graduate"];
  foreach(var c in input.Companies){var id=$"{c.Year}-MOE-r6-{c.UniversityId}-1";main.Add(new(id,c.Year,input.DataSource,c.UniversityKey,c.Count,c.Investment,c.FeedbackFund));for(var i=0;i<4;i++)employees.Add(new(id,kinds[i],c.EmployeeCounts[i]));}
  return new(main.ToImmutable(),employees.ToImmutable(),input.Warnings,input.OriginalPath);
 }
}
[Stage("PrepareWrite",StageBoundary.Effect)]
public sealed class SpinOutPrepareWriteStage(AccountingSeedPipelineContext context,Func<DateTime> clock) : IPrepareWriteStage<SpinOutShaped,SpinOutWritePlan>
{
 public ErrorCollection<SpinOutWritePlan> Execute(SpinOutShaped input)=>AccountingSeedStageExecution.Execute("PrepareWrite",Core,input,context,x=>x.Main.Length+x.Employees.Length,x=>x.Main.Length+x.Employees.Length);
 private SpinOutWritePlan Core(SpinOutShaped input)
 {
  Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var encoding=Encoding.GetEncoding(950,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
  void Check(string value,int max,string field){try{if(encoding.GetByteCount(value)>max)throw new AccountingImportException([new("TextCapacityExceeded","Value exceeds SQL varchar capacity.",null,field)]);}catch(EncoderFallbackException){throw new AccountingImportException([new("UnrepresentableText","Value cannot be encoded in CP950.",null,field)]);}}
  var time=clock().ToString("yyyy/MM/dd HH:mm:ss",CultureInfo.InvariantCulture);var main=ImmutableArray.CreateBuilder<SpinOutMainDataModel>();var employees=ImmutableArray.CreateBuilder<SpinOutEmployeeDataModel>();
  foreach(var r in input.Main){Check(r.Id,20,"id");Check(r.DataSource,12,"data_source");Check(r.UniversityKey,12,"university_key");foreach(var v in new[]{r.Investment,r.FeedbackFund})if(v>9999999999999.99m||v< -9999999999999.99m||decimal.Round(v,2)!=v)throw new AccountingImportException([new("MoneyPrecisionExceeded","Exact decimal(15,2) required.",null,null)]);main.Add(new(0,1,r.Year,r.Id,r.DataSource,r.UniversityKey,1,r.Count,r.Investment,r.FeedbackFund,"N",time,"Robot",1));}
  foreach(var r in input.Employees){Check(r.InfoId,25,"info_id");Check(r.Employees,15,"employees");employees.Add(new(0,1,r.InfoId,r.Employees,r.Count,"N",time,"Robot",1));}
  return new(context.Request.Target==ReportPersistenceTarget.Json,main.ToImmutable(),employees.ToImmutable(),input.Warnings,input.OriginalPath);
 }
}
[Stage("Commit",StageBoundary.Effect)]
public sealed class SpinOutCommitStage(AccountingSeedPipelineContext context,ISpinOutPersistence persistence) : ICommitStage<SpinOutWritePlan,SpinOutCommitResult>
{
 public ErrorCollection<SpinOutCommitResult> Execute(SpinOutWritePlan input)=>AccountingSeedStageExecution.Execute("Commit",Core,input,context,x=>x.Main.Length+x.Employees.Length,x=>x.Persistence.PreparedRowCount);
 private SpinOutCommitResult Core(SpinOutWritePlan input)=>new(persistence.Commit(input,context.Request),input.Warnings);
}
[Stage("ProjectResult")]
public sealed class SpinOutProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<SpinOutCommitResult,SpinOutOutcome>
{
 public SpinOutOutcome Execute(SpinOutCommitResult input){context.RecordSuccess("ProjectResult",input.Persistence.PreparedRowCount,input.Persistence.PreparedRowCount);return new(true,context.SourceRowCount,input.Persistence.PreparedRowCount,[],input.Warnings,context.SnapshotStageTraces(),input.Persistence);}
}
