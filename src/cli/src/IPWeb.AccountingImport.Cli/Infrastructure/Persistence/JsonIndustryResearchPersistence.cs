using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonIndustryResearchPersistence : IIndustryResearchPersistence
{
    public IndustryResearchPersistenceResult Commit(IndustryResearchWritePlan plan,ImportRequest request)
    {
        if(string.IsNullOrWhiteSpace(request.OutputPath))
            throw new AccountingImportException([new("MissingOutputPath","JSON output path is required.",null,null)]);
        var path=Path.GetFullPath(request.OutputPath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var result=new IndustryResearchPersistenceResult("json",IndustryResearchDataTable.TableName,plan.Rows.Count,plan.Rows.Count,path,false);
        using var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None);
        JsonSerializer.Serialize(stream,new {schema="ipweb.research.industry-cooperative-research-project.persistence-artifact.v1",persistence=result,writePlan=plan},new JsonSerializerOptions {WriteIndented=true});
        return result;
    }
}
