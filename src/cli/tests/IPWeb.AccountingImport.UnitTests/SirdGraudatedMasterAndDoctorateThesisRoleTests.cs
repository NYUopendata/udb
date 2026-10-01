using System.Collections;
using System.Data;
using System.Reflection;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Student;
using F = IPWeb.AccountingImport.Contracts.Student.SirdGraudatedMasterAndDoctorateThesisField;

namespace IPWeb.AccountingImport.UnitTests;
public sealed class SirdGraudatedMasterAndDoctorateThesisRoleTests
{
    private static readonly F[] Metrics = [F.GraudatedCount,F.AcademicResearchEthicsEducationA1,F.AcademicResearchEthicsEducationA2,F.AcademicResearchEthicsEducationA3,F.AcademicResearchEthicsEducationB,F.ThesisC1,F.ThesisC2,F.ThesisC3,F.ThesisD,F.ExaminationCommitteeE,F.ExaminationCommitteeF,F.ExaminationCommitteeG,F.ExaminationCommitteeH];
    private static readonly string[] Items = ["A","A1","A2","A3","B","C1","C2","C3","D","E","F","G","H"];
    private static readonly string[] Types = ["GraudatedCount","AcademicResearchEthicsEducation","AcademicResearchEthicsEducation","AcademicResearchEthicsEducation","AcademicResearchEthicsEducation","Thesis","Thesis","Thesis","Thesis","ExaminationCommittee","ExaminationCommittee","ExaminationCommittee","ExaminationCommittee"];
    private static readonly decimal[] Values = [13m,1m,0m,2m,3m,4m,5m,6m,7m,8m,9m,10m,11m];

