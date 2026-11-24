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
public sealed class ResearchAuthorizationReadSourceStage(AccountingSeedPipelineContext context, IResearchAuthorizationUniversityQueryService universities)
    : IReadSourceStage<ImportRequest, ResearchAuthorizationSource>
{
    public ErrorCollection<ResearchAuthorizationSource> Execute(ImportRequest input)
        => AccountingSeedStageExecution.Execute("ReadSource", Core, input, context, _ => 1, x => x.Rows.Length, x => context.SetSourceRowCount(x.Rows.Length));
    private ResearchAuthorizationSource Core(ImportRequest input)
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
            if (root.TryGetProperty("validationReportPath", out _) && root.TryGetProperty("configId", out var profile) && profile.GetString() is "research-authorization-current")
                verified = Infrastructure.Normalization.NormalizedWorkbookProvenance.Verify(input.FilePath, input.SourceManifestPath!, null, "research");
            if(!Path.IsPathFullyQualified(original)||!Matches(original,root.GetProperty("sourceSha256").GetString())||
                !Matches(input.FilePath,root.GetProperty("outputSha256").GetString())) throw new InvalidDataException();
        }
        catch(Exception ex) when(ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException or JsonException or KeyNotFoundException or InvalidOperationException)
        { throw Failure("InvalidSourceManifest","Original and normalized files must match manifest hashes."); }
        if (verified is not null)
        {
            if (input.SheetName is not null && input.SheetName != verified.OutputSheet) throw Failure("SheetNotFound", "Normalized sheet differs.");
            ImmutableArray<ResearchAuthorizationUniversity> currentSnapshot;
            try { currentSnapshot = universities.LoadSnapshot(); }
            catch (Exception ex) when (ex is not OutOfMemoryException) { throw Failure("UniversityLookupUnavailable", "School snapshot could not be materialized."); }
            return new(verified.OriginalPath, verified.Headers.ToImmutableArray(), verified.Rows.Select(row => new ResearchAuthorizationSourceRow(
                row.OriginalRows.Single().RowNumber, row.Cells.Select(value => new ResearchAuthorizationCell(value)).ToImmutableArray())).ToImmutableArray(), currentSnapshot);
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
        var headerCells=Cells(book,physical[0],shared);
        var headers=headerCells.Select(c=>c.RawValue.Trim()).ToImmutableArray();
        using var originalDocument=SpreadsheetDocument.Open(original,false);
        var originalBook=originalDocument.WorkbookPart ?? throw Failure("InvalidWorkbook","Original workbook part missing.");
        var originalSheet=originalBook.Workbook?.Sheets?.Elements<Sheet>().SingleOrDefault(s=>s.Name?.Value==selected.Name?.Value);
        if(originalSheet?.Id?.Value is null) throw Failure("SourceCellMismatch","Original worksheet does not match normalized worksheet.");
        var originalWorksheet=((WorksheetPart)originalBook.GetPartById(originalSheet.Id.Value)).Worksheet;
        if(originalWorksheet.Descendants<MergeCell>().Any()) throw Failure("UnsupportedCellRepresentation","Original merged cells require a reviewed profile.");
        var originalRows=originalWorksheet.Descendants<Row>().ToArray();
        var originalShared=originalBook.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().Select(x=>x.InnerText).ToArray() ?? [];
        if(originalRows.Length!=physical.Length||!Cells(originalBook,originalRows[0],originalShared).SequenceEqual(headerCells))
            throw Failure("SourceCellMismatch","Original and normalized row/header coordinates differ.");
        var sourceRows=originalRows.ToDictionary(r=>r.RowIndex?.Value ?? 0);
        var rows=ImmutableArray.CreateBuilder<ResearchAuthorizationSourceRow>();
        foreach(var row in physical.Skip(1))
        {
            if(row.Elements<Cell>().All(c=>c.CellValue is null&&c.InlineString is null&&c.CellFormula is null)) break;
            if(!sourceRows.TryGetValue(row.RowIndex?.Value ?? 0,out var originalRow)||
                !SameRawCells(Cells(originalBook,originalRow,originalShared),Cells(book,row,shared)))
                throw Failure("SourceCellMismatch","Original and normalized raw cells differ.");
            var values=Cells(originalBook,originalRow,originalShared);
            rows.Add(new(checked((int)(row.RowIndex?.Value ?? 0)),Enumerable.Range(0,Math.Max(values.Length,headers.Length))
                .Select(i=>i<values.Length?values[i]:new ResearchAuthorizationCell("")).ToImmutableArray()));
        }
        System.Collections.Immutable.ImmutableArray<ResearchAuthorizationUniversity> snapshot;
        try { snapshot=universities.LoadSnapshot(); }
        catch(Exception ex) when(ex is not OutOfMemoryException)
        { throw Failure("UniversityLookupUnavailable","School snapshot could not be materialized."); }
        return new(original,headers,rows.ToImmutable(),snapshot);
    }
    private static bool SameRawCells(ImmutableArray<ResearchAuthorizationCell> original,ImmutableArray<ResearchAuthorizationCell> normalized)
        => original.Length==normalized.Length && original.Zip(normalized).All(pair=>pair.Item1.RawValue==pair.Item2.RawValue && (pair.Item1.IsNumeric||!pair.Item2.IsNumeric));
    private static bool Matches(string path,string? expected)
    { using var stream=File.OpenRead(path);return string.Equals(Convert.ToHexString(SHA256.HashData(stream)),expected,StringComparison.OrdinalIgnoreCase); }
    private static ImmutableArray<ResearchAuthorizationCell> Cells(WorkbookPart book,Row row,string[] shared)
    {
        var values=new SortedDictionary<int,ResearchAuthorizationCell>();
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

            }
            else if(cell.DataType.Value!=CellValues.String) throw Failure("UnsupportedCellRepresentation","Unsupported cell type.");
            if(!values.TryAdd(col-1,new(value,cell.CellValue is not null && (cell.DataType is null||cell.DataType.Value==CellValues.Number)))) throw Failure("InvalidCellReference","Duplicate column reference.");
        }
        return Enumerable.Range(0,values.Count==0?0:values.Keys.Max()+1).Select(i=>values.GetValueOrDefault(i,new ResearchAuthorizationCell(""))).ToImmutableArray();
    }
    private static AccountingImportException Failure(string code,string message)=>new([new(code,message,null,null)]);
}


