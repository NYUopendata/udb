using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;
namespace IPWeb.AccountingImport.FunctionalTests;
public sealed class StudbStudentStatisticsCommandTests
{
    [Theory]
    [InlineData("", "InvalidYear")]
    [InlineData("0", "InvalidYear")]
    public void Missing_or_invalid_year_rejects_before_read(string year,string code)
    {
        var output=new StringWriter();var error=new StringWriter();
        var args=new List<string>{"student-studb-student-statistics","import","--file","missing.xlsx","--target","json","--output","x.json"};
        if(year.Length>0)args.AddRange(["--year",year]);
        Assert.Equal(2,StudbStudentStatisticsCommand.Run(args.ToArray(),output,error));
        Assert.Contains(code,output.ToString());
        Assert.Empty(JsonDocument.Parse(output.ToString()).RootElement.GetProperty("stageTraces").EnumerateArray());
    }
    [Theory]
    [InlineData("json", false, "MissingOutputPath")]
    [InlineData("mssql", true, "DryRunTargetConflict")]
    public void Persistence_policy_rejects_before_read(string target,bool dry,string code)
    {
        var output=new StringWriter();var error=new StringWriter();
        var args=new List<string>{"student-studb-student-statistics","import","--file","missing.xlsx","--year","114","--target",target};
        if(dry)args.Add("--dry-run");
        Assert.Equal(2,StudbStudentStatisticsCommand.Run(args.ToArray(),output,error));
        Assert.Contains(code,output.ToString());
        Assert.Empty(JsonDocument.Parse(output.ToString()).RootElement.GetProperty("stageTraces").EnumerateArray());
    }
}
