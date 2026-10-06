using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Data.SqlClient;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class SirdSourceReferenceQueryTests
{
    [Theory] [InlineData(false)] [InlineData(true)]
    public void Code_success_stops_name_lookup_and_preserves_original_SQL(bool college)
    {
        var f=new Factory([new("KEY","RB1","學士班")]);
        Assert.Equal("KEY",Get(college,f," RB1 ","missing")!.Key);
        Assert.Single(f.Commands);Assert.Single(f.Connections);
        Assert.Contains("WHERE LTRIM(RTRIM(SCHOOL_SYSTEM)) = @Code",f.Commands[0].Sql);
        Assert.Contains("ORDER BY SYSTEM_DET_KEY",f.Commands[0].Sql);
        Assert.DoesNotContain("ACTIVE",f.Commands[0].Sql);
        Assert.Equal("RB1",f.Commands[0].Parameters["Code"]);
    }
    [Theory] [InlineData(false)] [InlineData(true)]
    public void Blank_code_skips_code_and_trims_name(bool college)
    {
        var f=new Factory([new("NAMEKEY","RB1","學士班")]);
        Assert.Equal("NAMEKEY",Get(college,f," "," 學士班 ")!.Key);
        Assert.Single(f.Commands);Assert.Contains("WHERE LTRIM(RTRIM(SYSTEM_NAME)) = @Name",f.Commands[0].Sql);
        Assert.Equal("學士班",f.Commands[0].Parameters["Name"]);
    }
    [Theory] [InlineData(false,false)] [InlineData(true,false)] [InlineData(false,true)] [InlineData(true,true)]
    public void Missing_or_blank_key_falls_back_on_same_connection(bool college,bool blank)
    {
        var f=new Factory([blank?new(" ","RB1","ignored"):null,new("NAMEKEY","RB1","學士班")]);
        Assert.Equal("NAMEKEY",Get(college,f," RB1 "," 學士班 ")!.Key);
        Assert.Equal(2,f.Commands.Count);Assert.Single(f.Connections);
        Assert.Same(f.Commands[0].Connection,f.Commands[1].Connection);
    }
    [Theory] [InlineData(false)] [InlineData(true)]
    public void Both_lookups_missing_return_null(bool college)
        => Assert.Null(Get(college,new Factory([null,null]),"unknown","unknown"));
    [Fact] public void Master_SQL_preserves_int_parameters_order_and_active_filter()
    {
        var f=new Factory([new(" MASTER ",""," ")]);
        Assert.Equal("MASTER",new DapperSirdParticipationRptMstKeyResolver(new DapperSirdParticipationReferenceQueryService(f)).Resolve(113,2,9));
        Assert.Equal(113,f.Commands[0].Parameters["Year"]);Assert.Equal(2,f.Commands[0].Parameters["Semester"]);
        Assert.Contains("WHERE YEAR = @Year AND SEMESTER = @Semester AND ACTIVE = 'Y'",f.Commands[0].Sql);
        Assert.Contains("ORDER BY RPT_MST_KEY",f.Commands[0].Sql);
    }
    [Theory] [InlineData(false)] [InlineData(true)]
    public void Resolver_trims_DTO_and_maps_lookup_failure_with_source(bool college)
    {
        var f=new Factory([new(" KEY "," ID "," NAME ")]);
        var result=college?new DapperSirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver(f).Resolve("RB1","x",9):new DapperSirdParticipationEduSystemResolver(f).Resolve("RB1","x",9);
        Assert.Equal(new ResolvedEduSystem("KEY","ID","NAME"),result);
        var missing=new Factory([null,null]);
        if(college) {
            var i=Assert.Single(Assert.Throws<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException>(()=>new DapperSirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver(missing).Resolve("x","y",9)).Issues);
            Assert.Equal(("EducationSystemLookupNotFound",9,"EducationSystemName"),(i.Code,i.SourceRowNumber,i.Field));
        } else {
            var i=Assert.Single(Assert.Throws<SirdParticipationStatisticsImportException>(()=>new DapperSirdParticipationEduSystemResolver(missing).Resolve("x","y",9)).Issues);
            Assert.Equal(("EducationSystemLookupNotFound",9,"EducationSystemName"),(i.Code,i.SourceRowNumber,i.Field));
        }
    }
    [Theory] [InlineData(false,false)] [InlineData(true,false)] [InlineData(false,true)] [InlineData(true,true)]
    public void Resolver_maps_unavailable_but_does_not_swallow_OOM(bool college,bool oom)
    {
        var f=new Factory([]) {Failure=oom?new OutOfMemoryException("oom"):new IOException("lookup failed")};
        if(oom) {
            if(college) Assert.Throws<OutOfMemoryException>(()=>new DapperSirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver(f).Resolve("x","y",9));
            else Assert.Throws<OutOfMemoryException>(()=>new DapperSirdParticipationEduSystemResolver(f).Resolve("x","y",9));
        } else if(college) {
            var i=Assert.Single(Assert.Throws<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException>(()=>new DapperSirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver(f).Resolve("x","y",9)).Issues);
            Assert.Equal(("EducationSystemLookupUnavailable",9,"EducationSystemName"),(i.Code,i.SourceRowNumber,i.Field));
        } else {
            var i=Assert.Single(Assert.Throws<SirdParticipationStatisticsImportException>(()=>new DapperSirdParticipationEduSystemResolver(f).Resolve("x","y",9)).Issues);
            Assert.Equal(("EducationSystemLookupUnavailable",9,"EducationSystemName"),(i.Code,i.SourceRowNumber,i.Field));
        }
    }
    [Theory] [InlineData(null)] [InlineData("")] [InlineData("  ")]
    public void Master_missing_or_blank_key_remains_source_attributed(string? key)
    {
        var f=new Factory([key is null?null:new(key,"","")]);
        var i=Assert.Single(Assert.Throws<SirdParticipationStatisticsImportException>(()=>new DapperSirdParticipationRptMstKeyResolver(f).Resolve(113,2,9)).Issues);
        Assert.Equal(("ReportMasterLookupNotFound",9,"Year"),(i.Code,i.SourceRowNumber,i.Field));
    }
    [Fact] public void Master_unavailable_preserves_source_field_and_message()
    {
        var f=new Factory([]){Failure=new IOException("lookup failed")};
        var i=Assert.Single(Assert.Throws<SirdParticipationStatisticsImportException>(()=>new DapperSirdParticipationRptMstKeyResolver(f).Resolve(113,2,9)).Issues);
        Assert.Equal(("ReportMasterLookupUnavailable",9,"Year","lookup failed"),(i.Code,i.SourceRowNumber,i.Field,i.Message));
    }
    [Fact] public void Master_OOM_is_not_swallowed()
        => Assert.Throws<OutOfMemoryException>(()=>new DapperSirdParticipationRptMstKeyResolver(new Factory([]){Failure=new OutOfMemoryException()}).Resolve(113,2,9));
    private static ResolvedEduSystem? Get(bool college,Factory f,string? code,string name)
    {
        if (college) {
            var d=new DapperSirdCollegeGrandPeopleStatisticsAndDegreeInfoReferenceQueryService(f).GetEducationSystem(code,name);
            return d is null?null:new(d.Key,d.Id,d.Name);
        }
        var p=new DapperSirdParticipationReferenceQueryService(f).GetEducationSystem(code,name);
        return p is null?null:new(p.Key,p.Id,p.Name);
    }
    private sealed record CommandFact(string Sql,Dictionary<string,object?> Parameters,DbConnection Connection);
    private sealed class Factory(ResolvedEduSystem?[] results) : IDbConnectionFactory
    {
        public Exception? Failure {get;init;}
        public List<DbConnection> Connections {get;}=[];
        public List<CommandFact> Commands {get;}=[];
        public IDbConnection CreateConnection() {if(Failure is not null)throw Failure;var c=new Connection(this);Connections.Add(c);return c;}
        public DbDataReader Read(Command c) {
            var parameters=c.Parameters.Cast<DbParameter>().ToDictionary(p=>p.ParameterName.TrimStart('@'),p=>p.Value);
            Commands.Add(new(c.CommandText,parameters,c.Connection!));var r=results[Commands.Count-1];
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
