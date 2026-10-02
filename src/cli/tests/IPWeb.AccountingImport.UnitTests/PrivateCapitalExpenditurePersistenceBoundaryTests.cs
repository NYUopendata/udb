using System.Data;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class PrivateCapitalExpenditurePersistenceBoundaryTests
{
    /// <summary>C08/C09：SQL 序號來自已配置 key，並驗證 adapter 的 Int32 上界。</summary>
    [Theory]
    [InlineData("000000000065", 100)]
    [InlineData("000080000000", int.MaxValue)]
    public void Sql_sequence_uses_allocated_key_minus_one(string key, int expected)
    {
        var db = new Context();
        new SqlPrivateCapitalExpenditurePersistence(new Factory(db), new Keys([key], db)).Commit(Plan("KEY"), Request);
        Assert.Equal(expected, db.Table!.Rows[0]["RPT_SEQ"]);
        Assert.True(db.Committed);
    }

    /// <summary>C09：無法表示的配置序號不能進入 bulk 或 commit。</summary>
    [Theory]
    [InlineData("000080000001")]
    [InlineData("000000000000")]
    [InlineData("not-hex")]
    public void Invalid_sequence_fails_before_bulk(string key)
    {
        var db = new Context();
        Assert.ThrowsAny<Exception>(() => new SqlPrivateCapitalExpenditurePersistence(new Factory(db), new Keys([key], db)).Commit(Plan("KEY"), Request));
        Assert.Null(db.Table);
        Assert.False(db.Committed);
        Assert.True(db.Disposed);
    }

    /// <summary>C10：十四欄不可為 NULL，字串容量符合文件化 SQL schema。</summary>
    [Fact]
    public void Materialization_schema_matches_not_null_and_string_lengths()
    {
        var table = PrivateCapitalExpenditureDataTable.Create([]);
        Assert.Equal(14, table.Columns.Count);
        Assert.All(table.Columns.Cast<DataColumn>(), c => Assert.False(c.AllowDBNull));
        var parameters = typeof(PrivateCapitalExpenditureDataModel).GetConstructors().Single().GetParameters();
        var nullability = new System.Reflection.NullabilityInfoContext();
        Assert.Equal(parameters.Select(p => (p.Name, p.ParameterType)),
            table.Columns.Cast<DataColumn>().Select(c => ((string?)c.ColumnName, c.DataType)));
        Assert.All(parameters, p => Assert.Equal(System.Reflection.NullabilityState.NotNull, nullability.Create(p).ReadState));
        foreach (var (name,length) in new[] { ("CAPITAL_EXPENDITURE_KEY",12), ("YEAR_TYPE",12), ("DATA_SOURCE",12), ("UNIVERSITY_KEY",12), ("CAPITAL_EXPENDITURE_TYPE",40), ("HAVE_DATA",1), ("ACTIVE",1), ("TRX_DATE",19), ("TRX_USER_KEY",12) })
            Assert.Equal(length, table.Columns[name]!.MaxLength);
    }

    /// <summary>C11：後列超出 schema 容量時，先前 materialize 的列不能先 bulk。</summary>
    [Theory]
    [InlineData("XXXXXXXXXXXXX")]
    [InlineData(null)]
    public void Late_materialization_failure_prevents_bulk_and_commit(string? invalid)
    {
        var db = new Context();
        Assert.ThrowsAny<Exception>(() => new SqlPrivateCapitalExpenditurePersistence(new Factory(db), new Keys(["000000000001","000000000002"]))
            .Commit(Plan("KEY", invalid!), Request));
        Assert.Null(db.Table);
        Assert.False(db.Committed);
        Assert.True(db.Disposed);
    }

    [Fact]
    public void Late_invalid_sequence_prevents_bulk_and_commit()
    {
        var db = new Context();
        Assert.ThrowsAny<Exception>(() => new SqlPrivateCapitalExpenditurePersistence(new Factory(db), new Keys(["000000000001", "000080000001"], db))
            .Commit(Plan("KEY", "KEY"), Request));
        Assert.Null(db.Table);
        Assert.False(db.Committed);
        Assert.True(db.Disposed);
    }

    [Fact]
    public void Exact_string_capacity_is_accepted()
    {
        var row = new PrivateCapitalExpenditureDataModel(0,new string('K',12),1,113,new string('Y',12),new string('D',12),
            new string('U',12),new string('T',40),1.23456m,"Y","N","2026/10/02 00:00:00",new string('R',12),1);
        Assert.Single(PrivateCapitalExpenditureDataTable.Create([row]).Rows.Cast<DataRow>());
    }

    private static readonly ImportRequest Request = new("input.xlsx","財2-8",false,"json",null,ReportPersistenceTarget.Mssql);
    private static PrivateCapitalExpenditureWritePlan Plan(params string[] keys) => new("ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE",false,"Legacy",
        keys.Select((key,i) => new PrivateCapitalExpenditureWritePlanRow(i,"temporary",1,113,"SY","ACCOUNTING",key,"EQUIPMENT",1m,"Y","N","Robot",1)).ToArray());
    private sealed class Keys(string[] keys, IAccountingDbContext? expected = null) : ISysSequenceService
    {
        public string[] GetsysKey(IAccountingDbContext context, string id, int count)
        {
            if (expected is not null) Assert.Same(expected, context);
            Assert.Equal("SEQ_RPT", id);
            Assert.Equal(keys.Length, count);
            return keys;
        }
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
