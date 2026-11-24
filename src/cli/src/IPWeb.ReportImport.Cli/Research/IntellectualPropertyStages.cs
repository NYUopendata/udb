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
public sealed class IntellectualPropertyReadSourceStage(IUniversityQueryService universities, AccountingSeedPipelineContext context)
    : IReadSourceStage<ImportRequest, IntellectualPropertySource>
{
    public ErrorCollection<IntellectualPropertySource> Execute(ImportRequest input)
        => AccountingSeedStageExecution.Execute("ReadSource", Core, input, context, _ => 1, x => x.Rows.Length, x => context.SetSourceRowCount(x.Rows.Length));
    private IntellectualPropertySource Core(ImportRequest input)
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
            if (root.TryGetProperty("validationReportPath", out _) && root.TryGetProperty("configId", out var profile) && profile.GetString() is "intellectual-property-current" or "research-4-tvedb" or "research-4-hedb")
                verified = Infrastructure.Normalization.NormalizedWorkbookProvenance.Verify(input.FilePath, input.SourceManifestPath!, null, "research");
            if(!Path.IsPathFullyQualified(original)||!Matches(original,root.GetProperty("sourceSha256").GetString())||
                !Matches(input.FilePath,root.GetProperty("outputSha256").GetString())) throw new InvalidDataException();
        }
        catch(Exception ex) when(ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException or JsonException or KeyNotFoundException or InvalidOperationException)
        { throw Failure("InvalidSourceManifest","Original and normalized files must match manifest hashes."); }
        if (verified is not null)
        {
            if (input.SheetName is not null && input.SheetName != verified.OutputSheet) throw Failure("SheetNotFound", "Normalized sheet differs.");
            var currentRows = verified.Rows.Select(row => new IntellectualPropertySourceRow(row.OriginalRows.Single().RowNumber, row.Cells.ToImmutableArray())).ToImmutableArray();
            var currentKeys = ImmutableDictionary.CreateBuilder<string, string?>(StringComparer.Ordinal);
            var schoolColumn = verified.Headers.ToList().IndexOf("學校代碼");
            if (schoolColumn >= 0)
                foreach (var row in currentRows)
                {
                    var code = UniversityCode.FromText(row.Cells[schoolColumn]).Value;
                    if (currentKeys.ContainsKey(code)) continue;
                    try { currentKeys.Add(code, universities.GetUniversityKey(code)?.UNIVERSITY_KEY); }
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
        var headers=Cells(book,physical[0]);
        using var originalDocument=SpreadsheetDocument.Open(original,false);
        var originalBook=originalDocument.WorkbookPart ?? throw Failure("InvalidWorkbook","Original workbook part missing.");
        var originalSheet=originalBook.Workbook?.Sheets?.Elements<Sheet>().SingleOrDefault(s=>s.Name?.Value==selected.Name?.Value);
        if(originalSheet?.Id?.Value is null) throw Failure("SourceCellMismatch","Original worksheet does not match normalized worksheet.");
        var originalWorksheet=((WorksheetPart)originalBook.GetPartById(originalSheet.Id.Value)).Worksheet;
        if(originalWorksheet.Descendants<MergeCell>().Any()) throw Failure("UnsupportedCellRepresentation","Original merged cells require a reviewed profile.");
        var originalRows=originalWorksheet.Descendants<Row>().ToArray();
        if(originalRows.Length!=physical.Length||!Cells(originalBook,originalRows[0]).SequenceEqual(headers))
            throw Failure("SourceCellMismatch","Original and normalized row/header coordinates differ.");
        var sourceRows=originalRows.ToDictionary(r=>r.RowIndex?.Value ?? 0);
        var rows=ImmutableArray.CreateBuilder<IntellectualPropertySourceRow>();
        foreach(var row in physical.Skip(1))
        {
            if(row.Elements<Cell>().All(c=>c.CellValue is null&&c.InlineString is null&&c.CellFormula is null)) break;
            if(!sourceRows.TryGetValue(row.RowIndex?.Value ?? 0,out var originalRow)||
                !Cells(book,row).SequenceEqual(Cells(originalBook,originalRow)))
                throw Failure("SourceCellMismatch","Original and normalized raw cells differ.");
            var values=Cells(originalBook,originalRow,legacyNumeric:true);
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
                try { keys.Add(code,universities.GetUniversityKey(code)?.UNIVERSITY_KEY); }
                catch(Exception ex) when(ex is not OutOfMemoryException)
                { throw Failure("UniversityLookupUnavailable","University reference lookup failed."); }
            }
        return new(original,headers,rows.ToImmutable(),keys.ToImmutable());
    }
    private static bool Matches(string path,string? expected)
    { using var stream=File.OpenRead(path);return string.Equals(Convert.ToHexString(SHA256.HashData(stream)),expected,StringComparison.OrdinalIgnoreCase); }
    private static ImmutableArray<string> Cells(WorkbookPart book,Row row,bool legacyNumeric=false)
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
                value=book.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().ElementAt(int.Parse(value,CultureInfo.InvariantCulture)).InnerText ?? "";
            else if(cell.DataType?.Value==CellValues.InlineString) value=cell.InlineString?.InnerText ?? "";
            else if(cell.DataType is null||cell.DataType.Value==CellValues.Number)
            {
                var format=book.WorkbookStylesPart?.Stylesheet?.CellFormats?.Elements<CellFormat>().ElementAtOrDefault((int)(cell.StyleIndex?.Value ?? 0))?.NumberFormatId?.Value ?? 0;
                if(format is >=14 and <=22 or >=45 and <=47 || format>=164)
                    throw Failure("UnsupportedCellRepresentation","Date or custom numeric formatting requires a reviewed profile.");
                // Legacy NPOI on .NET Framework formats numeric cells through binary64/G15.
                // Only original numeric cells use this path; all business amounts remain decimal.
                if(legacyNumeric&&value.Length>0)
                    value=double.Parse(value,NumberStyles.Float,CultureInfo.InvariantCulture).ToString("G15",CultureInfo.CurrentCulture);
            }
            else if(cell.DataType.Value!=CellValues.String) throw Failure("UnsupportedCellRepresentation","Unsupported cell type.");
            if(!values.TryAdd(col-1,value.Trim())) throw Failure("InvalidCellReference","Duplicate column reference.");
        }
        return Enumerable.Range(0,values.Count==0?0:values.Keys.Max()+1).Select(i=>values.GetValueOrDefault(i,"")).ToImmutableArray();
    }
    private static AccountingImportException Failure(string code,string message)=>new([new(code,message,null,null)]);
}

