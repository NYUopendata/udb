using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlUnlockGrantReadRepository(IsolatedSqlDatabase database) : IUnlockGrantReadRepository
{
    public async Task<UnlockGrantReadSnapshot?> ReadAsync(string schoolName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationResourceName.TryParse(schoolName, out var school) || school!.School is null || school.Check is not null)
            throw new ArgumentException("A canonical school name is required.");
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            var stage = await SqlReportCheckReadRepository.Stage(c, t, school.Period, cancellationToken);
            long requirement; bool? submitted; Guid? evidence;
            using (var root = new SqlCommand("""
                SELECT RequirementRevision,HasSubmittedSignature,CurrentSignatureEvidenceId
                FROM verification.SchoolVerification WITH(HOLDLOCK) WHERE PeriodId=@period AND SchoolId=@school
                """, c, t))
            {
                root.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
                root.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
                await using var row = await root.ExecuteReaderAsync(cancellationToken);
                if (!await row.ReadAsync(cancellationToken)) return null;
                requirement = row.GetInt64(0); submitted = row.IsDBNull(1) ? null : row.GetBoolean(1);
                evidence = row.IsDBNull(2) ? null : row.GetGuid(2);
            }
            var grants = new List<UnlockGrantReadFact>();
            using (var query = new SqlCommand("""
                SELECT GrantId,Scope,CheckId,Reason,Version,CreatedAtUtc,ConsumedSubmissionId,ConsumedAtUtc,
                       ActorIssuer,ActorSubject,LegacyUserKey
                FROM verification.UnlockGrant WITH(HOLDLOCK)
                WHERE PeriodId=@period AND SchoolId=@school ORDER BY GrantId
                """, c, t))
            {
                query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
                query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
                await using var rows = await query.ExecuteReaderAsync(cancellationToken);
                while (await rows.ReadAsync(cancellationToken))
                {
                    var id = rows.GetGuid(0);
                    grants.Add(new(schoolName + "/unlockGrants/" + id.ToString("N"), rows.GetString(1),
                        rows.IsDBNull(2) ? null : schoolName + "/reportChecks/" + rows.GetString(2), rows.GetString(3),
                        SqlReportCheckReadRepository.ETag((byte[])rows[4]), SqlReportCheckReadRepository.Utc(rows.GetDateTime(5)),
                        rows.IsDBNull(6) ? null : rows.GetGuid(6),
                        rows.IsDBNull(7) ? null : SqlReportCheckReadRepository.Utc(rows.GetDateTime(7)),
                        new(rows.GetString(8), rows.GetGuid(9), rows.GetString(10))));
                }
            }
            var pending = grants.Where(x => x.ConsumedSubmissionId is null).ToArray();
            Guid? current = null;
            if (pending.Length == 1 && submitted is true && evidence is { } currentEvidence)
                current = await SqlPreUploadCheckRepository.ActiveGrant(c, t, school, requirement, currentEvidence, cancellationToken);
            var valid = requirement > 0 && (grants.Count == 0 || submitted is true)
                && pending.Length <= 1 && (pending.Length == 0 || current is not null
                && pending[0].Name == schoolName + "/unlockGrants/" + current.Value.ToString("N"));
            using var time = new SqlCommand("SELECT SYSUTCDATETIME()", c, t);
            var observed = SqlReportCheckReadRepository.Utc((DateTime)(await time.ExecuteScalarAsync(cancellationToken))!);
            await t.CommitAsync(cancellationToken);
            return new(schoolName, observed, stage, valid, current, grants.AsReadOnly());
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

}
