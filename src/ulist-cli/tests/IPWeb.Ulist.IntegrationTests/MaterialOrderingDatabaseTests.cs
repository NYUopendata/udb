using System.Data;
using System.Globalization;
using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

public sealed class MaterialOrderingDatabaseTests : IAsyncLifetime
{
    private readonly MaterialDatabaseTests fixture=new();
    private string connection="";
    public async Task InitializeAsync()
    {await fixture.InitializeAsync();connection=await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);}
    public Task DisposeAsync()=>fixture.DisposeAsync();
    private static readonly string[] SortColumns=["UNIVERSITY_ID","UKIND","UTYPE","DEPARTMENT_ID","DEPARTMENT_NAME","REGULAR","TRANSFER","RANKNO","TEACHER_NAME"];
    private async Task<MaterialPlan> Plan()=>new TeacherMaterialPlanner(new ImportStorageContract()).Build(
        await new SqlMaterialQueryService(connection).ReadAsync(new(new(114,1,"third","batch-a"),"TVEDB")),
        SqlMaterialQueryService.RulesHash,DateTimeOffset.UnixEpoch);

    private static string Signature(IReadOnlyDictionary<string,string> row,IEnumerable<string> columns)
        =>JsonSerializer.Serialize(columns.Select(c=>row[c]));
    private async Task<MaterialPlan> VerifyOriginalOrder()
    {
        // This oracle was extracted from FrmTeacherQuery, not generated from the new query.
        var lines=await File.ReadAllLinesAsync(Path.Combine(AppContext.BaseDirectory,"Fixtures","teacher-material.sql"));
        Assert.Single(lines,l=>l.StartsWith("DECLARE @batch ",StringComparison.Ordinal));
        var sql=string.Join('\n',lines.Where(l=>!l.StartsWith("DECLARE @batch ",StringComparison.Ordinal)));
        Assert.DoesNotContain("%s",sql);
        var expected=new List<IReadOnlyDictionary<string,string>>();
        await using(var c=await ContainerDatabaseTests.OpenAsync())
        await using(var q=new SqlCommand(sql,c))
        {
            q.Parameters.Add("@batch",SqlDbType.NVarChar,128).Value="batch-a";
            q.Parameters.Add("@year",SqlDbType.Int).Value=114;
            q.Parameters.Add("@section",SqlDbType.VarChar,6).Value="THIRD";
            await using var r=await q.ExecuteReaderAsync();
            while(await r.ReadAsync())expected.Add(TeacherMaterialPlanner.TextColumns.ToDictionary(column=>column,
                column=>r.IsDBNull(r.GetOrdinal(column))?"":Convert.ToString(r[column],CultureInfo.InvariantCulture)!));
        }
        var plan=await Plan();
        var actual=plan.Candidates.Select(candidate=>(IReadOnlyDictionary<string,string>)TeacherMaterialPlanner.TextColumns.ToDictionary(
            column=>column,column=>Convert.ToString(candidate.Values[column],CultureInfo.InvariantCulture)!)).ToArray();
        Assert.Equal(4,expected.Count);Assert.Equal(expected.Count,actual.Length);
        Assert.Equal(expected.Select(r=>Signature(r,SortColumns)),actual.Select(r=>Signature(r,SortColumns)));
        // Legacy has no tie-breaker beyond these nine columns: compare full rows as a multiset within a tied group.
        foreach(var group in expected.GroupBy(r=>Signature(r,SortColumns)))
            Assert.Equal(group.Select(r=>Signature(r,TeacherMaterialPlanner.TextColumns)).Order(StringComparer.Ordinal),
                actual.Where(r=>Signature(r,SortColumns)==group.Key).Select(r=>Signature(r,TeacherMaterialPlanner.TextColumns)).Order(StringComparer.Ordinal));
        return plan;
    }

    [Fact]
    [Trait("CaseId","M02")]
    public async Task LegacyBusinessOrderingAndChineseNamesArePreservedWithoutMergingEqualSortKeys()
    {
        await using var c=await ContainerDatabaseTests.OpenAsync();
        var keys=new List<string>();
        await using(var q=new SqlCommand("SELECT t.TEACHER_KEY FROM dbo.SYS_B_TEACHER t JOIN dbo.SYS_B_DEP_TEA d ON d.TEACHER_KEY=t.TEACHER_KEY WHERE t.TEACHER_TYPE='Teacher' ORDER BY t.TEACHER_KEY",c))
        await using(var r=await q.ExecuteReaderAsync())while(await r.ReadAsync())keys.Add(r.GetString(0));
        Assert.Equal(2,keys.Count);
        await using(var q=new SqlCommand("""
            UPDATE dbo.SSYS_COMBOBOX_LIST SET DATA_ID='2' WHERE DATA_TYPE='RANK';
            INSERT dbo.SSYS_COMBOBOX_LIST(COMBOBOX_KEY,COMBOBOX_SERIAL_KEY,DATA_TYPE,DATA_ID,DATA_NAME,SORTING_CODE,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES('rank-other',1,'RANK','10',N'副教授',10,'Y','2026/11/03 00:00:00','fixture',1);
            UPDATE dbo.SYS_B_TEACHER SET RANK=CASE WHEN TEACHER_KEY=@first THEN N'教授' ELSE N'副教授' END,
                TEACHER_NAME=CASE WHEN TEACHER_KEY=@first THEN N'A' ELSE N'Z' END WHERE TEACHER_KEY IN (@first,@second);
            """,c))
        {
            q.Parameters.Add("@first",SqlDbType.NVarChar,12).Value=keys[0];q.Parameters.Add("@second",SqlDbType.NVarChar,12).Value=keys[1];
            await q.ExecuteNonQueryAsync();
        }
        var ranked=await VerifyOriginalOrder();
        var department=ranked.Candidates.Where(r=>Equals(r.Values["DEPARTMENT_ID"],"0113")).ToArray();
        Assert.Equal(new[]{"10","2"},department.Select(r=>r.Values["RANKNO"]));
        Assert.Equal(new[]{keys[1],keys[0]},department.Select(r=>r.Values["TEACHER_KEY"]));

        await using(var q=new SqlCommand("UPDATE dbo.SYS_B_TEACHER SET RANK=N'教授',TEACHER_NAME=CASE WHEN TEACHER_KEY=@first THEN N'林甲' ELSE N'陳甲' END WHERE TEACHER_KEY IN (@first,@second)",c))
        {
            q.Parameters.Add("@first",SqlDbType.NVarChar,12).Value=keys[0];q.Parameters.Add("@second",SqlDbType.NVarChar,12).Value=keys[1];
            await q.ExecuteNonQueryAsync();
        }
        await VerifyOriginalOrder();
        await using(var q=new SqlCommand("UPDATE t SET TEACHER_NAME=N'同名教師' FROM dbo.SYS_B_TEACHER t JOIN dbo.SYS_B_DEP_TEA d ON d.TEACHER_KEY=t.TEACHER_KEY WHERE t.TEACHER_TYPE='Teacher'",c))
            await q.ExecuteNonQueryAsync();
        var tied=await VerifyOriginalOrder();
        var same=tied.Candidates.Where(r=>Equals(r.Values["TEACHER_NAME"],"同名教師")).ToArray();
        Assert.Equal(2,same.Length);Assert.Equal(2,same.Select(r=>r.Key).Distinct().Count());
        Assert.Equal(keys.Order(StringComparer.Ordinal),same.Select(r=>(string)r.Values["TEACHER_KEY"]!).Order(StringComparer.Ordinal));
        Assert.Equal(tied.Candidates.Select(r=>r.Key),(await Plan()).Candidates.Select(r=>r.Key));
    }
}
