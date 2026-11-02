using System.Data;
using System.Reflection;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class FinancialSituationMaterializationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Schema_and_model_match_documented_nullability_lengths_and_order(bool log)
    {
        var table = log ? FinancialSituationLogDataTable.Create([]) : FinancialSituationDataTable.Create([]);
        var type = log ? typeof(FinancialSituationLogDataModel) : typeof(FinancialSituationDataModel);
        var parameters = type.GetConstructors().Single().GetParameters();
        var nullable = new[] { "FACTOR", "RESULT", "COMMENT" };
        var lengths = new Dictionary<string,int> { ["FINANCIAL_SITUATION_KEY"]=12,["DATA_SOURCE"]=12,["UNIVERSITY_KEY"]=12,["AUDIT_RANGE"]=20,["SITUATION"]=40,["FACTOR"]=400,["RESULT"]=400,["COMMENT"]=400,["HAVE_DATA"]=1,["ACTIVE"]=1,["TRX_DATE"]=19,["TRX_USER_KEY"]=12,["LOG_DATE"]=19 };
        Assert.Equal(log ? 18 : 17, table.Columns.Count);
        Assert.Equal(parameters.Select(p => (p.Name,p.ParameterType)),table.Columns.Cast<DataColumn>().Select(c => ((string?)c.ColumnName,c.DataType)));
        foreach (DataColumn column in table.Columns)
        {
            Assert.Equal(nullable.Contains(column.ColumnName),column.AllowDBNull);
            var parameter = parameters.Single(p => p.Name == column.ColumnName);
            Assert.Equal(nullable.Contains(column.ColumnName) ? NullabilityState.Nullable : NullabilityState.NotNull,new NullabilityInfoContext().Create(parameter).ReadState);
            if (column.DataType == typeof(string)) Assert.Equal(lengths[column.ColumnName],column.MaxLength);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Nullable_text_and_exact_capacity_are_accepted_but_overflow_and_required_null_rejected(bool log)
    {
        var table = log ? FinancialSituationLogDataTable.Create([]) : FinancialSituationDataTable.Create([]);
        object[] row = [0,"KEY",1,114,"ACCOUNTING","SCHOOL",new string('A',20),"NONE",DBNull.Value,0,DBNull.Value,DBNull.Value,"Y","N","2026/01/02 03:04:05","Robot",1];
        if (log) row = [..row,"2026/01/02 03:04:05"];
        table.Rows.Add(row);
        foreach(var name in new[]{"FACTOR","RESULT","COMMENT"}) Assert.Equal(DBNull.Value,table.Rows[0][name]);
        row[6] = new string('A',21);
        Assert.Throws<ArgumentException>(() => table.Rows.Add(row));
        row[6] = DBNull.Value;
        Assert.Throws<NoNullAllowedException>(() => table.Rows.Add(row));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Mixed_late_log_or_update_failure_occurs_before_any_bulk(bool invalidLog)
    {
        var context = new RecordingContext();
        var old = new FinancialSituationExistingRecord("OLD1",1,0,114,"ACCOUNTING","OLD","113","NONE",null,0,null,null,"Y","N","2026/01/02 03:04:05","Robot",1);
        var second = old with { FinancialSituationKey="OLD2", TrxDate=invalidLog ? new string('X',20) : old.TrxDate };
        var service = new SqlFinancialSituationPersistence(new Factory(context),new Keys(),new Query(old,second));
        var rows = new[]{ Row("NEW"),Row("OLD") with { Result=invalidLog ? "new" : new string('X',401) } };
        Assert.ThrowsAny<Exception>(() => service.Commit(new("ACCOUNTING_FINANCIAL_SITUATION",false,"Legacy",rows),new("input.xlsx","sheet",false,"json",null,ReportPersistenceTarget.Mssql)));
        Assert.Equal(0,context.Bulks);
        Assert.False(context.Committed);
        Assert.True(context.Disposed);
    }
    private static FinancialSituationWritePlanRow Row(string school) => new(0,"temp",1,114,"ACCOUNTING",school,"113","NONE",null,0,null,null,"Y","N","Robot",1);
    private sealed class Query(params FinancialSituationExistingRecord[] rows) : IFinancialSituationQueryService
    { public IReadOnlyList<FinancialSituationExistingRecord> FindByYearAndUniversity(IAccountingDbContext c,int year,string school) => rows.Where(r=>r.UniversityKey==school).ToArray(); }
    private sealed class Keys : ISysSequenceService
    { public string[] GetsysKey(IAccountingDbContext c,string id,int count) => ["000000000001"]; }
    private sealed class Factory(RecordingContext context) : IAccountingDbContextFactory
    { public IAccountingDbContext Create() => context; }
    private sealed class RecordingContext : IAccountingDbContext
    {
        public IDbConnection Connection => throw new NotSupportedException();
        public IDbTransaction Transaction => throw new NotSupportedException();
        public int Bulks {get;private set;}
        public bool Committed {get;private set;}
        public bool Disposed {get;private set;}
        public void BulkInsert(DataTable t) => Bulks++;
        public void Commit() => Committed=true;
        public void Dispose() => Disposed=true;
    }
}
