using System.Globalization;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public sealed partial class StudentInternshipInstitutionApplyBusinessRulesStage
{
    private StudentInternshipInstitutionBusinessRulesResult ApplyDetail(StudentInternshipInstitutionValidatedSourceWorkbook input)
    {
        if (input.Source.SourceProfile != "institution-details-v1" || input.Source.DataSource != "HEDB")
            throw new StudentInternshipInstitutionImportException([new("InvalidSourceProfile", "Detail profile requires institution-details-v1 and explicit HEDB.", null, null)]);
        var issues = new List<StudentInternshipInstitutionValidationIssue>();
        var schools = new Dictionary<string, string>(StringComparer.Ordinal);
        var systems = new Dictionary<string, ResolvedEduSystem>(StringComparer.Ordinal);
        var groups = new Dictionary<(string Year, string School, string Department, string Name, string System, string Industry), DetailGroup>();
        foreach (var row in input.Source.Rows)
        {
            string Cell(int index)
            {
                var value = row.Cells[input.HeaderMap[(StudentInternshipInstitutionField)index]].Trim();
                return value.Equals("NULL", StringComparison.OrdinalIgnoreCase) ? "" : value;
            }
            // Count.TryParse in the legacy import retains negative values and defaults failed parses to zero.
            // Its Validate method is not called by this table's command/batch path.
            var values = Enumerable.Range(6, 9).Select(index =>
            {
                var raw = Cell(index);
                var parsed = int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value);
                if (!parsed || value < 0)
                    context?.Diagnostics.Add(new(row.RowNumber, ((StudentInternshipInstitutionField)index).ToString(),
                        row.Cells[input.HeaderMap[(StudentInternshipInstitutionField)index]], value,
                        parsed ? "LegacyNegativeValuePreserved" : "LegacyTryParseDefaultZero", "warning", row.Cells.ToArray()));
                return value;
            }).ToArray();
            try
            {
                var year = ParseYear(Cell(0), row.RowNumber);
                var school = NormalizeUniversityId(Cell(1), row.RowNumber);
                var department = NormalizeDepartmentId(Cell(2), row.RowNumber);
                var name = NormalizeDepartmentName(Cell(3), row.RowNumber);
                var system = NormalizeEducationSystemName(Cell(4), row.RowNumber);
                var industry = NormalizeIndustry(Cell(5), row.RowNumber);
                if (!schools.TryGetValue(school, out var schoolKey))
                {
                    schoolKey = universityKeyResolver.Resolve(school, row.RowNumber);
                    if (string.IsNullOrWhiteSpace(schoolKey))
                        throw new StudentInternshipInstitutionImportException([new("UniversityLookupNotFound", $"Cannot resolve university '{school}'.", row.RowNumber, "UniversityId")]);
                    schools.Add(school, schoolKey);
                }
                if (!systems.TryGetValue(system, out var resolvedSystem))
                {
                    resolvedSystem = eduSystemResolver.Resolve(system, row.RowNumber);
                    systems.Add(system, resolvedSystem);
                }
                var key = (year, school, department, name, system, industry);
                if (!groups.TryGetValue(key, out var group))
                {
                    var id = CreateDeterministicId(year, school, department, name, system, industry, row.RowNumber);
                    var seed = new StudentInternshipInstitutionRuledRow(row.RowNumber, year, "HEDB", school, schoolKey, department, name,
                        resolvedSystem.Key, industry, 0, id, 0, 0, 0, 0, 0, 0, 0, 0);
                    groups.Add(key, group = new(seed));
                }
                group.SourceRows.Add(row.RowNumber);
                for (var index = 0; index < values.Length; index++) group.Totals[index] += values[index];
            }
            catch (StudentInternshipInstitutionImportException ex) { issues.AddRange(ex.Issues); }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(issue => new StudentInternshipInstitutionValidationIssue(issue.Code, issue.Message, issue.SourceRowNumber, issue.Field)));
            }
        }
        var rows = new List<StudentInternshipInstitutionRuledRow>();
        foreach (var group in groups.Values)
        {
            var overflow = group.Totals.Select((value, index) => (value, index)).Where(x => x.value < int.MinValue || x.value > int.MaxValue).ToArray();
            if (overflow.Length > 0)
            {
                foreach (var sourceRow in group.SourceRows)
                    foreach (var item in overflow)
                        issues.Add(new("AggregateCountOverflow", $"Group total {item.value} exceeds SQL int range.", sourceRow, ((StudentInternshipInstitutionField)(item.index + 6)).ToString()));
                continue;
            }
            var v = group.Totals.Select(value => (int)value).ToArray();
            rows.Add(group.Seed with { InstitutionCount = v[0], LaborInsurance = v[1], InternshipInsurance = v[2], BothInsurances = v[3], NoInsurance = v[4], Salary = v[5], Scholarship = v[6], Allowance = v[7], None = v[8] });
            context?.SourceGroups.Add(new(group.Seed.Id, group.SourceRows.ToArray()));
        }
        if (issues.Count > 0) throw new StudentInternshipInstitutionImportException(issues);
        return new(rows, universityKeyResolver.Mode);
    }

    private sealed class DetailGroup(StudentInternshipInstitutionRuledRow seed)
    {
        public StudentInternshipInstitutionRuledRow Seed { get; } = seed;
        public long[] Totals { get; } = new long[9];
        public List<int> SourceRows { get; } = [];
    }
}
