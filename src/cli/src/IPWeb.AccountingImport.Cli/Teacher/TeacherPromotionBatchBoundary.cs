namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherPromotionBatchBoundary(TeacherPromotionContractBoundary rows)
{
    public IReadOnlyList<TeacherPromotionTargetRow> ExpandBoth(
        IReadOnlyList<TeacherPromotionSourceRow> technical,
        IReadOnlyList<TeacherPromotionSourceRow> higherEducation)
    {
        if (technical.Count == 0 || higherEducation.Count == 0
            || technical.Any(row => row.DataSource != "TVEDB")
            || higherEducation.Any(row => row.DataSource != "HEDB"))
            throw new InvalidDataException("教7批次必須同時提供技專與高教來源。");
        return rows.Expand(technical.Concat(higherEducation).ToArray());
    }

    public int Execute(
        IReadOnlyList<TeacherPromotionSourceRow> technical,
        IReadOnlyList<TeacherPromotionSourceRow> higherEducation,
        Func<IReadOnlyList<TeacherPromotionTargetRow>, int> commit)
        => commit(ExpandBoth(technical, higherEducation));
}
