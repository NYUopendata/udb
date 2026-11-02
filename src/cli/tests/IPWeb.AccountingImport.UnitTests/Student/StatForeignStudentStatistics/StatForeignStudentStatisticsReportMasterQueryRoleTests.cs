using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Data.SqlClient;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class StatForeignStudentStatisticsReportMasterQueryRoleTests
{
    [Fact]
    public void Original_master_SQL_is_ACTIVE_year_semester_unsorted_TOP1()
    {
        var factory=new Factory([" KEY "]);
        Assert.Equal(" KEY ",new DapperStatForeignStudentStatisticsReportMasterQueryService(factory).GetReportMasterKey("114","1")!.Key);
        var command=Assert.Single(factory.Commands);Assert.Single(factory.Connections);
        Assert.Equal("114",command.Parameters["Year"]);Assert.Equal("1",command.Parameters["Semester"]);
        const string originalSql="SELECT TOP 1 RPT_MST_KEY FROM SYS_RPT_MST WHERE YEAR = @Year AND SEMESTER = @Semester AND ACTIVE = 'Y'";
        Assert.Equal(originalSql,System.Text.RegularExpressions.Regex.Replace(command.Sql,@"\s+"," ").Trim());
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
            Commands.Add(new(c.CommandText,parameters,c.Connection!));if(SqlFailure is not null)throw SqlFailure;var t=new DataTable();t.Columns.Add("RPT_MST_KEY",typeof(string));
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
