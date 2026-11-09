using System.Data;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class ForeignLanguageTeacherAndStudentPersistenceTests
{
    internal static ForeignLanguageTeacherAndStudentWritePlan Plan(int count = 1) => new(false, "original.xlsx", Enumerable.Range(0, count).Select(i => new ForeignLanguageTeacherAndStudentPlanRow(i, "HEDB", "M", "U", "中文學系", "03143040", "SYS", "英語", 1, 2, 3, 4, 5, 6, "Y", "N", "Robot", 1)).ToArray(), []);
    private static ImportRequest Request(ReportPersistenceTarget target = ReportPersistenceTarget.Mssql) => new("normalized.xlsx", null, target == ReportPersistenceTarget.Json, "json", "manifest.json", target, "output.json");
    [Theory]
    [InlineData("columns")]
    [InlineData("name")]
    [InlineData("type")]
    [InlineData("length")]
    [InlineData("nullable")]
    [InlineData("precision")]
    [InlineData("scale")]
    [InlineData("identity")]
    [InlineData("pk2")]
    [InlineData("pkfirst")]
    [InlineData("codepage")]
    [InlineData("datetime")]
    public void Exact_nvarchar_schema_and_single_PK_reject_before_allocation(string mismatch)
    { var f = new Fixture(mismatch: mismatch); var ex = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(ex.Issues, i => i.Code == "TargetSchemaMismatch"); Assert.Empty(f.Sequence.ReceivedCalls()); Assert.Empty(f.Tables); f.Context.DidNotReceive().Commit(); }
    [Theory]
    [InlineData(null, "SequenceMissing")]
    [InlineData(-1L, "SequenceExhausted")]
    [InlineData(-2147483648L, "SequenceExhausted")]
    [InlineData(2147483648L, "SequenceExhausted")]
    public void Current_allocator_domain_rejects_before_allocation(long? current, string code)
    { var f = new Fixture(now: current); var ex = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(ex.Issues, i => i.Code == code); Assert.Empty(f.Sequence.ReceivedCalls()); Assert.Empty(f.Tables); }
    [Fact]
    public void Batch_beyond_last_legal_key_fails_without_wraparound()
    { var f = new Fixture(now: int.MaxValue); var ex = Assert.Throws<AccountingImportException>(() => f.Commit(2)); Assert.Contains(ex.Issues, i => i.Code == "SequenceExhausted"); Assert.Empty(f.Sequence.ReceivedCalls()); Assert.Empty(f.Tables); }
    [Theory]
    [InlineData(-1)]
    [InlineData(-2147483648)]
    public void Negative_persisted_RptSeq_is_invalid(int rpt) { var f = new Fixture(rpt: rpt); var ex = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(ex.Issues, i => i.Code == "ExistingReportSequenceInvalid"); Assert.Empty(f.Sequence.ReceivedCalls()); }
    [Fact] public void Overlay_readiness_requires_max_RptSeq_plus_one_without_invented_business_key() { var f = new Fixture(now: 4, rpt: 4); var ex = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(ex.Issues, i => i.Code == "SequenceNotReady"); Assert.Empty(f.Sequence.ReceivedCalls()); }
    [Fact] public void Allocated_keys_only_populate_RptSeq_and_are_not_invented_as_a_target_column() { var f = new Fixture(now: 100, rpt: 99); f.Commit(2); var t = Assert.Single(f.Tables); Assert.Equal([100, 101], t.Rows.Cast<DataRow>().Select(r => (int)r["RPT_SEQ"])); Assert.Equal(19, t.Columns.Count); Assert.DoesNotContain(t.Columns.Cast<DataColumn>(), c => c.ColumnName.Contains("BUSINESS")); Assert.DoesNotContain(f.Commands, c => c.Contains("WEBSITE_KEY") || c.Contains("DIRECTOR_AND_SUPERVISOR_KEY")); }
    [Theory]
    [InlineData(2147483646L, "00007FFFFFFF")]
    [InlineData(2147483647L, "000080000000")]
    public void Last_two_legal_allocator_values_are_allowed(long now, string key)
    { var f = new Fixture(now: now); f.Commit(); var row = Assert.Single(Assert.Single(f.Tables).Rows.Cast<DataRow>()); Assert.Equal(checked((int)now), row["RPT_SEQ"]); Assert.Equal(key, f.Allocated.Single()); Assert.Contains(f.Commands, c => c.Contains("UPDLOCK")); f.Context.Received(1).Commit(); }
    [Theory]
    [InlineData("bad")]
    [InlineData("000000000000")]
    [InlineData("000080000001")]
    [InlineData("2")]
    [InlineData("000000000003")]
    [InlineData("000000000001")]
    public void Malformed_out_of_range_or_noncontiguous_allocation_fails_before_bulk(string key)
    { var f = new Fixture(); f.Sequence.GetsysKey(f.Context, "SEQ_RPT", 1).Returns([key]); var ex = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(ex.Issues, i => i.Code == "SequenceAllocationMismatch"); Assert.Empty(f.Tables); f.Context.DidNotReceive().Commit(); }
    [Fact]
    public void Duplicate_allocated_keys_fail_before_bulk()
    { var f = new Fixture(); f.Sequence.GetsysKey(f.Context, "SEQ_RPT", 2).Returns(["000000000002", "000000000002"]); var ex = Assert.Throws<AccountingImportException>(() => f.Commit(2)); Assert.Contains(ex.Issues, i => i.Code == "SequenceAllocationMismatch"); Assert.Empty(f.Tables); }
    [Fact]
    public void Incorrect_allocation_count_fails_before_bulk()
    { var f = new Fixture(); f.Sequence.GetsysKey(f.Context, "SEQ_RPT", 1).Returns([]); var ex = Assert.Throws<AccountingImportException>(() => f.Commit()); Assert.Contains(ex.Issues, i => i.Code == "SequenceAllocationMismatch"); Assert.Empty(f.Tables); }
    [Theory]
    [InlineData(true, ReportPersistenceTarget.Mssql)]
    [InlineData(false, ReportPersistenceTarget.Json)]
    public void Preview_target_rejected_before_connection(bool dry, ReportPersistenceTarget target)
    { var f = new Fixture(); var ex = Assert.Throws<AccountingImportException>(() => new SqlForeignLanguageTeacherAndStudentPersistence(f.Factory, f.Sequence).Commit(Plan() with { DryRun = dry }, Request(target))); Assert.Contains(ex.Issues, i => i.Code == "PersistenceTargetMismatch"); f.Factory.DidNotReceive().Create(); }
    [Fact] public void Every_row_gets_whole_second_DateTime_before_bulk() { var f = new Fixture(); var calls = 0; new SqlForeignLanguageTeacherAndStudentPersistence(f.Factory, f.Sequence, () => new DateTime(2026, 10, 6, 0, 0, calls++, DateTimeKind.Local).AddMilliseconds(456)).Commit(Plan(2), Request()); var t = Assert.Single(f.Tables); Assert.Equal(2, calls); Assert.Equal([new DateTime(2026, 10, 6, 0, 0, 0), new DateTime(2026, 10, 6, 0, 0, 1)], t.Rows.Cast<DataRow>().Select(r => (DateTime)r["TRX_DATE"])); f.Context.Received(1).Commit(); }
    [Fact] public void CP950_byte_length_not_character_length_rejects_before_bulk() { var f = new Fixture(); var plan = Plan(2); plan = plan with { Rows = [plan.Rows[0], plan.Rows[1] with { TeachingUnitChineseName = new string('學', 151) }] }; var ex = Assert.Throws<AccountingImportException>(() => new SqlForeignLanguageTeacherAndStudentPersistence(f.Factory, f.Sequence).Commit(plan, Request())); Assert.Contains(ex.Issues, i => i.Code == "VarcharByteLengthExceeded"); Assert.Empty(f.Tables); f.Context.DidNotReceive().Commit(); }
    [Fact] public void Approved_compatibility_chars_remain_original_in_DataTable_not_preconverted() { var f = new Fixture(); var plan = Plan(); plan = plan with { Rows = [plan.Rows[0] with { TeachingUnitChineseName = "理工大數據" }] }; new SqlForeignLanguageTeacherAndStudentPersistence(f.Factory, f.Sequence).Commit(plan, Request()); Assert.Equal("理工大數據", Assert.Single(f.Tables).Rows[0]["TEACHING_UNIT_CHINESE_NAME"]); }
    [Theory]
    [InlineData("department")]
    [InlineData("language")]
    public void Other_irreversible_characters_or_approved_chars_in_wrong_field_reject(string field) { var f = new Fixture(); var plan = Plan(); plan = plan with { Rows = [field == "department" ? plan.Rows[0] with { TeachingUnitChineseName = "𠀀" } : plan.Rows[0] with { TeachingLanguage = "理" }] }; var ex = Assert.Throws<AccountingImportException>(() => new SqlForeignLanguageTeacherAndStudentPersistence(f.Factory, f.Sequence).Commit(plan, Request())); Assert.Contains(ex.Issues, i => i.Code == "UnrepresentableVarchar"); Assert.Empty(f.Tables); }
    [Fact]
    public void Production_identity_is_not_written_or_compared_to_business_sequence()
    { var f = new Fixture(productionIdentity: true, rpt: 999); f.Commit(); Assert.False(Assert.Single(f.Tables).Columns.Contains("RPT_SEQ")); f.Context.Received(1).Commit(); }
    internal sealed class Fixture
    {
        public IAccountingDbContextFactory Factory { get; } = Substitute.For<IAccountingDbContextFactory>(); public IAccountingDbContext Context { get; } = Substitute.For<IAccountingDbContext>(); public ISysSequenceService Sequence { get; } = Substitute.For<ISysSequenceService>(); public List<string> Commands { get; } = []; public List<DataTable> Tables { get; } = []; public List<string> Allocated { get; } = [];
        public Fixture(string mismatch = "", long? now = 1, int rpt = 0, bool productionIdentity = false)
        {
            var metadata = new DataTable(); foreach (var p in new[] { ("Name", typeof(string)), ("Type", typeof(string)), ("Length", typeof(short)), ("Precision", typeof(byte)), ("Scale", typeof(byte)), ("Nullable", typeof(bool)), ("Identity", typeof(bool)), ("CodePage", typeof(int)), ("PrimaryKeyOrdinal", typeof(int)) }) metadata.Columns.Add(p.Item1, p.Item2);
            string[] names = ["RPT_SEQ", "DATA_SOURCE", "RPT_MST_KEY", "UNIVERSITY_KEY", "TEACHING_UNIT_CHINESE_NAME", "ISCED_ID", "EDU_SYSTEM_ID", "TEACHING_LANGUAGE", "DOMESTIC_STUDENT_MALE_COUNT", "DOMESTIC_STUDENT_FEMALE_COUNT", "FOREIGN_STUDENT_MALE_COUNT", "FOREIGN_STUDENT_FEMALE_COUNT", "FULL_TIME_TEACHER", "PART_TIME_TEACHER", "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY"]; int[] lengths = [4, 24, 12, 12, 300, 50, 12, 100, 4, 4, 4, 4, 4, 4, 1, 1, 8, 12, 4];
            for (var i = 0; i < names.Length; i++) { var integer = i is 0 or >= 8 and <= 13 or 18; var date = i == 16; metadata.Rows.Add(names[i], integer ? "int" : date ? "datetime" : i == 1 ? "nvarchar" : "varchar", (short)lengths[i], (byte)(integer ? 10 : date ? 23 : 0), (byte)(date ? 3 : 0), false, false, i == 1 || integer || date ? 0 : 950, i == 0 ? 1 : 0); }
            if (mismatch == "columns") metadata.Rows.RemoveAt(18); if (mismatch == "name") metadata.Rows[7]["Name"] = "WRONG"; if (mismatch == "type") metadata.Rows[7]["Type"] = "nvarchar"; if (mismatch == "length") metadata.Rows[7]["Length"] = (short)30; if (mismatch == "nullable") metadata.Rows[9]["Nullable"] = true; if (mismatch == "precision") metadata.Rows[0]["Precision"] = (byte)18; if (mismatch == "scale") metadata.Rows[0]["Scale"] = (byte)2; if (mismatch == "identity") metadata.Rows[8]["Identity"] = true; if (mismatch == "pk2") metadata.Rows[1]["PrimaryKeyOrdinal"] = 2; if (mismatch == "codepage") metadata.Rows[4]["CodePage"] = 1252; if (mismatch == "datetime") metadata.Rows[16]["Type"] = "nvarchar"; if (mismatch == "pkfirst") metadata.Rows[0]["PrimaryKeyOrdinal"] = 0;
            if (productionIdentity) metadata.Rows[0]["Identity"] = true;
            var persisted = new DataTable(); persisted.Columns.Add("RPT_SEQ", typeof(int)); persisted.Rows.Add(rpt);
            var connection = Substitute.For<IDbConnection>(); connection.State.Returns(ConnectionState.Open); Context.Connection.Returns(connection); Factory.Create().Returns(Context);
            connection.CreateCommand().Returns(_ => { var cmd = Substitute.For<IDbCommand>(); cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter()); cmd.Parameters.Returns(Substitute.For<IDataParameterCollection>()); cmd.ExecuteReader(Arg.Any<CommandBehavior>()).Returns(_ => { Commands.Add(cmd.CommandText); return (cmd.CommandText.Contains("sys.columns") ? metadata : persisted).CreateDataReader(); }); cmd.ExecuteScalar().Returns(_ => { Commands.Add(cmd.CommandText); return now is null ? null : now.Value; }); return cmd; });
            Sequence.GetsysKey(Context, "SEQ_RPT", Arg.Any<int>()).Returns(c => { var keys = Enumerable.Range(1, c.ArgAt<int>(2)).Select(i => ((now ?? 0) + i).ToString("X12")).ToArray(); Allocated.AddRange(keys); return keys; }); Context.When(c => c.BulkInsert(Arg.Any<DataTable>())).Do(c => Tables.Add(c.Arg<DataTable>().Copy()));
        }
        public ForeignLanguageTeacherAndStudentPersistenceResult Commit(int count = 1) => new SqlForeignLanguageTeacherAndStudentPersistence(Factory, Sequence).Commit(Plan(count), Request());
    }
}
