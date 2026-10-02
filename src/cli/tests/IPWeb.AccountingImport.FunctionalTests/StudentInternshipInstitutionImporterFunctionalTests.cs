using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class StudentInternshipInstitutionImporterFunctionalTests
{
    [Fact]
    public void Import_flat_headers_creates_institution_and_equity_write_plan()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教學21.學生實習機構及權益保障.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "學系代碼", "學系名稱", "學制名稱", "實習機構行業別", "實習機構數", "投保勞保", "投保校外實習保險", "投保兩者皆有", "投保兩者皆無", "待遇工資", "待遇獎學金", "待遇津貼", "待遇無"],
                ["113", "0001", "02222031", "民族學系", "學士班", "教育業", "4", "0", "4", "0", "0", "0", "0", "0", "4"],
            ]);

        var persistence = new RecordingStudentInternshipInstitutionPersistence();
        var outcome = StudentInternshipInstitutionImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
                new ResolvedEduSystemResolver(new Dictionary<string, ResolvedEduSystem> { ["學士班"] = new("SYS-UG", "UG", "學士班") }))
            .Import(new StudentInternshipInstitutionImportRequest(path, "工作表1", true, "json", StudentInternshipInstitutionPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(9, outcome.PreparedRowCount);
        Assert.Equal((1,1),(outcome.StageTraces[2].InputCount,outcome.StageTraces[2].OutputCount));
        Assert.Equal((1,9),(outcome.StageTraces[3].InputCount,outcome.StageTraces[3].OutputCount));
        Assert.Equal((9,9),(outcome.StageTraces[4].InputCount,outcome.StageTraces[4].OutputCount));
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        var writePlan = persistence.LastWritePlan!;
        Assert.Equal("SIRD_STUDENT_INTERNSHIP_INSTITUTION", writePlan.PrimaryTableName);
        Assert.Equal("SIRD_STUDENT_INTERNSHIP_EQUITY", writePlan.DetailTableName);

        var institution = writePlan.InstitutionRows.Single();
        Assert.Equal(0, institution.RptSeq);
        Assert.Equal(1, institution.SerialNumber);
        Assert.Equal("HEDB", institution.DataSource);
        Assert.Equal("UNI-0001", institution.UniversityKey);
        Assert.Equal("02222031", institution.DepartmentId);
        Assert.Equal("民族學系", institution.DepartmentName);
        Assert.Equal("SYS-UG", institution.SchoolSystemId);
        Assert.Equal("教育業", institution.Industry);
        Assert.Equal(4, institution.Count);
        Assert.Equal(
            "113-S21-0001-02222031-ED38665117EA-3DFD801FEC55-9CF95E85A0FD",
            institution.Id);

        Assert.Equal(
            [
                ("insurance", "i1", 0),
                ("insurance", "i2", 4),
                ("insurance", "i3", 0),
                ("insurance", "i4", 0),
                ("salary", "s1", 0),
                ("salary", "s2", 0),
                ("salary", "s3", 0),
                ("salary", "s4", 4),
            ],
            writePlan.EquityRows.Select(static row => (row.Equity, row.Item, row.Count)).ToArray());
    }

    [Fact]
    public void Import_raw_header_block_flattens_to_legacy_command_shape()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "技職學21原始資料.xlsx",
            "學21",
            [
                ["學21.學生實習機構及權益保障"],
                ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "系所代碼", "系所名稱", "學制班別", "實習機構行業別", "實習機構數", "投保情形(人次)", "", "", "", "實習待遇(人次)"],
                ["", "", "", "", "", "", "", "", "", "", "僅勞保", "僅校外實習保險", "兩者皆有", "兩者皆無", "工資", "獎學金", "津貼", "無"],
                ["113", "公立", "技專校院", "0022", "國立臺灣科技大學", "02311003", "應用外語系", "二技(日)", "支援服務業", "2", "0", "0", "2", "0", "2", "0", "0", "0"],
            ]);

        var persistence = new RecordingStudentInternshipInstitutionPersistence();
        var outcome = StudentInternshipInstitutionImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }),
                new ResolvedEduSystemResolver(new Dictionary<string, ResolvedEduSystem> { ["二技(日)"] = new("SYS-TW", "TW", "二技(日)") }))
            .Import(new StudentInternshipInstitutionImportRequest(path, "學21", true, "json", StudentInternshipInstitutionPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal("TVEDB", persistence.LastWritePlan!.InstitutionRows[0].DataSource);
        Assert.Equal("02311003", persistence.LastWritePlan.InstitutionRows[0].DepartmentId);
        Assert.Equal(8, persistence.LastWritePlan.EquityRows.Count);
    }

    [Fact]
    public void Import_missing_required_header_halts_before_prepare_write()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教學21-missing-header.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "學系代碼", "學系名稱", "學制名稱", "實習機構數", "投保勞保", "投保校外實習保險", "投保兩者皆有", "投保兩者皆無", "待遇工資", "待遇獎學金", "待遇津貼", "待遇無"],
                ["113", "0001", "02222031", "民族學系", "學士班", "4", "0", "4", "0", "0", "0", "0", "0", "4"],
            ]);

        var outcome = StudentInternshipInstitutionImporter.CreateDefault(
                new RecordingStudentInternshipInstitutionPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()),
                new ResolvedEduSystemResolver(new Dictionary<string, ResolvedEduSystem>()))
            .Import(new StudentInternshipInstitutionImportRequest(path, "工作表1", true, "json", StudentInternshipInstitutionPersistenceTarget.Json));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == StudentInternshipInstitutionField.Industry.ToString());
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class ResolvedEduSystemResolver(IReadOnlyDictionary<string, ResolvedEduSystem> systems) : IEduSystemResolver
    {
        public ResolvedEduSystem Resolve(string educationSystemName, int sourceRowNumber)
            => systems.TryGetValue(educationSystemName, out var system)
                ? system
                : throw new StudentInternshipInstitutionImportException(
                [
                    new("EducationSystemLookupNotFound", $"Cannot resolve education system '{educationSystemName}'.", sourceRowNumber, StudentInternshipInstitutionField.EducationSystemName.ToString()),
                ]);
    }

    private sealed class RecordingStudentInternshipInstitutionPersistence : IStudentInternshipInstitutionPersistence
    {
        public StudentInternshipInstitutionWritePlan? LastWritePlan { get; private set; }

        public StudentInternshipInstitutionPersistenceResult Commit(
            StudentInternshipInstitutionWritePlan writePlan,
            StudentInternshipInstitutionImportRequest request)
        {
            LastWritePlan = writePlan;
            return new StudentInternshipInstitutionPersistenceResult(
                "json",
                writePlan.PrimaryTableName,
                writePlan.DetailTableName,
                writePlan.InstitutionRows.Count + writePlan.EquityRows.Count,
                writePlan.InstitutionRows.Count + writePlan.EquityRows.Count,
                request.OutputPath,
                false);
        }
    }
}
