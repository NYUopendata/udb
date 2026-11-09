using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Teacher;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class TeacherProfessionalCounselorSqlTests
{
    [LocalSqlFact]
    public void Both_sources_commit_rerun_ignore_and_conflict_preserves_existing_values()
    {
        using var db = Database();
        using var seq = new LocalSqlDatabase(); seq.CreateSequence(100);
        var service = Service(db, seq);
        var rows = Rows("HEDB").Concat(Rows("TVEDB")).ToArray();
        service.Commit(rows);
        Assert.All(rows, r => Assert.Equal("written", r.Status));
        Assert.Equal(2, db.Scalar<int>("SELECT COUNT(*) FROM SIRD_PROFESSIONAL_COUNSELOR"));
        Assert.Equal(102, seq.Scalar<int>("SELECT NOW_VALUE FROM SYS_SEQ"));
        rows = Rows("HEDB").Concat(Rows("TVEDB")).ToArray();
        service.Commit(rows);
        Assert.All(rows, r => Assert.Equal("ignored", r.Status));
        Assert.Equal(102, seq.Scalar<int>("SELECT NOW_VALUE FROM SYS_SEQ"));
        var conflict = Rows("HEDB", "99");
        service.Commit(conflict);
        Assert.Equal("rejected", conflict[0].Status);
        Assert.Contains("既有值衝突", conflict[0].Diagnostics[0].Reason);
        Assert.Equal(8, db.Scalar<int>("SELECT FULL_TIME_COUNT FROM SIRD_PROFESSIONAL_COUNSELOR WHERE DATA_SOURCE='HEDB'"));
    }

    [LocalSqlFact]
    public void Bulk_failure_rolls_back_rows_and_shared_sequence_then_retry_succeeds()
    {
        using var db = Database();
        using var seq = new LocalSqlDatabase(); seq.CreateSequence(100);
        db.Execute("ALTER TABLE SIRD_PROFESSIONAL_COUNSELOR ADD CONSTRAINT TEST_FAILURE CHECK(FULL_TIME_COUNT<>99)");
        var rows = Rows("HEDB").Concat(Rows("TVEDB", "99")).ToArray();
        Assert.Throws<SqlException>(() => Service(db, seq).Commit(rows));
        Assert.All(rows, r => Assert.Equal("not_committed", r.Status));
        Assert.Equal(0, db.Scalar<int>("SELECT COUNT(*) FROM SIRD_PROFESSIONAL_COUNSELOR"));
        Assert.Equal(100, seq.Scalar<int>("SELECT NOW_VALUE FROM SYS_SEQ"));
        Service(db, seq).Commit(Rows("HEDB"));
        Assert.Equal(1, db.Scalar<int>("SELECT COUNT(*) FROM SIRD_PROFESSIONAL_COUNSELOR"));
    }

    [LocalSqlFact]
    public void Invalid_row_is_excluded_while_valid_school_commits_and_zero_is_real_data()
    {
        using var db = Database();
        using var seq = new LocalSqlDatabase(); seq.CreateSequence(100);
        var rows = new TeacherProfessionalCounselorContractBoundary().Parse([
            new WorksheetRow(2,["115","0001","甲校","-1","2"]),
            new WorksheetRow(3,["115","0002","乙校","","NULL"])], "HEDB");
        TeacherProfessionalCounselorReferences.Resolve(rows, _ => "000000000001", (_, _) => "000000000002");
        Service(db, seq).Commit(rows);
        Assert.Equal(new[] {"rejected","written"}, rows.Select(r => r.Status));
        Assert.Equal("Y", db.Scalar<string>("SELECT HAVE_DATA FROM SIRD_PROFESSIONAL_COUNSELOR"));
        Assert.Equal(0, db.Scalar<int>("SELECT FULL_TIME_COUNT+PART_TIME_EQUIVALENT_COUNT FROM SIRD_PROFESSIONAL_COUNSELOR"));
    }

    [LocalSqlFact]
    public void Database_constraints_reject_negative_and_duplicate_keys()
    {
        using var db = Database();
        using var seq = new LocalSqlDatabase(); seq.CreateSequence(100);
        Service(db, seq).Commit(Rows("HEDB"));
        Assert.Throws<SqlException>(() => db.Execute("UPDATE SIRD_PROFESSIONAL_COUNSELOR SET PART_TIME_EQUIVALENT_COUNT=-1"));
        Assert.Throws<SqlException>(() => db.Execute("""
            INSERT SIRD_PROFESSIONAL_COUNSELOR
            SELECT PROFESSIONAL_COUNSELOR_KEY, PROFESSIONAL_COUNSELOR_SERIAL_KEY, DATA_SOURCE,
              RPT_MST_KEY,UNIVERSITY_KEY,FULL_TIME_COUNT,PART_TIME_EQUIVALENT_COUNT,HAVE_DATA,ACTIVE,
              TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY FROM SIRD_PROFESSIONAL_COUNSELOR
            """));
        Assert.Equal(1, db.Scalar<int>("SELECT COUNT(*) FROM SIRD_PROFESSIONAL_COUNSELOR"));
    }

    [LocalSqlFact]
    public void Report_view_keeps_both_sources_and_excludes_pre_publication_year()
    {
        using var db = Database();
        using var seq = new LocalSqlDatabase(); seq.CreateSequence(100);
        db.Execute("""
            CREATE TABLE SYS_RPT_MST(RPT_MST_KEY varchar(12),YEAR int,SEMESTER int,ACTIVE varchar(1));
            INSERT SYS_RPT_MST VALUES('000000000002',115,0,'Y'),('000000000003',114,0,'Y');
            CREATE TABLE SYS_B_UNIVERSITY(UNIVERSITY_KEY varchar(12),UNIVERSITY_ID varchar(12),
              UNIVERSITY_NAME nvarchar(100),UNIVERSITY_KIND varchar(12),UNIVERSITY_TYPE varchar(12));
            INSERT SYS_B_UNIVERSITY VALUES('000000000001','0001',N'測試大學','PUB','Reg');
            CREATE TABLE SSYS_COMBOBOX_LIST(DATA_ID varchar(12),DATA_TYPE varchar(30),DATA_NAME nvarchar(100));
            INSERT SSYS_COMBOBOX_LIST VALUES('PUB','BUILD_TYPE',N'公立'),('Reg','UNIVERSITY_TYPE',N'一般大學');
            """);
        db.Execute(File.ReadAllText(SqlPath("teacher-professional-counselor-view.sql")));
        var history = Rows("TVEDB")[0]; history.Target = history.Target! with { PeriodKey = "000000000003", Year = 114 };
        Service(db, seq).Commit(Rows("HEDB").Concat(Rows("TVEDB")).Append(history).ToArray());
        Assert.Equal(3, db.Scalar<int>("SELECT COUNT(*) FROM SIRD_PROFESSIONAL_COUNSELOR"));
        Assert.Equal(2, db.Scalar<int>("SELECT COUNT(*) FROM OPENDATA_SIRD_PROFESSIONAL_COUNSELOR_REPORT_VIEW"));
        Assert.Equal(6, db.Scalar<int>("SELECT SUM(PART_TIME_EQUIVALENT_COUNT) FROM OPENDATA_SIRD_PROFESSIONAL_COUNSELOR_REPORT_VIEW"));
    }

    private static ProfessionalCounselorRow[] Rows(string source, string full = "8")
    {
        var rows = new TeacherProfessionalCounselorContractBoundary().Parse([new WorksheetRow(2,["115","0001","測試大學",full,"3"])], source);
        TeacherProfessionalCounselorReferences.Resolve(rows, _ => "000000000001", (_, _) => "000000000002");
        return rows;
    }
    private static TeacherProfessionalCounselorPersistence Service(LocalSqlDatabase db, LocalSqlDatabase seq)
        => new(new SqlAccountingDbContextFactory(db.ConnectionString), DapperSysSequenceService.FromSameServerConnections(db.ConnectionString,seq.ConnectionString));
    private static LocalSqlDatabase Database()
    { var db = new LocalSqlDatabase(); db.Execute(File.ReadAllText(SqlPath("teacher-professional-counselor.sql"))); return db; }
    private static string SqlPath(string name)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName,"src/cli/sql",name))) root = root.Parent;
        return Path.Combine(root?.FullName ?? throw new InvalidOperationException("Repository SQL not found"), "src/cli/sql", name);
    }
}
