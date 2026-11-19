using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SchemaMigrator(IsolatedSqlDatabase database)
{
    private static readonly string[] Scripts = [ReadScript("001-first-stage.sql"), ReadScript("002-period-and-config.sql"), ReadScript("003-config-creation-metadata.sql"), ReadScript("004-stage-creation-metadata.sql"), ReadScript("005-school-progress-evidence.sql"), ReadScript("006-period-school-roster.sql"), ReadScript("007-config-update-metadata.sql"), ReadScript("008-school-submission-history.sql"), ReadScript("009-batch-respond-journal.sql"), ReadScript("010-signature-upload-attempt.sql"), ReadScript("011-signature-submission.sql"), ReadScript("012-unlock-grant.sql"), ReadScript("013-source-change-receipt.sql"), ReadScript("014-reminder-journal.sql"), ReadScript("015-signature-replacement.sql"), ReadScript("016-signature-attachment-deletion.sql"), ReadScript("017-reminder-provider-trace.sql"), ReadScript("018-school-applicability-change.sql")];
    private static readonly string[] BusinessTables = ["SchoolApplicabilityChange", "ReminderAttempt", "ReminderRequest", "SourceChangePair", "SourceChangeReceipt", "UnlockGrant", "SignatureAttachmentDeletion", "SignatureSubmission", "SignatureUploadAttempt", "BatchRespondItem", "BatchRespondOperation", "SchoolVerification", "ReportCheck", "CheckResponseHistory", "AuditEvent", "IdempotencyRecord", "ReportConfig", "VerificationStage", "SchoolApplicabilityRevision", "SchoolApplicabilityMember", "SchoolSignatureEvidence", "PeriodSchoolRoster", "PeriodSchoolRosterRevision", "PeriodSchoolRosterMember"];

    public async Task ApplyAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        await LockAsync(connection, transaction, cancellationToken);
        var schemaExists = await ScalarAsync(connection, transaction, "SELECT COUNT(*) FROM sys.schemas WHERE name='verification'", cancellationToken);
        var currentVersion = 0;
        if (Convert.ToInt32(schemaExists) != 0)
            currentVersion = await VerifyAsync(connection, transaction, cancellationToken);
        else
            await ExecuteAsync(connection, transaction, "EXEC('CREATE SCHEMA verification')", cancellationToken);
        for (var index = currentVersion; index < Scripts.Length; index++)
        {
            await ExecuteAsync(connection, transaction, Scripts[index], cancellationToken);
            var schemaHash = await FingerprintAsync(connection, transaction, cancellationToken);
            using var insert = new SqlCommand("INSERT verification.SchemaMigration(Version,ScriptHash,SchemaHash) VALUES(@version,@script,@schema)", connection, transaction);
            insert.Parameters.Add("@version", SqlDbType.Int).Value = index + 1;
            insert.Parameters.Add("@script", SqlDbType.Char, 64).Value = Hash(Scripts[index]);
            insert.Parameters.Add("@schema", SqlDbType.Char, 64).Value = schemaHash;
            await insert.ExecuteNonQueryAsync(cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task RevertEmptyAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        await LockAsync(connection, transaction, cancellationToken);
        var currentVersion = await VerifyAsync(connection, transaction, cancellationToken);
        if (currentVersion != Scripts.Length) throw new InvalidOperationException("Apply pending forward migrations before an empty rollback.");
        // All identifiers come from this fixed manifest. Exclusive locks protect the empty checks until DROP.
        foreach (var table in BusinessTables)
            if (Convert.ToInt32(await ScalarAsync(connection, transaction,
                $"SELECT CASE WHEN EXISTS(SELECT 1 FROM verification.[{table}] WITH(TABLOCKX,HOLDLOCK)) THEN 1 ELSE 0 END", cancellationToken)) != 0)
                throw new InvalidOperationException("Rollback refused: verification business data exists. Preserve data and use a forward migration.");
        await ExecuteAsync(connection, transaction, """
            DROP TABLE verification.SchoolApplicabilityChange;
            DROP TABLE verification.ReminderAttempt;
            DROP TABLE verification.ReminderRequest;
            DROP TABLE verification.SourceChangePair;
            DROP TABLE verification.SourceChangeReceipt;
            DROP TABLE verification.UnlockGrant;
            DROP TABLE verification.SignatureAttachmentDeletion;
            DROP TABLE verification.SignatureSubmission;
            DROP TABLE verification.SignatureUploadAttempt;
            DROP TABLE verification.BatchRespondItem;
            DROP TABLE verification.BatchRespondOperation;
            ALTER TABLE verification.PeriodSchoolRoster DROP CONSTRAINT FK_Roster_CurrentRevision;
            DROP TABLE verification.PeriodSchoolRosterMember;
            DROP TABLE verification.PeriodSchoolRosterRevision;
            DROP TABLE verification.PeriodSchoolRoster;
            ALTER TABLE verification.SchoolVerification DROP CONSTRAINT FK_School_CurrentApplicability, FK_School_CurrentSignatureEvidence;
            DROP TABLE verification.SchoolApplicabilityMember;
            DROP TABLE verification.SchoolApplicabilityRevision;
            DROP TABLE verification.SchoolSignatureEvidence;
            DROP TABLE verification.ReportConfig;
            DROP TABLE verification.VerificationStage;
            ALTER TABLE verification.ReportCheck DROP CONSTRAINT FK_Check_CurrentResponse;
            DROP TABLE verification.CheckResponseHistory;
            DROP TABLE verification.ReportCheck;
            DROP TABLE verification.SchoolVerification;
            DROP TABLE verification.AuditEvent;
            DROP TABLE verification.IdempotencyRecord;
            DROP TABLE verification.SchemaMigration;
            DROP SCHEMA verification;
            """, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static async Task<int> VerifyAsync(SqlConnection connection, SqlTransaction transaction, CancellationToken cancellation)
    {
        if (Convert.ToInt32(await ScalarAsync(connection, transaction, "SELECT COUNT(*) FROM sys.tables WHERE schema_id=SCHEMA_ID('verification') AND name='SchemaMigration'", cancellation)) != 1)
            throw new InvalidOperationException("Verification schema has no trusted migration record; automatic adoption is prohibited.");
        using var command = new SqlCommand("SELECT Version,ScriptHash,SchemaHash FROM verification.SchemaMigration ORDER BY Version", connection, transaction);
        var version = 0;
        string? recordedHash = null;
        await using (var reader = await command.ExecuteReaderAsync(cancellation))
        {
            while (await reader.ReadAsync(cancellation))
            {
                if (version >= Scripts.Length || reader.GetInt32(0) != version + 1 || reader.GetString(1) != Hash(Scripts[version]))
                    throw new InvalidOperationException("Verification migration version or script hash mismatch.");
                recordedHash = reader.GetString(2);
                version++;
            }
        }
        if (version == 0 || recordedHash != await FingerprintAsync(connection, transaction, cancellation))
            throw new InvalidOperationException("Verification schema drift detected; automatic repair is prohibited.");
        return version;
    }

    private static async Task LockAsync(SqlConnection connection, SqlTransaction transaction, CancellationToken cancellation)
    {
        var result = Convert.ToInt32(await ScalarAsync(connection, transaction, """
            SET XACT_ABORT ON;
            DECLARE @result int;
            EXEC @result=sys.sp_getapplock @Resource=N'verification-schema-migration',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000;
            SELECT @result;
            """, cancellation));
        if (result < 0) throw new InvalidOperationException("Could not acquire verification schema migration lock.");
    }

    private static async Task<string> FingerprintAsync(SqlConnection connection, SqlTransaction transaction, CancellationToken cancellation)
    {
        // Data values, object ids and modification timestamps are deliberately excluded.
        string[] queries =
        [
            "SELECT name,type FROM sys.objects WHERE schema_id=SCHEMA_ID('verification') ORDER BY name,type FOR JSON PATH,INCLUDE_NULL_VALUES",
            "SELECT t.name AS [table],c.column_id,c.name,TYPE_NAME(c.user_type_id) AS [type],c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,c.collation_name,c.is_computed FROM sys.tables t JOIN sys.columns c ON c.object_id=t.object_id WHERE t.schema_id=SCHEMA_ID('verification') ORDER BY t.name,c.column_id FOR JSON PATH,INCLUDE_NULL_VALUES",
            "SELECT t.name AS [table],i.name,i.type,i.is_unique,i.is_primary_key,i.is_unique_constraint,i.is_disabled,i.filter_definition,ic.key_ordinal,ic.index_column_id,ic.is_descending_key,ic.is_included_column,c.name AS [column] FROM sys.tables t JOIN sys.indexes i ON i.object_id=t.object_id LEFT JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id LEFT JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE t.schema_id=SCHEMA_ID('verification') ORDER BY t.name,i.name,ic.index_column_id FOR JSON PATH,INCLUDE_NULL_VALUES",
            "SELECT t.name AS [table],c.name,c.definition,c.is_disabled,c.is_not_trusted FROM sys.tables t JOIN sys.check_constraints c ON c.parent_object_id=t.object_id WHERE t.schema_id=SCHEMA_ID('verification') ORDER BY t.name,c.name FOR JSON PATH,INCLUDE_NULL_VALUES",
            "SELECT t.name AS [table],d.name,d.definition FROM sys.tables t JOIN sys.default_constraints d ON d.parent_object_id=t.object_id WHERE t.schema_id=SCHEMA_ID('verification') ORDER BY t.name,d.name FOR JSON PATH,INCLUDE_NULL_VALUES",
            "SELECT t.name AS [table],fk.name,fk.is_disabled,fk.is_not_trusted,fk.delete_referential_action,fk.update_referential_action,fc.constraint_column_id,c.name AS [column],OBJECT_SCHEMA_NAME(fk.referenced_object_id) AS [referenceSchema],OBJECT_NAME(fk.referenced_object_id) AS [referenceTable],rc.name AS [referenceColumn] FROM sys.tables t JOIN sys.foreign_keys fk ON fk.parent_object_id=t.object_id JOIN sys.foreign_key_columns fc ON fc.constraint_object_id=fk.object_id JOIN sys.columns c ON c.object_id=fc.parent_object_id AND c.column_id=fc.parent_column_id JOIN sys.columns rc ON rc.object_id=fc.referenced_object_id AND rc.column_id=fc.referenced_column_id WHERE t.schema_id=SCHEMA_ID('verification') ORDER BY t.name,fk.name,fc.constraint_column_id FOR JSON PATH,INCLUDE_NULL_VALUES",
            "SELECT o.name,m.definition FROM sys.objects o JOIN sys.sql_modules m ON m.object_id=o.object_id WHERE o.schema_id=SCHEMA_ID('verification') ORDER BY o.name FOR JSON PATH,INCLUDE_NULL_VALUES"
        ];
        var content = new StringBuilder();
        foreach (var query in queries)
        {
            // FOR JSON can return multiple rows for a large document: never hash only ExecuteScalar's first chunk.
            using var command = new SqlCommand(query, connection, transaction);
            await using var reader = await command.ExecuteReaderAsync(cancellation);
            while (await reader.ReadAsync(cancellation)) content.Append(reader.GetString(0));
            content.Append('\n');
        }
        return Hash(content.ToString());
    }

    private static async Task<object?> ScalarAsync(SqlConnection connection, SqlTransaction transaction, string sql, CancellationToken cancellation)
    {
        using var command = new SqlCommand(sql, connection, transaction);
        return await command.ExecuteScalarAsync(cancellation);
    }

    private static async Task ExecuteAsync(SqlConnection connection, SqlTransaction transaction, string sql, CancellationToken cancellation)
    {
        using var command = new SqlCommand(sql, connection, transaction);
        await command.ExecuteNonQueryAsync(cancellation);
    }

    private static string ReadScript(string name)
    {
        using var stream = typeof(SchemaMigrator).Assembly.GetManifestResourceStream("IP.Verification.Infrastructure.Migrations." + name)
            ?? throw new InvalidOperationException("Embedded migration is missing.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
