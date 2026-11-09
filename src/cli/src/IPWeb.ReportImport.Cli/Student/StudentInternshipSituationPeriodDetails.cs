using System.Globalization;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.ReportImport.Cli.Accounting;

namespace IPWeb.ReportImport.Cli.Student;

public sealed partial class StudentInternshipSituationApplyBusinessRulesStage
{
    private sealed record PeriodDetail(int RowNumber,string Year,string UniversityId,string UniversityKey,
        string DepartmentId,string DepartmentName,string EducationSystemName,string SystemKey,int Period,int Male,int Female,decimal Hours);

    private StudentInternshipSituationBusinessRulesResult ApplyPeriodDetails(StudentInternshipSituationSourceWorkbook source)
    {
        var parsed=new List<PeriodDetail>();var issues=new List<StudentInternshipSituationValidationIssue>();
        var schools=new Dictionary<string,string>(StringComparer.Ordinal);
        var systems=new Dictionary<string,ResolvedEduSystem>(StringComparer.Ordinal);
        foreach(var row in source.Rows)
        {
            try
            {
                var c=row.Cells;var number=row.RowNumber;
                var year=ParseYear(c[0],number);var university=NormalizeUniversityId(c[1],number);
                var department=NormalizeDepartmentId(c[3],number);var name=NormalizeDepartmentName(c[4],number);
                var system=NormalizeEducationSystemName(c[5],number);
                var period=c[6].Trim() switch { "寒假實習"=>0,"暑假實習"=>1,"單一學期實習"=>2,"學期期間實習"=>3,"全學年"=>4,_=>-1 };
                var before=issues.Count;
                if(period<0)issues.Add(new("InvalidInternshipPeriod",$"Unknown internship period '{c[6]}'.",number,"實習期間"));
                int Count(int index)
                {
                    try{return ParseCount(c[index],number,index==7?StudentInternshipSituationField.WinterMaleCount:StudentInternshipSituationField.WinterFemaleCount);}
                    catch(StudentInternshipSituationImportException ex){issues.AddRange(ex.Issues.Select(x=>x with{Field=index==7?"人次男":"人次女"}));return 0;}
                }
                var male=Count(7);var female=Count(8);decimal hours=0;
                try
                {
                    _=ParseTotalHour(c[9],number,StudentInternshipSituationField.WinterTotalHours);
                    hours=decimal.Parse(c[9].Replace(",",string.Empty,StringComparison.Ordinal).Trim(),NumberStyles.Number,CultureInfo.InvariantCulture);
                }
                catch(StudentInternshipSituationImportException ex){issues.AddRange(ex.Issues.Select(x=>x with{Field="實習時數"}));}
                if(issues.Count!=before)continue;
                if(!schools.TryGetValue(university,out var schoolKey))schools[university]=schoolKey=universityKeyResolver.Resolve(university,number);
                if(string.IsNullOrWhiteSpace(schoolKey))throw new StudentInternshipSituationImportException([new("UniversityLookupNotFound",$"Cannot resolve university '{university}'.",number,"學校代碼")]);
                if(!systems.TryGetValue(system,out var education))systems[system]=education=eduSystemResolver.Resolve(system,number);
                parsed.Add(new(number,year,university,schoolKey,department,name,system,education.Key,period,male,female,hours));
            }
            catch(StudentInternshipSituationImportException ex){issues.AddRange(ex.Issues);}
            catch(StudentInternshipInstitutionImportException ex){issues.AddRange(ex.Issues.Select(x=>new StudentInternshipSituationValidationIssue(x.Code,x.Message,x.SourceRowNumber,x.Field)));}
            catch(AccountingImportException ex){issues.AddRange(ex.Issues.Select(x=>new StudentInternshipSituationValidationIssue(x.Code,x.Message,x.SourceRowNumber,x.Field)));}
            catch(Exception ex) when(ex is not OutOfMemoryException){issues.Add(new("DetailReferenceFailure",ex.Message,row.RowNumber,null));}
        }
        if(issues.Count>0)throw new StudentInternshipSituationImportException(issues);
        var rows=new List<StudentInternshipSituationRuledRow>();
        foreach(var group in parsed.GroupBy(r=>(r.Year,r.UniversityId,r.DepartmentId,r.DepartmentName,r.EducationSystemName)))
        {
            var first=group.First();
            try
            {
                var id=CreateDeterministicId(first.Year,first.UniversityId,first.DepartmentId,first.DepartmentName,first.EducationSystemName,first.RowNumber);
                context?.SourceGroups.Add(new(id,group.Select(r=>r.RowNumber).ToArray()));
                var counts=new int[10];var hours=new decimal[5];
                for(var period=0;period<5;period++)
                {
                    var matching=group.Where(r=>r.Period==period).ToArray();
                    counts[period*2]=checked(matching.Sum(r=>r.Male));counts[period*2+1]=checked(matching.Sum(r=>r.Female));
                    var total=matching.Sum(r=>r.Hours);
                    hours[period]=ParseTotalHour(total.ToString(CultureInfo.InvariantCulture),first.RowNumber,StudentInternshipSituationField.WinterTotalHours);
                }
                rows.Add(new(first.RowNumber,first.Year,"HEDB",first.UniversityId,first.UniversityKey,first.DepartmentId,first.DepartmentName,first.SystemKey,id,
                    counts[0],counts[1],counts[2],counts[3],counts[4],counts[5],counts[6],counts[7],counts[8],counts[9],hours[0],hours[1],hours[2],hours[3],hours[4]));
            }
            catch(OverflowException)
            {issues.AddRange(group.Select(r=>new StudentInternshipSituationValidationIssue("AggregateOverflow","Period count or total hours exceed the supported aggregate range.",r.RowNumber,"期間合計")));}
            catch(StudentInternshipSituationImportException ex)
            {issues.AddRange(group.SelectMany(r=>ex.Issues.Select(i=>i with{SourceRowNumber=r.RowNumber})));}
        }
        if(issues.Count>0)throw new StudentInternshipSituationImportException(issues);
        return new(rows,universityKeyResolver.Mode);
    }
}
