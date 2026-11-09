using Dapper;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class TeacherResearchSponsorSchemaSqlTests
{
    /// <summary>不相容目標須在配號前拒絕，包括real金額、Unicode欄位與欄數漂移。</summary>
    [LocalSqlTheory]
    [InlineData("ALTER COLUMN DOLLAR real NOT NULL")]
    [InlineData("ALTER COLUMN DOLLAR bigint NOT NULL")]
    [InlineData("ALTER COLUMN DOLLAR int NULL")]
    [InlineData("ALTER COLUMN DEPARTMENT_NAME nvarchar(149) NOT NULL")]
    [InlineData("ALTER COLUMN PROJECT_NAME varchar(800) NOT NULL")]
    [InlineData("ALTER COLUMN DIRECTOR_TYPE nvarchar(20) NOT NULL")]
    [InlineData("ALTER COLUMN SPONSOR varchar(12) COLLATE Latin1_General_CI_AS NOT NULL")]
    [InlineData("DROP COLUMN PROJECT_ID")]
    [InlineData("ADD EXTRA int NULL")]
    public void Schema_drift_preserves_existing_rows_and_business_sequence(string alteration)
    {
        using var db=CreateDatabase();
        Import(db,1);
        db.Execute("ALTER TABLE dbo.SIRD_TEACHER_RESEARCH_SPONSOR "+alteration);
        var before=Snapshot(db);
        var error=Assert.Throws<AccountingImportException>(()=>Import(db,16777217));
        Assert.Equal("TargetSchemaMismatch",Assert.Single(error.Issues).Code);
        Assert.Equal(1,db.Scalar<long>("SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(before,Snapshot(db));
    }

    /// <summary>兩輪匯入保留Int32邊界、超過real精確範圍的整數與Unicode字串。</summary>
    [LocalSqlFact]
    public void Valid_schema_preserves_exact_Int32_and_Unicode_across_two_imports()
    {
        using var db=CreateDatabase();
        foreach(var _ in new[]{1,2})
            Assert.Equal(3,Import(db,16777217,int.MinValue,int.MaxValue).CommittedRowCount);
        using var connection=new SqlConnection(db.ConnectionString);
        var rows=connection.Query<(int Id,string Key,int Amount,string Name)>(
            "SELECT RPT_SEQ,RESEARCH_SPONSOR_KEY,DOLLAR,PROJECT_NAME FROM dbo.SIRD_TEACHER_RESEARCH_SPONSOR ORDER BY RPT_SEQ").ToArray();
        Assert.Equal(new[]{101,104,107,110,113,116},rows.Select(x=>x.Id));
        Assert.Equal(new[]{16777217,int.MinValue,int.MaxValue,16777217,int.MinValue,int.MaxValue},rows.Select(x=>x.Amount));
        Assert.Equal(6,rows.Select(x=>x.Key).Distinct().Count());
        Assert.All(rows,x=>Assert.Equal("研究😀",x.Name));
    }

    /// <summary>真正bulk失敗須回滾整批與序號，既存列不變，移除失敗條件後可重試。</summary>
    [LocalSqlFact]
    public void Bulk_failure_rolls_back_rows_and_sequence_then_retry_succeeds()
    {
        using var db=CreateDatabase();
        Import(db,1);
        var before=Snapshot(db);
        db.Execute("ALTER TABLE dbo.SIRD_TEACHER_RESEARCH_SPONSOR ADD CONSTRAINT CK_review_failure CHECK (DOLLAR<>16777217)");
        Assert.Throws<SqlException>(()=>Import(db,2,16777217));
        Assert.Equal(before,Snapshot(db));
        Assert.Equal(1,db.Scalar<long>("SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT'"));
        db.Execute("ALTER TABLE dbo.SIRD_TEACHER_RESEARCH_SPONSOR DROP CONSTRAINT CK_review_failure");
        Assert.Equal(2,Import(db,2,16777217).CommittedRowCount);
        Assert.Equal(3,db.Scalar<long>("SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT'"));
    }

    private static LocalSqlDatabase CreateDatabase()
    {
        var db=new LocalSqlDatabase();
        try
        {
            db.CreateSequence(0);
            // Repository ERD types, with the explicitly isolated identity overlay.
            db.Execute("""
                CREATE TABLE dbo.SIRD_TEACHER_RESEARCH_SPONSOR (
                  RPT_SEQ int IDENTITY(101,3) NOT NULL,
                  RESEARCH_SPONSOR_KEY varchar(12) NOT NULL, RESEARCH_SPONSOR_SERIAL_KEY int NOT NULL,
                  YEAR int NOT NULL, DATA_SOURCE nvarchar(12) NOT NULL, UNIVERSITY_KEY nvarchar(12) NOT NULL,
                  DEPARTMENT_ID nvarchar(12) NULL, ISCED_ID nvarchar(12) NULL, DEPARTMENT_NAME nvarchar(150) NOT NULL,
                  DIRECTOR_TYPE varchar(20) NOT NULL, DIRECTOR varchar(50) NULL, PROJECT_ID varchar(100) NULL,
                  PROJECT_NAME nvarchar(800) NOT NULL, SPONSOR varchar(12) NOT NULL, DOLLAR int NOT NULL,
                  HAVE_DATA varchar(1) NOT NULL, ACTIVE varchar(1) NOT NULL, TRX_DATE varchar(19) NOT NULL,
                  TRX_USER_KEY varchar(12) NOT NULL, TRX_USER_SERIAL_KEY int NOT NULL,
                  PRIMARY KEY (RPT_SEQ,YEAR));
                """);
            return db;
        }
        catch {db.Dispose();throw;}
    }

    private static TeacherResearchSponsorPersistenceResult Import(LocalSqlDatabase db,params int[] amounts)
        =>new SqlTeacherResearchSponsorPersistence(new SqlAccountingDbContextFactory(db.ConnectionString),new DapperSysSequenceService(database: null))
            .Commit(new(false,[..amounts.Select(amount=>new TeacherResearchSponsorDataModel(0,"000000000000",1,113,"HEDB","UNI",
                "001","001","學系","A","-","-","研究😀","G1",amount,"Y","N","2026/10/21 00:00:00","Robot",1))],[]),
                new("source.xlsx",null,false,"json",null,ReportPersistenceTarget.Mssql));
    private static string Snapshot(LocalSqlDatabase db)
        =>db.Scalar<string>("SELECT * FROM dbo.SIRD_TEACHER_RESEARCH_SPONSOR ORDER BY RPT_SEQ FOR JSON PATH,INCLUDE_NULL_VALUES");
}
