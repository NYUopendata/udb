using System.Data;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class MemberOfTheBoardRelativesByBloodTests
{
    internal static AccountingSeedPipelineContext Context() => new(new("in.xlsx", null, true, "json", null, ReportPersistenceTarget.Json, "out.json"));
    internal static MemberOfTheBoardRelativesByBloodSource Source(string year = "113", string id = "1", string count = "7") => new("高教.xlsx", "MOE", new Dictionary<int, string> { { 0, "學年度" }, { 1, "學校代碼" }, { 2, "人數" } }, [new(2, [new(0, year), new(1, id), new(2, count)])]);
    internal static IMemberOfTheBoardRelativesByBloodQueryService Query() { var q = Substitute.For<IMemberOfTheBoardRelativesByBloodQueryService>(); q.FindUniversity(Arg.Any<string>()).Returns(c => new MemberOfTheBoardRelativesByBloodUniversityRow(" RAW ", c.Arg<string>(), false, "HISTORY")); return q; }
    internal static MemberOfTheBoardRelativesByBloodRuled Rules(MemberOfTheBoardRelativesByBloodSource s, IMemberOfTheBoardRelativesByBloodQueryService? q = null) => new MemberOfTheBoardRelativesByBloodApplyBusinessRulesStage(q ?? Query(), Context()).Execute(new(s));
    [Theory]
    [InlineData("0", 0)]
    [InlineData("0113", 113)]
    [InlineData("2147483647", 2147483647)]
    [InlineData("113\n", 113)]
    public void Regex_then_parse_keeps_zero_canonical_int_and_final_newline(string raw, int expected) { var q = Query(); var row = Assert.Single(Rules(Source(raw), q).Rows); Assert.Equal(expected, row.Year); Assert.Equal(" RAW ", row.UniversityKey); q.Received(1).FindUniversity("0001"); }
    [Theory]
    [InlineData("-1")]
    [InlineData("+1")]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("1.5")]
    [InlineData("2147483648")]
    [InlineData("１２３")]
    [InlineData("١١٣")]
    public void Year_invalid_or_overflow_fails_before_lookup(string raw) { var q = Query(); var e = Assert.Throws<AccountingImportException>(() => Rules(Source(raw), q)); Assert.Contains(e.Issues, x => x.Code == "InvalidAcademicYear"); Assert.Empty(q.ReceivedCalls()); }
    [Theory]
    [InlineData("-1", -1)]
    [InlineData("+2", 2)]
    [InlineData("2147483647", 2147483647)]
    [InlineData("-2147483648", -2147483648)]
    [InlineData("bad", 0)]
    [InlineData("1.5", 0)]
    [InlineData("1,000", 0)]
    [InlineData("2147483648", 0)]
    [InlineData("", 0)]
    public void Count_TryParse_and_uninvoked_validation_preserve_negative_and_fallback(string raw, int expected) { Assert.Equal(expected, Assert.Single(Rules(Source(count: raw)).Rows).Count); }
    [Fact] public void Lookup_exception_precedes_count_and_filter() { var q = Query(); q.FindUniversity("0001").Returns(_ => throw new InvalidOperationException("lookup")); Assert.Equal("lookup", Assert.Throws<InvalidOperationException>(() => Rules(Source(count: "bad"), q)).Message); }
    [Theory]
    [InlineData("null", "UniversityMissing")]
    [InlineData("empty", "UniversityMissing")]
    [InlineData("old", "UniversityOld")]
    public void Invalid_university_is_skipped_with_nonblocking_source_diagnostic(string mode, string code) { var q = Query(); q.FindUniversity("0001").Returns(mode == "null" ? null : new MemberOfTheBoardRelativesByBloodUniversityRow(mode == "empty" ? "" : "U", "0001", mode == "old", "CURRENT")); var result = Rules(Source(count: "bad"), q); Assert.Empty(result.Rows); var d = Assert.Single(result.Diagnostics); Assert.Equal(code, d.Code); Assert.Equal(2, d.SourceRowNumber); }
    [Theory]
    [InlineData(" ", "HISTORY")]
    [InlineData("RAW ", null)]
    [InlineData("U", "CLOSED")]
    public void Raw_whitespace_key_and_noncurrent_are_valid(string key, string? state) { var q = Query(); q.FindUniversity("0001").Returns(new MemberOfTheBoardRelativesByBloodUniversityRow(key, "0001", false, state)); Assert.Equal(key, Assert.Single(Rules(Source(), q).Rows).UniversityKey); }
    [Fact] public void Row_order_year_then_lookup_and_missing_row_does_not_stop_next() { var q = Query(); q.FindUniversity("0001").Returns((MemberOfTheBoardRelativesByBloodUniversityRow?)null); var s = Source(); s = s with { Rows = [s.Rows[0], Source("114", "2", "-3").Rows[0] with { RowNumber = 3 }] }; var result = Rules(s, q); Assert.Equal(114, Assert.Single(result.Rows).Year); Assert.Equal(-3, result.Rows[0].Count); Assert.Single(result.Diagnostics); Received.InOrder(() => { q.FindUniversity("0001"); q.FindUniversity("0002"); }); }
    [Theory]
    [InlineData("missing")]
    [InlineData("duplicate")]
    [InlineData("unknown")]
    public void Structure_is_explicit_and_does_not_guess_headers(string mode) { var s = Source(); s = s with { Headers = mode == "missing" ? new Dictionary<int, string> { { 0, "學年度" }, { 1, "學校代碼" } } : new Dictionary<int, string> { { 0, "學年度" }, { 1, "學校代碼" }, { 2, mode == "duplicate" ? "學年度" : "人員數" } } }; Assert.Throws<AccountingImportException>(() => new MemberOfTheBoardRelativesByBloodValidateStage(Context()).Execute(s)); }
    [Theory]
    [InlineData("𠀀")]
    [InlineData("理")]
    public void This_slice_has_no_CP950_bestfit_exceptions(string key) { var e = Assert.Throws<AccountingImportException>(() => new MemberOfTheBoardRelativesByBloodShapeTargetStage(Context()).Execute(new("x", [new(2, 113, key, 1)], []))); Assert.Contains(e.Issues, x => x.Code == "UnrepresentableVarchar"); }
    [Fact] public void Retained_shape_and_prepare_preserve_local_sequence_MOE_defaults() { var ctx = Context(); var shaped = new MemberOfTheBoardRelativesByBloodShapeTargetStage(ctx).Execute(new("x", [new(2, 113, "U", -2), new(3, 114, "U", 0)], [])); var p = new MemberOfTheBoardRelativesByBloodPrepareWriteStage(ctx).Execute(shaped); Assert.Equal([0, 1], p.Rows.Select(x => x.RptSeq)); Assert.Equal(9, typeof(MemberOfTheBoardRelativesByBloodPlanRow).GetProperties().Length); Assert.All(p.Rows, x => { Assert.Equal("MOE", x.DataSource); Assert.Equal(1, x.SerialNumber); Assert.Equal("N", x.Active); Assert.Equal("Robot", x.TrxUser); Assert.Equal(1, x.TrxUserSerialKey); }); Assert.Equal([-2, 0], p.Rows.Select(x => x.Count)); }
    [Fact] public void Empty_filtered_plan_preserves_diagnostics_through_commit_project() { var ctx = Context(); ctx.SetSourceRowCount(2); var diag = new MemberOfTheBoardRelativesByBloodDiagnostic("UniversityOld", 2, "學校代碼"); var p = new MemberOfTheBoardRelativesByBloodPrepareWriteStage(ctx).Execute(new("x", [], [diag])); Assert.Empty(p.Rows); Assert.Equal([diag], p.Diagnostics); var persistence = Substitute.For<IMemberOfTheBoardRelativesByBloodPersistence>(); persistence.Commit(p, ctx.Request).Returns(new MemberOfTheBoardRelativesByBloodPersistenceResult("json", 0, 0, "out", false)); var c = new MemberOfTheBoardRelativesByBloodCommitStage(persistence, ctx).Execute(p); persistence.Received(1).Commit(p, ctx.Request); var result = new MemberOfTheBoardRelativesByBloodProjectResultStage(ctx).Execute(c); Assert.True(result.Success); Assert.Equal(2, result.SourceRowCount); Assert.Equal([diag], result.Diagnostics); Assert.Empty(result.Issues); }
    [Fact] public void DataTable_exact_lowercase_ten_columns_maps_trx_user_ordinal_nine() { using var t = MemberOfTheBoardRelativesByBloodDataTable.Create([new(0, 1, "MOE", 113, " U ", -1, "N", "2026/10/06 12:34:56", "Robot", 1)]); Assert.Equal(["rpt_seq", "serial_number", "data_source", "year", "university_key", "count", "active", "trx_date", "trx_user", "trx_user_serial_key"], t.Columns.Cast<DataColumn>().Select(x => x.ColumnName)); Assert.Equal("Robot", t.Rows[0][8]); Assert.Equal(typeof(string), t.Columns["trx_date"]!.DataType); Assert.Equal("2026/10/06 12:34:56", t.Rows[0]["trx_date"]); Assert.All(t.Columns.Cast<DataColumn>(), x => Assert.False(x.AllowDBNull)); }
}
