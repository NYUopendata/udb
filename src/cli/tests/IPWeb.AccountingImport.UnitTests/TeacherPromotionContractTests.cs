using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherPromotionContractTests
{
    [Theory]
    [InlineData("50aaba22bf295fcdc97e8a1fef1d7a51bd3f019fef69ab6d923482d9245b5152", "teacher-promotion-113-tvedb-third", 167)]
    [InlineData("06ec22601ee05bb23f21f111c130c2f79009d5a235c1bff1170ea1be9720b63a", "teacher-promotion-113-hedb-third", 145)]
    public void T7_00_approved_flat_contract_is_accepted(
        string sourceSha, string configId, int count)
    {
        var accepted = new TeacherPromotionContractBoundary().VerifyNormalizedContract(
            sourceSha,
            TeacherPromotionContractBoundary.ApprovedConfigSha256,
            configId, TeacherPromotionContractBoundary.Headers, 2, count);
        Assert.True(accepted);
    }

    [Theory]
    [InlineData("wrong-source", "teacher-promotion-113-tvedb-third", 167)]
    [InlineData("50aaba22bf295fcdc97e8a1fef1d7a51bd3f019fef69ab6d923482d9245b5152", "wrong-mapping", 167)]
    [InlineData("50aaba22bf295fcdc97e8a1fef1d7a51bd3f019fef69ab6d923482d9245b5152", "teacher-promotion-113-tvedb-third", 166)]
    public void T7_00b_unapproved_flat_contract_is_rejected(
        string sourceSha, string configId, int count)
    {
        Assert.Throws<InvalidDataException>(() => new TeacherPromotionContractBoundary().VerifyNormalizedContract(
            sourceSha, TeacherPromotionContractBoundary.ApprovedConfigSha256, configId,
            TeacherPromotionContractBoundary.Headers, 2, count));
    }

    [Fact]
    public void T7_01_same_width_wrong_header_is_rejected()
    {
        var headers = TeacherPromotionContractBoundary.Headers.ToArray();
        headers[4] = "升等類別";
        Assert.False(new TeacherPromotionContractBoundary().HasExpectedHeaders(headers));
    }

    [Fact]
    public void T7_02_four_raw_details_keep_source_counts_including_zero()
    {
        var rows = new TeacherPromotionContractBoundary().Expand([Source()]);
        Assert.Equal(4, rows.Count);
        Assert.Collection(rows,
            x => { Assert.Equal("A", x.PromotionStatus); Assert.Equal("-", x.Rank); Assert.Equal(5, x.Count); },
            x => { Assert.Equal("B", x.PromotionStatus); Assert.Equal("Prof.", x.Rank); Assert.Equal(0, x.Count); },
            x => { Assert.Equal("B", x.PromotionStatus); Assert.Equal("A.P.", x.Rank); Assert.Equal(2, x.Count); },
            x => { Assert.Equal("B", x.PromotionStatus); Assert.Equal("Asst.Prof.", x.Rank); Assert.Equal(1, x.Count); });
    }

    [Fact]
    public void T7_03_trailing_space_is_kept_as_original_and_trimmed_for_code_lookup()
    {
        var rows = new TeacherPromotionContractBoundary().Expand([
            Source(method: "專門著作(教學實踐研究) ")]);
        Assert.Equal(4, rows.Count);
        Assert.All(rows, row => {
            Assert.Equal("專門著作(教學實踐研究) ", row.OriginalPromotionType);
            Assert.Equal("AcademicWork-PedagogicalPractice", row.PromotionType);
        });
    }

    [Fact]
    public void T7_04_unknown_nonblank_method_maps_to_unknown()
    {
        var rows = new TeacherPromotionContractBoundary().Expand([Source(method: "新型送審")]);
        Assert.Equal(4, rows.Count);
        Assert.All(rows, row => Assert.Equal("Unknown", row.PromotionType));
    }

    [Theory]
    [InlineData("", "是", "5", "0", "2", "1")]
    [InlineData("  ", "是", "5", "0", "2", "1")]
    [InlineData("專門著作(學術)", "未知", "5", "0", "2", "1")]
    [InlineData("專門著作(學術)", "是", "", "0", "2", "1")]
    [InlineData("專門著作(學術)", "是", "5.5", "0", "2", "1")]
    [InlineData("專門著作(學術)", "是", "5", "-1", "2", "1")]
    public void T7_05_invalid_source_row_rejects_with_original_line(
        string method, string auth, string applied, string professor,
        string associate, string assistant)
    {
        var error = Assert.Throws<InvalidDataException>(() => new TeacherPromotionContractBoundary().Expand([
            Source(rowNumber: 37, method: method, auth: auth, applied: applied,
                professor: professor, associate: associate, assistant: assistant)]));
        Assert.Contains("37", error.Message);
    }

    [Fact]
    public void T7_06_source_natural_key_collision_rejects_whole_batch()
    {
        var error = Assert.Throws<InvalidDataException>(() => new TeacherPromotionContractBoundary().Expand([
            Source(), Source(rowNumber: 3)]));
        Assert.Contains("3", error.Message);
    }

    [Fact]
    public void T7_06b_distinct_school_codes_resolving_to_one_key_reject_before_write()
    {
        var boundary = new TeacherPromotionContractBoundary();
        var raw = boundary.Expand([Source(), Source(rowNumber: 3) with { UniversityId = "0002" }]);
        var prepared = raw.Select(row => new TeacherPromotionPreparedRow(row, "same-master-key")).ToArray();
        var error = Assert.Throws<InvalidDataException>(() => boundary.ValidatePreparedNaturalKeys(prepared));
        Assert.Contains("第 3 列", error.Message);
        Assert.Contains("第 2 列", error.Message);
        Assert.Contains("0002", error.Message);
        Assert.Contains("0001", error.Message);
    }

    [Fact]
    public void T7_06c_same_master_key_in_distinct_data_sources_remains_distinct()
    {
        var boundary = new TeacherPromotionContractBoundary();
        var raw = boundary.Expand([Source(), Source(rowNumber: 3) with {
            DataSource = "TVEDB", UniversityId = "0002" }]);
        var prepared = raw.Select(row => new TeacherPromotionPreparedRow(row, "same-master-key")).ToArray();
        boundary.ValidatePreparedNaturalKeys(prepared);
        Assert.Equal(8, prepared.Length);
    }

    [Fact]
    public void T7_07_full_reimport_ignores_all_details_even_when_count_differs()
    {
        var incoming = Incoming();
        var existing = incoming.Select(x => new TeacherPromotionExistingRow(
            113, "HEDB", "0001", "Y", "AcademicWork-Academic",
            x.PromotionStatus, x.Rank, x.Count + 1)).ToArray();
        var plan = new TeacherPromotionContractBoundary().PlanAgainstExisting(incoming, existing);
        Assert.Empty(plan.Inserted);
        Assert.Equal(4, plan.Ignored.Count);
        Assert.Equal(4, plan.IgnoredCountDifferences);
    }

    [Fact]
    public void T7_08_partial_reimport_adds_only_missing_details()
    {
        var incoming = Incoming();
        var existing = new[] { new TeacherPromotionExistingRow(
            113, "HEDB", "0001", "Y", "AcademicWork-Academic", "A", "-", 9) };
        var plan = new TeacherPromotionContractBoundary().PlanAgainstExisting(incoming, existing);
        Assert.Equal(3, plan.Inserted.Count);
        Assert.Single(plan.Ignored);
        Assert.Equal(1, plan.IgnoredCountDifferences);
        Assert.Equal(4, plan.Inserted.Count + plan.Ignored.Count);
    }

    private static TeacherPromotionSourceRow Source(
        int rowNumber = 2, string method = "專門著作(學術)", string auth = "是",
        string applied = "5", string professor = "0", string associate = "2",
        string assistant = "1")
        => new(rowNumber, "113", "HEDB", "0001", auth, method,
            applied, professor, associate, assistant);

    private static TeacherPromotionTargetRow[] Incoming()
        => [
            new(2, 113, "HEDB", "0001", "Y", "專門著作(學術)", "AcademicWork-Academic", "A", "-", 5),
            new(2, 113, "HEDB", "0001", "Y", "專門著作(學術)", "AcademicWork-Academic", "B", "Prof.", 0),
            new(2, 113, "HEDB", "0001", "Y", "專門著作(學術)", "AcademicWork-Academic", "B", "A.P.", 2),
            new(2, 113, "HEDB", "0001", "Y", "專門著作(學術)", "AcademicWork-Academic", "B", "Asst.Prof.", 1),
        ];
}
