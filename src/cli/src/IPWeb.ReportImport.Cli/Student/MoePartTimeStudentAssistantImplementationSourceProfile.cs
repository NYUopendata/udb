using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

internal static class MoePartTimeStudentAssistantImplementationSourceProfile
{
    public const string LongFormatProfileId = "moe-long-v1";
    public const string LongFormatSourceShape = "canonical_long_format_v1";

    public static readonly string[] LongFormatHeaders =
    [
        "學年度",
        "學校代碼",
        "助學金類別",
        "助學方式",
        "參與人數",
        "領取金額",
        "服務(工作)時數",
    ];

    public static readonly HashSet<(string Category, string Type)> AllowedCategoryTypes =
    [
        ("工讀助學金", "純助學型"),
        ("工讀助學金", "勞僱型"),
        ("工讀助學金", "附服務負擔型"),
        ("生活助學金", "純助學型"),
        ("生活助學金", "附服務負擔型"),
    ];
}
