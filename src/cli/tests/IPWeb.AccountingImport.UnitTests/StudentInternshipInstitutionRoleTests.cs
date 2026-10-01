using System.Collections;
using System.Data;
using System.Reflection;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Student;
using F = IPWeb.AccountingImport.Contracts.Student.StudentInternshipInstitutionField;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class StudentInternshipInstitutionRoleTests
{
    private static readonly F[] Metrics = [F.LaborInsurance,F.InternshipInsurance,F.BothInsurances,F.NoInsurance,F.Salary,F.Scholarship,F.Allowance,F.None];
    [Fact] public void Rules_has_named_metrics_and_no_nested_target_collection() {
        var rows=Apply(Source(two:true)).Rows;Assert.Equal(2,rows.Count);
        Assert.Null(rows[0].GetType().GetProperty("Equities"));
        for(int i=0;i<Metrics.Length;i++)Assert.Equal(i,Get<int>(rows[0],Metrics[i].ToString()));
    }
    [Fact] public void Shape_materializes_flat_children_and_keeps_zero_and_parent_order() {
        var batch=new StudentInternshipInstitutionShapeTargetStage().Execute(Apply(Source(two:true)));
        var children=Get<IEnumerable>(batch,"EquityRows").Cast<object>().ToArray();Assert.Equal(2*Metrics.Length,children.Length);
        for(int i=0;i<children.Length;i++) {Assert.Equal(i/Metrics.Length,Get<int>(children[i],"ParentIndex"));Assert.Equal(i<Metrics.Length?i:0,Get<int>(children[i],"Count"));}
        Assert.Equal("UNI-0001",batch.Rows[0].UniversityKey);Assert.Equal("UNI-0022",batch.Rows[1].UniversityKey);

    }
    [Fact] public void Prepare_projects_original_tuple_order_and_each_parent_id() {
        var plan=Plan(two:true);var parents=plan.InstitutionRows;Assert.Equal(2,parents.Count);
        for(int i=0;i<plan.EquityRows.Count;i++) {var child=plan.EquityRows[i];Assert.Equal(i,child.RptSeq);Assert.Equal(parents[i/Metrics.Length].Id,child.InternshipId);Assert.Equal(i<Metrics.Length?i:0,child.Count);Assert.Equal(i%8<4?"insurance":"salary",child.Equity);Assert.Equal((i%8<4?"i":"s")+(i%4+1),child.Item);}

    }
    [Fact] public void Conversion_does_not_offer_a_public_alternate_parser() => Assert.Null(typeof(StudentInternshipInstitutionApplyBusinessRulesStage).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.StudentInternshipInstitutionValueParser"));
    [Theory] [InlineData("高教技職教育部統計處會計處","HEDB")] [InlineData("技职技職教育部","TVEDB")] [InlineData("教育部","MOE")] [InlineData("統計處會計處","STAT")] [InlineData("會計處","ACCOUNTING")]
    public void Source_modes_preserve_regex_priority(string path,string expected)=>Assert.Equal(expected,Plan(Source(path:path)).InstitutionRows[0].DataSource);
    [Theory] [InlineData("-1")] [InlineData("2147483648")] [InlineData("1.0")]
    public void Invalid_count_keeps_original_field(string raw) {
        var issue=Assert.Single(Assert.Throws<StudentInternshipInstitutionImportException>(()=>Apply(Source(metric:Metrics[0],value:raw))).Issues);Assert.Equal(("InvalidCount",23,Metrics[0].ToString()),(issue.Code,issue.SourceRowNumber,issue.Field));
    }
    [Fact] public void INT_maximum_comma_count_is_preserved()=>Assert.Equal(int.MaxValue,Plan(Source(metric:Metrics[0],value:"2,147,483,647")).EquityRows[0].Count);
    [Fact] public void Stable_identity_uses_original_trimmed_Unicode_inputs_and_not_reference_keys() {
        var a=Plan(Source(name:"  領航Ａ系  "));var b=Plan(Source(name:"領航Ａ系"));Assert.Equal("113-S21-0001-D1-088752421609-3DFD801FEC55-9CF95E85A0FD",a.InstitutionRows[0].Id);Assert.Equal(a.InstitutionRows[0].Id,b.InstitutionRows[0].Id);
    }
    [Fact] public void Numeric_failure_still_precedes_oversized_identity() {
        var source=Source(metric:Metrics[0],value:"bad",department:new string('x',30));var issue=Assert.Single(Assert.Throws<StudentInternshipInstitutionImportException>(()=>Apply(source)).Issues);Assert.Equal("InvalidCount",issue.Code);
    }
    [Fact] public void Too_long_identity_is_still_original_structured_failure() {
        var issue=Assert.Single(Assert.Throws<StudentInternshipInstitutionImportException>(()=>Apply(Source(department:new string('x',30)))).Issues);Assert.Equal(("IdentifierTooLong",23,(string?)null),(issue.Code,issue.SourceRowNumber,issue.Field));
    }
    [Fact] public void Identity_at_70_limit_is_legal_and_71_is_attributed() {
        Assert.Equal(70,Plan(Source(department:new string('x',18))).InstitutionRows[0].Id.Length);
        Assert.Equal("IdentifierTooLong",Assert.Single(Assert.Throws<StudentInternshipInstitutionImportException>(()=>Apply(Source(department:new string('x',19)))).Issues).Code);
    }
    [Fact] public void Different_industry_changes_only_business_identity_and_industry_context() {
        var s=Source();var first=Plan(s);var cells=s.Source.Rows[0].Cells.ToArray();cells[s.HeaderMap[F.Industry]]="資訊業";
        var second=Plan(s with {Source=s.Source with {Rows=[new(23,cells)]}});Assert.NotEqual(first.InstitutionRows[0].Id,second.InstitutionRows[0].Id);Assert.Equal(first.EquityRows.Select(x=>(x.Equity,x.Item,x.Count)),second.EquityRows.Select(x=>(x.Equity,x.Item,x.Count)));
    }
    [Theory] [InlineData(0)] [InlineData(1)]
    public void Each_late_offset_overflow_halts_before_first_bulk(int which) {
        var offsets=new int[2];offsets[which]=int.MaxValue;var c=new RecordingSqlDbContext(offsets);Assert.Throws<OverflowException>(()=>Persist(c,Plan(two:true)));Assert.Empty(c.BulkTables);Assert.False(c.Committed);
    }
    [Fact] public void Legal_maximum_offsets_keep_original_sql_and_links() {
        var c=new RecordingSqlDbContext(int.MaxValue-1,int.MaxValue-15);Persist(c,Plan(two:true));Assert.True(c.Committed);Assert.Equal(2,c.BulkTables.Count);
        Assert.All(c.BulkTables,t=>Assert.Equal(int.MaxValue,t.Rows[t.Rows.Count-1]["rpt_seq"]));Assert.All(c.ExecutedCommandTexts,sql=>Assert.Contains("SELECT ISNULL(MAX([rpt_seq]), -1) + 1 FROM [dbo].[SIRD_STUDENT_INTERNSHIP_",sql));
    }
    [Fact]
    public void Later_DataTable_length_failure_halts_before_first_bulk() {
        var p=Plan(two:true);p=p with {EquityRows=p.EquityRows.Select((r,i)=>i==15?r with {Item=new string('x',16)}:r).ToArray()};
        var c=new RecordingSqlDbContext(new int[2]);Assert.Throws<ArgumentException>(()=>Persist(c,p));Assert.Empty(c.BulkTables);Assert.False(c.Committed);
    }
    [Fact] public void Shape_normalizes_only_target_varchar_name_without_changing_hash_identity() {var b=new StudentInternshipInstitutionShapeTargetStage().Execute(Apply(Source(name:"領航Ａ系")));Assert.Equal("領航A系",b.Rows[0].DepartmentName);Assert.Equal("113-S21-0001-D1-088752421609-3DFD801FEC55-9CF95E85A0FD",b.Rows[0].Id);Assert.Equal("教育業",b.Rows[0].Industry);}
    [Fact] public void Query_constructor_uses_readonly_family_owned_DTO_port() {
        var ctor=Assert.Single(typeof(DapperEduSystemResolver).GetConstructors(),c=>c.GetParameters()[0].ParameterType.Name=="IStudentInternshipReferenceQueryService");var port=ctor.GetParameters()[0].ParameterType;Assert.True(port.IsInterface);Assert.Equal("IPWeb.AccountingImport.Cli.Queries",port.Namespace);var dto=port.GetMethod("GetEducationSystem")!.ReturnType;Assert.Equal(port.Namespace,dto.Namespace);Assert.True(dto.IsSealed);Assert.All(dto.GetProperties(),p=>Assert.Contains(typeof(System.Runtime.CompilerServices.IsExternalInit),p.SetMethod!.ReturnParameter.GetRequiredCustomModifiers()));
    }
    private static T Get<T>(object value,string name) {var p=value.GetType().GetProperty(name);Assert.NotNull(p);return Assert.IsAssignableFrom<T>(p.GetValue(value));}
    private static StudentInternshipInstitutionBusinessRulesResult Apply(StudentInternshipInstitutionValidatedSourceWorkbook source)=>new StudentInternshipInstitutionApplyBusinessRulesStage(new Schools(),new Systems()).Execute(source);
    private static StudentInternshipInstitutionWritePlan Plan(bool two=false)=>Plan(Source(two:two));
    private static StudentInternshipInstitutionWritePlan Plan(StudentInternshipInstitutionValidatedSourceWorkbook source)=>new StudentInternshipInstitutionPrepareWriteStage().Execute(new(new StudentInternshipInstitutionShapeTargetStage().Execute(Apply(source)),true));
    private static StudentInternshipInstitutionValidatedSourceWorkbook Source(bool two=false,F? metric=null,string? value=null,string path="高教.xlsx",string name="系1",string department="D1") {
        var fields=Enum.GetValues<F>();var cells=fields.Select(_=>"0").ToArray();void Set(F f,string v)=>cells[Array.IndexOf(fields,f)]=v;
        Set(F.Year,"113學年度");Set(F.UniversityId,"1");Set(F.DepartmentId,department);Set(F.DepartmentName,name);Set(F.EducationSystemName,"學士班");Set(F.Industry,"教育業");Set(F.InstitutionCount,"9");
        for(int i=0;i<Metrics.Length;i++)Set(Metrics[i],i.ToString());
        if(metric is not null)Set(metric.Value,value!);var rows=new List<StudentInternshipInstitutionWorksheetRow>{new(23,cells)};
        if(two){var second=cells.ToArray();second[Array.IndexOf(fields,F.UniversityId)]="22";second[Array.IndexOf(fields,F.DepartmentId)]="D2";second[Array.IndexOf(fields,F.DepartmentName)]="系2";foreach(var f in Metrics)second[Array.IndexOf(fields,f)]="0"; rows.Add(new(24,second));}
        return new(new(path,"學21",fields.Select(f=>f.ToString()).ToArray(),rows,"flat"),fields.Select((f,i)=>(f,i)).ToDictionary(x=>x.f,x=>x.i));
    }
    private sealed class Schools:IUniversityKeyResolver {public string Mode=>"Dapper";public string Resolve(string id,int row)=>"UNI-"+id;}
    private sealed class Systems:IEduSystemResolver {public ResolvedEduSystem Resolve(string name,int row)=>new("SYSDET210001","S210001",name);}
    private static void Persist(RecordingSqlDbContext c,StudentInternshipInstitutionWritePlan p)=>new SqlStudentInternshipInstitutionPersistence(new RecordingSqlDbContextFactory(c),()=>new DateTime(2026,10,2)).Commit(p,new("高教.xlsx","學21",false,"json",StudentInternshipInstitutionPersistenceTarget.Mssql));
    private sealed class RecordingSqlDbContextFactory(RecordingSqlDbContext context) : IAccountingDbContextFactory
    {
        public IAccountingDbContext Create() => context;
    }

    private sealed class RecordingSqlDbContext : IAccountingDbContext
    {
        private readonly Queue<int> _nextRptSeqValues;
        private readonly RecordingSqlDbConnection _connection;

        public RecordingSqlDbContext(params int[] nextRptSeqValues)
        {
            _nextRptSeqValues = new Queue<int>(nextRptSeqValues);
            _connection = new RecordingSqlDbConnection(this);
        }

        public IDbConnection Connection => _connection;

        public IDbTransaction? Transaction => null;

        public List<DataTable> BulkTables { get; } = [];

        public List<string> ExecutedCommandTexts { get; } = [];

        public bool Committed { get; private set; }

        public void BulkInsert(DataTable table) => BulkTables.Add(table);

        public void Commit() => Committed = true;

        public int DequeueNextRptSeq()
            => _nextRptSeqValues.Count > 0 ? _nextRptSeqValues.Dequeue() : 0;

        public void Dispose()
        {
        }
    }

    private sealed class RecordingSqlDbConnection(RecordingSqlDbContext context) : IDbConnection
    {
        [System.Diagnostics.CodeAnalysis.AllowNull] public string ConnectionString { get; set; } = string.Empty;

        public int ConnectionTimeout => 0;

        public string Database => "test";

        public ConnectionState State => ConnectionState.Open;

        public IDbTransaction BeginTransaction() => throw new NotSupportedException();

        public IDbTransaction BeginTransaction(IsolationLevel il) => throw new NotSupportedException();

        public void ChangeDatabase(string databaseName) => throw new NotSupportedException();

        public void Close()
        {
        }

        public IDbCommand CreateCommand() => new RecordingSqlDbCommand(context);

        public void Open()
        {
        }

        public void Dispose()
        {
        }
    }

    private sealed class RecordingSqlDbCommand(RecordingSqlDbContext context) : IDbCommand
    {
        [System.Diagnostics.CodeAnalysis.AllowNull] public string CommandText { get; set; } = string.Empty;

        public int CommandTimeout { get; set; }

        public CommandType CommandType { get; set; } = CommandType.Text;

        public IDbConnection? Connection { get; set; }

        public IDataParameterCollection Parameters { get; } = new RecordingSqlDataParameterCollection();

        public IDbTransaction? Transaction { get; set; }

        public UpdateRowSource UpdatedRowSource { get; set; }

        public void Cancel() => throw new NotSupportedException();

        public IDbDataParameter CreateParameter() => throw new NotSupportedException();

        public void Dispose()
        {
        }

        public int ExecuteNonQuery() => throw new NotSupportedException();

        public IDataReader ExecuteReader() => throw new NotSupportedException();

        public IDataReader ExecuteReader(CommandBehavior behavior) => throw new NotSupportedException();

        public object ExecuteScalar()
        {
            context.ExecutedCommandTexts.Add(CommandText);
            return context.DequeueNextRptSeq();
        }

        public void Prepare()
        {
        }
    }

    private sealed class RecordingSqlDataParameterCollection : List<object>, IDataParameterCollection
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
