from pathlib import Path
s=Path('src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SirdDirectorAndSupervisorListNormalizedTests.cs').read_text().replace('SirdDirectorAndSupervisorList','SirdOpenDataWebsiteList');a=s.index('    private static readonly string[] Fields');z=s.index('    [Theory]',a);s=s[:a]+'''    private static readonly string[] Fields=["學年度","學校代碼","學校名稱","課程資訊公開網址","採購案件公告網址","學校資訊公開網址","採購案件公告網址2"];
    private static readonly string[] Headers=["原始列號","原始列序",..Fields,"存在欄位順序"];
'''+s[z:]
a=s.index('    public void Fixed_13');z=s.index('    [Theory]\n    [InlineData("configSha256")]',a);s=s[:a]+'''    public void Fixed_10_preserves_six_or_seven_raw_report_fields_and_URL_order(bool seven)
    {
        var sink=new Sink();var q=Substitute.For<ISirdOpenDataWebsiteListQueryService>();q.GetUniversityKey(Arg.Any<string>()).Returns("U");var checker=new Checker();var req=Fixture("value",seven);var output=req.FilePath+".report.xlsx";
        var result=new SirdOpenDataWebsiteListImporter(q,sink,checker,new SirdOpenDataWebsiteListExcelReportExporter(),new(output)).Import(req);
        Assert.True(result.Success,JsonSerializer.Serialize(result.Issues));Assert.Equal(3,result.SourceRowCount);Assert.Equal(seven?8:6,sink.Plan!.Rows.Count);
        Assert.Equal(seven?["COURSE","PURCHASE2","PURCHASE","IR"]:["COURSE","PURCHASE","IR"],sink.Plan.Rows.Take(seven?4:3).Select(x=>x.Category));
        Assert.Equal("HEDB",sink.Plan.Rows[0].DataSource);Assert.True(result.Report!.Success);Assert.Equal(2,result.Report.ProblemRowCount);
        using var doc=SpreadsheetDocument.Open(output,false);var book=doc.WorkbookPart!;var selected=book.Workbook.Sheets!.Elements<Sheet>().First();var rows=((WorksheetPart)book.GetPartById(selected.Id!.Value!)).Worksheet.Descendants<Row>().ToArray();
        var rawHeaders=seven?Fields.Take(4).Concat([Fields[6]]).Concat(Fields.Skip(4).Take(2)).ToArray():Fields.Take(6).ToArray();
        Assert.Equal(rawHeaders.Concat(["來源列號","問題數","問題摘要"]),rows[0].Elements<Cell>().Select(c=>c.InnerText));
        Assert.Equal(" =1+1 ",rows[1].Elements<Cell>().ElementAt(3).InnerText);Assert.Equal(" 校一 ",rows[1].Elements<Cell>().ElementAt(2).InnerText);Assert.All(book.WorksheetParts.SelectMany(x=>x.Worksheet.Descendants<Cell>()),c=>Assert.Null(c.CellFormula));
        if(seven)Assert.Equal("",sink.Plan.Rows[1].WebAddress);
    }
    [Fact]
    public void Missing_physical_required_field_fails_before_lookup_HTTP_or_export()
    {
        var q=Substitute.For<ISirdOpenDataWebsiteListQueryService>();var checker=new Checker();var sink=new Sink();var r=new SirdOpenDataWebsiteListImporter(q,sink,checker).Import(Fixture("missing"));Assert.False(r.Success);Assert.Contains(r.Issues,x=>x.Code=="IncompleteSourceProfile");Assert.Empty(q.ReceivedCalls());Assert.Equal(0,checker.Calls);Assert.Null(sink.Plan);
    }
    [Fact]
    public void Explicit_skip_keeps_all_URLs_NotEvaluated_without_accessibility_claim()
    {
        var req=Fixture("value");var q=Substitute.For<ISirdOpenDataWebsiteListQueryService>();q.GetUniversityKey(Arg.Any<string>()).Returns("U");var sink=new Sink();var r=new SirdOpenDataWebsiteListImporter(q,sink,options:new(req.FilePath+".report.xlsx",true)).Import(req);Assert.True(r.Success,JsonSerializer.Serialize(r.Issues));Assert.All(sink.Plan!.ReportContext!.Checks,c=>Assert.Equal("NotEvaluated",c.Result));Assert.Equal(6,sink.Plan.ReportContext.Checks.Count);
    }
    [Fact]
    public void Report_collision_is_rejected_before_lookup_HTTP_commit()
    {
        var req=Fixture("value");var q=Substitute.For<ISirdOpenDataWebsiteListQueryService>();var checker=new Checker();var sink=new Sink();var r=new SirdOpenDataWebsiteListImporter(q,sink,checker,options:new(req.FilePath)).Import(req);Assert.False(r.Success);Assert.Contains(r.Issues,x=>x.Code=="InvalidReportOutput");Assert.Empty(q.ReceivedCalls());Assert.Equal(0,checker.Calls);Assert.Null(sink.Plan);
    }
    [Fact]
    public void Late_report_failure_keeps_committed_success_and_explicit_report_failure()
    {
        var req=Fixture("value");var q=Substitute.For<ISirdOpenDataWebsiteListQueryService>();q.GetUniversityKey(Arg.Any<string>()).Returns("U");var sink=new Sink();var exporter=Substitute.For<ISirdOpenDataWebsiteListReportExporter>();exporter.Export(Arg.Any<SirdOpenDataWebsiteListReportContext>(),Arg.Any<ImportRequest>(),Arg.Any<SirdOpenDataWebsiteListReportOptions>()).Returns(_=>throw new IOException("controlled report failure"));var r=new SirdOpenDataWebsiteListImporter(q,sink,new Checker(),exporter).Import(req);Assert.True(r.Success,JsonSerializer.Serialize(r.Issues));Assert.NotNull(sink.Plan);Assert.False(r.Report!.Success);Assert.Contains(r.Diagnostics,x=>x.Code=="ReportExportFailed");
    }
'''+s[z:]
s=s.replace('bool reverse=false','bool seven=false').replace('"L2"','"I2"').replace('ipweb.school.sird-director-and-supervisor-list.source-manifest.v1','ipweb.school.sird-opendata-website-list.source-manifest.v1')
a=s.index('        string[] rawHeaders=');z=s.index('        var rawRows=',a);s=s[:a]+'''        string[] rawHeaders=seven?Fields.Take(4).Concat([Fields[6]]).Concat(Fields.Skip(4).Take(2)).ToArray():Fields.Take(6).ToArray();
        string[] Values(int i)=>rawHeaders.Select(h=>h switch{"學年度"=>"114","學校代碼"=>i==0?"1195":"1085","學校名稱"=>i==0?" 校一 ":"校二","課程資訊公開網址"=>" =1+1 ","採購案件公告網址2"=>"",_=>" https://example.invalid/ "+i}).ToArray();
'''+s[z:]
s=s.replace('"技專-source.xlsx","工作表2"','"高教-source.xlsx","工作表1"').replace('Enumerable.Range(0,10)','Enumerable.Range(0,rawHeaders.Length)').replace('j==9','j==rawHeaders.Length-1').replace('"工作表2"','"工作表1"')
a=s.index('        if(reverse)');z=s.index('        using(var doc=',a);s=s[:a]+s[z:]
s=s.replace('Fields.Select(h=>i==0&&h==Fields[^1]&&mode=="missing"?"":values[Array.IndexOf(rawHeaders,h)])','Fields.Select(h=>Array.IndexOf(rawHeaders,h)<0||i==0&&h==rawHeaders[^1]&&mode=="missing"?"":values[Array.IndexOf(rawHeaders,h)])')
s=s.replace('numericFormats=new Dictionary<string,string>()','numericFormats=new Dictionary<string,string>(),constantColumns=Array.Empty<object>(),absentColumns=seven?Array.Empty<string>():new[]{Fields[6]}')
s=s.replace('id="school-sird-director-and-supervisor-list-tvedb-114"','id=seven?"school-sird-opendata-website-list-controlled-seven-114":"school-sird-opendata-website-list-hedb-114"')
s=s.replace('sourceValues=values,sourceCells=', 'sourceValues=values,derivedColumns=Array.Empty<object>(),missingColumns=seven?Array.Empty<object>():new object[]{new{targetHeader=Fields[6],reason="source-column-absent"}},sourceCells=')
s=s.replace('sourceValues=Array.Empty<string>(),sourceCells=Array.Empty<object>(),outputs=', 'sourceValues=Array.Empty<string>(),derivedColumns=Array.Empty<object>(),missingColumns=seven?Array.Empty<object>():new object[]{new{targetHeader=Fields[6],reason="source-column-absent"}},sourceCells=Array.Empty<object>(),outputs=')
a=s.index('    private sealed class Sink:');s=s[:a]+'''    private sealed class Checker:ISirdOpenDataWebsiteListUrlChecker
    {
        public int Calls;
        public IReadOnlyList<SirdOpenDataWebsiteListUrlCheck> Check(IReadOnlyList<SirdOpenDataWebsiteListUrlRequest> requests,SirdOpenDataWebsiteListReportOptions options)
        {Calls++;return requests.Select(x=>new SirdOpenDataWebsiteListUrlCheck(x,x.RawUrl.Trim(),x.Category=="COURSE"?"InvalidUrl":x.Category=="PURCHASE2"?"OptionalBlank":"Success",null,"controlled",null,DateTimeOffset.UtcNow,0,x.Category=="COURSE")).ToArray();}
    }
'''+s[a:]
Path('src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SirdOpenDataWebsiteListNormalizedTests.cs').write_text(s)