[Stage("Validate")]
public sealed class IntellectualPropertyValidateStage(AccountingSeedPipelineContext context)
    : IValidateStage<IntellectualPropertySource, IntellectualPropertyValidated>
{
    public ErrorCollection<IntellectualPropertyValidated> Execute(IntellectualPropertySource input)
        => AccountingSeedStageExecution.Execute("Validate", Core, input, context, x => x.Rows.Length, x => x.Source.Rows.Length);
    private IntellectualPropertyValidated Core(IntellectualPropertySource input)
    {
        string[] expected=["年度","學校代碼","學校名稱","代表單位","方式","科技部","經濟部","農委會","內政部","衛生福利部","原子能委員會","勞動部","中研院","故宮博物院","其他部會","不須繳交科發基金之金額"];
        if(input.Headers.Length!=16||input.Headers.Distinct(StringComparer.Ordinal).Count()!=16||!expected.All(input.Headers.Contains))
            throw new AccountingImportException([new("InvalidHeaders","Sixteen unique declared headers are required.",null,null)]);
        if(input.Rows.IsEmpty) throw new AccountingImportException([new("EmptySource","At least one data row is required.",null,null)]);
        foreach(var row in input.Rows)
            if(row.Cells.Length!=16) throw new AccountingImportException([new("InvalidRowWidth","Expected sixteen cells.",row.RowNumber,null)]);
        return new(input);
    }
}

