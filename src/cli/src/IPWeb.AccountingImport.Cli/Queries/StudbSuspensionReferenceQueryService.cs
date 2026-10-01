using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Governance;
namespace IPWeb.AccountingImport.Cli.Queries;
[DataContract("student.studb_suspension_status.educationreference")]
public sealed record StudbSuspensionEducationSystemReference(string Id);
public interface IStudbSuspensionReferenceQueryService
{
    StudbSuspensionEducationSystemReference? GetEducationSystemId(string name);
}
public sealed class DapperStudbSuspensionReferenceQueryService(IDbConnectionFactory connections) : IStudbSuspensionReferenceQueryService
{
    public StudbSuspensionEducationSystemReference? GetEducationSystemId(string name)
    {
        using var connection = connections.CreateConnection();
        var id = connection.QueryFirstOrDefault<string>("SELECT TOP 1 HEIP_EDU_SYSTEM FROM SYS_HEIP_EDU_SYSTEM WHERE HEIP_EDU_SYSTEM_NAME=@Name", new { Name = name });
        return id is null ? null : new(id.Trim());
    }
}
