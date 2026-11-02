using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.School;

public static class TeacherTeachingRatioHeaderMapBuilder
{
    private static readonly TeacherTeachingRatioField[] RequiredFields =
    [
        TeacherTeachingRatioField.Year,
        TeacherTeachingRatioField.Semester,
        TeacherTeachingRatioField.UniversityId,
        TeacherTeachingRatioField.FullTimeTeacherRequiredCourses,
        TeacherTeachingRatioField.FullTimeTeacherElectiveCourses,
        TeacherTeachingRatioField.PartTimeTeacherRequiredCourses,
        TeacherTeachingRatioField.PartTimeTeacherElectiveCourses,
        TeacherTeachingRatioField.FullTimeTeacherAllocationRatio,
        TeacherTeachingRatioField.PartTimeTeacherAllocationRatio,
    ];

    public static IReadOnlyList<string> LegacyHeaders =>
    [
        "學年度",
        "學期",
        "學校代碼",
        "專任教師授課數必修",
        "專任教師授課數選修",
        "兼任教師授課數必修",
        "兼任教師授課數選修",
        "專任教師授課比率",
        "兼任教師授課比率",
    ];

    public static IReadOnlyDictionary<TeacherTeachingRatioField, int> Build(IReadOnlyList<string> headers)
    {
        if (!headers.SequenceEqual(LegacyHeaders))
            throw new SchoolImportException([new("InvalidSourceManifest", "Fixed normalized headers are required.", null, null)]);
        return RequiredFields.Select((field, index) => (field, index)).ToDictionary(x => x.field, x => x.index);
    }
}