[Stage("ApplyBusinessRules")]
public sealed class IntellectualPropertyApplyBusinessRulesStage(AccountingSeedPipelineContext context, IntellectualPropertyWarningState warnings)
    : IApplyBusinessRulesStage<IntellectualPropertyValidated, IntellectualPropertyRuled>
{
    public ErrorCollection<IntellectualPropertyRuled> Execute(IntellectualPropertyValidated input)
        => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Core, input, context, x => x.Source.Rows.Length, x => x.Groups.Length, x => warnings.Capture(x.Warnings));
    private IntellectualPropertyRuled Core(IntellectualPropertyValidated input)
    {
        var source=input.Source;
        var positions=source.Headers.Select((h,i)=>(h,i)).ToDictionary(x=>x.h,x=>x.i,StringComparer.Ordinal);
        var groups=new Dictionary<(int Year,string Code,string Unit),Dictionary<string,IntellectualPropertySourceRow>>();
        foreach(var row in source.Rows)
        {
            var yearText=row.Cells[positions["年度"]];
            if(!int.TryParse(yearText,NumberStyles.Integer,CultureInfo.CurrentCulture,out var year)) throw Failure("InvalidYear","Year must be an integer.",row.RowNumber,"年度");
            var code=UniversityCode.FromText(row.Cells[positions["學校代碼"]]).Value;
            var unit=row.Cells[positions["代表單位"]].Trim();
            var kind=row.Cells[positions["方式"]].Trim() switch {
                "現金金額"=>"Cash", "股票股數" or "股票-股數"=>"Shares", "股票股價" or "股票-股價"=>"Price of shares",
                "其他項目說明" or "其他-項目說明"=>"Comment", "其他合計金額" or "其他-合計金額"=>"Other",
                _=>throw Failure("UnknownKind","Unknown intellectual property measure.",row.RowNumber,"方式") };
            var key=(year,code,unit);
            if(!groups.TryGetValue(key,out var measures)) groups.Add(key,measures=new(StringComparer.Ordinal));
            if(!measures.TryAdd(kind,row)) throw Failure("DuplicateMeasure","Duplicate measure within year, school and unit.",row.RowNumber,"方式");
        }
        string[] names=["科技部","經濟部","農委會","內政部","衛生福利部","原子能委員會","勞動部","中研院","故宮博物院","其他部會","不須繳交科發基金之金額"];
        string[] codes=["A","B","C","D","E","H","I","J","K","L","M"];
        var output=ImmutableArray.CreateBuilder<IntellectualPropertyGroup>();
        var issues=ImmutableArray.CreateBuilder<IntellectualPropertyWarning>();
        foreach(var (key,measures) in groups)
        {
            string[] required=["Cash","Shares","Price of shares","Comment","Other"];
            if(required.Any(k=>!measures.ContainsKey(k))) throw Failure("MissingMeasure","Each group requires five source measures.",measures.Values.First().RowNumber,"方式");
            if(!source.UniversityKeys.TryGetValue(key.Code,out var schoolKey)) throw Failure("UniversityLookupUnavailable","School lookup snapshot missing.",null,"學校代碼");
            var organizations=ImmutableArray.CreateBuilder<IntellectualPropertyOrganization>();
            for(var i=0;i<11;i++)
            {
                var cash=Amount(measures["Cash"],positions[names[i]],names[i]);
                var shares=Amount(measures["Shares"],positions[names[i]],names[i]);
                var price=Amount(measures["Price of shares"],positions[names[i]],names[i]);
                var other=Amount(measures["Other"],positions[names[i]],names[i]);
                var comment=measures["Comment"].Cells[positions[names[i]]].Trim();
                var rows=required.Select(k=>measures[k].RowNumber).ToImmutableArray();
                organizations.Add(new(codes[i],cash,shares,price,other,comment,rows));
                if(other>0&&(comment.Length==0||comment=="-"))
                    issues.Add(new("OtherDescriptionMissing","其他合計金額大於0時其他項目說明不可空白。",[rows[3],rows[4]],key.Year,key.Code,key.Unit,codes[i]));
                if(shares>0&&price==0)
                    issues.Add(new("SharesWithoutPrice","股數大於0時股價不可等於0。",[rows[1],rows[2]],key.Year,key.Code,key.Unit,codes[i]));
                if(shares==0&&price>0)
                    issues.Add(new("PriceWithoutShares","股價大於0時股數不可等於0。",[rows[1],rows[2]],key.Year,key.Code,key.Unit,codes[i]));
            }
            output.Add(new(key.Year,key.Code,schoolKey ?? "-",key.Unit,organizations.ToImmutable()));
        }
        var origin="";
        if(source.OriginalPath.Contains("高教",StringComparison.Ordinal)) origin="HEDB";
        if(source.OriginalPath.Contains("技專",StringComparison.Ordinal)) origin="TVEDB";
        if(source.OriginalPath.Contains("統計處",StringComparison.Ordinal)) origin="STAT";
        origin=IPWeb.ReportImport.Cli.Infrastructure.Normalization.DataSourceResolver.Resolve(context.Request.FilePath,source.OriginalPath,origin);
        return new(origin,output.ToImmutable(),issues.ToImmutable());
    }
    private static decimal Amount(IntellectualPropertySourceRow row,int column,string name)
        => decimal.TryParse(row.Cells[column],NumberStyles.Number,CultureInfo.CurrentCulture,out var value)?value:
            throw Failure("InvalidAmount","Amount must be a decimal number.",row.RowNumber,name);
    private static AccountingImportException Failure(string code,string message,int? row,string? field)=>new([new(code,message,row,field)]);
}

