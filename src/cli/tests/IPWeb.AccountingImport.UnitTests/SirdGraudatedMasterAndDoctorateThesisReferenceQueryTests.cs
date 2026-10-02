using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Data.SqlClient;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class SirdGraudatedMasterAndDoctorateThesisReferenceQueryTests
{
    [Fact] public void Name_success_ignores_contradictory_code_and_keeps_SQL_predicates()
    {
        var f=new Factory([new(" KEY "," RD1 "," 博士班 ")]);var row=new DapperSirdGraudatedMasterAndDoctorateThesisEduSystemResolver(f).Resolve("contradictory"," 博士班 ",17);
        Assert.Equal(new ResolvedEduSystem("KEY","RD1","博士班"),row);Assert.Single(f.Commands);Assert.Single(f.Connections);
        Assert.Contains("WHERE LTRIM(RTRIM(SYSTEM_NAME)) = @Name",f.Commands[0].Sql);Assert.Contains("SELECT TOP 1",f.Commands[0].Sql);Assert.Contains("ORDER BY SYSTEM_DET_KEY",f.Commands[0].Sql);Assert.DoesNotContain("ACTIVE",f.Commands[0].Sql);Assert.Equal("博士班",f.Commands[0].Parameters["Name"]);
    }
    [Theory] [InlineData(false)] [InlineData(true)]
    public void Missing_or_blank_name_key_falls_back_to_code_on_same_connection(bool blank)
    {
        var f=new Factory([blank?new(" ","RD1","博士班"):null,new("CODEKEY"," RD1 "," 博士班 ")]);var row=new DapperSirdGraudatedMasterAndDoctorateThesisEduSystemResolver(f).Resolve(" RD1 "," 博士班 ",17);
        Assert.Equal("CODEKEY",row.Key);Assert.Equal(2,f.Commands.Count);Assert.Single(f.Connections);Assert.Same(f.Commands[0].Connection,f.Commands[1].Connection);
        Assert.Contains("WHERE LTRIM(RTRIM(SCHOOL_SYSTEM)) = @Code",f.Commands[1].Sql);Assert.Contains("ORDER BY SYSTEM_DET_KEY",f.Commands[1].Sql);Assert.DoesNotContain("ACTIVE",f.Commands[1].Sql);Assert.Equal("RD1",f.Commands[1].Parameters["Code"]);
    }
    [Theory] [InlineData(null)] [InlineData("")] [InlineData(" ")]
    public void Missing_name_and_blank_code_return_NotFound_without_code_query(string? code)
    {
        var f=new Factory([null]);var i=Assert.Single(Assert.Throws<SirdGraudatedMasterAndDoctorateThesisImportException>(()=>new DapperSirdGraudatedMasterAndDoctorateThesisEduSystemResolver(f).Resolve(code,"unknown",17)).Issues);
        Assert.Single(f.Commands);Assert.Equal(("EducationSystemLookupNotFound",17,"EducationSystemName"),(i.Code,i.SourceRowNumber,i.Field));
    }
    [Theory] [InlineData(false)] [InlineData(true)]
    public void Both_name_and_code_missing_or_blank_key_return_NotFound(bool blank)
    {
        var f=new Factory([null,blank?new(" ","RD1","博士班"):null]);var i=Assert.Single(Assert.Throws<SirdGraudatedMasterAndDoctorateThesisImportException>(()=>new DapperSirdGraudatedMasterAndDoctorateThesisEduSystemResolver(f).Resolve("RD1","unknown",17)).Issues);
        Assert.Equal(2,f.Commands.Count);Assert.Equal(("EducationSystemLookupNotFound",17,"EducationSystemName"),(i.Code,i.SourceRowNumber,i.Field));
    }
    [Fact] public void Name_SQL_failure_is_attributed_and_does_not_fallback()
    {
        var f=new Factory([]){SqlFailure=new IOException("name query failed")};var i=Assert.Single(Assert.Throws<SirdGraudatedMasterAndDoctorateThesisImportException>(()=>new DapperSirdGraudatedMasterAndDoctorateThesisEduSystemResolver(f).Resolve("RD1","博士班",17)).Issues);
        Assert.Single(f.Commands);Assert.Equal(("EducationSystemLookupUnavailable",17,"EducationSystemName","name query failed"),(i.Code,i.SourceRowNumber,i.Field,i.Message));
    }
    [Fact] public void OOM_is_not_swallowed_or_retried()
    {
        var f=new Factory([]){SqlFailure=new OutOfMemoryException()};Assert.Throws<OutOfMemoryException>(()=>new DapperSirdGraudatedMasterAndDoctorateThesisEduSystemResolver(f).Resolve("RD1","博士班",17));Assert.Single(f.Commands);
    }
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
