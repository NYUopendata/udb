using System.Data;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class PrivateAllIncomesPersistenceBoundaryTests
{
    /// <summary>DB identity 與業務配號分離；materialization 只保留批內 placeholder。</summary>
    [Theory]
    [InlineData("000000000065")]
    [InlineData("00007FFFFFFF")]
    [InlineData("000000001234")]
    public void Sql_placeholder_does_not_derive_from_business_key(string key)
    {
        var db = new Context();
        new SqlPrivateAllIncomesPersistence(new Factory(db), new Keys([key])).Commit(Plan("KEY"), Request);
        Assert.Equal(42, db.Table!.Rows[0]["RPT_SEQ"]);
        Assert.Equal(key, db.Table.Rows[0]["PRIVATE_ALL_INCOMES_KEY"]);
        Assert.True(db.Committed);
    }

    /// <summary>P10：十五欄不可為 NULL，字串容量符合文件化 SQL schema。</summary>
    [Fact]
    public void Materialization_schema_matches_not_null_and_string_lengths()
    {
        var table = PrivateAllIncomesDataTable.Create([]);
        Assert.Equal(15, table.Columns.Count);
        Assert.All(table.Columns.Cast<DataColumn>(), c => Assert.False(c.AllowDBNull));
        var parameters = typeof(PrivateAllIncomesDataModel).GetConstructors().Single().GetParameters();
        var nullability = new System.Reflection.NullabilityInfoContext();
        Assert.Equal(parameters.Select(p => (p.Name, p.ParameterType)),
            table.Columns.Cast<DataColumn>().Select(c => ((string?)c.ColumnName, c.DataType)));
        Assert.All(parameters, p => Assert.Equal(System.Reflection.NullabilityState.NotNull, nullability.Create(p).ReadState));
        foreach (var (name,length) in new[] { ("PRIVATE_ALL_INCOMES_KEY",12), ("YEAR_TYPE",12), ("DATA_SOURCE",12), ("UNIVERSITY_KEY",12), ("INCOMES_TYPE",12), ("HAVE_DATA",1), ("ACTIVE",1), ("TRX_DATE",19), ("TRX_USER_KEY",12) })
            Assert.Equal(length, table.Columns[name]!.MaxLength);
    }

    /// <summary>P11：後列超出 schema 容量時，先前 materialize 的列不能先 bulk。</summary>
    [Fact]
    public void Late_materialization_failure_prevents_bulk_and_commit()
    {
        var db = new Context();
        Assert.ThrowsAny<Exception>(() => new SqlPrivateAllIncomesPersistence(new Factory(db), new Keys(["000000000001","000000000002"]))
            .Commit(Plan("KEY", new string('X',13)), Request));
        Assert.Null(db.Table);
        Assert.False(db.Committed);
        Assert.True(db.Disposed);
    }

    private static readonly ImportRequest Request = new("input.xlsx","財2-6",false,"json",null,ReportPersistenceTarget.Mssql);
    private static PrivateAllIncomesWritePlan Plan(params string[] keys) => new("ACCOUNTING_PRIVATE_ALL_INCOMES",false,"Legacy",
        keys.Select((key,i) => new PrivateAllIncomesWritePlanRow(i + 42,"temporary",1,113,"SY","ACCOUNTING",key,"TUITION",1m,2m,"Y","N","Robot",1)).ToArray());
    private sealed class Keys(string[] keys) : ISysSequenceService
    {
        public string[] GetsysKey(IAccountingDbContext context, string id, int count) => keys;
    }
    private sealed class Factory(Context context) : IAccountingDbContextFactory
    {
        public IAccountingDbContext Create() => context;
    }
    private sealed class Context : IAccountingDbContext
    {
        public IDbConnection Connection => throw new NotSupportedException();
        public IDbTransaction Transaction => throw new NotSupportedException();
        public DataTable? Table { get; private set; }
        public bool Committed { get; private set; }
        public bool Disposed { get; private set; }
        public void BulkInsert(DataTable table) => Table = table;
        public void Commit() => Committed = true;
        public void Dispose() => Disposed = true;
    }
}
