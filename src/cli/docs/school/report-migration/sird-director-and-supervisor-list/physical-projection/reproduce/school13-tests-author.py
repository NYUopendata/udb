from pathlib import Path
p=Path('src/cli/tests/IPWeb.AccountingImport.FunctionalTests/MoeTuitionAndMiscellaneousFeesExemptionNormalizedTests.cs');s=p.read_text().replace('MoeTuitionAndMiscellaneousFeesExemption','SirdDirectorAndSupervisorList');a=s.index('    private static readonly string[] Items');z=s.index('    [Theory]',a);s=s[:a]+'''    private static readonly string[] Fields=["學年度","學校代碼","學校名稱","學校財團法人名稱","類別","性別","姓名","本屆屆數","本屆任期起日","本屆任期迄日"];
    private static readonly string[] Headers=["原始列號","原始列序",..Fields,"存在欄位順序"];
'''+s[z:]
a=s.index('    public void Fixed_12');z=s.index('    [Theory]',a);s=s[:a]+'''    public void Fixed_13_columns_preserve_original_text_date_filter_and_presence_order(bool reverse)
    {
        var sink=new Sink();var q=Substitute.For<ISirdDirectorAndSupervisorListQueryService>();q.GetUniversityKey(Arg.Any<string>()).Returns(c=>"U"+c.ArgAt<string>(0));
        var result=new SirdDirectorAndSupervisorListImporter(q,sink).Import(Fixture("value",reverse));
        Assert.True(result.Success,JsonSerializer.Serialize(result.Issues));Assert.Equal(3,result.SourceRowCount);Assert.Single(sink.Plan!.Rows);
        var row=sink.Plan.Rows[0];Assert.Equal("U1195",row.UniversityKey);Assert.Equal("Chairman",row.Status);Assert.Equal("Female",row.Gender);Assert.Equal("",row.Name);Assert.Equal("-",row.Period);Assert.Equal("2023/03/15",row.BeginDate);Assert.Equal("2027/03/15",row.EndDate);Assert.Equal("TVEDB",row.DataSource);
        q.Received(1).GetUniversityKey("1085");Assert.Contains(result.Diagnostics,d=>d.SourceRowNumber==4&&d.Code=="EmptyCorporateName");
    }
'''+s[z:]
a=s.index('    [Theory]',s.index('public void Fixed_13'));z=s.index('    [Theory]',a+12);s=s[:a]+'''    [Theory]
    [InlineData("missing","IncompleteSourceProfile")]
    [InlineData("bad-filter-year","InvalidYear")]
    [InlineData("bad-filter-date","InvalidLegacyDate")]
    public void Missing_presence_and_filtered_rows_keep_legacy_validation_order(string mode,string code)
    {
        var q=Substitute.For<ISirdDirectorAndSupervisorListQueryService>();q.GetUniversityKey(Arg.Any<string>()).Returns("U");
        var r=new SirdDirectorAndSupervisorListImporter(q,new Sink()).Import(Fixture(mode));
        Assert.False(r.Success);Assert.Contains(r.Issues,x=>x.Code==code);
    }
    [Fact]
    public void All_filtered_valid_source_remains_successful_empty_plan()
    {
        var q=Substitute.For<ISirdDirectorAndSupervisorListQueryService>();q.GetUniversityKey(Arg.Any<string>()).Returns("U");var sink=new Sink();
        var r=new SirdDirectorAndSupervisorListImporter(q,sink).Import(Fixture("all-filtered"));Assert.True(r.Success,JsonSerializer.Serialize(r.Issues));Assert.Equal(3,r.SourceRowCount);Assert.Empty(sink.Plan!.Rows);Assert.Equal(2,q.ReceivedCalls().Count());
    }
    [Fact]
    public void Filtered_source_still_requires_current_university_before_dates_and_year()
    {
        var q=Substitute.For<ISirdDirectorAndSupervisorListQueryService>();q.GetUniversityKey("1195").Returns("U");
        var r=new SirdDirectorAndSupervisorListImporter(q,new Sink()).Import(Fixture("bad-filter-year"));Assert.False(r.Success);Assert.Contains(r.Issues,x=>x.Code=="ReferenceNotFound"&&x.SourceRowNumber==4);
    }
'''+s[z:]
s=s.replace('"K2"','"L2"').replace('ipweb.school.tuition-and-miscellaneous-fees-exemption.source-manifest.v1','ipweb.school.sird-director-and-supervisor-list.source-manifest.v1')
a=s.index('        string[] rawHeaders=');z=s.index('        var rawRows=',a);s=s[:a]+'''        string[] rawHeaders=Fields;
        string[] Values(int i)=>[i==1&&mode=="bad-filter-year"?"bad":"114",i==0?"1195":"1085","校"+(i+1),i==0?"法人":"",i==0&&mode!="all-filtered"?"董事長":"秘書","女","","",i==1&&mode=="bad-filter-date"?"99/1/1":"45000","2027/03/15"];
'''+s[z:]
s=s.replace('Enumerable.Range(0,11)','Enumerable.Range(0,10)').replace('j==10','j==9').replace('j>=6','j>=0').replace('bool Selected(int j)=>j==0||j==1||j>=4;','bool Selected(int j)=>true;').replace('h==Items[^1]','h==Fields[^1]').replace('"工作表1"','"工作表2"').replace('numericFormats=new Dictionary<string,string>{{"0","finite-int32-integer"}}','numericFormats=new Dictionary<string,string>()').replace('school-tuition-fees-exemption-tvedb-113','school-sird-director-and-supervisor-list-tvedb-114').replace('omittedCells=new[]{2,3}.Select(j=>new{coordinate=$"{Column(j)}{n}",reason="not-selected-column"}).ToArray()','omittedCells=Array.Empty<object>()')
Path('src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SirdDirectorAndSupervisorListNormalizedTests.cs').write_text(s)
