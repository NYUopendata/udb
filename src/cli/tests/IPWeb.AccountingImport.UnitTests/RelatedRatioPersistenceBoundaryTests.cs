using System.Data;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class RelatedRatioPersistenceBoundaryTests
{
    /// <summary>T09/T10：SQL 序號來自已配置 key，並驗證 adapter 的 Int32 上界。</summary>
    [Theory]
    [InlineData("000000000065", 100)]
    [InlineData("000080000000", int.MaxValue)]
    public void Sql_sequence_uses_allocated_key_minus_one(string key, int expected)
    {
        var db = new Context();
        new SqlRelatedRatioPersistence(new Factory(db), new Keys([key])).Commit(Plan("KEY"), Request);
        Assert.Equal(expected, db.Table!.Rows[0]["RPT_SEQ"]);
        Assert.True(db.Committed);
    }

    /// <summary>T10：無法表示的配置序號不能進入 bulk 或 commit。</summary>
    [Theory]
    [InlineData("000080000001")]
    [InlineData("000000000000")]
    public void Invalid_sequence_fails_before_bulk(string key)
    {
        var db = new Context();
        Assert.ThrowsAny<Exception>(() => new SqlRelatedRatioPersistence(new Factory(db), new Keys([key])).Commit(Plan("KEY"), Request));
        Assert.Null(db.Table);
        Assert.False(db.Committed);
        Assert.True(db.Disposed);
    }

    /// <summary>T11：十三欄不可為 NULL，字串容量符合文件化 SQL schema。</summary>
    [Fact]
    public void Materialization_schema_matches_not_null_and_string_lengths()
    {
        var table = RelatedRatioDataTable.Create([]);
        Assert.Equal(13, table.Columns.Count);
        Assert.All(table.Columns.Cast<DataColumn>(), c => Assert.False(c.AllowDBNull));
        var parameters = typeof(RelatedRatioDataModel).GetConstructors().Single().GetParameters();
        var nullability = new System.Reflection.NullabilityInfoContext();
        Assert.Equal(parameters.Select(p => (p.Name, p.ParameterType)),
            table.Columns.Cast<DataColumn>().Select(c => ((string?)c.ColumnName, c.DataType)));
        Assert.All(parameters, p => Assert.Equal(System.Reflection.NullabilityState.NotNull, nullability.Create(p).ReadState));
        foreach (var (name,length) in new[] { ("RELATED_RATIO_KEY",12), ("DATA_SOURCE",12), ("UNIVERSITY_KEY",12), ("RATIO_TYPE",40), ("HAVE_DATA",1), ("ACTIVE",1), ("TRX_DATE",19), ("TRX_USER_KEY",12) })
            Assert.Equal(length, table.Columns[name]!.MaxLength);
    }

    /// <summary>T12：後列超出 schema 容量時，先前 materialize 的列不能先 bulk。</summary>
    [Fact]
    public void Late_materialization_failure_prevents_bulk_and_commit()
    {
        var db = new Context();
        Assert.ThrowsAny<Exception>(() => new SqlRelatedRatioPersistence(new Factory(db), new Keys(["000000000001","000000000002"]))
            .Commit(Plan("KEY", new string('X',13)), Request));
        Assert.Null(db.Table);
        Assert.False(db.Committed);
        Assert.True(db.Disposed);
    }

    private static readonly ImportRequest Request = new("input.xlsx","財1-5",false,"json",null,ReportPersistenceTarget.Mssql);
    private static RelatedRatioWritePlan Plan(params string[] keys) => new("ACCOUNTING_RELATED_RATIO",false,"Legacy",
        keys.Select((key,i) => new RelatedRatioWritePlanRow(i,"temporary",1,113,"N/A",key,"TotalIncome",1m,"Y","N","Robot",1)).ToArray());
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
