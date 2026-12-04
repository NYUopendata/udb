using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using ImportExcel;
using ImportExcel.Ulist.Contracts;
using ImportExcel.UlistInputModel;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using ImportExcel.OpenDataInputModel.Shared;

namespace IPWeb.Ulist.LegacyOracle
{
    // Membership is supplied explicitly: this oracle verifies quality on selected normal objects,
    // not rejection eligibility, parent selection, storage limits or the WinForms UI.
    public sealed record QualitySource(string SourceRowId, string Sheet, IReadOnlyDictionary<string,string> Standard,
        bool IsCollege, string Delivery);
    public sealed record OriginalQualityIssue(string SourceRowId, string UniversitySourceRowId, string DataKeyToken,
        string Table, string Form, string Kind, string Message);
    public sealed record QualityExpectation(IReadOnlyList<OriginalQualityIssue> OriginalIssues,
        IReadOnlyList<OriginalQualityIssue> ExpectedIssues, IReadOnlyDictionary<string,int> ApprovedDifferences,
        int NormalObjects, int IndependentTeacherDuplicates);

    public sealed partial class LegacyProjection
    {
        private readonly List<string> lstsql = new List<string>(); // Original loop only clears this unused SQL buffer.
        private int KeyIndex;
        private string GetPeriod(string year) => Public.References.Value.PeriodKey;
        private sealed record Tracked(object Entity, QualitySource Source, string Kind, Organization School);

        public static QualityExpectation Quality(IReadOnlyList<QualitySource> input, string provider, string section, OracleReferences references)
        {
            var previous=Public.References.Value;Public.References.Value=references;
            try { return new LegacyProjection { DATA_SOURCE=provider,IMPORT_TYPE=section.ToUpperInvariant() }.QualityGraph(input); }
            finally { Public.References.Value=previous; }
        }

