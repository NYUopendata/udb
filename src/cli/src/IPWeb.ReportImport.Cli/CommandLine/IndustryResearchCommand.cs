using System.Text.Json;
using IPWeb.ReportImport.Cli.Configuration;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Research;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;

namespace IPWeb.ReportImport.Cli.CommandLine;

public static class IndustryResearchCommand
{
    public static int Run(string[] args,TextWriter output,TextWriter error)
    {
        if(args.Contains("--help"))
        {
            output.WriteLine("Usage: ipweb-import research-industry-cooperative-research-project import --file <normalized.xlsx> --manifest <manifest.json> [--sheet <name>] [--target json|mssql] [--output <artifact.json>]");
            return 0;
        }
        if(args.Length<2 || args[0]!="research-industry-cooperative-research-project" || args[1]!="import")
        { error.WriteLine("Expected research-industry-cooperative-research-project import."); return 64; }
        var values=new Dictionary<string,string?>(StringComparer.Ordinal);
        for(var i=2;i<args.Length;i++)
        {
            if(args[i]=="--dry-run") { values[args[i]]="true"; continue; }
            if(args[i] is not ("--file" or "--manifest" or "--sheet" or "--target" or "--output" or "--format") ||
               i+1>=args.Length || args[i+1].StartsWith("--",StringComparison.Ordinal))
            { error.WriteLine("Unknown option or missing option value."); return 64; }
            values[args[i]]=args[++i];
        }
        if(values.GetValueOrDefault("--format","json")!="json") return Fail("InvalidFormat","Only json summary is supported.");
        if(values.ContainsKey("--dry-run") && values.GetValueOrDefault("--target")=="mssql")
            return Fail("DryRunTargetConflict","Dry-run cannot write MSSQL.");
        var rawTarget=values.GetValueOrDefault("--target","json");
        if(rawTarget is not ("json" or "mssql")) return Fail("InvalidPersistenceTarget","Unknown persistence target.");
        var target=rawTarget=="mssql"?ReportPersistenceTarget.Mssql:ReportPersistenceTarget.Json;
        if(!PersistenceTargetPolicy.TryValidate(target,out var policy)) return Fail(policy.Code,policy.Message);
        if(!values.TryGetValue("--file",out var file)||string.IsNullOrWhiteSpace(file)) return Fail("FileRequired","Normalized workbook is required.");
        if(string.IsNullOrWhiteSpace(values.GetValueOrDefault("--manifest"))) return Fail("InvalidSourceManifest","Normalization manifest is required.");
        if(target==ReportPersistenceTarget.Json && string.IsNullOrWhiteSpace(values.GetValueOrDefault("--output"))) return Fail("MissingOutputPath","JSON requires an output path.");
        var connection=CliSettings.LoadDefault().GetConnectionString("Opendata");
        if(string.IsNullOrWhiteSpace(connection)) return Fail("UniversityLookupUnavailable","Opendata connection is required for readonly lookup.");
        var query=new DapperUniversityQueryService(new SqlConnectionFactory(connection));
        IIndustryResearchPersistence persistence=target==ReportPersistenceTarget.Json?new JsonIndustryResearchPersistence():
            new SqlIndustryResearchPersistence(new SqlAccountingDbContextFactory(connection),new DapperSysSequenceService(), new SqlReportBatchService(ReportBatchCatalog.LoadDefault()));
        var request=new ImportRequest(file,values.GetValueOrDefault("--sheet"),target==ReportPersistenceTarget.Json,"json",values.GetValueOrDefault("--manifest"),target,values.GetValueOrDefault("--output"));
        var outcome=new IndustryResearchImporter(query,persistence).Import(request);
        output.WriteLine(JsonSerializer.Serialize(outcome,new JsonSerializerOptions(JsonSerializerDefaults.Web)));
        return outcome.Success?0:2;

        int Fail(string code,string message)
        {
            output.WriteLine(JsonSerializer.Serialize(new IndustryResearchOutcome(false,IndustryResearchDataTable.TableName,0,0,[],[new(code,message,null,null)],null),new JsonSerializerOptions(JsonSerializerDefaults.Web)));
            return 2;
        }
    }
}
