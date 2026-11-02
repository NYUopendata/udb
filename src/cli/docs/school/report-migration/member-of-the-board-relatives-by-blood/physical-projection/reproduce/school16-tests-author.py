from pathlib import Path
p=Path('src/cli/tests/IPWeb.AccountingImport.FunctionalTests/MemberOfTheBoardRelativesByBloodNormalizedTests.cs');s=Path('src/cli/tests/IPWeb.AccountingImport.FunctionalTests/ForeignLanguageTeacherAndStudentNormalizedTests.cs').read_text().replace('ForeignLanguageTeacherAndStudent','MemberOfTheBoardRelativesByBlood').replace('foreign-language-teacher-and-student','member-of-the-board-relatives-by-blood');a=s.index('    private static readonly string[] Fields');z=s.index('    [Theory]\n    [InlineData("report-raw-value")]',a)
s=s[:a]+'''    private static readonly string[] Fields=["學年度","學校代碼","人數"];
    private static readonly string[] Headers=["原始列號","原始列序",..Fields,"存在欄位順序"];
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Fixed_6_preserves_original_rows_and_count_business(bool mixed)
    {
        var sink=new Sink();var q=Substitute.For<IMemberOfTheBoardRelativesByBloodQueryService>();q.FindUniversity(Arg.Any<string>()).Returns(new MemberOfTheBoardRelativesByBloodUniversityRow("U","1195",false,null));
        var result=new MemberOfTheBoardRelativesByBloodImporter(q,sink).Import(Fixture("value",mixed));Assert.True(result.Success,JsonSerializer.Serialize(result.Issues));Assert.Equal(3,result.SourceRowCount);Assert.Equal(2,sink.Plan!.Rows.Count);Assert.Equal("MOE",sink.Plan.Rows[0].DataSource);Assert.Equal(mixed?114:113,sink.Plan.Rows[0].Year);Assert.Equal(0,sink.Plan.Rows[0].Count);Assert.Equal(-2,sink.Plan.Rows[1].Count);Assert.Equal(new[]{0,1},sink.Plan.Rows.Select(r=>r.RptSeq));
    }
    [Fact]
    public void Missing_physical_count_is_legacy_zero_after_school_lookup()
    {
        var q=Substitute.For<IMemberOfTheBoardRelativesByBloodQueryService>();q.FindUniversity(Arg.Any<string>()).Returns(new MemberOfTheBoardRelativesByBloodUniversityRow("U","1195",false,null));var sink=new Sink();var r=new MemberOfTheBoardRelativesByBloodImporter(q,sink).Import(Fixture("missing"));Assert.True(r.Success,JsonSerializer.Serialize(r.Issues));Assert.Equal(0,sink.Plan!.Rows[0].Count);q.Received(2).FindUniversity(Arg.Any<string>());
    }
'''+s[z:];s=s.replace('    [InlineData("absent-reason")]\n','').replace('    [InlineData("absent-duplicate")]\n','').replace('"P2"','"E2"');a=s.index('        string[] rawHeaders=');z=s.index('        var rawRows=',a);s=s[:a]+'''        string[] rawHeaders=["學年度","設立別","學校類別","學校代碼","學校名稱","人數"];
        var absent=Array.Empty<string>();
        string[] Values(int i)=>rawHeaders.Select(h=>h switch{"學年度"=>technical?"114":"113","學校代碼"=>i==0?"1195":"1085","學校名稱"=>" 校一 ","設立別"=>"私立","學校類別"=>"一般大學",_=>i==0?"1,000":"-2"}).ToArray();
'''+s[z:];s=s.replace('numericFormats=technical?new Dictionary<string,string>():new Dictionary<string,string>{{"0","finite-int32-integer"}}','numericFormats=technical?new Dictionary<string,string>{{"0","finite-int32-integer"},{"3","integer-grouped"}}:new Dictionary<string,string>{{"0","finite-int32-integer"}}').replace('school-member-of-the-board-relatives-by-blood-tvedb-113','school-member-of-the-board-relatives-by-blood-mixed-114');p.write_text(s)
