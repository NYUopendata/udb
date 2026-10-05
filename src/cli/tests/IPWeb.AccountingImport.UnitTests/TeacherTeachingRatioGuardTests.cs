using System.Data;
using System.Reflection;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherTeachingRatioGuardTests
{
    internal static TeacherTeachingRatioWritePlan Plan(int ratio = 1, int detail = 4) => new("SIRD_REGULAR_ADJUNCT_TEACHER_RATIO", "SIRD_REGULAR_COURSE_TEACHING_ALLOCATION", false, "Legacy", Enumerable.Range(0, ratio).Select(i => new TeacherTeachingRatioWritePlanRatioRow(i, 1, "113-S20-0001-2", "MOE", "P", "U", 75m, 25m, "N", "Robot", 1)).ToArray(), Enumerable.Range(0, detail).Select(i => new TeacherTeachingRatioWritePlanAllocationRow(i, 1, "113-S20-0001-2", "Full", "Required", 10, "N", "Robot", 1)).ToArray());
    internal static TeacherTeachingRatioImportRequest Request() => new("input.xlsx", null, false, "json", TeacherTeachingRatioPersistenceTarget.Mssql);
    [Fact] public void Reference_lookup_stage_is_Effect() => Assert.Equal(StageBoundary.Effect, typeof(TeacherTeachingRatioApplyBusinessRulesStage).GetCustomAttribute<StageAttribute>()!.Boundary);
    [Theory]
    [InlineData("ratio", "columns")]
    [InlineData("ratio", "name")]
    [InlineData("ratio", "type")]
    [InlineData("ratio", "length")]
    [InlineData("ratio", "nullable")]
    [InlineData("ratio", "precision")]
    [InlineData("ratio", "scale")]
    [InlineData("ratio", "nonidentity")]
    [InlineData("ratio", "otheridentity")]
    [InlineData("ratio", "pk2")]
    [InlineData("ratio", "pkmissing")]
    [InlineData("ratio", "codepage")]
    [InlineData("detail", "columns")]
    [InlineData("detail", "name")]
    [InlineData("detail", "type")]
    [InlineData("detail", "length")]
    [InlineData("detail", "nullable")]
    [InlineData("detail", "precision")]
    [InlineData("detail", "scale")]
    [InlineData("detail", "nonidentity")]
    [InlineData("detail", "otheridentity")]
    [InlineData("detail", "pk2")]
    [InlineData("detail", "pkmissing")]
    [InlineData("detail", "codepage")]
    public void Both_exact_schemas_are_required_before_bulk(string side, string mismatch) { var f = new Fixture(side, mismatch); var e = Assert.Throws<SchoolImportException>(() => f.Commit()); Assert.Contains(e.Issues, x => x.Code == "TargetSchemaMismatch"); Assert.Empty(f.Tables); f.Context.DidNotReceive().Commit(); }
    [Theory]
    [InlineData("ratio", 0L, 1L)]
    [InlineData("ratio", 1L, 2L)]
    [InlineData("ratio", -1L, 1L)]
    [InlineData("detail", 0L, 1L)]
    [InlineData("detail", 1L, 2L)]
    [InlineData("detail", -1L, 1L)]
    public void Both_identity_configurations_must_be_one_one(string side, long seed, long increment) { var f = new Fixture(side, seed: seed, increment: increment); var e = Assert.Throws<SchoolImportException>(() => f.Commit()); Assert.Contains(e.Issues, x => x.Code == "IdentityConfigurationMismatch"); Assert.Empty(f.Tables); }
    [Theory]
    [InlineData("ratio", -1L)]
    [InlineData("ratio", 0L)]
    [InlineData("ratio", 2147483648L)]
    [InlineData("detail", -1L)]
    [InlineData("detail", 0L)]
    [InlineData("detail", 2147483648L)]
    public void Invalid_last_value_rejected_on_either_identity(string side, long last) { var f = new Fixture(side, last: last); var e = Assert.Throws<SchoolImportException>(() => f.Commit()); Assert.Contains(e.Issues, x => x.Code == "IdentityStateInvalid"); Assert.Empty(f.Tables); }
    [Theory]
    [InlineData("ratio", 2147483647L)]
    [InlineData("detail", 2147483644L)]
    public void Either_identity_capacity_blocks_entire_batch(string side, long last) { var f = new Fixture(side, last: last); var e = Assert.Throws<SchoolImportException>(() => f.Commit()); Assert.Contains(e.Issues, x => x.Code == "IdentityExhausted"); Assert.Empty(f.Tables); Assert.DoesNotContain(f.Commands, x => x.Contains("MAX(")); }
    [Theory]
    [InlineData("ratio", 0)]
    [InlineData("ratio", -1)]
    [InlineData("detail", 0)]
    [InlineData("detail", -1)]
    public void Existing_invalid_identity_keys_block_batch(string side, int rpt) { var f = new Fixture(side, rpt: rpt); var e = Assert.Throws<SchoolImportException>(() => f.Commit()); Assert.Contains(e.Issues, x => x.Code == "ExistingReportSequenceInvalid"); Assert.Empty(f.Tables); }
    [Fact] public void Empty_plan_at_both_terminal_identities_has_no_bulk() { var f = new Fixture("both", last: int.MaxValue); var result = f.Commit(Plan(0, 0)); Assert.Empty(f.Tables); Assert.Equal(0, result.CommittedRowCount); Assert.Equal(2, f.Commands.Count(x => x.Contains("sys.identity_columns"))); AssertNoSequence(f); }
    [Fact] public void Last_legal_rows_are_allowed_with_distinct_identity_capacities() { var f = new Fixture("ratio", last: int.MaxValue - 1); f.DetailLast = int.MaxValue - 4; f.Commit(); Assert.Equal(2, f.Commands.Count(x => x.Contains("sys.identity_columns"))); Assert.Equal(2, f.Tables.Count); AssertNoSequence(f); }
    [Fact] public void Null_pristine_identities_are_queried_and_local_sequence_is_preserved() { var f = new Fixture("both", last: null, rpt: null); f.Commit(); Assert.Equal(2, f.Commands.Count(x => x.Contains("sys.identity_columns"))); Assert.Equal([0, 1, 2, 3], f.Tables[1].Rows.Cast<DataRow>().Select(x => (int)x["rpt_seq"])); AssertNoSequence(f); }
    [Theory]
    [InlineData(true, false, TeacherTeachingRatioPersistenceTarget.Mssql)]
    [InlineData(false, true, TeacherTeachingRatioPersistenceTarget.Mssql)]
    [InlineData(false, false, TeacherTeachingRatioPersistenceTarget.Json)]
    public void SQL_provider_checks_both_preview_flags_before_context(bool planDry, bool requestDry, TeacherTeachingRatioPersistenceTarget target) { var f = new Fixture(); var e = Assert.Throws<SchoolImportException>(() => new SqlTeacherTeachingRatioPersistence(f.Factory).Commit(Plan() with { DryRun = planDry }, Request() with { DryRun = requestDry, Target = target })); Assert.Contains(e.Issues, x => x.Code == "PersistenceTargetMismatch"); f.Factory.DidNotReceive().Create(); }
    [Theory]
    [InlineData("ratio", "𠀀", "UnrepresentableVarchar")]
    [InlineData("detail", "𠀀", "UnrepresentableVarchar")]
    [InlineData("ratio", "理", "UnrepresentableVarchar")]
    [InlineData("detail", "理", "UnrepresentableVarchar")]
    [InlineData("ratio", "學學學學學學學學學學學學學", "VarcharByteLengthExceeded")]
    [InlineData("detail", "學學學學學學學學學學學", "VarcharByteLengthExceeded")]
    public void CP950_roundtrip_and_encoded_length_checked_before_any_bulk(string side, string value, string code) { var f = new Fixture(); var p = Plan(); p = side == "ratio" ? p with { RatioRows = [p.RatioRows[0] with { UniversityKey = value }] } : p with { AllocationRows = [p.AllocationRows[0] with { TeacherType = value }] }; var e = Assert.Throws<SchoolImportException>(() => f.Commit(p)); Assert.Contains(e.Issues, x => x.Code == code); Assert.Empty(f.Tables); }
    [Theory]
    [InlineData("100000000")]
    [InlineData("-100000000")]
    [InlineData("1.001")]
    public void Decimal_precision_scale_guard_prevents_SQL_rounding(string raw) { var f = new Fixture(); var p = Plan(); p = p with { RatioRows = [p.RatioRows[0] with { FullTimeTeacherTeachingRatio = decimal.Parse(raw, System.Globalization.CultureInfo.InvariantCulture) }] }; var e = Assert.Throws<SchoolImportException>(() => f.Commit(p)); Assert.Contains(e.Issues, x => x.Code == "DecimalPrecisionMismatch"); Assert.Empty(f.Tables); }
    [Fact] public void Detail_materialization_failure_occurs_before_primary_bulk() { var f = new Fixture(); var p = Plan(); p = p with { AllocationRows = [p.AllocationRows[0] with { TeacherType = new string('x', 21) }] }; Assert.NotNull(Record.Exception(() => f.Commit(p))); Assert.Empty(f.Tables); f.Context.DidNotReceive().Commit(); }
    private static void AssertNoSequence(Fixture f) => Assert.DoesNotContain(f.Commands, x => x.Contains("SEQ_RPT") || x.Contains("SYS_SEQUENCE") || x.Contains("RESEED"));
    internal sealed class Fixture
    {
        public IAccountingDbContextFactory Factory { get; } = Substitute.For<IAccountingDbContextFactory>(); public IAccountingDbContext Context { get; } = Substitute.For<IAccountingDbContext>(); public List<DataTable> Tables { get; } = []; public List<string> Commands { get; } = []; public long? DetailLast { get; set; } = 1;
        public Fixture(string side = "ratio", string mismatch = "", long? last = 1, long seed = 1, long increment = 1, int? rpt = 1)
        {
            var connection = Substitute.For<IDbConnection>(); connection.State.Returns(ConnectionState.Open); Context.Connection.Returns(connection); Factory.Create().Returns(Context);
            connection.CreateCommand().Returns(_ =>
            {
                var cmd = Substitute.For<IDbCommand>(); cmd.CreateParameter().Returns(_ => new Microsoft.Data.SqlClient.SqlParameter()); var parameters = Substitute.For<IDataParameterCollection>(); var captured = new List<IDataParameter>(); parameters.Add(Arg.Any<object>()).Returns(x => { captured.Add((IDataParameter)x[0]); return captured.Count - 1; }); cmd.Parameters.Returns(parameters); cmd.ExecuteReader(Arg.Any<CommandBehavior>()).Returns(_ =>
                {
                    Commands.Add(cmd.CommandText); bool detail = cmd.CommandText.Contains("COURSE_TEACHING_ALLOCATION", StringComparison.OrdinalIgnoreCase) || captured.Any(p => p.Value?.ToString()?.Contains("COURSE_TEACHING_ALLOCATION", StringComparison.OrdinalIgnoreCase) == true); bool selected = side == "both" || side == (detail ? "detail" : "ratio");
                    if (cmd.CommandText.Contains("sys.identity_columns")) { var t = new DataTable(); t.Columns.Add("SeedValue", typeof(long)); t.Columns.Add("IncrementValue", typeof(long)); t.Columns.Add("LastValue", typeof(long)); t.Rows.Add(selected ? seed : 1, selected ? increment : 1, (object?)(selected ? last : detail ? DetailLast : 1) ?? DBNull.Value); return t.CreateDataReader(); }
                    if (cmd.CommandText.Contains("sys.columns")) return Metadata(detail, selected ? mismatch : "").CreateDataReader();
                    var persisted = new DataTable(); persisted.Columns.Add("rpt_seq", typeof(int)); int? value = selected ? rpt : 1; if (value is not null) persisted.Rows.Add(value); return persisted.CreateDataReader();
                }); return cmd;
            }); Context.When(x => x.BulkInsert(Arg.Any<DataTable>())).Do(x => Tables.Add(x.Arg<DataTable>().Copy()));
        }
        public TeacherTeachingRatioPersistenceResult Commit(TeacherTeachingRatioWritePlan? p = null) => new SqlTeacherTeachingRatioPersistence(Factory, () => new DateTime(2026, 10, 6, 12, 34, 56)).Commit(p ?? Plan(), Request());
        internal static DataTable Metadata(bool detail, string mismatch = "")
        {
            var t = new DataTable(); foreach (var c in new[] { ("Name", typeof(string)), ("Type", typeof(string)), ("Length", typeof(short)), ("Precision", typeof(byte)), ("Scale", typeof(byte)), ("Nullable", typeof(bool)), ("Identity", typeof(bool)), ("CodePage", typeof(int)), ("PrimaryKeyOrdinal", typeof(int)) }) t.Columns.Add(c.Item1, c.Item2);
            string[] names = detail ? ["rpt_seq", "serial_number", "teacher_course_id", "teacher_type", "course_type", "allocation", "active", "trx_date", "trx_user", "trx_user_serial_key"] : ["rpt_seq", "serial_number", "id", "data_source", "period_key", "university_key", "full_time_teacher_teaching_ratio", "part_time_teacher_teaching_ratio", "active", "trx_date", "trx_user", "trx_user_serial_key"];
            int[] lengths = detail ? [4, 4, 50, 20, 20, 4, 1, 19, 12, 4] : [4, 4, 50, 25, 12, 25, 9, 9, 1, 19, 12, 4];
            for (var i = 0; i < names.Length; i++) { bool dec = !detail && (i == 6 || i == 7); bool integer = i == 0 || i == 1 || i == names.Length - 1 || (detail && i == 5); t.Rows.Add(names[i], dec ? "decimal" : integer ? "int" : "varchar", (short)lengths[i], (byte)(dec || integer ? 10 : 0), (byte)(dec ? 2 : 0), false, i == 0, dec || integer ? 0 : 950, i == 0 ? 1 : 0); }
            if (mismatch == "columns") t.Rows.RemoveAt(t.Rows.Count - 1); if (mismatch == "name") t.Rows[2]["Name"] = "WRONG"; if (mismatch == "type") t.Rows[2]["Type"] = "nvarchar"; if (mismatch == "length") t.Rows[2]["Length"] = (short)49; if (mismatch == "nullable") t.Rows[2]["Nullable"] = true; if (mismatch == "precision") t.Rows[0]["Precision"] = (byte)18; if (mismatch == "scale") t.Rows[0]["Scale"] = (byte)1; if (mismatch == "nonidentity") t.Rows[0]["Identity"] = false; if (mismatch == "otheridentity") t.Rows[1]["Identity"] = true; if (mismatch == "pk2") t.Rows[1]["PrimaryKeyOrdinal"] = 2; if (mismatch == "pkmissing") t.Rows[0]["PrimaryKeyOrdinal"] = 0; if (mismatch == "codepage") t.Rows[2]["CodePage"] = 1252; return t;
        }
    }
}
