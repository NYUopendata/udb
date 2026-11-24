using System.Globalization;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace IPWeb.ReportImport.Cli.Infrastructure.Normalization;

public sealed record VerifiedPhysicalCell(int Column, string Value);
public sealed record VerifiedPhysicalRow(int RowNumber, int Ordinal, IReadOnlyList<VerifiedPhysicalCell> Cells,
    IReadOnlyList<string> StandardValues, IReadOnlyList<string> OriginalValues);
public sealed record VerifiedPhysicalWorkbook(string OriginalPath, string OriginalSheet, string OutputSheet,
    IReadOnlyDictionary<int, string> Headers, IReadOnlyList<VerifiedPhysicalRow> Rows, int SourceRowCount,
    IReadOnlyList<string> OriginalHeaders);

/// <summary>核對實體投影的原格、處置及存在欄位紀錄；業務只取得已核對的標準值。</summary>
public static class PhysicalWorkbookProvenance
{
    public static VerifiedPhysicalWorkbook Verify(string file, string manifestPath, string? sheetName,
        string[] fields, string[] flatHeaders, IReadOnlyCollection<string> profiles, bool ordinalRequired,
        bool allowSemesterMetadata = false, IReadOnlyDictionary<string, string>? approvedConstants = null)
    {
        var verified = NormalizedWorkbookProvenance.Verify(file, manifestPath, null, "school", flatHeaders);
        using var md = JsonDocument.Parse(File.ReadAllText(manifestPath));
        var m = md.RootElement;
        Require(Text(m,"normalizationMode") == "physicalProjection" && profiles.Contains(Text(m,"configId")), "Unapproved physical profile.");
        Require(sheetName is null || sheetName == verified.OutputSheet, "Output worksheet override differs.");
        using var cd = JsonDocument.Parse(File.ReadAllText(Text(m,"configPath")));
        using var rd = JsonDocument.Parse(File.ReadAllText(Text(m,"validationReportPath")));
        var mapping = cd.RootElement.GetProperty("mappings").EnumerateArray().Single(x=>Text(x,"id")==Text(m,"configId"));
        var p = mapping.GetProperty("physicalProjection");
        Require(Text(p,"sourceRowHeader")==flatHeaders[0] && Text(p,"presenceHeader")==flatHeaders[^1]
            && Text(p,"formulaPolicy")=="reject" && Text(p,"mergedPolicy") is "reject" or "declared-header-only"
            && Text(p,"blankRowPolicy")=="stop-and-report-remainder"
            && Text(p,"blankTailPolicy")=="stop-when-blank-column-index-exceeds-physical-cell-count", "Physical policy differs.");
        Require(ordinalRequired == p.TryGetProperty("sourceRowOrdinalHeader",out var ordinalHeader)
            && (!ordinalRequired || ordinalHeader.GetString()==flatHeaders[1] && Text(p,"rowInventoryPolicy")=="physical-rows"), "Ordinal declaration differs.");
        var offset=ordinalRequired?2:1;
        var columns=p.GetProperty("columns").EnumerateArray().ToDictionary(x=>x.GetProperty("sourceColumn").GetInt32(),x=>Text(x,"targetHeader"));
        Require(columns.Count>0 && columns.Keys.All(n=>n>0) && columns.Values.Distinct().Count()==columns.Count && columns.Values.All(fields.Contains), "Physical columns differ.");
        var constants=p.TryGetProperty("constantColumns",out var cc)?cc.EnumerateArray().ToArray():[];
        var absent=p.TryGetProperty("absentColumns",out var ac)?Strings(ac):[];
        // 常數欄只允許「學期=1」（allowSemesterMetadata）或呼叫端逐一核准的欄與值（例如校10-1 整張皆為弱勢學生助學金）。
        Require(constants.All(c=>c.EnumerateObject().Count()==3 && Text(c,"reason")=="profile-metadata"
            && ((allowSemesterMetadata && Text(c,"targetHeader")=="學期" && Text(c,"value")=="1")
                || (approvedConstants is not null && approvedConstants.TryGetValue(Text(c,"targetHeader"), out var approved) && approved==Text(c,"value")))), "Unapproved constant metadata.");
        var constantsByHeader=constants.ToDictionary(x=>Text(x,"targetHeader"));
        Require(absent.Distinct().Count()==absent.Length && absent.All(fields.Contains)
            && columns.Values.Concat(constantsByHeader.Keys).Concat(absent).Distinct().Count()==columns.Count+constants.Length+absent.Length, "Physical/derived/absent partition overlaps.");
        if(p.TryGetProperty("constantColumns",out _) || p.TryGetProperty("absentColumns",out _))
            Require(fields.ToHashSet().SetEquals(columns.Values.Concat(constantsByHeader.Keys).Concat(absent)), "Incomplete semantic partition.");
        foreach(var name in new[]{"sourceRowLedger","excludedRows"})
            Require(JsonElement.DeepEquals(m.GetProperty(name),rd.RootElement.GetProperty(name)), $"Report {name} differs.");
        var originalReadable=m.TryGetProperty("sourceConversion",out var conversion)?Text(conversion,"convertedPath"):verified.OriginalPath;
        var raw=ReadPhysical(originalReadable,verified.OriginalSheet);
        var headerRows=m.GetProperty("sourceHeaderRows").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
        Require(headerRows.Length>0 && headerRows.SequenceEqual(Enumerable.Range(1,headerRows.Length))
            && m.GetProperty("sourceDataStartRow").GetInt32()==headerRows[^1]+1, "Header extent differs.");
        var declaredHeaders=mapping.GetProperty("sourceHeaders").EnumerateArray().Select(Strings).ToArray();
        Require(declaredHeaders.Length==headerRows.Length, "Header declaration count differs.");
        if(Text(p,"mergedPolicy")=="declared-header-only")
        {
            Require(p.GetProperty("headerRows").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(headerRows), "Header rows policy differs.");
            Require(raw.Merges.Order().SequenceEqual(Strings(p.GetProperty("headerMergedRanges")).Order())
                && raw.Merges.Order().SequenceEqual(Strings(m.GetProperty("sourceHeaderMergedRanges")).Order()), "Header merges differ.");
            foreach(var name in new[]{"sourceHeaderLedger","sourceHeaderMergedRanges"})
                Require(JsonElement.DeepEquals(m.GetProperty(name),rd.RootElement.GetProperty(name)), $"Report {name} differs.");
            var headers=m.GetProperty("sourceHeaderLedger").EnumerateArray().ToArray();
            Require(headers.Length==headerRows.Length,"Header ledger count differs.");
            for(var i=0;i<headers.Length;i++)
            {
                Require(headers[i].GetProperty("sourceRow").GetInt32()==headerRows[i]
                    && SamePadded(Strings(headers[i].GetProperty("sourceValues")),declaredHeaders[i]),"Header ledger values differ from config.");
                CheckRawCells(headers[i],raw.Rows.GetValueOrDefault(headerRows[i],[]),headerRows[i]);
            }
            Require(raw.Merges.All(range=>range.Split(':').All(coordinate=>RowNumber(coordinate)<=headerRows[^1])),"Merge outside declared header.");
        }
        else Require(raw.Merges.Length==0,"Original merges are forbidden.");
        var ledger=m.GetProperty("sourceRowLedger").EnumerateArray().ToArray();
        Require(ledger.Length==m.GetProperty("sourceRowCount").GetInt32(),"Source inventory count differs.");
        var expectedRows=ordinalRequired?raw.Rows.Keys.Where(n=>n>headerRows[^1]).ToArray():Enumerable.Range(headerRows[^1]+1,raw.Rows.Keys.Max()-headerRows[^1]).ToArray();
        Require(ledger.Select(e=>e.GetProperty("sourceRow").GetInt32()).SequenceEqual(expectedRows),"Source inventory coverage differs.");
        if(ordinalRequired)
            Require(m.GetProperty("sourcePhysicalRowNumbers").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(raw.Rows.Keys)
                && m.GetProperty("sourceLastRowNumber").GetInt32()==raw.Rows.Keys.Max(),"Original physical row inventory differs.");
        var excluded=m.GetProperty("excludedRows").EnumerateArray().ToDictionary(e=>e.GetProperty("sourceRow").GetInt32());
        var indices=fields.Select((h,i)=>(h,i)).ToDictionary(x=>x.h,x=>x.i);
        var result=new List<VerifiedPhysicalRow>();var outputIndex=0;var stopped=false;
        for(var ordinal=0;ordinal<ledger.Length;ordinal++)
        {
            var entry=ledger[ordinal];var number=entry.GetProperty("sourceRow").GetInt32();
            if(ordinalRequired) Require(entry.GetProperty("sourceRowOrdinal").GetInt32()==ordinal,"Source ordinal differs.");
            var actual=raw.Rows.GetValueOrDefault(number,[]);CheckRawCells(entry,actual,number);
            var originalValues=Strings(entry.GetProperty("sourceValues"));
            Require(actual.All(c=>c.Column<=originalValues.Length && originalValues[c.Column-1]==c.RawValue)
                && Enumerable.Range(1,originalValues.Length).All(n=>actual.Any(c=>c.Column==n)||originalValues[n-1]==""),"Source values lack physical binding.");
            var original=entry.GetProperty("sourceCells").EnumerateArray().ToDictionary(c=>Text(c,"coordinate"));
            foreach (var cell in original.Values)
            {
                var textCell=cell.GetProperty("type").GetString() is "s" or "str" or "inlineStr";
                if (textCell || cell.GetProperty("physicalBlank").GetBoolean())
                    Require(Text(cell,"value")==Text(cell,"rawValue"),"Original text/blank value was changed.");
                else if (Text(cell,"rawValue").Length>0)
                {
                    var formatId=cell.GetProperty("numberFormatId").GetInt32().ToString(CultureInfo.InvariantCulture);
                    Require(p.GetProperty("numericFormats").TryGetProperty(formatId,out var format),"Undeclared numeric format.");
                    if(format.ValueKind==JsonValueKind.Object && Text(format,"policy")=="finite-raw-lexeme")
                        Require(Text(cell,"value")==Text(cell,"rawValue") && Text(cell,"numberFormatCode")==Text(format,"formatCode"),"Finite raw numeric lexeme differs.");
                }
            }
            stopped |= actual.Length==0 || actual.All(c=>c.PhysicalBlank);
            var isExcluded=excluded.TryGetValue(number,out var exclusion);
            Require(stopped==isExcluded,"Excluded rows must cover the physical blank row and remainder.");
            var outputs=entry.GetProperty("outputs").EnumerateArray().ToArray();
            var omissions=entry.GetProperty("omittedCells").EnumerateArray().ToArray();
            var derived=entry.TryGetProperty("derivedColumns",out var dc)?dc.EnumerateArray().ToArray():[];
            var missing=entry.TryGetProperty("missingColumns",out var mc)?mc.EnumerateArray().ToArray():[];
            Require(missing.Select(x=>Text(x,"targetHeader")).SequenceEqual(absent)
                && missing.All(x=>x.EnumerateObject().Count()==2 && Text(x,"reason")=="source-column-absent"),"Absent ledger differs.");
            if(isExcluded)
            {
                Require(outputs.Length==0 && derived.Length==0 && Text(exclusion,"reason")=="after-first-physical-blank-row"
                    && JsonElement.DeepEquals(exclusion.GetProperty("sourceCells"),entry.GetProperty("sourceCells"))
                    && JsonElement.DeepEquals(exclusion.GetProperty("sourceValues"),entry.GetProperty("sourceValues"))
                    && (!ordinalRequired || exclusion.GetProperty("sourceRowOrdinal").GetInt32()==ordinal),"Excluded original row differs.");
            }
            var covered=new HashSet<string>();
            foreach(var omission in omissions)
            {
                var coordinate=Text(omission,"coordinate");Require(covered.Add(coordinate)&&original.ContainsKey(coordinate),"Omission source overlap.");
                var cell=original[coordinate];var reason=Text(omission,"reason");
                Require(reason switch { "not-selected-column"=>!isExcluded&&!columns.ContainsKey(cell.GetProperty("column").GetInt32()),
                    "after-first-physical-blank-row"=>isExcluded,
                    "after-physical-blank-tail-break"=>!isExcluded && actual.Take(Array.FindIndex(actual,c=>c.Coordinate==coordinate)+1).Any(c=>c.PhysicalBlank&&c.Column-1>actual.Length),_=>false },"Invalid omission disposition.");
            }
            var semantic=new List<VerifiedPhysicalCell>();
            var output=isExcluded?null:verified.Rows.ElementAtOrDefault(outputIndex);
            if(!isExcluded)
            {
                Require(output is not null && output.OriginalRows.Count==1 && output.OriginalRows[0].RowNumber==number
                    && output.Cells[0]==number.ToString(CultureInfo.InvariantCulture)
                    && (!ordinalRequired || output.Cells[1]==ordinal.ToString(CultureInfo.InvariantCulture)),"Output source row binding differs.");
                var presence=JsonSerializer.Deserialize<string[]>(output!.Cells[^1])??[];
                Require(presence.Distinct().Count()==presence.Length && presence.SequenceEqual(outputs.Select(x=>Text(x,"targetHeader")))
                    && presence.All(h=>indices.ContainsKey(h)&&!constantsByHeader.ContainsKey(h)&&!absent.Contains(h)),"Presence ledger differs.");
                Require(fields.Where(h=>!presence.Contains(h)&&!constantsByHeader.ContainsKey(h)).All(h=>output.Cells[indices[h]+offset]==""),"Absent physical value is not empty.");
            }
            foreach(var cell in outputs)
            {
                var coordinate=Text(cell,"sourceCoordinate");var target=Text(cell,"targetHeader");var value=Text(cell,"value");
                Require(covered.Add(coordinate)&&original.TryGetValue(coordinate,out var sourceCell),"Output source overlap.");
                sourceCell=original[coordinate];
                Require(columns.GetValueOrDefault(sourceCell.GetProperty("column").GetInt32())==target && Text(sourceCell,"value")==value
                    && cell.GetProperty("outputRow").GetInt32()==output!.RowNumber && output.Cells[indices[target]+offset]==value,"Output physical cell binding differs.");
                semantic.Add(new(indices[target],value));
            }
            var omitted=omissions.Select(x=>Text(x,"coordinate")).ToHashSet();
            Require(covered.Count==actual.Length && actual.Select(c=>c.Coordinate).Where(c=>!omitted.Contains(c)).SequenceEqual(outputs.Select(x=>Text(x,"sourceCoordinate"))),"Original physical order or coverage differs.");
            Require(derived.Length==(isExcluded?0:constants.Length),"Derived ledger count differs.");
            for(var i=0;i<derived.Length;i++)
            {
                var item=derived[i];var declaration=constants[i];var header=Text(item,"targetHeader");
                Require(item.EnumerateObject().Count()==4 && header==Text(declaration,"targetHeader") && Text(item,"reason")=="profile-metadata"
                    && Text(item,"value")==Text(declaration,"value") && item.GetProperty("outputRow").GetInt32()==output!.RowNumber
                    && output.Cells[indices[header]+offset]==Text(item,"value"),"Derived metadata differs.");
                semantic.Add(new(indices[header],Text(item,"value")));
            }
            if(!isExcluded){result.Add(new(number,ordinal,semantic,output!.Cells.Skip(offset).Take(fields.Length).ToArray(),originalValues));outputIndex++;}
        }
        Require(outputIndex==verified.Rows.Count && excluded.Keys.All(expectedRows.Contains),"Unaccounted output/excluded rows.");
        return new(verified.OriginalPath,verified.OriginalSheet,verified.OutputSheet,indices.Where(x=>!absent.Contains(x.Key)).ToDictionary(x=>x.Value,x=>x.Key),result,ledger.Length,declaredHeaders[^1]);
    }

