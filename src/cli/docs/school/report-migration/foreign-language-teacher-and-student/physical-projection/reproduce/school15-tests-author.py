from pathlib import Path
p=Path('src/cli/tests/IPWeb.AccountingImport.FunctionalTests/ForeignLanguageTeacherAndStudentNormalizedTests.cs');s=Path('src/cli/tests/IPWeb.AccountingImport.FunctionalTests/SirdOpenDataWebsiteListNormalizedTests.cs').read_text().replace('SirdOpenDataWebsiteList','ForeignLanguageTeacherAndStudent').replace('sird-opendata-website-list','foreign-language-teacher-and-student');a=s.index('    private static readonly string[] Fields');z=s.index('    [Theory]\n    [InlineData("report-raw-value")]',a)
s=s[:a]+'''    private static readonly string[] Fields=["學年度","學校代碼","學校名稱","新制學系代碼","學系名稱","學制代碼","學制名稱","授課語言","本國學生男","本國學生女","境外學生男","境外學生女","專任師資","兼任師資"];
    private static readonly string[] Headers=["原始列號","原始列序",..Fields,"存在欄位順序"];
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Fixed_17_preserves_original_Unicode_and_profile_defaults(bool technical)
    {
        var sink=new Sink();var q=Substitute.For<IForeignLanguageTeacherAndStudentQueryService>();q.GetUniversityKey(Arg.Any<string>()).Returns("U");q.GetSystemKeyByCode(Arg.Any<string>()).Returns("CODE");q.GetSystemKeyByName(Arg.Any<string>()).Returns("NAME");q.GetReportMasterKey(Arg.Any<string>(),"1").Returns("M");
        var result=new ForeignLanguageTeacherAndStudentImporter(q,sink).Import(Fixture("value",technical));Assert.True(result.Success,JsonSerializer.Serialize(result.Issues));Assert.Equal(3,result.SourceRowCount);Assert.Equal(2,sink.Plan!.Rows.Count);
        Assert.Equal("理工大數據",sink.Plan.Rows[0].TeachingUnitChineseName);Assert.Equal(technical?"TVEDB":"HEDB",sink.Plan.Rows[0].DataSource);Assert.Equal(technical?"NAME":"CODE",sink.Plan.Rows[0].EduSystemId);Assert.Equal(technical?0:5,sink.Plan.Rows[0].FullTimeTeacher);Assert.Equal(technical?0:6,sink.Plan.Rows[0].PartTimeTeacher);Assert.Contains(result.Diagnostics,x=>x.Code=="LegacyVarcharBestFitProjection");q.Received(1).GetReportMasterKey("113","1");
    }
    [Fact]
    public void Missing_physical_required_field_fails_before_lookup()
    {
        var q=Substitute.For<IForeignLanguageTeacherAndStudentQueryService>();var sink=new Sink();var r=new ForeignLanguageTeacherAndStudentImporter(q,sink).Import(Fixture("missing"));Assert.False(r.Success);Assert.Contains(r.Issues,x=>x.Code=="IncompleteSourceProfile");Assert.Empty(q.ReceivedCalls());Assert.Null(sink.Plan);
    }
'''+s[z:]
s=s.replace('bool seven=false','bool technical=false').replace('"I2"','"P2"');a=s.index('        string[] rawHeaders=');z=s.index('        var rawRows=',a)
s=s[:a]+'''        string[] rawHeaders=technical?Fields.Take(5).Concat([Fields[6]]).Concat(Fields.Skip(7).Take(5)).ToArray():Fields.Take(6).Concat(["學制班別名稱"]).Concat(Fields.Skip(7)).ToArray();
        var absent=Fields.Except(rawHeaders).ToArray();
        string[] Values(int i)=>rawHeaders.Select(h=>h switch{"學年度"=>"113","學校代碼"=>i==0?"1195":"1085","學校名稱"=>"校一","新制學系代碼"=>"12345678","學系名稱"=>i==0?" 理工大數據 ":"學系二","學制代碼"=>"RB1","學制名稱"=>"四技(日)","學制班別名稱"=>" 不可當成學制名稱 ","授課語言"=>"英文","專任師資"=>"5","兼任師資"=>"6",_=>"2"}).ToArray();
'''+s[z:]
s=s.replace('CreateWorkbook("高教-source.xlsx"','CreateWorkbook(technical?"技專-source.xlsx":"高教-source.xlsx"');s=s.replace('bool Selected(int j)=>true;','bool Selected(int j)=>Fields.Contains(rawHeaders[j]);');s=s.replace('absentColumns=seven?Array.Empty<string>():new[]{Fields[6]}','absentColumns=absent').replace('id=seven?"school-foreign-language-teacher-and-student-controlled-seven-114":"school-foreign-language-teacher-and-student-hedb-114"','id=technical?"school-foreign-language-teacher-and-student-tvedb-113":"school-foreign-language-teacher-and-student-hedb-113"');s=s.replace('missingColumns=seven?Array.Empty<object>():new object[]{new{targetHeader=Fields[6],reason="source-column-absent"}}','missingColumns=absent.Select(h=>new{targetHeader=h,reason="source-column-absent"}).ToArray()');s=s.replace('omittedCells=Array.Empty<object>()});\n        }','omittedCells=order.Where(j=>!Selected(j)).Select(j=>new{sourceCoordinate=$"{Column(j)}{n}",value=values[j],reason="not-selected"}).ToArray()});\n        }')
a=s.index('    private sealed class Checker:');z=s.index('    private sealed class Sink:',a);s=s[:a]+s[z:]
# Historical manifest must be genuinely valid old profile to demonstrate removed bytecopy, not a missing legacyDefaultFields error.
s=s.replace('outputSha256=Hash(output)}));','outputSha256=Hash(output),legacyDefaultFields=Array.Empty<string>()}));')
p.write_text(s)
