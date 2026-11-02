using System.Data;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using Microsoft.Data.SqlClient;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherResearchSponsorPersistenceTests
{
    /// <summary>每種結構漂移均須在配號或寫入前拒絕。</summary>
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
    [InlineData("amount_storage")]
    [InlineData("precision")]
    [InlineData("scale")]
    [InlineData("nullable")]
    [InlineData("required_nullable")]
    [InlineData("codepage")]
    public void Incompatible_target_is_rejected_before_allocation_or_writes(string drift)
    {
        var (adapter, context, sequence) = Adapter(drift);
        var error = Assert.Throws<AccountingImportException>(() => adapter.Commit(Plan(), Request()));
        Assert.Equal("TargetSchemaMismatch", Assert.Single(error.Issues).Code);
        sequence.DidNotReceiveWithAnyArgs().GetsysKey(default!, default!, default);
        context.DidNotReceiveWithAnyArgs().BulkInsert(default!);
        context.DidNotReceive().Commit();
        context.Received(1).Dispose();
    }

    /// <summary>合法Int32金額超過浮點精確範圍仍保持原值，identity不由client預測。</summary>
    [Fact]
    public void Compatible_target_preserves_exact_integer_amount_and_server_identity()
    {
        var (adapter, context, _) = Adapter();
        DataTable? written = null;
        context.When(x => x.BulkInsert(Arg.Any<DataTable>())).Do(x => written = x.Arg<DataTable>());
        var result = adapter.Commit(Plan(), Request());
        Assert.NotNull(written);
        Assert.Equal(16777217, written.Rows[0]["DOLLAR"]);
        Assert.Equal(0, written.Rows[0]["RPT_SEQ"]);
        Assert.Equal("000000001234", written.Rows[0]["RESEARCH_SPONSOR_KEY"]);
        Assert.Equal(1, result.CommittedRowCount);
        context.Received(1).Commit();
        context.Received(1).Dispose();
    }

    private static (SqlTeacherResearchSponsorPersistence, IAccountingDbContext, ISysSequenceService) Adapter(
        string? drift = null)
    {
        var metadata = new DataTable();
        foreach (var (name, type) in new (string, Type)[] { ("Name", typeof(string)), ("Type", typeof(string)),
            ("Length", typeof(short)), ("Precision", typeof(byte)), ("Scale", typeof(byte)),
            ("Nullable", typeof(bool)), ("Identity", typeof(bool)), ("CodePage", typeof(int)), ("Computed", typeof(bool)) })
            metadata.Columns.Add(name, type);
        string[] names = ["RPT_SEQ", "RESEARCH_SPONSOR_KEY", "RESEARCH_SPONSOR_SERIAL_KEY", "YEAR", "DATA_SOURCE",
            "UNIVERSITY_KEY", "DEPARTMENT_ID", "ISCED_ID", "DEPARTMENT_NAME", "DIRECTOR_TYPE", "DIRECTOR",
            "PROJECT_ID", "PROJECT_NAME", "SPONSOR", "DOLLAR", "HAVE_DATA", "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY"];
        int[] lengths = [4, 12, 4, 4, 24, 24, 24, 24, 300, 20, 50, 100, 1600, 12, 4, 1, 1, 19, 12, 4];
        for (var i = 0; i < names.Length; i++)
        {
            var integer = i is 0 or 2 or 3 or 14 or 19;
            var unicode = i is 4 or 5 or 6 or 7 or 8 or 12;
            metadata.Rows.Add(names[i], integer ? "int" : unicode ? "nvarchar" : "varchar", lengths[i],
                integer ? 10 : 0, 0, i is 6 or 7 or 10 or 11, i == 0, integer ? 0 : 950, false);
        }
        switch (drift)
        {
            case "identity": metadata.Rows[0]["Identity"] = false; break;
            case "extra_identity": metadata.Rows[2]["Identity"] = true; break;
            case "computed": metadata.Rows[14]["Computed"] = true; break;
            case "missing_column": metadata.Rows.RemoveAt(19); break;
            case "extra_column": metadata.Rows.Add(metadata.Rows[19].ItemArray); break;
            case "name": metadata.Rows[1]["Name"] = "WRONG"; break;
            case "order": var row = metadata.Rows[1].ItemArray; metadata.Rows.RemoveAt(1); metadata.Rows.Add(row); break;
            case "type": metadata.Rows[14]["Type"] = "real"; break;
            case "length": metadata.Rows[8]["Length"] = 298; break;
            case "amount_storage": metadata.Rows[14]["Length"] = 8; break;
            case "precision": metadata.Rows[14]["Precision"] = 9; break;
            case "scale": metadata.Rows[14]["Scale"] = 1; break;
            case "nullable": metadata.Rows[6]["Nullable"] = false; break;
            case "required_nullable": metadata.Rows[14]["Nullable"] = true; break;
            case "codepage": metadata.Rows[1]["CodePage"] = 1252; break;
        }
        var connection = Substitute.For<IDbConnection>();
        connection.State.Returns(ConnectionState.Open);
        var command = Substitute.For<IDbCommand>();
        command.Parameters.Returns(new SqlCommand().Parameters);
        command.CreateParameter().Returns(_ => new SqlParameter());
        // Support the existing partial gate as well as the full metadata gate so RED demonstrates the missing protection.
        command.ExecuteScalar().Returns(drift == "identity" ? 0 : 1);
        command.ExecuteReader(Arg.Any<CommandBehavior>()).Returns(_ =>
        {
            if (command.CommandText.Contains("JOIN sys.types")) return metadata.CreateDataReader();
            var codepages = new DataTable(); codepages.Columns.Add("CodePage", typeof(int));
            for (var i = 0; i < 15; i++) codepages.Rows.Add(drift == "codepage" ? 1252 : 950);
            return codepages.CreateDataReader();
        });
        connection.CreateCommand().Returns(command);
        var context = Substitute.For<IAccountingDbContext>(); context.Connection.Returns(connection);
        var factory = Substitute.For<IAccountingDbContextFactory>(); factory.Create().Returns(context);
        var sequence = Substitute.For<ISysSequenceService>();
        sequence.GetsysKey(context, "SEQ_RPT", 1).Returns(["000000001234"]);
        return (new(factory, sequence), context, sequence);
    }

    private static TeacherResearchSponsorWritePlan Plan() => new(false,
        [new(0,"000000000000",1,113,"HEDB","UNI","001","001","學系","A","-","-","計畫","G1",16777217,
            "Y","N","2026/10/21 00:00:00","Robot",1)], []);
    private static ImportRequest Request() => new("source.xlsx", null, false, "json", null, ReportPersistenceTarget.Mssql);
}
