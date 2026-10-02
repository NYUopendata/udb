using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Data.SqlClient;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class SirdContinuingEducationAndExchangeStudentsStatisticsReferenceQueryTests {
 [Fact] public void Code_success_only_checks_Key_and_stops_name_lookup() {var fact=new Factory([new(" KEY "," "," 名 ")]);Assert.Equal(new ResolvedEduSystem("KEY","","名"),new DapperSirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver(fact).Resolve(" RB1 ","ignored",17));var c=Assert.Single(fact.Commands);Assert.Single(fact.Connections);Assert.Equal("RB1",c.Parameters["Code"]);Assert.DoesNotContain("ACTIVE",c.Sql);
 const string sql="SELECT TOP 1 SYSTEM_DET_KEY AS [Key], SCHOOL_SYSTEM AS [Id], SYSTEM_NAME AS [Name] FROM SYS_SYSTEM_DET WHERE LTRIM(RTRIM(SCHOOL_SYSTEM)) = @Code ORDER BY SYSTEM_DET_KEY";
 Assert.Equal(sql,System.Text.RegularExpressions.Regex.Replace(c.Sql,@"\s+"," ").Trim());}
 [Theory] [InlineData(false)] [InlineData(true)]
 public void Code_missing_or_blank_key_uses_name_on_same_connection(bool blank) {var fact=new Factory([blank?new(" ","x","x"):null,new(" NAME "," ID "," 名 ")]);Assert.Equal(new ResolvedEduSystem("NAME","ID","名"),new DapperSirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver(fact).Resolve(" RB1 "," 名 ",17));Assert.Equal(2,fact.Commands.Count);Assert.Single(fact.Connections);Assert.Same(fact.Commands[0].Connection,fact.Commands[1].Connection);Assert.Equal("名",fact.Commands[1].Parameters["Name"]);
 const string sql="SELECT TOP 1 SYSTEM_DET_KEY AS [Key], SCHOOL_SYSTEM AS [Id], SYSTEM_NAME AS [Name] FROM SYS_SYSTEM_DET WHERE LTRIM(RTRIM(SYSTEM_NAME)) = @Name ORDER BY SYSTEM_DET_KEY";
 Assert.Equal(sql,System.Text.RegularExpressions.Regex.Replace(fact.Commands[1].Sql,@"\s+"," ").Trim());}
 [Fact] public void Blank_code_only_queries_name() {var fact=new Factory([new("KEY","ID","名")]);Assert.Equal("KEY",new DapperSirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver(fact).Resolve(" "," 名 ",17).Key);Assert.Single(fact.Commands);Assert.Equal("名",fact.Commands[0].Parameters["Name"]);}
 [Fact] public void Missing_system_is_structured() {var fact=new Factory([null,null]);var i=Assert.Single(Assert.Throws<SirdContinuingEducationAndExchangeStudentsStatisticsImportException>(()=>new DapperSirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver(fact).Resolve("x","y",17)).Issues);Assert.Equal(("EducationSystemLookupNotFound",17,"EducationSystemName"),(i.Code,i.SourceRowNumber,i.Field));Assert.Equal(2,fact.Commands.Count);}
 [Fact] public void Master_preserves_SQL_parameters_order_trim() {var fact=new Factory([new(" MASTER ","","")]);Assert.Equal("MASTER",new DapperSirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver(fact).Resolve(113,2,17));var c=Assert.Single(fact.Commands);Assert.Equal(113,c.Parameters["Year"]);Assert.Equal(2,c.Parameters["Semester"]);
 const string sql="SELECT TOP 1 RPT_MST_KEY FROM SYS_RPT_MST WHERE YEAR = @Year AND SEMESTER = @Semester AND ACTIVE = 'Y' ORDER BY RPT_MST_KEY";
 Assert.Equal(sql,System.Text.RegularExpressions.Regex.Replace(c.Sql,@"\s+"," ").Trim());}
 [Theory] [InlineData(null)] [InlineData(" ")]
 public void Missing_master_is_structured(string? key) {var fact=new Factory([key is null?null:new(key,"","")]);var i=Assert.Single(Assert.Throws<SirdContinuingEducationAndExchangeStudentsStatisticsImportException>(()=>new DapperSirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver(fact).Resolve(113,2,17)).Issues);Assert.Equal(("ReportMasterLookupNotFound",17,"Year"),(i.Code,i.SourceRowNumber,i.Field));Assert.Single(fact.Commands);}
 [Theory] [InlineData(false,false)] [InlineData(false,true)] [InlineData(true,false)] [InlineData(true,true)]
 public void Query_failure_is_Unavailable_and_OOM_is_unhandled(bool master,bool oom) {var fact=new Factory([]){SqlFailure=oom?new OutOfMemoryException():new IOException("original query failure")};Action call=master?()=>new DapperSirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver(fact).Resolve(113,1,17):()=>new DapperSirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver(fact).Resolve("x","y",17);
 if(oom)Assert.Throws<OutOfMemoryException>(call);else{var i=Assert.Single(Assert.Throws<SirdContinuingEducationAndExchangeStudentsStatisticsImportException>(call).Issues);Assert.Equal((master?"ReportMasterLookupUnavailable":"EducationSystemLookupUnavailable","original query failure",17,master?"Year":"EducationSystemName"),(i.Code,i.Message,i.SourceRowNumber,i.Field));}Assert.Single(fact.Commands);}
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
