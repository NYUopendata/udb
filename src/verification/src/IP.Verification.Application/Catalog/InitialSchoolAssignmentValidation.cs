using IP.Verification.Application.Authorization;
using IP.Verification.Contracts;

namespace IP.Verification.Application.Catalog;

// Shared structural validation at both the application and direct persistence boundaries.
public static class InitialSchoolAssignmentValidation
{
    public static InitialSchoolAssignmentPlan? CopyValidated(InitialSchoolAssignmentPlan? plan, string parentName)
    {
        if (!VerificationTarget.TryParse(parentName, out var parent) || parent!.Kind != VerificationTargetKind.Period) return null;
        if (plan is null || plan.Parent != parent.Name || string.IsNullOrWhiteSpace(plan.SourceRevision)
            || string.IsNullOrWhiteSpace(plan.FirstStageETag) || plan.ExpectedSchoolCount < 0
            || plan.Schools is null || plan.Schools.Count != plan.ExpectedSchoolCount) return null;
        var names = new HashSet<string>(StringComparer.Ordinal);
        var configs = new Dictionary<string, (string Report, string ETag)>(StringComparer.Ordinal);
        var reports = new Dictionary<string, string>(StringComparer.Ordinal);
        var schools = new List<InitialSchoolAssignment>();
        foreach (var school in plan.Schools)
        {
            if (school is null || !VerificationResourceName.TryParse(school.Name, out var name)
                || name!.Period != parent.Period || name.School is null || name.Check is not null || !names.Add(name.Name)
                || string.IsNullOrWhiteSpace(school.StatisticalCode) || school.ExpectedReportCount < 0
                || school.Reports is null || school.Reports.Count != school.ExpectedReportCount) return null;
            var schoolReports = new HashSet<string>(StringComparer.Ordinal);
            var assignments = new List<InitialReportAssignment>();
            foreach (var report in school.Reports)
            {
                if (report is null || !ReportConfigName.TryParse(report.ReportConfigName, out var config)
                    || config!.Period != parent.Period || string.IsNullOrWhiteSpace(report.ReportConfigETag)
                    || !ReportConfigName.TryParse(parent.Name + "/reportConfigs/" + report.ReportId, out _)
                    || string.IsNullOrWhiteSpace(report.DataRevision) || !schoolReports.Add(report.ReportId)) return null;
                var binding = (report.ReportId, report.ReportConfigETag);
                if (configs.TryGetValue(config.Name, out var previous) && previous != binding) return null;
                if (reports.TryGetValue(report.ReportId, out var previousConfig) && previousConfig != config.Name) return null;
                configs[config.Name] = binding; reports[report.ReportId] = config.Name;
                assignments.Add(report);
            }
            if (assignments.Count != school.ExpectedReportCount) return null;
            schools.Add(school with { Reports = assignments.AsReadOnly() });
        }
        if (schools.Count != plan.ExpectedSchoolCount) return null;
        // Copies prevent an adapter retaining mutable collections from changing the validated write during await.
        return plan with { Schools = schools.AsReadOnly(), ObservedAt = plan.ObservedAt.ToUniversalTime() };
    }

}
