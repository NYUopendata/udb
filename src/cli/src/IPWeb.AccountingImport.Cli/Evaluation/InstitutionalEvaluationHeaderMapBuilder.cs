using System.Text.RegularExpressions;
using IPWeb.AccountingImport.Contracts.Evaluation;

namespace IPWeb.AccountingImport.Cli.Evaluation;

public static class InstitutionalEvaluationHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<InstitutionalEvaluationField, string[]> Aliases =
        new Dictionary<InstitutionalEvaluationField, string[]>
        {
            [InstitutionalEvaluationField.CycleSequence] = ["週期"],
            [InstitutionalEvaluationField.CycleStart] = ["起"],
            [InstitutionalEvaluationField.CycleEnd] = ["迄"],
            [InstitutionalEvaluationField.UniversityId] = ["學校代碼"],
            [InstitutionalEvaluationField.UniversityName] = ["學校名稱"],
            [InstitutionalEvaluationField.Category] = ["項目"],
            [InstitutionalEvaluationField.Value] = ["值"],
        };

    public static IReadOnlyDictionary<InstitutionalEvaluationField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(Normalize).ToArray();
        var map = new Dictionary<InstitutionalEvaluationField, int>();
        foreach (var (field, aliases) in Aliases)
        {
            var index = Array.FindIndex(normalizedHeaders, header =>
                aliases.Select(Normalize).Contains(header, StringComparer.OrdinalIgnoreCase));
            if (index >= 0)
            {
                map[field] = index;
            }
        }

        var missing = Enum.GetValues<InstitutionalEvaluationField>()
            .Where(field => !map.ContainsKey(field))
            .Select(field => new InstitutionalEvaluationValidationIssue(
                "MissingRequiredHeader", $"Missing required header for {field}.", null, field.ToString()))
            .ToArray();
        if (missing.Length > 0)
        {
            throw new InstitutionalEvaluationImportException(missing);
        }

        return map;
    }

    private static string Normalize(string value)
        => Regex.Replace(value.Trim().Replace(" ", string.Empty, StringComparison.Ordinal).Replace("\u3000", string.Empty, StringComparison.Ordinal), @"\s+", string.Empty);
}