    [Fact] public void Rules_retains_source_grain_and_named_metrics_without_target_discriminators()
    {
        var result=Apply(Source(two:true));Assert.Equal(2,result.Rows.Count);
        var row=result.Rows[0];Assert.Null(row.GetType().GetProperty("Details"));
        foreach(var field in Metrics) Assert.Equal(Values[Array.IndexOf(Metrics,field)],Get<decimal>(row,field.ToString()));
        Assert.Null(row.GetType().GetProperty("DataType"));Assert.Null(row.GetType().GetProperty("DataItem"));
    }
    [Fact] public void Shape_materializes_thirteen_ordered_zero_preserving_details_for_each_parent()
    {
        var batch=new SirdGraudatedMasterAndDoctorateThesisShapeTargetStage().Execute(Apply(Source(two:true)));
        Assert.Equal(2,batch.Rows.Count);var details=Get<IEnumerable>(batch,"DetailRows").Cast<object>().ToArray();Assert.Equal(26,details.Length);
        for(int i=0;i<details.Length;i++) {
            Assert.Equal(i/13,Get<int>(details[i],"ParentIndex"));Assert.Equal(Types[i%13],Get<string>(details[i],"DataType"));
            Assert.Equal(Items[i%13],Get<string>(details[i],"DataItem"));Assert.Equal(i<13?Values[i]:0m,Get<decimal>(details[i],"Value"));
        }
        Assert.Equal("UNI-0001",batch.Rows[0].UniversityKey);Assert.Equal("UNI-0022",batch.Rows[1].UniversityKey);
        Assert.Equal("D1",batch.Rows[0].DepartmentId);Assert.Equal("D2",batch.Rows[1].DepartmentId);
    }
    [Fact] public void Prepare_keeps_order_values_and_substitutes_each_parent_placeholder_once()
    {
        var plan=Plan(two:true);Assert.Equal(2,plan.MasterRows.Count);Assert.Equal(26,plan.DetailRows.Count);
        for(int i=0;i<26;i++) {
            Assert.Equal(i,plan.DetailRows[i].RptSeq);Assert.Equal(plan.MasterRows[i/13].TemporaryMasterKey,plan.DetailRows[i].TemporaryMasterKey);
            Assert.Equal((Types[i%13],Items[i%13],i<13?Values[i]:0m),(plan.DetailRows[i].DataType,plan.DetailRows[i].DataItem,plan.DetailRows[i].Value));
        }
    }
    [Fact] public void Report_conversion_has_no_public_alternate_parser_entry()
        => Assert.Null(typeof(SirdGraudatedMasterAndDoctorateThesisApplyBusinessRulesStage).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.SirdGraudatedMasterAndDoctorateThesisValueParser"));
    [Fact] public void Reference_adapter_is_owned_by_Queries_and_returns_readonly_DTO()
    {
        var ctor=Assert.Single(typeof(DapperSirdGraudatedMasterAndDoctorateThesisEduSystemResolver).GetConstructors(),c=>c.GetParameters()[0].ParameterType.Name=="ISirdGraudatedMasterAndDoctorateThesisReferenceQueryService");
        var port=ctor.GetParameters()[0].ParameterType;Assert.True(port.IsInterface);Assert.Equal("IPWeb.AccountingImport.Cli.Queries",port.Namespace);
        var dto=port.GetMethod("GetEducationSystem")!.ReturnType;Assert.Equal(port.Namespace,dto.Namespace);Assert.True(dto.IsSealed);
        Assert.All(dto.GetProperties(),property=>Assert.Contains(typeof(System.Runtime.CompilerServices.IsExternalInit),property.SetMethod!.ReturnParameter.GetRequiredCustomModifiers()));
    }

    [Theory] [InlineData("9999999.999")] [InlineData("9999999.9994")]
    public void Metric_preserves_legal_SQL_capacity_after_original_rounding(string raw)
    {
        var row=Plan(Source(metric:F.GraudatedCount,value:raw)).DetailRows[0];Assert.Equal(9999999.999m,row.Value);
    }
    [Theory] [InlineData("9999999.9995")] [InlineData("10000000")] [InlineData("79228162514264337593543950335")]
    public void Metric_capacity_failure_remains_row_and_field_attributed(string raw)
    {
        var issue=Assert.Single(Assert.Throws<SirdGraudatedMasterAndDoctorateThesisImportException>(()=>Apply(Source(metric:F.GraudatedCount,value:raw))).Issues);
        Assert.Equal(("InvalidMetricValue",23,"GraudatedCount"),(issue.Code,issue.SourceRowNumber,issue.Field));
    }
    [Fact] public void Late_percentage_multiply_overflow_is_structured_and_source_attributed()
    {
        var issue=Assert.Single(Assert.Throws<SirdGraudatedMasterAndDoctorateThesisImportException>(()=>Apply(Source(metric:F.ExaminationCommitteeH,value:"79228162514264337593543950335"))).Issues);
        Assert.Equal(("InvalidMetricValue",23,"ExaminationCommitteeH"),(issue.Code,issue.SourceRowNumber,issue.Field));
    }
    [Theory] [InlineData(F.AcademicResearchEthicsEducationB)] [InlineData(F.ThesisD)] [InlineData(F.ExaminationCommitteeH)]
    public void Each_percentage_keeps_fraction_scientific_literal_blank_and_above_100(F field)
    {
        foreach(var (raw,value) in new (string,decimal)[]{("0.25",25m),("3.85E-2",3.85m),("33.33%",33.33m),("",0m),("200%",200m)}) {
            var row=Plan(Source(metric:field,value:raw)).DetailRows[Array.IndexOf(Metrics,field)];Assert.Equal(value,row.Value);
        }
    }
    [Fact] public void Legacy_subtotal_console_warning_does_not_reject_valid_metrics()
        => Assert.Equal(14,Plan().MasterRows.Count+Plan().DetailRows.Count);
    [Fact] public void Missing_school_precedes_invalid_late_numeric()
    {
        var issue=Assert.Single(Assert.Throws<SirdGraudatedMasterAndDoctorateThesisImportException>(()=>new SirdGraudatedMasterAndDoctorateThesisApplyBusinessRulesStage(new Schools(true),new Systems()).Execute(Source(metric:F.ExaminationCommitteeH,value:"bad"))).Issues);
        Assert.Equal(("UniversityLookupNotFound",23,"UniversityId"),(issue.Code,issue.SourceRowNumber,issue.Field));
    }
    [Theory] [InlineData("/tmp/高教/校庫/source.xlsx","HEDB")] [InlineData("/tmp/技職/技專/source.xlsx","TVEDB")]
    public void Source_priority_and_blanks_keep_original_behavior(string path,string expected)
    {
        var plan=Plan(Source(path:path));Assert.Equal(expected,plan.MasterRows[0].DataSource);Assert.Equal("-",plan.MasterRows[0].Grouping);
    }
    [Theory] [InlineData(true)] [InlineData(false)]
    public void Either_late_offset_overflow_halts_before_any_bulk(bool master)
    {
        var context=new RecordingSqlDbContext(master?int.MaxValue:0,master?0:int.MaxValue);
        Assert.Throws<OverflowException>(()=>Persist(context,Plan(two:true)));
        Assert.Empty(context.BulkTables);Assert.False(context.Committed);
    }
    [Fact] public void Legal_maximum_offset_and_interleaved_keys_preserve_parent_association()
    {
        var context=new RecordingSqlDbContext(int.MaxValue-1,int.MaxValue-25);Persist(context,Plan(two:true));
        Assert.True(context.Committed);Assert.Equal(int.MaxValue,context.BulkTables[0].Rows[1]["RptSeq"]);Assert.Equal(int.MaxValue,context.BulkTables[1].Rows[25]["RptSeq"]);
        Assert.Equal("000000000001",context.BulkTables[0].Rows[0]["GraudatedThesisMasterKey"]);Assert.Equal("00000000000F",context.BulkTables[0].Rows[1]["GraudatedThesisMasterKey"]);
        for(int i=0;i<26;i++) Assert.Equal(context.BulkTables[0].Rows[i/13]["GraudatedThesisMasterKey"],context.BulkTables[1].Rows[i]["GraudatedThesisMasterKey"]);
    }
    [Fact] public void Detail_technical_materialization_finishes_before_any_bulk()
    {
        var plan=Plan();plan=plan with {DetailRows=plan.DetailRows.Select((r,i)=>i==12?r with {DataItem=new string('x',51)}:r).ToArray()};
        var context=new RecordingSqlDbContext(0,0);Assert.Throws<ArgumentException>(()=>Persist(context,plan));Assert.Empty(context.BulkTables);Assert.False(context.Committed);
    }

    private static T Get<T>(object value,string name) {
        var property=value.GetType().GetProperty(name);Assert.NotNull(property);return Assert.IsAssignableFrom<T>(property.GetValue(value));
    }
    private static SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult Apply(SirdGraudatedMasterAndDoctorateThesisValidatedSourceWorkbook input)
        => new SirdGraudatedMasterAndDoctorateThesisApplyBusinessRulesStage(new Schools(),new Systems()).Execute(input);
    private static SirdGraudatedMasterAndDoctorateThesisWritePlan Plan(bool two=false) => Plan(Source(two:two));
    private static SirdGraudatedMasterAndDoctorateThesisWritePlan Plan(SirdGraudatedMasterAndDoctorateThesisValidatedSourceWorkbook source)
        => new SirdGraudatedMasterAndDoctorateThesisPrepareWriteStage().Execute(new(new SirdGraudatedMasterAndDoctorateThesisShapeTargetStage().Execute(Apply(source)),true));
    private static SirdGraudatedMasterAndDoctorateThesisValidatedSourceWorkbook Source(bool two=false,F? metric=null,string? value=null,string path="/tmp/高教/source.xlsx") {
        var fields=Enum.GetValues<F>();var cells=fields.Select(_=>"0").ToArray();
        void Set(F f,string v)=>cells[Array.IndexOf(fields,f)]=v;
        Set(F.Year,"113");Set(F.UniversityId,"1");Set(F.CollegeName,"院");Set(F.DepartmentId,"D1");Set(F.DepartmentName,"系1");Set(F.EducationSystemCode,"RD1");Set(F.EducationSystemName,"博士班");Set(F.Grouping,"");
        string[] literals=["13","1","0","2","0.03","4","5","6","7%","8","9","10","11%"];
        for(int i=0;i<Metrics.Length;i++)Set(Metrics[i],literals[i]);if(metric is not null)Set(metric.Value,value!);
        var rows=new List<SirdGraudatedMasterAndDoctorateThesisWorksheetRow>{new(23,cells)};
        if(two) {var second=cells.ToArray();second[Array.IndexOf(fields,F.UniversityId)]="22";second[Array.IndexOf(fields,F.DepartmentId)]="D2";second[Array.IndexOf(fields,F.DepartmentName)]="系2";foreach(var f in Metrics)second[Array.IndexOf(fields,f)]="0";rows.Add(new(24,second));}
        return new(new(path,"學20-3",fields.Select(f=>f.ToString()).ToArray(),rows,"flat"),fields.Select((f,i)=>(f,i)).ToDictionary(x=>x.f,x=>x.i));
    }
    private sealed class Schools(bool missing=false):IUniversityKeyResolver {public string Mode=>"Dapper";public string Resolve(string id,int row)=>missing?"":"UNI-"+id;}
    private sealed class Systems:ISirdGraudatedMasterAndDoctorateThesisEduSystemResolver {public string Mode=>"Dapper";public ResolvedEduSystem Resolve(string? code,string name,int row)=>new("SYSDET240001","RD1","博士班");}
    private static void Persist(RecordingSqlDbContext context,SirdGraudatedMasterAndDoctorateThesisWritePlan plan)
        => new SqlSirdGraudatedMasterAndDoctorateThesisPersistence(new RecordingSqlDbContextFactory(context),new StubSqlSysSequenceService(),()=>new DateTime(2026,10,2,0,0,0)).Commit(plan,new("/tmp/高教/input.xlsx","學20-3",false,"json",SirdGraudatedMasterAndDoctorateThesisPersistenceTarget.Mssql));
    private sealed class StubSqlSysSequenceService : ISysSequenceService
    {
        public string[] GetsysKey(IAccountingDbContext context, string seqId, int count)
            => Enumerable.Range(1, count).Select(LegacySysSequenceKey.Format).ToArray();
    }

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
