using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public static class MoePartTimeStudentAssistantImplementationHeaderMapBuilder
{
    public static IReadOnlyDictionary<MoePartTimeStudentAssistantImplementationField, int> BuildLongFormat(IReadOnlyList<string> headers)
    {
        string[] requiredHeaders = ["學年度", "學校代碼", "助學金類別", "助學方式", "參與人數", "領取金額", "服務(工作)時數"];
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var required = requiredHeaders.Select(HeaderMapBuilder.Normalize).ToArray();
        if (!normalizedHeaders.SequenceEqual(required, StringComparer.OrdinalIgnoreCase))
        {
            var missing = requiredHeaders
                .Where(header => !normalizedHeaders.Contains(HeaderMapBuilder.Normalize(header), StringComparer.OrdinalIgnoreCase))
                .Select(header => new MoePartTimeStudentAssistantImplementationValidationIssue(
                    "MissingRequiredHeader",
                    $"Missing required header for long-format field '{header}'.",
                    null,
                    header))
                .ToArray();
            if (missing.Length == 0)
            {
                missing = [new("InvalidLongFormatHeaders", "Canonical long-format headers must match the declared order exactly.", null, null)];
            }

            throw new MoePartTimeStudentAssistantImplementationImportException(missing);
        }

        return new Dictionary<MoePartTimeStudentAssistantImplementationField, int>
        {
            [MoePartTimeStudentAssistantImplementationField.Year] = 0,
            [MoePartTimeStudentAssistantImplementationField.UniversityId] = 1,
            [MoePartTimeStudentAssistantImplementationField.Category] = 2,
            [MoePartTimeStudentAssistantImplementationField.Type] = 3,
            [MoePartTimeStudentAssistantImplementationField.Count] = 4,
            [MoePartTimeStudentAssistantImplementationField.Amount] = 5,
            [MoePartTimeStudentAssistantImplementationField.Hour] = 6,
        };
    }

    private static readonly IReadOnlyDictionary<MoePartTimeStudentAssistantImplementationField, string[]> Aliases =
        new Dictionary<MoePartTimeStudentAssistantImplementationField, string[]>
        {
            [MoePartTimeStudentAssistantImplementationField.Year] = ["學年度", "年度"],
            [MoePartTimeStudentAssistantImplementationField.UniversityId] = ["學校代碼", "學校統計處代碼", "學校代號"],
            [MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceCount] = ["工讀助學金純助學型人數"],
            [MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceAmount] = ["工讀助學金純助學型金額"],
            [MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceHour] = ["工讀助學金純助學型時數"],
            [MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentCount] = ["工讀助學金勞僱型人數"],
            [MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentAmount] = ["工讀助學金勞僱型金額"],
            [MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentHour] = ["工讀助學金勞僱型時數"],
            [MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationCount] = ["工讀助學金附服務負擔型人數"],
            [MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationAmount] = ["工讀助學金附服務負擔型金額"],
            [MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationHour] = ["工讀助學金附服務負擔型時數"],
            [MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceCount] = ["生活助學金純助學型人數"],
            [MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceAmount] = ["生活助學金純助學型金額"],
            [MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceHour] = ["生活助學金純助學型時數"],
            [MoePartTimeStudentAssistantImplementationField.LivingServiceObligationCount] = ["生活助學金附服務負擔型人數"],
            [MoePartTimeStudentAssistantImplementationField.LivingServiceObligationAmount] = ["生活助學金附服務負擔型金額"],
            [MoePartTimeStudentAssistantImplementationField.LivingServiceObligationHour] = ["生活助學金附服務負擔型時數"],
        };

    private static readonly MoePartTimeStudentAssistantImplementationField[] RequiredFields =
    [
        MoePartTimeStudentAssistantImplementationField.Year,
        MoePartTimeStudentAssistantImplementationField.UniversityId,
        MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceCount,
        MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceAmount,
        MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceHour,
        MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentCount,
        MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentAmount,
        MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentHour,
        MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationCount,
        MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationAmount,
        MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationHour,
        MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceCount,
        MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceAmount,
        MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceHour,
        MoePartTimeStudentAssistantImplementationField.LivingServiceObligationCount,
        MoePartTimeStudentAssistantImplementationField.LivingServiceObligationAmount,
        MoePartTimeStudentAssistantImplementationField.LivingServiceObligationHour,
    ];

    public static IReadOnlyList<string> LegacyHeaders =>
    [
        "學年度",
        "設立別",
        "學校類別",
        "學校代碼",
        "學校名稱",
        "工讀助學金純助學型人數",
        "工讀助學金純助學型金額",
        "工讀助學金純助學型時數",
        "工讀助學金勞僱型人數",
        "工讀助學金勞僱型金額",
        "工讀助學金勞僱型時數",
        "工讀助學金附服務負擔型人數",
        "工讀助學金附服務負擔型金額",
        "工讀助學金附服務負擔型時數",
        "生活助學金純助學型人數",
        "生活助學金純助學型金額",
        "生活助學金純助學型時數",
        "生活助學金附服務負擔型人數",
        "生活助學金附服務負擔型金額",
        "生活助學金附服務負擔型時數",
    ];

    public static IReadOnlyDictionary<MoePartTimeStudentAssistantImplementationField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<MoePartTimeStudentAssistantImplementationField, int>();

        foreach (var (field, aliases) in Aliases)
        {
            var normalizedAliases = aliases.Select(HeaderMapBuilder.Normalize).ToArray();
            for (var index = 0; index < normalizedHeaders.Length; index++)
            {
                if (normalizedAliases.Contains(normalizedHeaders[index], StringComparer.OrdinalIgnoreCase))
                {
                    map[field] = index;
                    break;
                }
            }
        }

        var missing = RequiredFields
            .Where(field => !map.ContainsKey(field))
            .Select(field => new MoePartTimeStudentAssistantImplementationValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new MoePartTimeStudentAssistantImplementationImportException(missing);
        }

        return map;
    }

    public static bool ContainsAllRequiredHeaders(IReadOnlyList<string> headers)
    {
        try
        {
            _ = Build(headers);
            return true;
        }
        catch (MoePartTimeStudentAssistantImplementationImportException)
        {
            return false;
        }
    }
}
