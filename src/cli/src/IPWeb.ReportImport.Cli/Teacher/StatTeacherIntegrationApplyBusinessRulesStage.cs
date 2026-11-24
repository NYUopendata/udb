using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Teacher;
using IPWeb.AccountingImport.Contracts.Governance;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using System.Text.RegularExpressions;

namespace IPWeb.ReportImport.Cli.Teacher;

[Stage("ApplyBusinessRules")]
public sealed class StatTeacherIntegrationApplyBusinessRulesStage(AccountingSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<StatTeacherIntegrationValidatedSource, IReadOnlyList<StatTeacherIntegrationBusinessRow>>
{
    public IReadOnlyList<StatTeacherIntegrationBusinessRow> Execute(StatTeacherIntegrationValidatedSource source)
    {
        var result = new List<StatTeacherIntegrationBusinessRow>();
        var dataSource = IPWeb.ReportImport.Cli.Infrastructure.Normalization.DataSourceResolver.Resolve(context?.Request.FilePath, source.OriginalSourcePath, SourceIdentity(source.OriginalSourcePath));
        foreach (var row in source.Rows)
        {
            if (!Regex.IsMatch(row.Year, @"^\d+$")) throw new ArgumentException("Academic year must contain digits.");
            var year = int.Parse(row.Year);
            int.TryParse(row.Count, out var count);
            var rank = row.Rank switch
            {
                "教授" => "Prof", "副教授" => "Associate Prof", "助理教授" => "Assistant Prof", "講師" => "Instructor",
                "教官" => "Military Instructor", "護理教師" => "Nursing Teacher", "護理臨床指導教師" => "Clinical Preceptors",
                "運動教練" => "Coach", "助教" => "Teaching Assistant", "86年03月21日前之助教" => "Teaching Assistant before 86", _ => "",
            };
            rank = CanonicalRank(rank);
            var age = row.Age switch
            {
                "未滿25歲" => 2500, "25歲至未滿30歲" => 2530, "30歲至未滿35歲" => 3035, "35歲至未滿40歲" => 3540,
                "40歲至未滿45歲" => 4045, "45歲至未滿50歲" => 4550, "50歲至未滿55歲" => 5055, "55歲至未滿60歲" => 5560,
                "60歲至未滿65歲" => 6065, "65歲以上" => 6500, _ => 0,
            };
            var education = row.Education switch { "博士" => "D", "碩士" => "M", "學士" => "B", "副學士" => "B1", "其他" => "O", _ => "" };
            var teacherType = row.TeacherType switch { "一般教師" => "Normal", "專業技術人員" => "Technical", "專業技術教師" => "TechnicalTeacher", "專案教學人員" => "Project", "其他教師" => "Other", _ => "" };
            var appointment = row.Appointment.ToLower() switch { "編制內" or "in" => "In", "編制外" or "out" => "Out", _ => "None" };
            var gender = row.Gender.ToLower() switch { "男" or "m" => "Male", "女" or "f" => "Female", _ => row.Gender };
            var employment = row.Employment switch { "專任" => "Full", "兼任" => "Part", _ => row.Employment };
            result.Add(new(row.SourceRowNumber, year,
                source.Periods.FirstOrDefault(p => p.Year == row.Year && p.Semester == "1")?.PeriodKey,
                dataSource, source.UniversityKeys.GetValueOrDefault(row.UniversityId.PadLeft(4, '0')),
                string.IsNullOrEmpty(row.DepartmentId) ? "N/A" : row.DepartmentId, row.DepartmentName,
                row.NationId, appointment, age, employment, education, teacherType, rank, gender, count));
        }
        return result.AsReadOnly();
    }
    private static string CanonicalRank(string rank) => rank switch { "Lecturer" => "Instructor", "Assistant Prof" => "Asst Prof", "Associate Prof" => "AP", _ => rank };
    private static string SourceIdentity(string path)
    {
        var result = "";
        if (path.Contains("高教")) result = "HEDB";
        if (path.Contains("技專")) result = "TVEDB";
        if (path.Contains("統計處")) result = "STAT";
        if (path.Contains("學基庫")) result = "STUDB";
        return result;
    }
    ErrorCollection<IReadOnlyList<StatTeacherIntegrationBusinessRow>> IStage<StatTeacherIntegrationValidatedSource, ErrorCollection<IReadOnlyList<StatTeacherIntegrationBusinessRow>>>.Execute(StatTeacherIntegrationValidatedSource input)
        => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context ?? throw new InvalidOperationException("Seed context required."), s => s.Rows.Count, r => r.Count);
}
