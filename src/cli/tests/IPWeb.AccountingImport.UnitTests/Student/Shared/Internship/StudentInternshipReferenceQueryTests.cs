using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Data.SqlClient;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class StudentInternshipReferenceQueryTests {
    [Fact] public void Name_lookup_preserves_original_SQL_params_trim_and_single_connection() {
        var f=new Factory([new(" KEY "," ID "," 名 ")]);Assert.Equal(new ResolvedEduSystem("KEY","ID","名"),new DapperEduSystemResolver(f).Resolve(" 名 ",17));var c=Assert.Single(f.Commands);Assert.Single(f.Connections);Assert.Equal("名",c.Parameters["Name"]);
        const string originalSql = "SELECT TOP 1 SYSTEM_DET_KEY AS [Key], SCHOOL_SYSTEM AS [Id], SYSTEM_NAME AS [Name] FROM SYS_SYSTEM_DET WHERE LTRIM(RTRIM(SYSTEM_NAME)) = @Name ORDER BY SYSTEM_DET_KEY";
        Assert.Equal(originalSql,System.Text.RegularExpressions.Regex.Replace(c.Sql,@"\s+"," ").Trim());
    }
    [Theory] [InlineData(null,null)] [InlineData(" ","ID")] [InlineData("KEY"," ")]
    public void Missing_or_half_blank_TOP1_row_is_NotFound_and_not_retried(string? key,string? id) {
        var f=new Factory([key is null?null:new(key,id!,"名")]);var issue=Assert.Single(Assert.Throws<StudentInternshipInstitutionImportException>(()=>new DapperEduSystemResolver(f).Resolve("名",17)).Issues);Assert.Equal(("EducationSystemLookupNotFound",17,"EducationSystemName"),(issue.Code,issue.SourceRowNumber,issue.Field));Assert.Single(f.Commands);
    }
    [Fact] public void Query_failure_is_Unavailable_and_original_message_row_field() {var f=new Factory([]){SqlFailure=new IOException("exact query failure")};var i=Assert.Single(Assert.Throws<StudentInternshipInstitutionImportException>(()=>new DapperEduSystemResolver(f).Resolve("名",17)).Issues);Assert.Equal(("EducationSystemLookupUnavailable","exact query failure",17,"EducationSystemName"),(i.Code,i.Message,i.SourceRowNumber,i.Field));Assert.Single(f.Commands);}
    [Fact] public void OOM_remains_unhandled() {var f=new Factory([]){SqlFailure=new OutOfMemoryException()};Assert.Throws<OutOfMemoryException>(()=>new DapperEduSystemResolver(f).Resolve("名",17));Assert.Single(f.Commands);}
    private sealed record CommandFact(string Sql,Dictionary<string,object?> Parameters,DbConnection Connection);
    private sealed class Factory(ResolvedEduSystem?[] results) : IDbConnectionFactory
    {
        public Exception? Failure {get;init;}
        public Exception? SqlFailure {get;init;}
        public List<DbConnection> Connections {get;}=[];
        public List<CommandFact> Commands {get;}=[];
        public IDbConnection CreateConnection() {if(Failure is not null)throw Failure;var c=new Connection(this);Connections.Add(c);return c;}
        public DbDataReader Read(Command c) {
            var parameters=c.Parameters.Cast<DbParameter>().ToDictionary(p=>p.ParameterName.TrimStart('@'),p=>p.Value);
            Commands.Add(new(c.CommandText,parameters,c.Connection!));if(SqlFailure is not null)throw SqlFailure;var r=results[Commands.Count-1];
            var t=new DataTable();
            if(c.CommandText.Contains("RPT_MST_KEY")) {t.Columns.Add("RPT_MST_KEY",typeof(string));if(r is not null)t.Rows.Add(r.Key);}
            else {t.Columns.Add("Key",typeof(string));t.Columns.Add("Id",typeof(string));t.Columns.Add("Name",typeof(string));if(r is not null)t.Rows.Add(r.Key,r.Id,r.Name);}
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
