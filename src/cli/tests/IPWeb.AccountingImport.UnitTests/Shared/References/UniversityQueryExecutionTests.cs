using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using IPWeb.AccountingImport.Cli.Queries;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class UniversityQueryExecutionTests
{
    [Fact]
    public void Missing_current_school_returns_null()
    {
        var factory = new Factory([]);
        Assert.Null(new DapperUniversityQueryService(factory).GetUniversityKey("0007"));
        Assert.Equal("0007", factory.LastId);
    }

    [Fact]
    public void Single_current_school_returns_master_key_and_uses_a_parameter()
    {
        var factory = new Factory(["00001820B2E6"]);
        const string input = "0007' OR 1=1 --";
        var result = new DapperUniversityQueryService(factory).GetUniversityKey(input);
        Assert.Equal("00001820B2E6", result!.UNIVERSITY_KEY);
        Assert.Equal(input, factory.LastId);
        Assert.DoesNotContain(input, factory.LastSql);
    }

    [Fact]
    public void Two_eligible_keys_fail_instead_of_taking_the_first()
    {
        var factory = new Factory(["0000000A4983", "00001820B2E6"]);
        Assert.Throws<InvalidOperationException>(() => new DapperUniversityQueryService(factory).GetUniversityKey("0007"));
    }

    private sealed class Factory(string[] keys) : IDbConnectionFactory
    {
        public string? LastId { get; private set; }
        public string LastSql { get; private set; } = "";
        public IDbConnection CreateConnection() => new Connection(this);
        public DbDataReader Read(Command command)
        {
            LastId = (string)command.Parameters["UniversityId"].Value;
            LastSql = command.CommandText;
            var table = new DataTable();
            table.Columns.Add("UNIVERSITY_KEY", typeof(string));
            table.Columns.Add("UNIVERSITY_NAME", typeof(string));
            foreach (var key in keys) table.Rows.Add(key, "測試大學");
            return table.CreateDataReader();
        }
    }

    private sealed class Connection(Factory factory) : DbConnection
    {
        [AllowNull] public override string ConnectionString { get; set; } = "";
        public override string Database => "Test";
        public override string DataSource => "Test";
        public override string ServerVersion => "1";
        public override ConnectionState State => ConnectionState.Open;
        public override void Open() { }
        public override void Close() { }
        public override void ChangeDatabase(string name) => throw new NotSupportedException();
        protected override DbTransaction BeginDbTransaction(IsolationLevel level) => throw new NotSupportedException();
        protected override DbCommand CreateDbCommand() => new Command(factory) { Connection = this };
    }

    private sealed class Command(Factory factory) : DbCommand
    {
        private readonly SqlCommand parameters = new();
        [AllowNull] public override string CommandText { get; set; } = "";
        public override int CommandTimeout { get; set; }
        public override CommandType CommandType { get; set; }
        public override bool DesignTimeVisible { get; set; }
        public override UpdateRowSource UpdatedRowSource { get; set; }
        protected override DbConnection? DbConnection { get; set; }
        protected override DbTransaction? DbTransaction { get; set; }
        protected override DbParameterCollection DbParameterCollection => parameters.Parameters;
        protected override DbParameter CreateDbParameter() => new SqlParameter();
        public override void Cancel() => throw new NotSupportedException();
        public override void Prepare() { }
        public override int ExecuteNonQuery() => throw new NotSupportedException();
        public override object? ExecuteScalar() => throw new NotSupportedException();
        protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior) => factory.Read(this);
    }
}
