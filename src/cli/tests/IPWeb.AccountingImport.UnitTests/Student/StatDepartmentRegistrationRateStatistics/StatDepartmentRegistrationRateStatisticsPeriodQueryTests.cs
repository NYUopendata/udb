using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Data.SqlClient;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class StatDepartmentRegistrationRateStatisticsPeriodQueryTests
{
    [Fact]
    public void Original_SQL_parameters_and_trim_are_preserved()
    {
        var factory = new Factory([" KEY "]);
        Assert.Equal("KEY", new DapperStatDepartmentRegistrationRateStatisticsPeriodKeyResolver(factory).Resolve("114", "1", 17));
        var command = Assert.Single(factory.Commands);
        Assert.Single(factory.Connections);
        Assert.Equal("114", command.Parameters["Year"]);
        Assert.Equal("1", command.Parameters["Semester"]);
        // Legacy parity: ImportExcel Public.GetRptMstKey reads the HEIP (Opendata) SYS_RPT_MST, active rows only.
        const string originalSql = "SELECT RPT_MST_KEY FROM SYS_RPT_MST WHERE ACTIVE = 'Y' AND YEAR = @Year AND SEMESTER = @Semester";
        Assert.Equal(originalSql, System.Text.RegularExpressions.Regex.Replace(command.Sql, @"\s+", " ").Trim());
    }

    [Theory] [InlineData(null)] [InlineData(" ")]
    public void Missing_or_blank_key_is_original_structured_NotFound(string? key)
    {
        var factory = new Factory([key]);
        var issue = Assert.Single(Assert.Throws<StatDepartmentRegistrationRateStatisticsImportException>(() => new DapperStatDepartmentRegistrationRateStatisticsPeriodKeyResolver(factory).Resolve("114", "1", 17)).Issues);
        Assert.Equal(("PeriodLookupNotFound", 17, "Semester"), (issue.Code, issue.SourceRowNumber, issue.Field));
        Assert.Single(factory.Commands);
    }

    [Fact]
    public void Duplicate_period_is_Unavailable_instead_of_arbitrary_first()
    {
        var factory = new Factory(["A", "B"]);
        var issue = Assert.Single(Assert.Throws<StatDepartmentRegistrationRateStatisticsImportException>(() => new DapperStatDepartmentRegistrationRateStatisticsPeriodKeyResolver(factory).Resolve("114", "1", 17)).Issues);
        Assert.Equal(("PeriodLookupUnavailable", 17, "Semester"), (issue.Code, issue.SourceRowNumber, issue.Field));
        Assert.Single(factory.Commands);
    }

    [Theory] [InlineData(false)] [InlineData(true)]
    public void Original_query_error_and_OOM_policy_remain(bool oom)
    {
        var factory = new Factory([]) { SqlFailure = oom ? new OutOfMemoryException() : new IOException("period read failure") };
        Action call = () => new DapperStatDepartmentRegistrationRateStatisticsPeriodKeyResolver(factory).Resolve("114", "1", 17);
        if (oom) Assert.Throws<OutOfMemoryException>(call);
        else
        {
            var issue = Assert.Single(Assert.Throws<StatDepartmentRegistrationRateStatisticsImportException>(call).Issues);
            Assert.Equal(("PeriodLookupUnavailable", "period read failure", 17, "Semester"), (issue.Code, issue.Message, issue.SourceRowNumber, issue.Field));
        }
        Assert.Single(factory.Commands);
    }
    private sealed record CommandFact(string Sql,Dictionary<string,object?> Parameters,DbConnection Connection);
    private sealed class Factory(string?[] results) : IDbConnectionFactory
    {
        public Exception? Failure {get;init;}
        public Exception? SqlFailure {get;init;}
        public List<DbConnection> Connections {get;}=[];
        public List<CommandFact> Commands {get;}=[];
        public IDbConnection CreateConnection() {if(Failure is not null)throw Failure;var c=new Connection(this);Connections.Add(c);return c;}
        public DbDataReader Read(Command c) {
            var parameters=c.Parameters.Cast<DbParameter>().ToDictionary(p=>p.ParameterName.TrimStart('@'),p=>p.Value);
            Commands.Add(new(c.CommandText,parameters,c.Connection!));if(SqlFailure is not null)throw SqlFailure;var t=new DataTable();t.Columns.Add("PERIOD_KEY",typeof(string));
            foreach(var result in results)if(result is not null)t.Rows.Add(result);
            return t.CreateDataReader();
        }
    }
    private sealed class Connection(Factory f):DbConnection
    {
        [AllowNull] public override string ConnectionString {get;set;}=string.Empty;
        public override string Database=>"Test";public override string DataSource=>"Test";public override string ServerVersion=>"1";public override ConnectionState State=>ConnectionState.Open;
        public override void Open(){}public override void Close(){}public override void ChangeDatabase(string name)=>throw new NotSupportedException();
        protected override DbTransaction BeginDbTransaction(IsolationLevel level)=>throw new NotSupportedException();
        protected override DbCommand CreateDbCommand()=>new Command(f){Connection=this};
    }
    private sealed class Command(Factory f):DbCommand
    {
        private readonly SqlCommand parameterOwner=new();
        [AllowNull] public override string CommandText {get;set;}=string.Empty;
        public override int CommandTimeout {get;set;}public override CommandType CommandType {get;set;}
        public override bool DesignTimeVisible {get;set;}public override UpdateRowSource UpdatedRowSource {get;set;}
        protected override DbConnection? DbConnection {get;set;}protected override DbTransaction? DbTransaction {get;set;}
        protected override DbParameterCollection DbParameterCollection=>parameterOwner.Parameters;
        protected override DbParameter CreateDbParameter()=>new SqlParameter();
        public override void Cancel()=>throw new NotSupportedException();public override void Prepare(){}
        public override int ExecuteNonQuery()=>throw new NotSupportedException();public override object? ExecuteScalar()=>throw new NotSupportedException();
        protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior)=>f.Read(this);
    }
}
