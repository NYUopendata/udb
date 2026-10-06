using System.Data;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using NSubstitute;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class IndustryResearchPersistenceTests
{
    private static readonly string[] Columns = ["RPT_SEQ", "RESEARCH_PROJECT_KEY", "RESEARCH_PROJECT_SERIAL_KEY", "DATA_SOURCE", "YEAR", "UNIVERSITY_KEY", "FUND_CATEGORY", "PROJECT_CATEGORY", "NT", "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY", "REPRESENTATIVE_UNIT"];
    [Fact]
    public void Schema_preserves_order_types_and_single_nullable_field()
    {
        using var table = IndustryResearchDataTable.Create([]);
        Assert.Equal(Columns, table.Columns.Cast<DataColumn>().Select(x => x.ColumnName));
        Assert.Equal(new[]{typeof(int),typeof(string),typeof(int),typeof(string),typeof(int),typeof(string),typeof(string),typeof(string),typeof(decimal),typeof(string),typeof(string),typeof(string),typeof(string),typeof(int),typeof(string)}, table.Columns.Cast<DataColumn>().Select(x => x.DataType));
        Assert.Equal(new[]{"REPRESENTATIVE_UNIT"}, table.Columns.Cast<DataColumn>().Where(x => x.AllowDBNull).Select(x => x.ColumnName));
        Assert.Equal(19, table.Columns["TRX_DATE"]!.MaxLength);
        Assert.Equal(100, table.Columns["REPRESENTATIVE_UNIT"]!.MaxLength);
    }

    [Fact]
    public void Schema_materializes_nullable_unit_as_database_null()
    {
        using var table = IndustryResearchDataTable.Create([new(0,"KEY",1,"HEDB",113,"UNI","T","N",-1,"Y","N","2026/10/03 00:00:00","Robot",1,null)]);
        Assert.Equal(DBNull.Value, table.Rows[0]["REPRESENTATIVE_UNIT"]);
        Assert.Equal(-1m, table.Rows[0]["NT"]);
    }

    [Fact]
    public void Adapter_keeps_identity_placeholder_independent_of_allocated_business_key()
    {
        var context = Substitute.For<IAccountingDbContext>();
        ConfigureSchema(context);
        var factory = Substitute.For<IAccountingDbContextFactory>(); factory.Create().Returns(context);
        var seq = Substitute.For<ISysSequenceService>(); seq.GetsysKey(context,"SEQ_RPT",1).Returns(["000000001234"]);
        DataTable? written = null; context.When(x => x.BulkInsert(Arg.Any<DataTable>())).Do(x => written=x.Arg<DataTable>());
        new SqlIndustryResearchPersistence(factory,seq).Commit(Plan(),Request());
        Assert.NotNull(written);
        Assert.Equal(0,written.Rows[0]["RPT_SEQ"]);
        Assert.Equal("000000001234",written.Rows[0]["RESEARCH_PROJECT_KEY"]);
        context.Received(1).Commit(); context.Received(1).Dispose();
    }

    [Fact]
    public void Json_provider_cannot_overwrite_existing_artifact()
    {
        var path=Path.GetTempFileName();
        try
        {
            File.WriteAllText(path,"preserve");
            Assert.Throws<IOException>(()=>new JsonIndustryResearchPersistence().Commit(Plan(),Request() with {Target=ReportPersistenceTarget.Json,OutputPath=path}));
            Assert.Equal("preserve",File.ReadAllText(path));
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void Failed_bulk_never_commits_and_disposes_transaction()
    {
        var context = Substitute.For<IAccountingDbContext>();
        ConfigureSchema(context);
        var factory = Substitute.For<IAccountingDbContextFactory>(); factory.Create().Returns(context);
        var seq = Substitute.For<ISysSequenceService>(); seq.GetsysKey(context,"SEQ_RPT",1).Returns(["000000001234"]);
        context.When(x => x.BulkInsert(Arg.Any<DataTable>())).Do(_ => throw new InvalidOperationException("bulk failed"));
        Assert.Throws<InvalidOperationException>(() => new SqlIndustryResearchPersistence(factory,seq).Commit(Plan(),Request()));
        context.DidNotReceive().Commit(); context.Received(1).Dispose();
    }

    /// <summary>JSON artifact creation reports prepared rows without claiming database commits.</summary>
    [Fact]
    public void Json_reports_zero_committed_rows_in_result_and_artifact()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid()+".json");
        try
        {
            var result = new JsonIndustryResearchPersistence().Commit(Plan(), Request() with { Target=ReportPersistenceTarget.Json, OutputPath=path });
            Assert.Equal(1, result.PreparedRowCount);
            Assert.Equal(0, result.CommittedRowCount);
            Assert.False(result.HasDatabaseSideEffects);
            using var json=JsonDocument.Parse(File.ReadAllText(path));
            Assert.Equal(0,json.RootElement.GetProperty("persistence").GetProperty("CommittedRowCount").GetInt32());
        }
        finally { File.Delete(path); }
    }

    /// <summary>Every incompatible metadata dimension stops before sequence allocation or bulk writes.</summary>
    [Theory]
    [InlineData("identity")]
    [InlineData("extra_identity")]
    [InlineData("computed")]
    [InlineData("missing_column")]
    [InlineData("extra_column")]
    [InlineData("name")]
    [InlineData("order")]
    [InlineData("type")]
    [InlineData("length")]
    [InlineData("precision")]
    [InlineData("scale")]
    [InlineData("nullable")]
    [InlineData("codepage")]
    public void Schema_mismatch_never_allocates_or_writes(string drift)
    {
        var context=Substitute.For<IAccountingDbContext>();
        ConfigureSchema(context,drift);
        var factory=Substitute.For<IAccountingDbContextFactory>();factory.Create().Returns(context);
        var sequence=Substitute.For<ISysSequenceService>();
        sequence.GetsysKey(context,"SEQ_RPT",1).Returns(["000000001234"]);
        var error=Assert.Throws<AccountingImportException>(()=>new SqlIndustryResearchPersistence(factory,sequence).Commit(Plan(),Request()));
        Assert.Equal("TargetSchemaMismatch",Assert.Single(error.Issues).Code);
        sequence.DidNotReceiveWithAnyArgs().GetsysKey(default!,default!,default);
        context.DidNotReceiveWithAnyArgs().BulkInsert(default!);
        context.DidNotReceive().Commit();
        context.Received(1).Dispose();
    }

    /// <summary>Preview or mismatched targets must not open a database transaction, even with a SQL adapter injected.</summary>
    [Theory]
    [InlineData(false,false,ReportPersistenceTarget.Json)]
    [InlineData(false,true,ReportPersistenceTarget.Json)]
    [InlineData(true,false,ReportPersistenceTarget.Json)]
    [InlineData(true,true,ReportPersistenceTarget.Json)]
    [InlineData(false,true,ReportPersistenceTarget.Mssql)]
    [InlineData(true,false,ReportPersistenceTarget.Mssql)]
    [InlineData(true,true,ReportPersistenceTarget.Mssql)]
    public void Preview_or_target_mismatch_is_rejected_before_context_creation(bool planPreview,bool requestPreview,ReportPersistenceTarget target)
    {
        var context=Substitute.For<IAccountingDbContext>();
        ConfigureSchema(context);
        var factory=Substitute.For<IAccountingDbContextFactory>();factory.Create().Returns(context);
        var sequence=Substitute.For<ISysSequenceService>();
        sequence.GetsysKey(context,"SEQ_RPT",1).Returns(["000000001234"]);
        var error=Assert.Throws<AccountingImportException>(()=>new SqlIndustryResearchPersistence(factory,sequence)
            .Commit(Plan() with {DryRun=planPreview},Request() with {DryRun=requestPreview,Target=target}));
        Assert.Equal("PersistenceTargetMismatch",Assert.Single(error.Issues).Code);
        factory.DidNotReceive().Create();
        sequence.DidNotReceiveWithAnyArgs().GetsysKey(default!,default!,default);
        context.DidNotReceiveWithAnyArgs().BulkInsert(default!);
        context.DidNotReceive().Commit();
    }

    private static void ConfigureSchema(IAccountingDbContext context,string? drift=null)
    {
        var metadata=new DataTable();
        foreach(var (name,type) in new (string,Type)[] {("Name",typeof(string)),("Type",typeof(string)),("Length",typeof(short)),("Precision",typeof(byte)),("Scale",typeof(byte)),("Nullable",typeof(bool)),("Identity",typeof(bool)),("CodePage",typeof(int)),("Computed",typeof(bool))})
            metadata.Columns.Add(name,type);
        int[] lengths=[4,12,4,12,4,12,12,12,9,1,1,19,12,4,100];
        for(var i=0;i<Columns.Length;i++)
        {
            var integer=i is 0 or 2 or 4 or 13;
            metadata.Rows.Add(Columns[i],integer?"int":i==8?"decimal":"varchar",lengths[i],integer?10:i==8?12:0,0,i==14,i==0,integer||i==8?0:950,false);
        }
        switch(drift)
        {
            case "identity":metadata.Rows[0]["Identity"]=false;break;
            case "extra_identity":metadata.Rows[2]["Identity"]=true;break;
            case "computed":metadata.Rows[8]["Computed"]=true;break;
            case "missing_column":metadata.Rows.RemoveAt(14);break;
            case "extra_column":metadata.Rows.Add(metadata.Rows[14].ItemArray);break;
            case "name":metadata.Rows[1]["Name"]="WRONG";break;
            case "order":var row=metadata.Rows[1].ItemArray;metadata.Rows.RemoveAt(1);metadata.Rows.Add(row);break;
            case "type":metadata.Rows[1]["Type"]="nvarchar";break;
            case "length":metadata.Rows[14]["Length"]=99;break;
            case "precision":metadata.Rows[8]["Precision"]=11;break;
            case "scale":metadata.Rows[8]["Scale"]=1;break;
            case "nullable":metadata.Rows[14]["Nullable"]=false;break;
            case "codepage":metadata.Rows[1]["CodePage"]=1252;break;
        }
        var connection=Substitute.For<IDbConnection>();
        connection.State.Returns(ConnectionState.Open);
        var command=Substitute.For<IDbCommand>();
        command.Parameters.Returns(new SqlCommand().Parameters);
        command.CreateParameter().Returns(_=>new SqlParameter());
        command.ExecuteReader(Arg.Any<CommandBehavior>()).Returns(_=>metadata.CreateDataReader());
        connection.CreateCommand().Returns(command);
        context.Connection.Returns(connection);
    }
    private static IndustryResearchWritePlan Plan() => new(false,"2026/10/03 00:00:00",[new(0,"000000000000",1,"HEDB",113,"UNI","T","N",1,"Y","N","2026/10/03 00:00:00","Robot",1,"學校")]);
    private static ImportRequest Request() => new("source.xlsx",null,false,"json",null,ReportPersistenceTarget.Mssql);
}
