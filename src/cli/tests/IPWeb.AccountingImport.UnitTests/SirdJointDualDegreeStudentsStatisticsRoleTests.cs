using System.Data;
using System.Reflection;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class SirdJointDualDegreeStudentsStatisticsRoleTests {
 [Fact] public void No_extra_public_parser()=>Assert.Null(typeof(SirdJointDualDegreeStudentsStatisticsImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.SirdJointDualDegreeStudentsStatisticsValueParser"));
 [Fact] public void Rules_remain_source_grain()=>Assert.Single(Rules().Rows);
 [Fact] public void Shape_preserves_original_expansion()=>Assert.Equal(2,new SirdJointDualDegreeStudentsStatisticsShapeTargetStage().Execute(Rules()).Rows.Count);
 [Theory] [InlineData("EduSystem")] [InlineData("RptMstKey")]
 public void Resolver_uses_report_owned_readonly_port(string role) {
  var a=typeof(SirdJointDualDegreeStudentsStatisticsImporter).Assembly;var t=a.GetType("IPWeb.AccountingImport.Cli.Student.DapperSirdJointDualDegreeStudentsStatistics"+role+"Resolver")!;
  var p=a.GetType("IPWeb.AccountingImport.Cli.Queries.ISirdJointDualDegreeStudentsStatisticsReferenceQueryService");Assert.NotNull(p);
  Assert.Contains(t.GetConstructors().SelectMany(c=>c.GetParameters()),v=>v.ParameterType==p);
  foreach(var method in p.GetMethods()) {var dto=method.ReturnType;Assert.Equal(p.Namespace,dto.Namespace);Assert.All(dto.GetProperties(),v=>Assert.True(v.SetMethod is null||v.SetMethod.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(System.Runtime.CompilerServices.IsExternalInit))));}
 }
 [Fact] public void Late_offset_overflow_precedes_Bulk() {
  var c=new RecordingDbContext{NextRptSeq=int.MaxValue};var plan=Plan();plan=plan with {Rows=[plan.Rows[0] with {RptSeq=0},plan.Rows[0] with {RptSeq=1}]};
  Assert.Throws<OverflowException>(()=>new SqlSirdJointDualDegreeStudentsStatisticsPersistence(new RecordingDbContextFactory(c),new StubSysSequenceService()).Commit(plan,new("/tmp/高教/in.xlsx",null,false,"json",SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Mssql)));Assert.Empty(c.BulkTables);Assert.False(c.Committed);
 }
 [Fact] public void Legal_max_offset_and_late_DataTable_failure() {
  var c=new RecordingDbContext{NextRptSeq=int.MaxValue};var plan=Plan();plan=plan with {Rows=[plan.Rows[0] with {RptSeq=0}]};
  var p=new SqlSirdJointDualDegreeStudentsStatisticsPersistence(new RecordingDbContextFactory(c),new StubSysSequenceService());p.Commit(plan,new("in.xlsx",null,false,"json",SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Mssql));Assert.True(c.Committed);Assert.Equal(int.MaxValue,c.BulkTables[0].Rows[0]["RPT_SEQ"]);
  c=new RecordingDbContext();p=new(new RecordingDbContextFactory(c),new StubSysSequenceService());plan=plan with {Rows=[plan.Rows[0],plan.Rows[0] with {RptSeq=1,DepartmentName=new string('X',101)}]};
  Assert.Throws<ArgumentException>(()=>p.Commit(plan,new("in.xlsx",null,false,"json",SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Mssql)));Assert.Empty(c.BulkTables);Assert.False(c.Committed);
 }
 [Theory] [InlineData("高教","HEDB")] [InlineData("技職","TVEDB")] [InlineData("技職高教","HEDB")]
 public void Shape_is_source_major_and_preserves_counts_and_provenance(string path,string mode) {
  var s=Source();var cells=s.Source.Rows[0].Cells.ToArray();cells[Array.IndexOf(Enum.GetValues<SirdJointDualDegreeStudentsStatisticsField>(),SirdJointDualDegreeStudentsStatisticsField.UniversityId)]="0002";
  s=s with {Source=s.Source with {FilePath=$"/tmp/{path}/in.xlsx",Rows=[s.Source.Rows[0],new(10,cells)]}};
  var r=new SirdJointDualDegreeStudentsStatisticsApplyBusinessRulesStage(new University(),new Edu(),new Master()).Execute(s);Assert.Equal(2,r.Rows.Count);var b=new SirdJointDualDegreeStudentsStatisticsShapeTargetStage().Execute(r);Assert.Equal(4,b.Rows.Count);Assert.All(b.Rows.Take(2),v=>Assert.Equal("UNI-0001",v.UniversityKey));Assert.All(b.Rows.Skip(2),v=>Assert.Equal("UNI-0002",v.UniversityKey));Assert.All(b.Rows,v=>Assert.Equal(mode,v.DataSource));
 }
 [Fact] public void Unsupported_source_precedes_row_issue() {var s=Source();s=s with{Source=s.Source with{FilePath="/tmp/unknown/in.xlsx",Rows=[new(9,[])]}};Assert.Equal("UnsupportedDataSource",Assert.Single(Assert.Throws<SirdJointDualDegreeStudentsStatisticsImportException>(()=>new SirdJointDualDegreeStudentsStatisticsApplyBusinessRulesStage(new University(),new Edu(),new Master()).Execute(s)).Issues).Code);}
 [Fact] public void Shape_has_established_target_ids() {var row=new SirdJointDualDegreeStudentsStatisticsShapeTargetStage().Execute(Rules()).Rows[0];Assert.Equal("D1",row.GetType().GetProperty("IscedId")?.GetValue(row));Assert.Equal("D1",row.GetType().GetProperty("ExternalDepartmentId")?.GetValue(row));}
 [Fact] public void Prepare_honors_already_shaped_ids() {var batch=new SirdJointDualDegreeStudentsStatisticsShapeTargetStage().Execute(Rules());var node=JsonNode.Parse(JsonSerializer.Serialize(batch.Rows[0]))!;node["IscedId"]="SHAPED";node["ExternalDepartmentId"]="EXTERNAL";node["DepartmentId"]="OTHER";var row=node.Deserialize<SirdJointDualDegreeStudentsStatisticsBatchRow>()!;batch=batch with {Rows=[row]};var target=Assert.Single(new SirdJointDualDegreeStudentsStatisticsPrepareWriteStage().Execute(new(batch,true)).Rows);Assert.Equal("SHAPED",target.IscedId);Assert.Equal("EXTERNAL",target.ExternalDepartmentId);}
 [Fact] public void Count_Max() {var s=Source();var cells=s.Source.Rows[0].Cells.ToArray();cells[Array.IndexOf(Enum.GetValues<SirdJointDualDegreeStudentsStatisticsField>(),SirdJointDualDegreeStudentsStatisticsField.NativeMaleCount)]="2147483647";s=s with{Source=s.Source with{Rows=[new(9,cells)]}};
Assert.NotEmpty(new SirdJointDualDegreeStudentsStatisticsShapeTargetStage().Execute(new SirdJointDualDegreeStudentsStatisticsApplyBusinessRulesStage(new University(),new Edu(),new Master()).Execute(s)).Rows);}
 [Fact] public void Count_RejectNegative() {var s=Source();var cells=s.Source.Rows[0].Cells.ToArray();cells[Array.IndexOf(Enum.GetValues<SirdJointDualDegreeStudentsStatisticsField>(),SirdJointDualDegreeStudentsStatisticsField.NativeMaleCount)]="-1";s=s with{Source=s.Source with{Rows=[new(9,cells)]}};
var i=Assert.Single(Assert.Throws<SirdJointDualDegreeStudentsStatisticsImportException>(()=>new SirdJointDualDegreeStudentsStatisticsApplyBusinessRulesStage(new University(),new Edu(),new Master()).Execute(s)).Issues);Assert.Equal("InvalidCount",i.Code);Assert.Equal(9,i.SourceRowNumber);Assert.Equal("NativeMaleCount",i.Field);}
 [Fact] public void Count_RejectOverflow() {var s=Source();var cells=s.Source.Rows[0].Cells.ToArray();cells[Array.IndexOf(Enum.GetValues<SirdJointDualDegreeStudentsStatisticsField>(),SirdJointDualDegreeStudentsStatisticsField.NativeMaleCount)]="2147483648";s=s with{Source=s.Source with{Rows=[new(9,cells)]}};
var i=Assert.Single(Assert.Throws<SirdJointDualDegreeStudentsStatisticsImportException>(()=>new SirdJointDualDegreeStudentsStatisticsApplyBusinessRulesStage(new University(),new Edu(),new Master()).Execute(s)).Issues);Assert.Equal("InvalidCount",i.Code);Assert.Equal(9,i.SourceRowNumber);Assert.Equal("NativeMaleCount",i.Field);}
 [Fact] public void Count_RejectDecimal() {var s=Source();var cells=s.Source.Rows[0].Cells.ToArray();cells[Array.IndexOf(Enum.GetValues<SirdJointDualDegreeStudentsStatisticsField>(),SirdJointDualDegreeStudentsStatisticsField.NativeMaleCount)]="1.5";s=s with{Source=s.Source with{Rows=[new(9,cells)]}};
var i=Assert.Single(Assert.Throws<SirdJointDualDegreeStudentsStatisticsImportException>(()=>new SirdJointDualDegreeStudentsStatisticsApplyBusinessRulesStage(new University(),new Edu(),new Master()).Execute(s)).Issues);Assert.Equal("InvalidCount",i.Code);Assert.Equal(9,i.SourceRowNumber);Assert.Equal("NativeMaleCount",i.Field);}
 [Fact] public void Count_RejectBlank() {var s=Source();var cells=s.Source.Rows[0].Cells.ToArray();cells[Array.IndexOf(Enum.GetValues<SirdJointDualDegreeStudentsStatisticsField>(),SirdJointDualDegreeStudentsStatisticsField.NativeMaleCount)]="";s=s with{Source=s.Source with{Rows=[new(9,cells)]}};
var i=Assert.Single(Assert.Throws<SirdJointDualDegreeStudentsStatisticsImportException>(()=>new SirdJointDualDegreeStudentsStatisticsApplyBusinessRulesStage(new University(),new Edu(),new Master()).Execute(s)).Issues);Assert.Equal("MissingCellValue",i.Code);Assert.Equal(9,i.SourceRowNumber);Assert.Equal("NativeMaleCount",i.Field);}
 internal static SirdJointDualDegreeStudentsStatisticsBusinessRulesResult RuleCell(SirdJointDualDegreeStudentsStatisticsField field,string value,int row=1) {var source=Source();var cells=source.Source.Rows[0].Cells.ToArray();cells[Array.IndexOf(Enum.GetValues<SirdJointDualDegreeStudentsStatisticsField>(),field)]=value;return new SirdJointDualDegreeStudentsStatisticsApplyBusinessRulesStage(new University(),new Edu(),new Master()).Execute(source with{Source=source.Source with{Rows=[new(row,cells)]}});}
 [Fact] public void Missing_school_precedes_invalid_count() {var source=Source();var cells=source.Source.Rows[0].Cells.ToArray();cells[Array.IndexOf(Enum.GetValues<SirdJointDualDegreeStudentsStatisticsField>(),SirdJointDualDegreeStudentsStatisticsField.NativeMaleCount)]="invalid";var issue=Assert.Single(Assert.Throws<SirdJointDualDegreeStudentsStatisticsImportException>(()=>new SirdJointDualDegreeStudentsStatisticsApplyBusinessRulesStage(new University(false),new Edu(),new Master()).Execute(source with{Source=source.Source with{Rows=[new(9,cells)]}})).Issues);Assert.Equal(("UniversityLookupNotFound",9,"UniversityId"),(issue.Code,issue.SourceRowNumber,issue.Field));}
 [Fact] public void Raw_required_nation_precedes_missing_school() {var source=Source();var cells=source.Source.Rows[0].Cells.ToArray();cells[Array.IndexOf(Enum.GetValues<SirdJointDualDegreeStudentsStatisticsField>(),SirdJointDualDegreeStudentsStatisticsField.NationName)]="";var issue=Assert.Single(Assert.Throws<SirdJointDualDegreeStudentsStatisticsImportException>(()=>new SirdJointDualDegreeStudentsStatisticsApplyBusinessRulesStage(new University(false),new Edu(),new Master()).Execute(source with{Source=source.Source with{Rows=[new(9,cells)]}})).Issues);Assert.Equal(("MissingCellValue",9,"NationName"),(issue.Code,issue.SourceRowNumber,issue.Field));}
 internal static SirdJointDualDegreeStudentsStatisticsBusinessRulesResult Rules()=>new SirdJointDualDegreeStudentsStatisticsApplyBusinessRulesStage(new University(),new Edu(),new Master()).Execute(Source());
 private static SirdJointDualDegreeStudentsStatisticsWritePlan Plan()=>new SirdJointDualDegreeStudentsStatisticsPrepareWriteStage().Execute(new(new SirdJointDualDegreeStudentsStatisticsShapeTargetStage().Execute(Rules()),false));
 internal static SirdJointDualDegreeStudentsStatisticsValidatedSourceWorkbook Source() {var fields=Enum.GetValues<SirdJointDualDegreeStudentsStatisticsField>();return new(new("/tmp/高教/in.xlsx","Sheet1",fields.Select(v=>v.ToString()).ToArray(),[new(9,["113","1","0001","理學院","D1","數學系","RB1","學士班","425","國","理"," A B ","學士","1","1","1","1","1","1","1","1","系"])],"flat"),fields.Select((v,i)=>(v,i)).ToDictionary(x=>x.v,x=>x.i));}
 private sealed class University(bool found=true) : IUniversityKeyResolver {public string Mode=>"Legacy";public string Resolve(string id,int row)=>found?"UNI-"+id:string.Empty;}
 private sealed class Edu : ISirdJointDualDegreeStudentsStatisticsEduSystemResolver {public string Mode=>"Dapper";public ResolvedEduSystem Resolve(string? code,string name,int row)=>new("SYSDET-RB1","RB1","學士班");}
 private sealed class Master : ISirdJointDualDegreeStudentsStatisticsRptMstKeyResolver {public string Mode=>"Dapper";public string Resolve(int year,int semester,int row)=>"RPTMST1131";}
    private sealed class StubSysSequenceService : ISysSequenceService
    {
        public string[] GetsysKey(IAccountingDbContext context, string seqId, int count)
            => Enumerable.Range(1, count).Select(LegacySysSequenceKey.Format).ToArray();
    }

    private sealed class RecordingDbContextFactory(RecordingDbContext context) : IAccountingDbContextFactory
    {
        public IAccountingDbContext Create() => context;
    }

    private sealed class RecordingDbContext : IAccountingDbContext
    {
        private readonly RecordingDbConnection _connection;

        public RecordingDbContext()
        {
            _connection = new RecordingDbConnection(this);
        }

        public int NextRptSeq { get; set; }

        public IDbConnection Connection => _connection;

        public IDbTransaction? Transaction => null;

        public List<DataTable> BulkTables { get; } = [];

        public bool Committed { get; private set; }

        public void BulkInsert(DataTable table) => BulkTables.Add(table);

        public void Commit() => Committed = true;

        public void Dispose()
        {
        }
    }

    private sealed class RecordingDbConnection(RecordingDbContext context) : IDbConnection
    {
        [AllowNull] public string ConnectionString { get; set; } = string.Empty;

        public int ConnectionTimeout => 0;

        public string Database => "test";

        public ConnectionState State => ConnectionState.Open;

        public IDbTransaction BeginTransaction() => throw new NotSupportedException();

        public IDbTransaction BeginTransaction(IsolationLevel il) => throw new NotSupportedException();

        public void ChangeDatabase(string databaseName) => throw new NotSupportedException();

        public void Close()
        {
        }

        public IDbCommand CreateCommand() => new RecordingDbCommand(context);

        public void Open()
        {
        }

        public void Dispose()
        {
        }
    }

    private sealed class RecordingDbCommand(RecordingDbContext context) : IDbCommand
    {
        [AllowNull] public string CommandText { get; set; } = string.Empty;

        public int CommandTimeout { get; set; }

        public CommandType CommandType { get; set; } = CommandType.Text;

        public IDbConnection? Connection { get; set; }

        public IDataParameterCollection Parameters { get; } = new FakeParameterCollection();

        public IDbTransaction? Transaction { get; set; }

        public UpdateRowSource UpdatedRowSource { get; set; }

        public void Cancel()
        {
        }

        public IDbDataParameter CreateParameter() => throw new NotSupportedException();

        public void Dispose()
        {
        }

        public int ExecuteNonQuery() => throw new NotSupportedException();

        public IDataReader ExecuteReader() => throw new NotSupportedException();

        public IDataReader ExecuteReader(CommandBehavior behavior) => throw new NotSupportedException();

        public object ExecuteScalar() => context.NextRptSeq;

        public void Prepare()
        {
        }
    }

    private sealed class FakeParameterCollection : List<object>, IDataParameterCollection
    {
        public bool Contains(string parameterName) => false;

        public int IndexOf(string parameterName) => -1;

        public void RemoveAt(string parameterName)
        {
        }

        object IDataParameterCollection.this[string parameterName]
        {
            get => null!;
            set { }
        }
    }
}