[Stage("ShapeTarget")]
public sealed class IntellectualPropertyShapeTargetStage(AccountingSeedPipelineContext context)
    : IShapeTargetStage<IntellectualPropertyRuled, IntellectualPropertyShaped>
{
    public ErrorCollection<IntellectualPropertyShaped> Execute(IntellectualPropertyRuled input)
        => AccountingSeedStageExecution.Execute("ShapeTarget", Core, input, context, x => x.Groups.Length, x => x.Rows.Length);
    private IntellectualPropertyShaped Core(IntellectualPropertyRuled input)
    {
        var rows=ImmutableArray.CreateBuilder<IntellectualPropertyTargetRow>();
        foreach(var group in input.Groups)
            foreach(var kind in new[]{"Cash","Shares","Price of shares","Other"})
                foreach(var item in group.Organizations)
                {
                    var amount=kind switch {"Cash"=>item.Cash,"Shares"=>item.Shares,"Price of shares"=>item.SharePrice,_=>item.OtherAmount};
                    if(amount>999999999999999999.99m||amount< -999999999999999999.99m)
                        throw new AccountingImportException([new("AmountCapacityExceeded","Amount exceeds numeric(20,2).",null,"DOLLAR")]);
                    if(decimal.Round(amount,2)!=amount)
                        throw new AccountingImportException([new("AmountPrecisionExceeded","Amount cannot be represented without rounding.",null,"DOLLAR")]);
                    rows.Add(new(group.Year,input.DataSource,group.UniversityKey,group.RepresentativeUnit,item.Organization,kind,amount,kind=="Other"?item.OtherComment:"-"));
                }
        return new(rows.ToImmutable(),input.Warnings);
    }
}

[Stage("PrepareWrite", StageBoundary.Effect)]
public sealed class IntellectualPropertyPrepareWriteStage(AccountingSeedPipelineContext context, Func<DateTime> clock)
    : IPrepareWriteStage<IntellectualPropertyShaped, IntellectualPropertyWritePlan>
{
    public ErrorCollection<IntellectualPropertyWritePlan> Execute(IntellectualPropertyShaped input)
        => AccountingSeedStageExecution.Execute("PrepareWrite", Core, input, context, x => x.Rows.Length, x => x.Rows.Length);
    private IntellectualPropertyWritePlan Core(IntellectualPropertyShaped input)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding=Encoding.GetEncoding(950,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        var time=clock().ToString("yyyy/MM/dd HH:mm:ss",CultureInfo.InvariantCulture);
        var rows=ImmutableArray.CreateBuilder<IntellectualPropertyDataModel>();
        foreach(var row in input.Rows)
        {
            foreach(var (value,length,field) in new[]{(row.UniversityKey,12,"UNIVERSITY_KEY"),(row.RepresentativeUnit,100,"REPRESENTATIVE_UNIT"),
                (row.Comment,400,"COMMENT"),(row.Kind,50,"KIND"),(row.Organization,12,"ORGANIZE"),(row.DataSource,12,"DATA_SOURCE")})
            {
                try { if(encoding.GetByteCount(value)>length) throw new AccountingImportException([new("TextCapacityExceeded","Encoded text exceeds SQL varchar capacity.",null,field)]); }
                catch(EncoderFallbackException) { throw new AccountingImportException([new("UnrepresentableText","Text cannot be represented in target code page.",null,field)]); }
            }
            rows.Add(new(0,"000000000000",1,row.DataSource,row.Year,row.UniversityKey,row.Organization,row.Amount,"Y","N",time,"Robot",1,row.Kind,row.Comment,row.RepresentativeUnit));
        }
        return new(context.Request.Target==ReportPersistenceTarget.Json,rows.ToImmutable(),input.Warnings);
    }
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class IntellectualPropertyCommitStage(AccountingSeedPipelineContext context, IIntellectualPropertyPersistence persistence)
    : ICommitStage<IntellectualPropertyWritePlan, IntellectualPropertyCommitResult>
{
    public ErrorCollection<IntellectualPropertyCommitResult> Execute(IntellectualPropertyWritePlan input)
        => AccountingSeedStageExecution.Execute("Commit", Core, input, context, x => x.Rows.Length, x => x.Persistence.PreparedRowCount);
    private IntellectualPropertyCommitResult Core(IntellectualPropertyWritePlan input)
        => new(persistence.Commit(input,context.Request),input.Warnings);
}

[Stage("ProjectResult")]
public sealed class IntellectualPropertyProjectResultStage(AccountingSeedPipelineContext context)
    : IProjectResultStage<IntellectualPropertyCommitResult, IntellectualPropertyOutcome>
{
    public IntellectualPropertyOutcome Execute(IntellectualPropertyCommitResult input)
    {
        context.RecordSuccess("ProjectResult",input.Persistence.PreparedRowCount,input.Persistence.PreparedRowCount);
        return new(true,context.SourceRowCount,input.Persistence.PreparedRowCount,[],input.Warnings,context.SnapshotStageTraces(),input.Persistence);
    }
}