    private sealed record RawCell(string Coordinate,int Column,string RawValue,bool PhysicalBlank,string? Type,int? NumberFormatId,string? NumberFormatCode);
    private sealed record RawSheet(Dictionary<int,RawCell[]> Rows,string[] Merges);
    private static RawSheet ReadPhysical(string file,string sheetName)
    {
        using var document=SpreadsheetDocument.Open(file,false);var book=document.WorkbookPart!;
        var sheet=book.Workbook.Sheets!.Elements<Sheet>().Single(s=>s.Name?.Value==sheetName);
        var worksheet=((WorksheetPart)book.GetPartById(sheet.Id!.Value!)).Worksheet;
        Require(!worksheet.Descendants<CellFormula>().Any(),"Physical original formulas are forbidden.");
        var shared=book.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().Select(s=>s.InnerText).ToArray()??[];
        var styles=book.WorkbookStylesPart?.Stylesheet;
        var formats=styles?.CellFormats?.Elements<CellFormat>().Select(f=>checked((int)(f.NumberFormatId?.Value??0))).ToArray()??[0];
        if(formats.Length==0)formats=[0];
        var codes=new Dictionary<int,string>{{0,"General"},{3,"#,##0"},{9,"0%"},{10,"0.00%"},{49,"@"}};
        foreach(var format in styles?.NumberingFormats?.Elements<NumberingFormat>()??[])
            codes[checked((int)format.NumberFormatId!.Value)]=format.FormatCode!.Value!;
        var rows=new Dictionary<int,RawCell[]>();
        foreach(var row in worksheet.Descendants<Row>())
        {
            var number=checked((int)row.RowIndex!.Value);
            rows.Add(number,row.Elements<Cell>().Select(c=>
            {
                var coordinate=c.CellReference?.Value??"";var column=0;
                foreach(var letter in coordinate.TakeWhile(char.IsLetter))column=checked(column*26+char.ToUpperInvariant(letter)-'A'+1);
                Require(column>0&&RowNumber(coordinate)==number,"Original cell coordinate differs.");
                var value=c.CellValue?.InnerText??"";
                if(c.DataType?.Value==CellValues.InlineString)value=c.InlineString?.InnerText??"";
                else if(c.DataType?.Value==CellValues.SharedString)value=shared[int.Parse(value,CultureInfo.InvariantCulture)];
                var style=checked((int)(c.StyleIndex?.Value??0));
                int? formatId=style<formats.Length?formats[style]:null;
                return new RawCell(coordinate,column,value,c.CellValue is null&&c.InlineString is null&&c.DataType is null,c.DataType?.InnerText,
                    formatId,formatId is int id?codes.GetValueOrDefault(id):null);
            }).ToArray());
        }
        return new(rows,worksheet.Descendants<MergeCell>().Select(c=>c.Reference!.Value!).ToArray());
    }
    private static void CheckRawCells(JsonElement entry,RawCell[] actual,int number)
    {
        var cells=entry.GetProperty("sourceCells").EnumerateArray().ToArray();
        Require(cells.Length==actual.Length,"Original physical cell count differs.");
        for(var i=0;i<cells.Length;i++)
            Require(Text(cells[i],"coordinate")==actual[i].Coordinate && cells[i].GetProperty("column").GetInt32()==actual[i].Column
                && Text(cells[i],"rawValue")==actual[i].RawValue && cells[i].GetProperty("physicalBlank").GetBoolean()==actual[i].PhysicalBlank
                && cells[i].GetProperty("type").GetString()==actual[i].Type
                && (cells[i].GetProperty("numberFormatId").ValueKind==JsonValueKind.Null?null:(int?)cells[i].GetProperty("numberFormatId").GetInt32())==actual[i].NumberFormatId
                && (!cells[i].TryGetProperty("numberFormatCode",out var code)||code.GetString()==actual[i].NumberFormatCode),$"Original physical cell differs at row {number}.");
    }
    private static bool SamePadded(string[] raw,string[] declared)
        => raw.Skip(declared.Length).All(string.IsNullOrEmpty)
            && Enumerable.Range(0,declared.Length).All(i=>(i<raw.Length?raw[i]:"")==declared[i]);
    private static int RowNumber(string coordinate)=>int.Parse(new string(coordinate.SkipWhile(char.IsLetter).ToArray()),CultureInfo.InvariantCulture);
    private static string Text(JsonElement e,string name)=>e.GetProperty(name).GetString()??"";
    private static string[] Strings(JsonElement a)=>a.EnumerateArray().Select(x=>x.GetString()??"").ToArray();
    private static void Require(bool condition,string message){if(!condition)throw new InvalidDataException(message);}
}
