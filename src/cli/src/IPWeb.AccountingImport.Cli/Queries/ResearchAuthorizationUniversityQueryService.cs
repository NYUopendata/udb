using System.Collections.Immutable;
using Dapper;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.AccountingImport.Cli.Queries;
public interface IResearchAuthorizationUniversityQueryService { ImmutableArray<ResearchAuthorizationUniversity> LoadSnapshot(); }
public sealed class DapperResearchAuthorizationUniversityQueryService(IDbConnectionFactory connectionFactory) : IResearchAuthorizationUniversityQueryService
{
 public const string SnapshotSql="SELECT UNIVERSITY_ID AS UniversityId, UNIVERSITY_KEY AS UniversityKey, UNIVERSITY_NAME AS UniversityName FROM SYS_B_UNIVERSITY";
 public ImmutableArray<ResearchAuthorizationUniversity> LoadSnapshot()
 {using var connection=connectionFactory.CreateConnection();return connection.Query<ResearchAuthorizationUniversity>(SnapshotSql).ToImmutableArray();}
}
