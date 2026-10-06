using System.Data;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class SirdAssistancesForStudentCorrectionSqlTests
{
    [Fact]public void Formal_identity_and_unique_schema_accepts_and_ignores_identity_for_sequence_readiness()
    {var f=new Fixture();Assert.Null(Record.Exception(()=>f.Commit()));Assert.Single(f.Tables);Assert.Contains(f.Commands,x=>x.Contains("ASSISTANCES_KEY"));Assert.DoesNotContain(f.Commands,x=>x.Contains("MAX(RPT_SEQ)"));}
    [Theory][InlineData("missing")][InlineData("order")][InlineData("filtered")][InlineData("disabled")][InlineData("ignore")][InlineData("extra")]
    public void Invalid_unique_key_rejected_before_allocation(string mismatch)
    {var f=new Fixture(unique:mismatch);var e=Record.Exception(()=>f.Commit());Assert.IsType<AccountingImportException>(e);Assert.Contains(((AccountingImportException)e!).Issues,x=>x.Code=="TargetUniqueKeyMismatch");Assert.Empty(f.Sequence.ReceivedCalls());}
    [Theory][InlineData(0L,1L,0L)][InlineData(1L,2L,0L)][InlineData(1L,1L,2147483647L)]
    public void Invalid_identity_metadata_or_capacity_rejected(long seed,long increment,long last)
    {var f=new Fixture(seed:seed,increment:increment,last:last);var e=Record.Exception(()=>f.Commit());Assert.IsType<AccountingImportException>(e);Assert.Contains(((AccountingImportException)e!).Issues,x=>x.Code=="IdentityNotReady");Assert.Empty(f.Sequence.ReceivedCalls());}
    [Theory][InlineData("BAD")][InlineData("00000000000a")][InlineData("000000000000")][InlineData("000080000001")][InlineData("000000000002")]
    public void Invalid_or_ahead_business_key_rejected(string key)
    {var f=new Fixture(keys:[key]);var e=Record.Exception(()=>f.Commit());Assert.IsType<AccountingImportException>(e);Assert.Contains(((AccountingImportException)e!).Issues,x=>x.Code=="SequenceNotReady");Assert.Empty(f.Sequence.ReceivedCalls());}
    [Fact]public void Business_max_equal_NOW_is_valid_despite_identity_gaps()
    {var f=new Fixture(keys:["000000000001"],last:1000);Assert.Null(Record.Exception(()=>f.Commit()));Assert.Single(f.Tables);}
    [Theory][InlineData("precision")][InlineData("scale")][InlineData("bytes")][InlineData("unencodable")]
    public void Target_value_loss_rejected_before_bulk(string kind)
    {var f=new Fixture();var plan=Plan();var row=plan.Rows[0];row=kind switch {"precision"=>row with{MoeDollar=10000000000000000m},"scale"=>row with{MoeDollar=0.001m},"bytes"=>row with{MeasuresKind=new string('中',51)},_=>row with{MeasuresKind="😀"}};var e=Record.Exception(()=>f.Commit(plan with{Rows=[row]}));Assert.IsType<AccountingImportException>(e);Assert.Contains(((AccountingImportException)e!).Issues,x=>x.Code=="TargetValueMismatch");Assert.Empty(f.Tables);}
    [Fact]public void Direct_MOE_adapter_is_rejected_before_connection()
    {var f=new Fixture();var e=Record.Exception(()=>new SqlSirdAssistancesForStudentPersistence(f.Factory,f.Sequence).Commit(Plan(),new("in.xlsx",null,"MOE",ReportPersistenceTarget.Mssql)));Assert.IsType<AccountingImportException>(e);Assert.Contains(((AccountingImportException)e!).Issues,x=>x.Code=="InvalidDataSource");f.Factory.DidNotReceive().Create();}
    [Fact]public void Wrong_codepage_rejects_before_allocation()
    {var f=new Fixture(codePage:1252);var e=Record.Exception(()=>f.Commit());Assert.IsType<AccountingImportException>(e);Assert.Contains(((AccountingImportException)e!).Issues,x=>x.Code=="TargetCodePageMismatch");Assert.Empty(f.Sequence.ReceivedCalls());}
    internal static SirdAssistancesForStudentWritePlan Plan()=>new("SIRD_ASSISTANCES_FOR_STUDENT",false,[new(0,"AS1",1,"MASTER","HEDB","UNI","A","Male",1,2m,3m,"Y","N","Robot",1)]);
    internal sealed class Fixture
    {
      public IAccountingDbContextFactory Factory{get;}=Substitute.For<IAccountingDbContextFactory>();public IAccountingDbContext Context{get;}=Substitute.For<IAccountingDbContext>();public ISysSequenceService Sequence{get;}=Substitute.For<ISysSequenceService>();public List<DataTable> Tables{get;}=[];public List<string> Commands{get;}=[];
      public Fixture(string unique="",long seed=1,long increment=1,long last=100,string[]? keys=null,long now=1,int codePage=950)
      {
        var metadata=new DataTable();foreach(var c in new[]{("Name",typeof(string)),("Type",typeof(string)),("Length",typeof(short)),("Precision",typeof(byte)),("Scale",typeof(byte)),("Nullable",typeof(bool)),("Identity",typeof(bool)),("CodePage",typeof(int)),("PrimaryKeyOrdinal",typeof(int))})metadata.Columns.Add(c.Item1,c.Item2);
        using var schema=SirdAssistancesForStudentDataTable.Create([]);foreach(DataColumn c in schema.Columns){var i=c.DataType==typeof(int);var d=c.DataType==typeof(decimal);metadata.Rows.Add(c.ColumnName,i?"int":d?"decimal":"varchar",(short)(i?4:d?9:c.MaxLength),(byte)(i?10:d?18:0),(byte)(d?2:0),c.AllowDBNull,c.Ordinal==0,i||d?0:codePage,c.Ordinal==0?1:0);}
        var keytable=new DataTable();keytable.Columns.Add("ASSISTANCES_KEY",typeof(string));foreach(var key in keys??[])keytable.Rows.Add(key);
        var uk=new DataTable();foreach(var c in new[]{("Name",typeof(string)),("Ordinal",typeof(int)),("Disabled",typeof(bool)),("Filtered",typeof(bool)),("IgnoreDuplicate",typeof(bool)),("IsConstraint",typeof(bool))})uk.Columns.Add(c.Item1,c.Item2);
        var names=new[]{"DATA_SOURCE","RPT_MST_KEY","UNIVERSITY_KEY","MEASURES_KIND","GENDER"};if(unique=="order")Array.Reverse(names);if(unique!="missing")for(int i=0;i<names.Length;i++)uk.Rows.Add(names[i],i+1,unique=="disabled",unique=="filtered",unique=="ignore",true);if(unique=="extra")uk.Rows.Add("ACTIVE",6,false,false,false,true);
        var conn=Substitute.For<IDbConnection>();conn.State.Returns(ConnectionState.Open);Context.Connection.Returns(conn);Factory.Create().Returns(Context);
        conn.CreateCommand().Returns(_=>{var cmd=Substitute.For<IDbCommand>();cmd.CreateParameter().Returns(_=>new Microsoft.Data.SqlClient.SqlParameter());cmd.Parameters.Returns(Substitute.For<IDataParameterCollection>());cmd.ExecuteReader(Arg.Any<CommandBehavior>()).Returns(_=>{Commands.Add(cmd.CommandText);return (cmd.CommandText.Contains("is_unique_constraint")?uk:cmd.CommandText.Contains("SELECT ASSISTANCES_KEY")?keytable:metadata).CreateDataReader();});cmd.ExecuteScalar().Returns(_=>{Commands.Add(cmd.CommandText);return cmd.CommandText.Contains("seed_value")?seed:cmd.CommandText.Contains("increment_value")?increment:cmd.CommandText.Contains("last_value")?last:cmd.CommandText.Contains("MAX(RPT_SEQ)")?last:now;});return cmd;});
        Sequence.GetsysKey(Context,"SEQ_RPT",Arg.Any<int>()).Returns(c=>Enumerable.Range(1,c.ArgAt<int>(2)).Select(i=>(now+i).ToString("X12")).ToArray());Context.When(c=>c.BulkInsert(Arg.Any<DataTable>())).Do(c=>Tables.Add(c.Arg<DataTable>().Copy()));
      }
      public void Commit(SirdAssistancesForStudentWritePlan? plan=null)=>new SqlSirdAssistancesForStudentPersistence(Factory,Sequence).Commit(plan??Plan(),new("in.xlsx",null,"HEDB",ReportPersistenceTarget.Mssql));
    }
}
