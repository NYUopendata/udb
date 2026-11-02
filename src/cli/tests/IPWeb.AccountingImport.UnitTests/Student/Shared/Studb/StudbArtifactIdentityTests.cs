using System.Text.Json;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class StudbArtifactIdentityTests
{
    [Theory]
    [InlineData(false,"ipweb.student.studb-suspension-status.persistence-artifact.v1")]
    [InlineData(true,"ipweb.student.studb-dropout-status.persistence-artifact.v1")]
    public void Json_artifact_identifies_correct_report_and_has_no_database_effect(bool dropout,string expected)
    {
        var dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));var output=Path.Combine(dir,"artifact.json");
        try
        {
            if(dropout)new JsonStudbDropoutPersistence().Commit(new("STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_DROP_UP_STUDENT",true,[]),new("unused.xlsx",null,113,OutputPath:output));
            else new JsonStudbSuspensionPersistence().Commit(new("STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT",true,[]),new("unused.xlsx",null,113,OutputPath:output));
            var artifact=JsonDocument.Parse(File.ReadAllText(output)).RootElement;
            Assert.Equal(expected,artifact.GetProperty("schema").GetString());Assert.False(artifact.GetProperty("persistence").GetProperty("hasDatabaseSideEffects").GetBoolean());
        }
        finally{if(Directory.Exists(dir))Directory.Delete(dir,true);}
    }
}
