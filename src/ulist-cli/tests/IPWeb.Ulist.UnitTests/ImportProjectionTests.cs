using IPWeb.Ulist.Application;
using IPWeb.Ulist.Domain.Primitives;
using IPWeb.Ulist.Domain.Rules;
using IPWeb.Ulist.Infrastructure;
using Xunit;
using Legacy = ImportExcel.UlistInputModel;

namespace IPWeb.Ulist.UnitTests;

public sealed class ImportProjectionTests
{
    internal static VerifiedImportPackage ValidFixture()
    {
        var p = ImportCandidateTests.Fixture();
        p = ImportCandidateTests.Change(p, "校區", new() { ["校區分類"] = "校本部", ["郵遞區號"] = "001234" });
        p = ImportCandidateTests.Change(p, "行政單位", new() { ["是否獨立聘任教師"] = "是", ["是否有獨立研究成效者"] = "否", ["單位類型"] = "一級行政單位" });
        p = ImportCandidateTests.Change(p, "學制", new() { ["畢業學分"] = "128", ["一般修業年限"] = "4", ["最高修業年限"] = "4", ["學制代碼"] = "B" });
        foreach (var sheet in new[] { "行政主管", "學院主管", "系所主管" })
            p = ImportCandidateTests.Change(p, sheet, new() { ["是否代理"] = "否" });
        return p;
    }
    internal static ImportCandidatePlan Plan(VerifiedImportPackage p, CampusComparison? campuses = null) => new ImportCandidatePlanner(new ImportStorageContract())
        .Build(p, ImportCandidateTests.References(), campuses ?? ImportCandidateTests.Campuses(p), DateTimeOffset.UnixEpoch);
    [Fact]
    public void RealStorageSchema_AllNormalMappingsFit_AndEveryInternalReferenceResolves()
    {
        var plan = Plan(ValidFixture());
        Assert.DoesNotContain(plan.Dispositions, d => d.Status == "Rejected");
        var keys = plan.Candidates.Select(c => c.Key).ToHashSet();
        Assert.Equal(plan.Candidates.Count, keys.Count);
        Assert.All(plan.Candidates.SelectMany(c => c.Values.Values.OfType<CandidateKey>()), k => Assert.Contains(k, keys));
        Assert.DoesNotContain(plan.Issues, i => i.Code == "Storage.DecimalRounding");
        var program = Assert.Single(plan.Candidates, c => c.Table == "SYS_B_DEP_DET");
        Assert.Equal(128m, program.Values["REQUIRED_CREDIT"]);
        Assert.Equal("000000000002", program.Values["DEP_DET_ID"]);
    }
    [Fact]
    public void MissingDepartment_WrongTeacherUsesOriginalRoleAndDoesNotWriteNormalOrphan()
    {
        var p = ImportCandidateTests.Change(ValidFixture(), "系所主管", new() { ["校庫學系唯一識別碼"] = "missing", ["職稱"] = "副校長" });
        var id = p.Tables.Single(t => t.Schema.Name == "系所主管").Rows.Single().SourceRowId;
        var plan = Plan(p);
        var wrong = Assert.Single(plan.Candidates, c => c.SourceRowId == id && c.Table == "SYS_B_TEACHER_WRONG");
        Assert.Equal("Manager", wrong.Values["TEACHER_TYPE"]);
        Assert.Equal("-", wrong.Values["EXPERTISE"]);
        Assert.Null(wrong.Values["OFFICE"]);
        Assert.DoesNotContain(plan.Candidates, c => c.SourceRowId == id && c.Table == "SYS_B_TEACHER");
        Assert.Contains(plan.Dispositions, d => d.SourceRowId == id && d.Status == "Rejected");
    }
    [Fact]
    public void TeacherWrongHasSmallerCapacity_OriginalExpertiseIsNotTruncated()
    {
        var p = ImportCandidateTests.Change(ValidFixture(), "系聘教師", new() { ["校庫學系唯一識別碼"] = "missing", ["學術專長"] = new string('文', 101) });
        var ids = p.Tables.Single(t => t.Schema.Name == "系聘教師").Rows.Select(r => r.SourceRowId).ToHashSet();
        var plan = Plan(p);
        Assert.DoesNotContain(plan.Candidates, c => ids.Contains(c.SourceRowId));
        Assert.Equal(2, plan.Issues.Count(i => ids.Contains(i.SourceRowId) && i.Code == "Storage.TextLength" && i.Column == "EXPERTISE"));
    }
    [Fact]
    public void RejectedDepartmentPropagatesToProgramsAndTeachers_CollegeCanRemain()
    {
        var p = ImportCandidateTests.Change(ValidFixture(), "學系", new() { ["學系名稱"] = new string('文', 51) });
        var plan = Plan(p);
        Assert.DoesNotContain(plan.Candidates, c => c.Table is "SYS_B_DEPARTMENT" or "SYS_B_DEP_TEA" or "SYS_B_DEP_DET");
        Assert.Single(plan.Candidates, c => c.Table == "SYS_B_COLLEGE");
        Assert.Contains(plan.Issues, i => i.Code == "ParentRejected");
        Assert.Contains(plan.Candidates, c => c.Table == "SYS_B_TEACHER_WRONG");
    }
    [Fact]
    public void RejectedSchoolLeavesNoNormalDescendant_AndNoUnresolvedCandidateKeys()
    {
        var p = ImportCandidateTests.Change(ValidFixture(), "學校", new() { ["學校中文名稱"] = new string('文', 81) });
        var plan = Plan(p);
        Assert.All(plan.Candidates, c => Assert.EndsWith("_WRONG", c.Table));
        Assert.Single(plan.Candidates, c => c.Table == "SYS_B_COLLEGE_WRONG");
        Assert.Single(plan.Candidates, c => c.Table == "SYS_B_DEPARTMENT_WRONG");
        Assert.Single(plan.Candidates, c => c.Table == "SYS_B_DEP_DET_WRONG");
        Assert.All(plan.Candidates, c => Assert.Empty(new ImportStorageContract().Validate(c)));
        Assert.All(plan.Candidates.SelectMany(c => c.Values.Values.OfType<CandidateKey>()), k => Assert.Contains(plan.Candidates, c => c.Key == k));
    }
    [Fact]
    public void ApprovedCampusSkipKeepsNullAndOtherSchoolData()
    {
        var p = ValidFixture(); var campuses = ImportCandidateTests.Campuses(p);
        campuses = campuses with { Rows = campuses.Rows.Select(r => r with { Status = "SkippedDataIssue", DeliveryFlag = null }).ToArray(),
            SkippedSchools = [new("TVEDB", "0001")] };
        var plan = Plan(p, campuses);
        Assert.Null(Assert.Single(plan.Candidates, c => c.Table == "SYS_B_UNIVERSITY_AREA").Values["COL_OF_LEETER"]);
        Assert.Contains(plan.Candidates, c => c.Table == "SYS_B_TEACHER");
        Assert.Single(plan.Issues, i => i.Disposition == "SkippedEnrichment");
    }
    [Fact]
    public void UnresolvedCampusIsRejected_AndCannotSilentlyBecomeN()
    {
        var p = ValidFixture(); var campuses = ImportCandidateTests.Campuses(p);
        campuses = campuses with { Rows = campuses.Rows.Select(r => r with { Status = "Unresolved", DeliveryFlag = null }).ToArray() };
        var plan = Plan(p, campuses);
        Assert.DoesNotContain(plan.Candidates, c => c.Table == "SYS_B_UNIVERSITY_AREA");
        Assert.Equal(3, plan.Issues.Count(i => i.LegacyKind == "ERROR_ADDRESS"));
        Assert.Single(plan.Issues, i => i.Code == "UL-R04" && i.Message == "無校本部");
    }
    [Fact]
    public void DecimalOverflowIsRejected_ZeroRuleKeepsRepeatedIssuesAndReportEligibility()
    {
        var p = ImportCandidateTests.Change(ValidFixture(), "學制", new() { ["畢業學分"] = "999999999999999999.5" });
        Assert.Contains(Plan(p).Issues, i => i.Code == "Storage.DecimalOverflow");
        p = ImportCandidateTests.Change(ValidFixture(), "學制", new() { ["畢業學分"] = "0", ["一般修業年限"] = "0", ["最高修業年限"] = "0", ["學制狀態"] = "Y", ["備註"] = "不分系" });
        var plan = Plan(p);
        Assert.Equal(5, plan.Issues.Count(i => i.Code == "UL-R11"));
        Assert.All(plan.Issues.Where(i => i.Code == "UL-R11"), i => Assert.Equal("ExcludedUndeclaredDepartment", i.ReportEligibility));
    }
    private static VerifiedImportPackage AddCampus(VerifiedImportPackage p, string? name = "第二校區", string? address = null)
    {
        var table = p.Tables.Single(t => t.Schema.Name == "校區"); var first = table.Rows[0];
        var values = first.Values.ToArray(); values[first.Schema.Column("來源列識別碼")] = "additional-campus";
        if (name is not null) values[first.Schema.Column("校區名稱")] = name;
        if (address is not null) values[first.Schema.Column("地址")] = address;
        var row = new StandardSourceRow(first.Schema, first.RowNumber + 1, values);
        var origins = p.Origins.ToDictionary(x => x.Key, x => x.Value);
        origins.Add(row.SourceRowId, origins[first.SourceRowId] with { SourceRowId = row.SourceRowId, SourceRow = 3, StandardRow = row.RowNumber });
        return p with { Origins = origins, Tables = p.Tables.Select(t => t.Schema.Name == "校區" ? new StandardSourceTable(t.Schema, [first, row]) : t).ToArray() };
    }
    [Fact]
    public void BlankCampusExternalIdsRemainSeparateAsLegacyGeneratedIdentities()
    {
        var p = AddCampus(ImportCandidateTests.Change(ValidFixture(), "校區", new() { ["校庫校區唯一識別碼"] = null }));
        var campuses = ImportCandidateTests.Campuses(p);
        campuses = campuses with { Rows = campuses.Rows.Select((r,i) => r with { DeliveryFlag = i == 0 ? "Y" : "N" }).ToArray() };
        var plan = Plan(p, campuses);
        Assert.Equal(2, plan.Candidates.Count(c => c.Table == "SYS_B_UNIVERSITY_AREA"));
        Assert.DoesNotContain(plan.Issues, i => i.Code == "UL-R04");
    }
    [Fact]
    public void MainCampusMayHaveDeliveryNWhenBranchHasTheOnlyDeliveryY()
    {
        var p = AddCampus(ImportCandidateTests.Change(ValidFixture(), "校區", new() { ["校庫校區唯一識別碼"] = null }));
        p = p with { Tables = p.Tables.Select(t => t.Schema.Name != "校區" ? t : new StandardSourceTable(t.Schema,
            t.Rows.Select((r, index) => new StandardSourceRow(r.Schema, r.RowNumber,
                r.Schema.Headers.Select((h, i) => h == "校區分類" && index == 1 ? "分部" : r.Values[i]))).ToArray())).ToArray() };
        var campuses = ImportCandidateTests.Campuses(p);
        campuses = campuses with { Rows = campuses.Rows.Select((r, i) => r with { DeliveryFlag = i == 0 ? "N" : "Y" }).ToArray() };
        var plan = Plan(p, campuses);
        Assert.Equal(2, plan.Candidates.Count(c => c.Table == "SYS_B_UNIVERSITY_AREA"));
        Assert.DoesNotContain(plan.Issues, i => i.Code == "UL-R04");
    }
    [Fact]
    public void IdenticalCampusRowsReuseTheFirstAndCannotDiscardTheOnlyDeliveryY()
    {
        // 整列相同（同校、同名、同地址）才是重複校區；首筆代表，後筆 AcceptedExistingParent。
        var p = AddCampus(ValidFixture(), name: null); var campuses = ImportCandidateTests.Campuses(p);
        var plan = Plan(p, campuses);
        Assert.Single(plan.Candidates, c => c.Table == "SYS_B_UNIVERSITY_AREA");
        Assert.Single(plan.Dispositions, d => d.Status == "AcceptedExistingParent");
        campuses = campuses with { Rows = campuses.Rows.Select((r,i) => r with { DeliveryFlag = i == 0 ? "N" : "Y" }).ToArray() };
        plan = Plan(p, campuses);
        Assert.DoesNotContain(plan.Candidates, c => c.Table == "SYS_B_UNIVERSITY_AREA");
        Assert.Contains(plan.Issues, i => i.Code == "CampusProjectionDeliveryInvariant");
        Assert.Equal(2, plan.Dispositions.Count(d => d.Status == "Rejected"));
    }
    [Fact]
    public void SameCampusExternalIdWithDifferentNamesStaysSeparate_U24()
    {
        // 技專把分類代碼填進「校庫校區唯一識別碼」：高科大 5 個本部同碼 0，仍是 5 個校區。
        var p = AddCampus(ValidFixture()); var campuses = ImportCandidateTests.Campuses(p);
        Assert.Equal(p.Tables.Single(t => t.Schema.Name == "校區").Rows[0].Text("校庫校區唯一識別碼"),
            p.Tables.Single(t => t.Schema.Name == "校區").Rows[1].Text("校庫校區唯一識別碼"));
        campuses = campuses with { Rows = campuses.Rows.Select((r,i) => r with { DeliveryFlag = i == 0 ? "N" : "Y" }).ToArray() };
        var plan = Plan(p, campuses);
        Assert.Equal(2, plan.Candidates.Count(c => c.Table == "SYS_B_UNIVERSITY_AREA"));
        Assert.DoesNotContain(plan.Dispositions, d => d.Status is "AcceptedExistingParent" or "Rejected");
        Assert.DoesNotContain(plan.Issues, i => i.Code == "CampusProjectionDeliveryInvariant");
    }
    [Fact]
    public void SameCampusNameWithDifferentAddressStaysSeparate_U24()
    {
        // 中華科大 5029：本部與兩個分部校區名稱都是校名，靠地址區分。
        var p = AddCampus(ValidFixture(), name: null, address: "雲林縣古坑鄉崁腳村南昌6之26號"); var campuses = ImportCandidateTests.Campuses(p);
        campuses = campuses with { Rows = campuses.Rows.Select((r,i) => r with { DeliveryFlag = i == 0 ? "Y" : "N" }).ToArray() };
        var plan = Plan(p, campuses);
        Assert.Equal(2, plan.Candidates.Count(c => c.Table == "SYS_B_UNIVERSITY_AREA"));
        Assert.DoesNotContain(plan.Dispositions, d => d.Status == "AcceptedExistingParent");
    }
    [Theory]
    [InlineData("正常", "Y")] [InlineData("已停招", "N")] [InlineData("Y", "Y")] [InlineData("N", "N")] [InlineData("y", "Y")]
    public void TvedbProgramStatusWordsAreStoredAsYN_U25(string source, string stored)
    {
        // 技專表5 學制狀態填「正常」／「已停招」；往年靠人工整合檔改成 Y／N，現在由匯入轉碼。
        var p = ImportCandidateTests.Change(ValidFixture(), "學制", new() { ["學制狀態"] = source });
        var program = Assert.Single(Plan(p).Candidates, c => c.Table == "SYS_B_DEP_DET");
        Assert.Equal(stored, program.Values["STATUS"]);
    }
    [Fact]
    public void TvedbBlankSystemTypeDefaultsToGeneralDepartment_U25()
    {
        // 技專沒有單位類別欄；往年公開資料在庫內補「一般系所」。有值時保留原值。
        var p = ImportCandidateTests.Change(ValidFixture(), "學制", new() { ["單位類別"] = "" });
        Assert.Equal("TVEDB", p.Tables.Single(t => t.Schema.Name == "學制").Rows[0].Provider);
        Assert.Equal("一般系所", Assert.Single(Plan(p).Candidates, c => c.Table == "SYS_B_DEP_DET").Values["SchoolSystemType"]);
        p = ImportCandidateTests.Change(ValidFixture(), "學制", new() { ["單位類別"] = "特殊專班" });
        Assert.Equal("特殊專班", Assert.Single(Plan(p).Candidates, c => c.Table == "SYS_B_DEP_DET").Values["SchoolSystemType"]);
    }
    [Fact]
    public void CampusSkipReasonIsRetainedForEverySourceIncludingReusedParents()
    {
        var p = AddCampus(ValidFixture()); var campuses = ImportCandidateTests.Campuses(p);
        campuses = campuses with { Rows = campuses.Rows.Select(r => r with { Status = "SkippedDataIssue", DeliveryFlag = null }).ToArray(), SkippedSchools = [new("TVEDB", "0001")] };
        Assert.Equal(2, Plan(p, campuses).Issues.Count(i => i.Code == "UserApprovedCampusDataIssue"));
    }
    [Theory]
    [InlineData("公立", "校本部", "一級學術單位", "創校")]
    [InlineData("Private", "分部/分校", "一級行政單位", "改名科大")]
    [InlineData("未知", "未知", "未知", "校名變更")]
    public void CodePrimitivesMatchUnmodifiedLegacy(string kind, string campus, string unit, string history)
    {
        Assert.Equal(ImportExcel.OpenDataInputModel.Shared.BuildType.FromString(kind).Id, UniversityKind.Parse(kind).Value!.Id);
        Assert.Equal(Legacy.AreaType.FromString(campus).Id.ToString(), CampusCategory.Parse(campus).Value!.Id);
        Assert.Equal(Legacy.UnitType.FromString(unit).Id, OrganizationUnitType.Parse(unit).Value!.Id);
        Assert.Equal(Legacy.MileStone.FromString(history).Id, HistoryMilestone.Parse(history).Value!.Id);
    }
    [Theory]
    [InlineData("123456", "123-456")]
    [InlineData("1234567轉12", "123-4567轉12")]
    [InlineData("123456轉12", "123456轉12")]
    [InlineData("12-34", "12-34")]
    [InlineData("1234-5678", "1234-5678")]
    public void PhoneFormattingPreservesLegacyLengthBranches(string raw, string expected) => Assert.Equal(expected, LegacyImportText.Phone(raw));
    [Fact]
    public void ApostropheStaysDataAndIsNotSqlEscaped() => Assert.Equal("O'Neil", LegacyImportText.Cell("O'Neil"));
    [Theory]
    [InlineData("University", "Teacher", 3)]
    [InlineData("College", "Teacher", 2)]
    [InlineData("Department", "Teacher", 2)]
    [InlineData("College", "Manager", 2)]
    public void QualityDispatchPreservesLegacyBranchAndDuplicateIssues(string path, string role, int expected)
    {
        var phone = TelecomNumber.Parse("02", "12345678", "").Value!;
        var issues = TeacherImportQuality.Apply(new(path, role, "?", "?", phone, phone, "a@example.test"));
        Assert.Equal(expected, issues.Count);
    }
    [Fact]
    public void ExplicitReportingLengthAlsoAppliesToCollegeTeacher()
        => Assert.Single(TeacherImportQuality.Apply(new("College", "Teacher", "正常", new string('文', 36), null, null, null)));
    [Fact]
    public void DictionaryMissingReturnsLegacyEmpty_DifferentDuplicateKeysRetainSnapshotFirst()
    {
        Assert.Equal("", ImportCandidateTests.References().SchoolSystem("HEDB", "missing"));
        Assert.Equal("", ImportCandidateTests.References().City("missing"));
        var multiple = new ImportReferenceSnapshot("p", [new("a", "B", "X"), new("b", "b", "Y")], []);
        Assert.Equal("a", multiple.SchoolSystem("HEDB", "B"));
        Assert.Equal(new[] { "a", "b" }, multiple.SchoolSystemMatches("HEDB", "B"));
    }
}