[Stage("Validate")]
public sealed class ResearchAuthorizationValidateStage(AccountingSeedPipelineContext context) : IValidateStage<ResearchAuthorizationSource,ResearchAuthorizationValidated>
{
 public ErrorCollection<ResearchAuthorizationValidated> Execute(ResearchAuthorizationSource input)=>AccountingSeedStageExecution.Execute("Validate",Core,input,context,x=>x.Rows.Length,x=>x.Source.Rows.Length);
 private ResearchAuthorizationValidated Core(ResearchAuthorizationSource input)
 {
  string[] names=["年度","學校代碼","學校名稱","代表單位","中華民國有實體審查專利公告數","中華民國有實體審查新品種數","美國專利公告數","其他國家有實體審查專利公告數","其他國家有實體審查新品種數","已授權專利公告數","已授權新品種數"];
  if(input.Headers.Length!=11||input.Headers.Distinct(StringComparer.Ordinal).Count()!=11||!names.All(input.Headers.Contains))throw new AccountingImportException([new("InvalidHeaders","Eleven unique declared headers required.",null,null)]);
  if(input.Rows.IsEmpty)throw new AccountingImportException([new("EmptySource","Source must contain data rows.",null,null)]);
  foreach(var row in input.Rows)if(row.Cells.Length!=11)throw new AccountingImportException([new("InvalidRowWidth","Expected eleven cells.",row.RowNumber,null)]);
  return new(input);
 }
}
[Stage("ApplyBusinessRules")]
public sealed class ResearchAuthorizationApplyBusinessRulesStage(AccountingSeedPipelineContext context,ResearchAuthorizationDiagnosticState diagnostics) : IApplyBusinessRulesStage<ResearchAuthorizationValidated,ResearchAuthorizationRuled>
{
 public ErrorCollection<ResearchAuthorizationRuled> Execute(ResearchAuthorizationValidated input)=>AccountingSeedStageExecution.Execute("ApplyBusinessRules",Core,input,context,x=>x.Source.Rows.Length,x=>x.Rows.Length);
 private ResearchAuthorizationRuled Core(ResearchAuthorizationValidated input)
 {
  var source=input.Source;var positions=source.Headers.Select((h,i)=>(h,i)).ToDictionary(x=>x.h,x=>x.i,StringComparer.Ordinal);
  string[] measures=["中華民國有實體審查專利公告數","中華民國有實體審查新品種數","美國專利公告數","其他國家有實體審查專利公告數","其他國家有實體審查新品種數","已授權專利公告數","已授權新品種數"];
  var rows=ImmutableArray.CreateBuilder<ResearchAuthorizationBusinessRow>();var origin="";
  foreach(var pair in new[]{("高教","HEDB"),("技專","TVEDB"),("統計處","STAT")})if(source.OriginalPath.Contains(pair.Item1,StringComparison.Ordinal))origin=pair.Item2;
  origin=IPWeb.ReportImport.Cli.Infrastructure.Normalization.DataSourceResolver.Resolve(context.Request.FilePath,source.OriginalPath,origin);
  foreach(var row in source.Rows)
  {
   string Text(string name)=>row.Cells[positions[name]].RawValue.Trim();
   int Integer(string name,string code)
   {
    var column=positions[name];var cell=row.Cells[column];var valid=cell.IsNumeric?TryExactNumericInteger(cell.RawValue,out var value):int.TryParse(cell.RawValue.Trim(),NumberStyles.Integer,CultureInfo.CurrentCulture,out value);
    if(valid)return value;
    var message=code=="InvalidCount"?"件數必須為精確signed Int32，不捨入、不轉為零。":"年度必須為signed Int32。";
    diagnostics.Capture(new(code,message,source.OriginalPath,row.RowNumber,column+1,name,cell.RawValue));
    throw new AccountingImportException([new(code,message,row.RowNumber,name)]);
   }
   var year=Integer("年度","InvalidYear");var counts=measures.Select(h=>Integer(h,"InvalidCount")).ToImmutableArray();var id=Text("學校代碼");
   var school=source.Universities.FirstOrDefault(x=>CultureInfo.CurrentCulture.CompareInfo.Compare(x.UniversityId,id,CompareOptions.IgnoreCase|CompareOptions.IgnoreKanaType|CompareOptions.IgnoreWidth)==0);
   rows.Add(new(year,id,school?.UniversityKey??"-",Text("代表單位"),counts));
  }
  return new(source.OriginalPath,origin,rows.ToImmutable());
 }
 private static bool TryExactNumericInteger(string raw,out int value)
 {
  value=0;
  var m=Regex.Match(raw.Trim(),@"^(?<sign>[+-]?)(?<whole>[0-9]*)(?:\.(?<fraction>[0-9]*))?(?:[eE](?<exponent>[+-]?[0-9]+))?$");
  if(!m.Success||(m.Groups["whole"].Length==0&&m.Groups["fraction"].Length==0))return false;
  var digits=(m.Groups["whole"].Value+m.Groups["fraction"].Value).TrimStart('0');
  if(digits.Length==0)return true;
  var exponent=0;
  if(m.Groups["exponent"].Success&&!int.TryParse(m.Groups["exponent"].Value,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out exponent))return false;
  long scale=m.Groups["fraction"].Length-(long)exponent;
  while(scale>0&&digits.EndsWith('0')){digits=digits[..^1];scale--;}
  if(scale>0||digits.Length-scale>10||!long.TryParse(digits,NumberStyles.None,CultureInfo.InvariantCulture,out var magnitude))return false;
  for(long i=0;i< -scale;i++)magnitude*=10;
  var signed=m.Groups["sign"].Value=="-"?-magnitude:magnitude;
  if(signed<int.MinValue||signed>int.MaxValue)return false;
  value=(int)signed;return true;
 }
}
[Stage("ShapeTarget")]
public sealed class ResearchAuthorizationShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<ResearchAuthorizationRuled,ResearchAuthorizationShaped>
{
 public ErrorCollection<ResearchAuthorizationShaped> Execute(ResearchAuthorizationRuled input)=>AccountingSeedStageExecution.Execute("ShapeTarget",Core,input,context,x=>x.Rows.Length,x=>x.Rows.Length);
 private ResearchAuthorizationShaped Core(ResearchAuthorizationRuled input)
 {
  (string Investigate,string Type)[] kinds=[("ROC","PATENT"),("ROC","NEW_ITEM"),("US","PATENT"),("OTHER","PATENT"),("OTHER","NEW_ITEM"),("AUTHORISED","PATENT"),("AUTHORISED","NEW_ITEM")];
  var rows=ImmutableArray.CreateBuilder<ResearchAuthorizationTargetRow>();
  foreach(var r in input.Rows)for(var i=0;i<kinds.Length;i++)rows.Add(new(r.Year,input.DataSource,r.UniversityKey,r.RepresentativeUnit,kinds[i].Investigate,kinds[i].Type,r.Counts[i]));
  return new(input.OriginalPath,rows.ToImmutable());
 }
}
[Stage("PrepareWrite",StageBoundary.Effect)]
public sealed class ResearchAuthorizationPrepareWriteStage(AccountingSeedPipelineContext context,Func<DateTime> clock) : IPrepareWriteStage<ResearchAuthorizationShaped,ResearchAuthorizationWritePlan>
{
 public ErrorCollection<ResearchAuthorizationWritePlan> Execute(ResearchAuthorizationShaped input)=>AccountingSeedStageExecution.Execute("PrepareWrite",Core,input,context,x=>x.Rows.Length,x=>x.Rows.Length);
 private ResearchAuthorizationWritePlan Core(ResearchAuthorizationShaped input)
 {
  Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var encoding=Encoding.GetEncoding(950,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
  void Check(string? value,int max,string field){if(value is null)return;try{if(encoding.GetByteCount(value)>max)throw new AccountingImportException([new("TextCapacityExceeded","Value exceeds SQL varchar capacity.",null,field)]);}catch(EncoderFallbackException){throw new AccountingImportException([new("UnrepresentableText","Value cannot be encoded in CP950.",null,field)]);}}
  var time=clock().ToString("yyyy/MM/dd HH:mm:ss",CultureInfo.InvariantCulture);var rows=ImmutableArray.CreateBuilder<ResearchAuthorizationDataModel>();
  foreach(var r in input.Rows)
  {Check(r.DataSource,12,"DATA_SOURCE");Check(r.UniversityKey,12,"UNIVERSITY_KEY");Check(r.Investigate,12,"INVESTIGATE");Check(r.Type,12,"TYPE");Check(r.RepresentativeUnit,100,"REPRESENTATIVE_UNIT");rows.Add(new(0,"000000000000",1,r.DataSource,r.Year,r.UniversityKey,r.Investigate,r.Type,r.Count,"Y","N",time,"Robot",1,r.RepresentativeUnit));}
  return new(context.Request.Target==ReportPersistenceTarget.Json,input.OriginalPath,rows.ToImmutable());
 }
}
[Stage("Commit",StageBoundary.Effect)]
public sealed class ResearchAuthorizationCommitStage(AccountingSeedPipelineContext context,IResearchAuthorizationPersistence persistence) : ICommitStage<ResearchAuthorizationWritePlan,ResearchAuthorizationCommitResult>
{
 public ErrorCollection<ResearchAuthorizationCommitResult> Execute(ResearchAuthorizationWritePlan input)=>AccountingSeedStageExecution.Execute("Commit",Core,input,context,x=>x.Rows.Length,x=>x.Persistence.PreparedRowCount);
 private ResearchAuthorizationCommitResult Core(ResearchAuthorizationWritePlan input)=>new(persistence.Commit(input,context.Request));
}
[Stage("ProjectResult")]
public sealed class ResearchAuthorizationProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<ResearchAuthorizationCommitResult,ResearchAuthorizationOutcome>
{
 public ResearchAuthorizationOutcome Execute(ResearchAuthorizationCommitResult input){context.RecordSuccess("ProjectResult",input.Persistence.PreparedRowCount,input.Persistence.PreparedRowCount);return new(true,context.SourceRowCount,input.Persistence.PreparedRowCount,[],[],context.SnapshotStageTraces(),input.Persistence);}
}
