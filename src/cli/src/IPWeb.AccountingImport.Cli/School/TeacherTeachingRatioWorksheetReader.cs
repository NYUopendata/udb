using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.School;

public sealed class TeacherTeachingRatioWorksheetReader
{
    private static readonly string[] Profiles=["school17-technical-raw","school17-higher-raw-113-2","school17-higher-raw-114-1","school17-technical-base","school17-technical-correction","school17-higher-113-2","school17-higher-114-1"];
    public TeacherTeachingRatioSourceWorkbook Read(TeacherTeachingRatioImportRequest request)
    {
        try { return ReadNormalized(request); }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or JsonException or InvalidDataException or InvalidOperationException or KeyNotFoundException or ArgumentException or FormatException or OverflowException or IndexOutOfRangeException)
        {throw new SchoolImportException([new("InvalidSourceManifest",e.Message,null,null)]);}
    }
    private static TeacherTeachingRatioSourceWorkbook ReadNormalized(TeacherTeachingRatioImportRequest request)
    {
        if(string.IsNullOrWhiteSpace(request.SourceManifestPath))throw new InvalidDataException("Shared manifest is required.");
        using var manifest=JsonDocument.Parse(File.ReadAllText(request.SourceManifestPath));var root=manifest.RootElement;
        if(root.GetProperty("schema").GetString()!="ipweb.school.normalized-sheet.v1")throw new InvalidDataException("Shared manifest schema is required.");
        var original=root.GetProperty("sourcePath").GetString()!;var output=root.GetProperty("outputPath").GetString()!;var configPath=root.GetProperty("configPath").GetString()!;
        var paths=new[]{original,output,Path.GetFullPath(request.SourceManifestPath),configPath};
        if(paths.Any(p=>!Path.IsPathFullyQualified(p))||paths.Select(Path.GetFullPath).Distinct(StringComparer.Ordinal).Count()!=paths.Length||Path.GetFullPath(output)!=Path.GetFullPath(request.FilePath))throw new InvalidDataException("Manifest paths must be distinct absolute paths matching input.");
        foreach(var path in paths){if(new FileInfo(path).LinkTarget is not null)throw new InvalidDataException("Symlinks are not supported.");for(var parent=Directory.GetParent(path);parent is not null;parent=parent.Parent)if(parent.LinkTarget is not null)throw new InvalidDataException("Symlink directories are not supported.");}
        if(!HashMatches(original,root.GetProperty("sourceSha256").GetString())||!HashMatches(output,root.GetProperty("outputSha256").GetString()))throw new InvalidDataException("Source and normalized SHA mismatch.");
        if(!HashMatches(configPath,root.GetProperty("configSha256").GetString()))throw new InvalidDataException("Config SHA mismatch.");
        using var config=JsonDocument.Parse(File.ReadAllText(configPath));if(config.RootElement.GetProperty("schema").GetString()!="ipweb.school.normalization-config.v1")throw new InvalidDataException("Config schema mismatch.");
        var id=root.GetProperty("configId").GetString();var candidates=config.RootElement.GetProperty("mappings").EnumerateArray().Where(m=>m.GetProperty("id").GetString()==id).ToArray();
        if(!Profiles.Contains(id)||candidates.Length!=1)throw new InvalidDataException("Config mapping not found.");var mapping=candidates[0];
        if(!JsonNode.DeepEquals(JsonNode.Parse(mapping.GetRawText()),JsonNode.Parse(root.GetProperty("configMapping").GetRawText())))throw new InvalidDataException("Config mapping mismatch.");
        if(mapping.GetProperty("target").GetProperty("table").GetString()!="SIRD_REGULAR_ADJUNCT_TEACHER_RATIO")throw new InvalidDataException("Config target mismatch.");
        if(mapping.GetProperty("sheetName").GetString()!=root.GetProperty("sourceSheet").GetString())throw new InvalidDataException("Config mapping mismatch.");
        if(root.GetProperty("projectionVersion").GetInt32()!=1)throw new InvalidDataException("Projection version mismatch.");
        if(mapping.GetProperty("projection").GetProperty("ledgerPolicy").GetString()!="all-physical-cells-v1")throw new InvalidDataException("Complete source ledger policy is required.");
        var headers=TeacherTeachingRatioHeaderMapBuilder.LegacyHeaders;
        if(!Strings(root.GetProperty("headers")).SequenceEqual(headers)||!Strings(mapping.GetProperty("headers")).SequenceEqual(headers))throw new InvalidDataException("Output headers mismatch.");
        var outputSheet=root.GetProperty("outputSheet").GetString();if(request.SheetName is not null&&request.SheetName!=outputSheet)throw new InvalidDataException("Output sheet mismatch.");
        using var doc=SpreadsheetDocument.Open(output,false);var book=doc.WorkbookPart??throw new InvalidDataException("Missing workbook.");var selected=book.Workbook.Sheets!.Elements<Sheet>().Where(s=>s.Name?.Value==outputSheet).ToArray();if(selected.Length!=1)throw new InvalidDataException("Output sheet mismatch.");
        var sheet=(WorksheetPart)book.GetPartById(selected[0].Id!.Value!);if(sheet.Worksheet.Descendants<MergeCell>().Any()||sheet.Worksheet.Descendants<CellFormula>().Any())throw new InvalidDataException("Normalized cells must be plain text.");
        var rows=sheet.Worksheet.Descendants<Row>().ToArray();if(rows.Length!=root.GetProperty("dataRowCount").GetInt32()+1)throw new InvalidDataException("Output row count mismatch.");
        var shared=book.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().Select(x=>x.InnerText).ToArray()??[];var flat=new List<string[]>();
        for(int r=0;r<rows.Length;r++)
        {
            var cells=rows[r].Elements<Cell>().ToArray();if(rows[r].RowIndex?.Value!=r+1||cells.Length!=9)throw new InvalidDataException("Fixed rows require nine contiguous cells.");var values=new string[9];
            for(int c=0;c<9;c++){var cell=cells[c];if(cell.CellReference?.Value!=$"{(char)('A'+c)}{r+1}")throw new InvalidDataException("Fixed cell coordinate mismatch.");values[c]=cell.DataType?.Value==CellValues.InlineString?cell.InlineString?.InnerText??"":cell.DataType?.Value==CellValues.SharedString?shared[int.Parse(cell.CellValue!.InnerText,CultureInfo.InvariantCulture)]:cell.DataType?.Value==CellValues.String?cell.CellValue?.InnerText??"":throw new InvalidDataException("Normalized cells must be text.");}flat.Add(values);
        }
        if(flat.Count==0||!flat[0].SequenceEqual(headers))throw new InvalidDataException("Output headers mismatch.");
        var count=ValidateLedger(root,flat);var sourceNumbers=Ints(root.GetProperty("sourceRowNumbers"));
        return new(original,outputSheet!,headers,flat.Skip(1).Select((v,i)=>new TeacherTeachingRatioWorksheetRow(sourceNumbers[i],v)).ToArray(),"shared_projection_fixed_9",count);
    }
    private static int ValidateLedger(JsonElement root,IReadOnlyList<string[]> flat)
    {
        var sourceRows=Ints(root.GetProperty("sourceRowNumbers"));var headerRows=Ints(root.GetProperty("sourceHeaderRows"));var start=root.GetProperty("sourceDataStartRow").GetInt32();var end=root.GetProperty("sourceDataEndRow").GetInt32();
        if(headerRows.Length==0||sourceRows.Length!=flat.Count-1||sourceRows.Any(n=>n<=headerRows.Max())||!sourceRows.SequenceEqual(sourceRows.Distinct().Order())||start!=headerRows.Max()+1||end<start)throw new InvalidDataException("Source row mapping mismatch.");
        var ledger=root.GetProperty("sourceWorksheetLedger");if(ledger.GetProperty("version").GetInt32()!=1)throw new InvalidDataException("Ledger version mismatch.");
        var physical=ledger.GetProperty("physicalRows").EnumerateArray().ToArray();var physicalNumbers=physical.Select(r=>r.GetProperty("sourceRow").GetInt32()).ToArray();
        if(physicalNumbers.Length==0||physicalNumbers[0]!=1||!physicalNumbers.SequenceEqual(physicalNumbers.Distinct().Order()))throw new InvalidDataException("Physical row inventory mismatch.");
        var inventory=ledger.GetProperty("dataRows").EnumerateArray().ToArray();var dataNumbers=inventory.Select(r=>r.GetProperty("sourceRow").GetInt32()).ToArray();
        if(!dataNumbers.SequenceEqual(physicalNumbers.Where(n=>n>=start&&n<=end)))throw new InvalidDataException("Original data row inventory mismatch.");
        var excluded=root.GetProperty("excludedRows").EnumerateArray().ToDictionary(r=>r.GetProperty("sourceRow").GetInt32());
        var kept=inventory.Where(r=>r.GetProperty("kind").GetString()=="retained").ToArray();var rejected=inventory.Where(r=>r.GetProperty("kind").GetString()=="excluded").ToArray();
        if(kept.Length+rejected.Length!=inventory.Length||!kept.Select(r=>r.GetProperty("sourceRow").GetInt32()).SequenceEqual(sourceRows)||!rejected.Select(r=>r.GetProperty("sourceRow").GetInt32()).SequenceEqual(excluded.Keys))throw new InvalidDataException("Excluded and retained rows must partition inventory.");
        foreach(var row in rejected){var original=excluded[row.GetProperty("sourceRow").GetInt32()];var reason=row.GetProperty("reason").GetString();if(string.IsNullOrWhiteSpace(reason)||reason!=original.GetProperty("reason").GetString()||original.GetProperty("kind").GetString() is not ("selection" or "approved-problem"))throw new InvalidDataException("Excluded reason mismatch.");}
        for(int i=0;i<kept.Length;i++)if(kept[i].GetProperty("outputRow").GetInt32()!=i+2)throw new InvalidDataException("Output ordinal mismatch.");
        var coordinates=new HashSet<string>(StringComparer.Ordinal);var count=0;
        foreach(var row in physical)
        {
            var number=row.GetProperty("sourceRow").GetInt32();var cells=row.GetProperty("cells").EnumerateArray().ToArray();var outputs=new Dictionary<int,string>();
            foreach(var cell in cells)
            {
                count++;var coordinate=cell.GetProperty("coordinate").GetString()!;var match=Regex.Match(coordinate,"^[A-Z]+([1-9][0-9]*)$");if(!match.Success||int.Parse(match.Groups[1].Value,CultureInfo.InvariantCulture)!=number||!coordinates.Add(coordinate))throw new InvalidDataException("Physical cell partition mismatch.");
                var disposition=cell.GetProperty("disposition").GetString();if(disposition is not("header" or "retained-output" or "source-column-not-selected" or "outside-source-range" or "selection" or "approved-problem" or "after-data-boundary"))throw new InvalidDataException("Unknown cell disposition.");
                if(number<start&&disposition!="header"||number>end&&disposition!="after-data-boundary"||number>=start&&number<=end&&disposition is "header" or "after-data-boundary")throw new InvalidDataException("Cell disposition outside row scope.");
                if(excluded.TryGetValue(number,out var exclusion)&&disposition!=exclusion.GetProperty("kind").GetString()&&disposition!="outside-source-range")throw new InvalidDataException("Excluded cell disposition mismatch.");
                if(disposition=="retained-output")
                {if(!sourceRows.Contains(number))throw new InvalidDataException("Output cell on excluded row.");var column=cell.GetProperty("outputColumn").GetInt32();if(column<1||column>9||!outputs.TryAdd(column,cell.GetProperty("rawValue").GetString()!))throw new InvalidDataException("Output cell mapping mismatch.");}
                else if(cell.TryGetProperty("outputColumn",out _))throw new InvalidDataException("Non-output cell cannot bind output.");
            }
            if(excluded.TryGetValue(number,out var excludedRow))
            {
                var raw=cells.ToDictionary(c=>CoordinateColumn(c.GetProperty("coordinate").GetString()!),c=>c.GetProperty("rawValue").GetString());
                var values=Strings(excludedRow.GetProperty("sourceValues"));
                for(int c=1;c<=Math.Max(values.Length,raw.Keys.DefaultIfEmpty().Max());c++)
                    if((c<=values.Length?values[c-1]:"")!=(raw.GetValueOrDefault(c)??""))throw new InvalidDataException("Excluded original values differ from physical cells.");
                var sourceColumns=Ints(root.GetProperty("configMapping").GetProperty("projection").GetProperty("sourceColumns"));
                if(!Strings(excludedRow.GetProperty("projectedSourceValues")).SequenceEqual(sourceColumns.Select(c=>raw.GetValueOrDefault(c)??"")))throw new InvalidDataException("Excluded projected values differ from physical cells.");
            }
            var index=Array.IndexOf(sourceRows,number);if(index>=0&&(outputs.Count!=9||Enumerable.Range(1,9).Any(c=>!outputs.TryGetValue(c,out var value)||value!=flat[index+1][c-1])))throw new InvalidDataException("Original cells and flat values differ.");
        }
        if(count!=ledger.GetProperty("physicalCellCount").GetInt32())throw new InvalidDataException("Physical cell count mismatch.");
        var sheets=new HashSet<string>(StringComparer.Ordinal);foreach(var excludedSheet in root.GetProperty("scopeExcluded").EnumerateArray()){var name=excludedSheet.GetProperty("sheetName").GetString()!;if(string.IsNullOrEmpty(name)||!sheets.Add(name)||name==root.GetProperty("sourceSheet").GetString()||excludedSheet.GetProperty("sourceSha256").GetString()!=root.GetProperty("sourceSha256").GetString()||excludedSheet.GetProperty("reason").GetString()!="not-selected-worksheet")throw new InvalidDataException("Other-sheet scope mismatch.");}
        return inventory.Length;
    }
    private static int CoordinateColumn(string coordinate)
    {
        var result=0;foreach(var c in coordinate){if(c<'A'||c>'Z')break;result=checked(result*26+c-'A'+1);}return result;
    }
    private static bool HashMatches(string path,string? hash)=>string.Equals(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))),hash,StringComparison.OrdinalIgnoreCase);
    private static string?[] Strings(JsonElement element)=>element.EnumerateArray().Select(x=>x.GetString()).ToArray();
    private static int[] Ints(JsonElement element)=>element.EnumerateArray().Select(x=>x.GetInt32()).ToArray();
}
