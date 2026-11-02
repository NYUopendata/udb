from pathlib import Path
p=Path('src/cli/src/IPWeb.AccountingImport.Cli/School/SirdOpenDataWebsiteListStages.cs');s=p.read_text();b=Path('src/cli/src/IPWeb.AccountingImport.Cli/School/SirdDirectorAndSupervisorListStages.cs').read_text();block=b[b.index('    public SirdDirectorAndSupervisorListSource Execute'):b.index('\n[Stage("Validate")]')].replace('SirdDirectorAndSupervisorList','SirdOpenDataWebsiteList').replace('校13須共用Python固定13','校14須共用Python固定10')
a=block.index('    public SirdOpenDataWebsiteListSource Execute');z=block.index('    private static readonly string[] Fields',a);block=block[:a]+'''    public SirdOpenDataWebsiteListSource Execute(ImportRequest input)
    {
        SirdOpenDataWebsiteListSource result;
        try { result=ReadNormalized(input); }
        catch(Exception ex) when(ex is not OutOfMemoryException) { throw Fail("InvalidNormalizedInput", "校14須共用Python固定10文字欄及完整原件/config追溯。"); }
        try { SirdOpenDataWebsiteListExcelReportExporter.ValidatePath(input,result.OriginalPath,options??new()); }
        catch(Exception ex) when(ex is not OutOfMemoryException) { throw Fail("InvalidReportOutput",ex.Message); }
        return result;
    }
'''+block[z:]
a=block.index('    private static readonly string[] Fields');z=block.index('\n',a);block=block[:a]+'''    private static readonly string[] Fields=["學年度","學校代碼","學校名稱","課程資訊公開網址","採購案件公告網址","學校資訊公開網址","採購案件公告網址2"];'''+block[z:]
block=block.replace('school-sird-director-and-supervisor-list-hedb-114','school-sird-opendata-website-list-hedb-114').replace('school-sird-director-and-supervisor-list-tvedb-114','school-sird-opendata-website-list-tvedb-114').replace('or "school-sird-opendata-website-list-tvedb-114")','or "school-sird-opendata-website-list-tvedb-114" or "school-sird-opendata-website-list-controlled-seven-114")')
a=block.index('        string[] expectedSourceHeaders=');z=block.index('        var declaredHeaders=',a);block=block[:a]+'''        var seven=id=="school-sird-opendata-website-list-controlled-seven-114";
        string[] expectedSourceHeaders=seven?Fields.Take(4).Concat([Fields[6]]).Concat(Fields.Skip(4).Take(2)).ToArray():Fields.Take(6).ToArray();
        var expectedSheet="工作表1";
'''+block[z:]
block=block.replace('mapped.Count!=Fields.Length','mapped.Count!=expectedSourceHeaders.Length')
needle='        var mapped = policy.GetProperty("columns")';a=block.index(needle);block=block[:a]+'''        var absent=seven?Array.Empty<string>():new[]{Fields[6]};
        if(policy.GetProperty("constantColumns").GetArrayLength()!=0 || !Strings(policy.GetProperty("absentColumns")).SequenceEqual(absent)) throw new InvalidDataException("Optional source-column absence must be explicit.");
'''+block[a:]
block=block.replace('var headers = Fields.Select((h,i) => (h,i)).ToDictionary(x => x.i, x => x.h);','var headers = Fields.Select((h,i) => (h,i)).Where(x=>!absent.Contains(x.h)).ToDictionary(x => x.i, x => x.h);').replace('Fields.Where(h => !presence.Contains(h)).Any(h => flat[nextOutput-1][indices[h]+2] != "")','Fields.Where(h => !presence.Contains(h)).Any(h => flat[nextOutput-1][Array.IndexOf(Fields,h)+2] != "")')
block=block.replace('        var rows = new List<SirdOpenDataWebsiteListSourceRow>();','        var rows = new List<SirdOpenDataWebsiteListSourceRow>();\n        var reportRows=new List<SirdOpenDataWebsiteListOriginalReportRow>();')
needle='            var covered = new HashSet<string>';a=block.index(needle);block=block[:a]+'''            var rawValues=Strings(entry.GetProperty("sourceValues"));
            if(rawValues.Length>expectedSourceHeaders.Length || entry.GetProperty("derivedColumns").GetArrayLength()!=0) throw new InvalidDataException("Original report values or derived columns differ.");
            var missing=entry.GetProperty("missingColumns").EnumerateArray().ToArray();
            if(!missing.Select(x=>x.GetProperty("targetHeader").GetString()).SequenceEqual(absent) || missing.Any(x=>x.GetProperty("reason").GetString()!="source-column-absent")) throw new InvalidDataException("Original missing-column reasons differ.");
            var rawReport=Enumerable.Range(0,expectedSourceHeaders.Length).Select(i=>i<rawValues.Length?rawValues[i]:"").ToArray();
            var originalColumns=new HashSet<int>();
            foreach(var cell in cells.Values)
            {
                var col=cell.GetProperty("column").GetInt32();
                if(col<1 || col>rawReport.Length || !originalColumns.Add(col) || cell.GetProperty("coordinate").GetString()!=$"{ExcelColumnName(col-1)}{number}" || cell.GetProperty("rawValue").GetString()!=rawReport[col-1] || cell.GetProperty("value").GetString()!=rawReport[col-1]) throw new InvalidDataException("Original report cell/value binding differs.");
            }
            if(Enumerable.Range(1,rawReport.Length).Any(c=>!originalColumns.Contains(c)&&rawReport[c-1]!="")) throw new InvalidDataException("Report value has no original cell.");
'''+block[a:]
block=block.replace('rows.Add(new(number,business));','rows.Add(new(number,business));\n                reportRows.Add(new(number,rawReport));').replace('if (original.Contains(token, StringComparison.Ordinal))','if (Path.GetFileName(original).Contains(token, StringComparison.Ordinal))').replace('return new(original,source,headers,rows);','return new(original,source,headers,rows,expectedSourceHeaders,reportRows);')
a=s.index('    public SirdOpenDataWebsiteListSource Execute');z=s.index('\n[Stage("Validate")]',a);s=s[:a]+block+s[z:];s=s.replace('                if (cell.IsBlank && cell.Column > row.Cells.Count) break;\n','').replace('var cells = row.Cells.OrderBy(c => c.Column).ToArray();','var cells = row.Cells.ToArray();');p.write_text(s)
p=Path('src/cli/src/IPWeb.AccountingImport.Cli/School/SirdOpenDataWebsiteListExcelReportExporter.cs');s=p.read_text();a=s.index('            var headers =');z=s.index('            AddSheet(book, "問題資料"',a);s=s[:a]+'''            var headers = report.Source.OriginalReportHeaders ?? report.Source.Headers.OrderBy(h=>h.Key).Select(h=>h.Value).ToArray();
            var originalRows=report.Source.OriginalReportRows ?? report.Source.Rows.Select(row=>new SirdOpenDataWebsiteListOriginalReportRow(row.RowNumber,report.Source.Headers.OrderBy(h=>h.Key).Select(h=>row.Cells.Single(c=>c.Column==h.Key).Value).ToArray())).ToArray();
            var rows = new List<IReadOnlyList<string>> { headers.Concat(["來源列號", "問題數", "問題摘要"]).ToArray() };
            foreach (var row in originalRows)
                if (problems.TryGetValue(row.RowNumber, out var issues))
                    rows.Add(row.Values.Concat([row.RowNumber.ToString(CultureInfo.InvariantCulture), issues.Length.ToString(CultureInfo.InvariantCulture), string.Join("；", issues.Select(i => i.Request.Field + "：" + i.Reason))]).ToArray());
'''+s[z:];p.write_text(s)