        private QualityExpectation QualityGraph(IReadOnlyList<QualitySource> input)
        {
            var tracked=new List<Tracked>();int independentDuplicates=0;
            int Order(QualitySource s) => s.IsCollege ? 1 : s.Sheet switch
            { "學校"=>0,"沿革"=>2,"校區"=>3,"行政單位"=>4,"學系"=>5,"學制"=>6,_=>7 };
            foreach(var source in input.OrderBy(Order))
            {
                var (headers,row)=PrepareCells(source.Sheet,source.Standard,source.Delivery);
                string Text(string key)=>GetCellValue(row,headers,key);
                if(source.Sheet=="學校")
                {
                    AddUniversity(row,headers);var university=app.GetUniversity(Text("校庫學校唯一識別碼"));
                    tracked.Add(new(university,source,"school",university));continue;
                }
                var school=app.GetUniversity(Text("校庫學校唯一識別碼"));
                College College()=>school.Colleges.Single(c=>c.CUSTOMIEZ_COLLEGE_ID==Text("校庫學院唯一識別碼"));
                Department Department()=>College().Departments.Single(d=>d.CUSTOMIEZ_DEPARTMENT_ID==Text("校庫學系唯一識別碼"));
                if(source.IsCollege)
                {
                    app.AddCollege(new AddCollegeCommand { ExternalId=Text("校庫學校唯一識別碼"),CollegeId=Text("校庫學院唯一識別碼"),CollegeName=Text("學院名稱") });
                    tracked.Add(new(College(),source,"college",school));continue;
                }
                switch(source.Sheet)
                {
                    case "沿革": Details(row,headers);tracked.Add(new(school.Histories.Last(),source,"history",school));break;
                    case "校區": AddArea(row,headers);tracked.Add(new(school.Locations.Last(),source,"campus",school));break;
                    case "行政單位": AddUnit(row,headers);tracked.Add(new(school.UnitList.Last(),source,"unit",school));break;
                    case "學系": app.AddDepartment(ReadDepartment(row,headers));tracked.Add(new(Department(),source,"department",school));break;
                    case "學制": app.AddEduSystem(ReadProgram(row,headers));tracked.Add(new(Department().SystemList.Last(),source,"program",school));break;
                    default:
                        ErrorRow<Teacher> created=source.Sheet switch
                        {
                            "行政主管"=>app.AddManager(CreateAddAdminManagerCommand(row,headers)),
                            "行政教師"=>app.AddTeacher(CreateAddAdminTeacherCommand(row,headers)),
                            "學院主管"=>app.AddManager(CreateAddCollegeManagerCommand(row,headers)),
                            "院聘教師"=>app.AddTeacher(CreateAddCollegeTeacherCommand(row,headers)),
                            "系所主管"=>app.AddManager(CreateAddDepartmentManagerCommand(row,headers)),
                            "系聘教師"=>app.AddTeacher(CreateAddDepartmentTeacherCommand(row,headers)),
                            _=>throw new InvalidOperationException("UnsupportedQualitySheet")
                        };
                        if(!created.Success)
                        {
                            // Explicit user exception: keep distinct source rows even when old teacher-ID dedup rejects.
                            // Original object construction and all downstream quality branches remain unchanged.
                            var list=source.Sheet switch
                            {
                                "行政主管" or "行政教師"=>(List<Teacher>)typeof(Organization).GetField("_employeeList",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(school),
                                "學院主管" or "院聘教師"=>College().Employees,
                                _=>Department().Employees
                            };
                            if(!list.Any(t=>t.Information.TeacherId==created.Data.Information.TeacherId))
                                throw new InvalidOperationException("UnexpectedLegacyTeacherRejection");
                            list.Add(created.Data);independentDuplicates++;
                        }
                        tracked.Add(new(created.Data,source,"teacher",school));break;
                }
            }
            if(tracked.Select(t=>t.Entity).Distinct(ReferenceEqualityComparer.Instance).Count()!=tracked.Count)
                throw new InvalidOperationException("QualityInputContainsReusedParent");
            // No original allocator or DB IO. Keys only reconnect error rows to source objects after the untouched loop.
            var keys=Enumerable.Range(1,input.Count*4+100).Select(i=>i.ToString("X12",CultureInfo.InvariantCulture)).ToArray();
            RunOriginalQualityGraph(app.UniversityList,keys);
            var schools=tracked.Where(t=>t.Kind=="school").ToArray();
            var schoolKeys=schools.Select((t,i)=>(Key:(string)InsertUniversityDataTable.Rows[i]["UNIVERSITY_KEY"],Track:t)).ToDictionary(x=>x.Key,x=>x.Track);
            var byObject=tracked.ToDictionary(t=>t.Entity,ReferenceEqualityComparer.Instance);
            string Key(Tracked t)=>t.Entity switch
            { Teacher v=>v.Id,Location v=>v.Id,Unit v=>v.UnitKey,College v=>v.CollegeKey,Department v=>v.DepartmentKey,SchoolSystem v=>v.SchoolSystemKey,_=>null };
            var objectKeys=tracked.Where(t=>Key(t)!=null).ToDictionary(Key);
            var original=new List<OriginalQualityIssue>();
            if(InsertErrorMessageDataTable!=null)
                foreach(DataRow row in InsertErrorMessageDataTable.Rows)
                {
                    var school=schoolKeys[(string)row["UNIVERSITY_KEY"]];var key=(string)row["DATA_KEY"];
                    var target=key.Length==0 ? school : objectKeys[key];
                    original.Add(new(target.Source.SourceRowId,school.Source.SourceRowId,key.Length==0 ? "" : target.Source.SourceRowId+":"+target.Kind,
                        (string)row["TABLE_NAME"],(string)row["ERROR_DATA_FORM"],(string)row["ERROR_DATA_KIND"],(string)row["COMMENT"]));
                }
            var expected=original.ToList();var differences=new Dictionary<string,int>();
            // Approved correction: retain the untouched legacy result, then independently
            // check each original school object instead of reproducing Where(...) == null.
            foreach(var school in schools)
            {
                var staff=school.School.EmployeeList
                    .Concat(school.School.Colleges.SelectMany(c=>c.Employees))
                    .Concat(school.School.Colleges.SelectMany(c=>c.Departments).SelectMany(d=>d.Employees));
                if(!staff.Any(t=>t.Type=="Teacher"))
                {
                    expected.Add(new(school.Source.SourceRowId,school.Source.SourceRowId,"",
                        "SYS_B_TEACHER","U_TEACHER","ERROR_TEACHER","學校無任何師資"));
                    differences["ApprovedUniversityTeacherRequired"]=differences.GetValueOrDefault("ApprovedUniversityTeacherRequired")+1;
                }
                if(school.School.Locations.Any(c=>c.Category.Id==0))continue;
                expected.Add(new(school.Source.SourceRowId,school.Source.SourceRowId,"",
                    "SYS_B_UNIVERSITY_AREA","U_AREA","ERROR_ADDRESS","無校本部"));
                differences["ApprovedMainCampusRequired"]=differences.GetValueOrDefault("ApprovedMainCampusRequired")+1;
            }
            foreach(var item in tracked)
            {
                OriginalQualityIssue Issue(string table,string form,string kind,string message)=>new(item.Source.SourceRowId,
                    byObject[item.School].Source.SourceRowId,item.Source.SourceRowId+":"+item.Kind,table,form,kind,message);
                // Read the classification produced by the untouched AddUniversityRow.
                if(item.Entity is College collegeFields
                    && InsertUniversityDataTable.Rows.Cast<DataRow>().Any(r=>
                        ReferenceEquals(schoolKeys[(string)r["UNIVERSITY_KEY"]].School,item.School)
                        && (string)r["UNIVERSITY_SORT"]=="Col")
                    && (collegeFields.CUSTOMIEZ_COLLEGE_ID!="無" || collegeFields.Name!="無"))
                {
                    expected.Add(Issue("SYS_B_COLLEGE","U_COLLEGE","ERROR_COL",
                        "學校本身為學院時，校庫學院唯一識別碼及學院名稱須皆為無"));
                    differences["ApprovedCollegeSchoolFields"]=differences.GetValueOrDefault("ApprovedCollegeSchoolFields")+1;
                }
                // Approved college rule: derive eligibility from the original object graph,
                // independently of the product rule and the old missing-department-manager flag.
                var airSchool=InsertUniversityDataTable.Rows.Cast<DataRow>().Any(r=>
                    ReferenceEquals(schoolKeys[(string)r["UNIVERSITY_KEY"]].School,item.School) && (string)r["UNIVERSITY_TYPE"]=="Air");
                if(item.Entity is College airCollege && airSchool)
                {
                    // User rule 2026-11-09: air universities have no college manager; not an error.
                    var removed=expected.RemoveAll(i=>i.DataKeyToken==item.Source.SourceRowId+":"+item.Kind&&i.Kind=="ERROR_COL_M");
                    if(removed>0)differences["ApprovedAirUniversityNoCollegeManager"]=differences.GetValueOrDefault("ApprovedAirUniversityNoCollegeManager")+removed;
                }
                if(item.Entity is College college && !airSchool && !college.Employees.Any(t=>t.Type=="Manager")
                    && !college.Name.Contains("不分院")
                    && college.Departments.Any(d=>d.SystemList.Any(s=>s.Stop=="Y")))
                {
                    var issue=Issue("SYS_B_COL_TEA","C_MANAGER","ERROR_COL_M","學院無任何學院主管");
                    if(!expected.Contains(issue))
                    {
                        expected.Add(issue);
                        differences["ApprovedCollegeManagerRecruitingDepartment"]=differences.GetValueOrDefault("ApprovedCollegeManagerRecruitingDepartment")+1;
                    }
                }
                if(item.Entity is Location campus)
                {
                    var issue=Issue("SYS_B_UNIVERSITY_AREA","U_AREA","ERROR_AREA_ID","郵遞區號錯誤");
                    var postal=campus.Address.PostCode;
                    var wasInvalid=string.IsNullOrEmpty(postal)||postal=="NULL";
                    var invalid=postal.Length!=6||postal.Any(c=>c<'0'||c>'9');
                    if(wasInvalid!=invalid)
                    {
                        if(invalid)expected.Add(issue);else if(!expected.Remove(issue))throw new InvalidOperationException("MissingOriginalPostalIssue");
                        differences["ApprovedSixDigitPostalCode"]=differences.GetValueOrDefault("ApprovedSixDigitPostalCode")+1;
                    }
                }
                // Approved correction: inspect the original contact/name objects for
                // presidents, without changing the generated legacy loop or calling product rules.
                if(item.Entity is Teacher president && president.Type is "President" or "V_President")
                {
                    var path=item.Source.Sheet switch
                    {
                        "行政主管" => ("SYS_B_UNI_TEA", "U_MANAGER", "行政主管"),
                        "學院主管" => ("SYS_B_COL_TEA", "C_MANAGER", "學院主管"),
                        _ => ("SYS_B_DEP_TEA", "D_MANAGER", "學系主管")
                    };
                    void AddPresident(string kind, string suffix)
                    {
                        expected.Add(Issue(path.Item1,path.Item2,kind,path.Item3+suffix));
                        differences["ApprovedPresidentQuality"]=differences.GetValueOrDefault("ApprovedPresidentQuality")+1;
                    }
                    if(!president.Contact.CheckPhone()) AddPresident("ERROR_PHONE","電話格式");
                    if(!president.Contact.CheckFax()) AddPresident("ERROR_FAX","傳真格式");
                    if(!IsValid(president.Contact.Email)) AddPresident("ERROR_MAIL","電子郵件格式");
                    if(president.Information.ErrorName())
                    {
                        AddPresident("ERROR_STRING","姓名亂碼");
                        if(item.Source.Sheet=="學院主管") AddPresident("ERROR_STRING","姓名亂碼");
                    }
                }
                if(item.Entity is Teacher teacher && teacher.Type=="Teacher")
                {
                    // Independent codepoint scan of source text, before old SQL-literal escaping.
                    var expertise=item.Source.Standard["學術專長"].Trim();int halfUnits=0;
                    if(item.Source.Sheet=="院聘教師")
                    {
                        void AddCollegeTeacher(string message)
                        {
                            expected.Add(Issue("SYS_B_COL_TEA","C_TEACHER","ERROR_STRING",message));
                            differences["ApprovedCollegeTeacherQuality"]=differences.GetValueOrDefault("ApprovedCollegeTeacherQuality")+1;
                        }
                        if(teacher.Information.ErrorName()) AddCollegeTeacher("學院聘教師姓名亂碼");
                        if(expertise.Length==0 || expertise.Contains('?')) AddCollegeTeacher("學院聘教師學術專長亂碼");
                    }
                    for(int i=0;i<expertise.Length;i++)
                    {
                        var c=expertise[i];halfUnits+=(c>='A'&&c<='Z')||(c>='a'&&c<='z') ? 1 : 2;
                        if(char.IsHighSurrogate(c)&&i+1<expertise.Length&&char.IsLowSurrogate(expertise[i+1]))i++;
                    }
                    if(halfUnits>70)
                    {
                        var path=item.Source.Sheet switch { "行政教師"=>("SYS_B_UNI_TEA","U_TEACHER","校聘教師"),"院聘教師"=>("SYS_B_COL_TEA","C_TEACHER","學院聘教師"),_=>("SYS_B_DEP_TEA","D_TEACHER","學系聘教師") };
                        expected.Add(Issue(path.Item1,path.Item2,"ERROR_STRING",path.Item3+"學術專長超過35中文字當量"));
                        differences["Approved35ChineseEquivalent"]=differences.GetValueOrDefault("Approved35ChineseEquivalent")+1;
                    }
                }
            }
            return new(original.AsReadOnly(),expected.AsReadOnly(),differences,tracked.Count,independentDuplicates);
        }
    }
}
