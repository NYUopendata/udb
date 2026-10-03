using System.Data;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using NSubstitute;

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
        var factory = Substitute.For<IAccountingDbContextFactory>(); factory.Create().Returns(context);
        var seq = Substitute.For<ISysSequenceService>(); seq.GetsysKey(context,"SEQ_RPT",1).Returns(["000000001234"]);
        context.When(x => x.BulkInsert(Arg.Any<DataTable>())).Do(_ => throw new InvalidOperationException("bulk failed"));
        Assert.Throws<InvalidOperationException>(() => new SqlIndustryResearchPersistence(factory,seq).Commit(Plan(),Request()));
        context.DidNotReceive().Commit(); context.Received(1).Dispose();
    }
    private static IndustryResearchWritePlan Plan() => new(false,"2026/10/03 00:00:00",[new(0,"000000000000",1,"HEDB",113,"UNI","T","N",1,"Y","N","2026/10/03 00:00:00","Robot",1,"學校")]);
    private static ImportRequest Request() => new("source.xlsx",null,false,"json",null,ReportPersistenceTarget.Mssql);
}
