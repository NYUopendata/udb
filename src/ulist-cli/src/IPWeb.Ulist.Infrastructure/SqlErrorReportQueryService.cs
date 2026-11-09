using System.Data;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Domain.Rules;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.Infrastructure;

/// <summary>一次批次SELECT取得指定匯入批次的行政錯誤快照；不寫資料、不重測網址。</summary>
public sealed class SqlErrorReportQueryService(string connectionString) : IErrorReportQueryService
{
    private static string Resource(string name)
    {
        using var stream = typeof(SqlErrorReportQueryService).Assembly.GetManifestResourceStream("ErrorReportSql." + name + ".sql")!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd().Replace("/*URL_CHECK_MESSAGES*/", UrlCheckMessageList, StringComparison.Ordinal);
    }
    // Compile-time rule constants, not user input; quotes are still escaped.
    internal static readonly string UrlCheckMessageList = string.Join(",",
        UrlMustBeReachable.CheckMessages.Select(m => "N'" + m.Replace("'", "''", StringComparison.Ordinal) + "'"));
    private static string Sql(bool effectiveExpertise) => """
        SELECT INPUT_FINGERPRINT,REPORT_ARCHIVE,ARCHIVE_SHA256 FROM dbo.ULIST_IMPORT_BATCH
        WHERE BATCH_ID=@batch AND [YEAR]=@year AND SEMESTER=@semester AND SECTION=@section;
        SELECT DISTINCT R.PROVIDER,CASE WHEN S.BATCH_ID=@batch THEN 1 ELSE 0 END AS IsSelected
        FROM dbo.ULIST_IMPORT_SOURCE_RESULT R LEFT JOIN dbo.ULIST_IMPORT_SELECTION S
          ON S.PROVIDER=R.PROVIDER AND S.[YEAR]=@year AND S.SEMESTER=@semester AND S.SECTION=@section
        WHERE R.BATCH_ID=@batch AND (@source='all' OR R.PROVIDER=@source) ORDER BY R.PROVIDER;
        """ + Resource("Scope") + """
        SELECT UNIVERSITY_KEY,__PROVIDER,CUSTOMIEZ_UNIVERSITY_ID,UNIVERSITY_ID,UNIVERSITY_NAME,UNIVERSITY_TYPE
        FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_ID,UNIVERSITY_KEY;
        SELECT SOURCE_ROW_ID,PROVIDER,SOURCE_ID,SOURCE_SHEET,SOURCE_ROW,STANDARD_SHEET,STANDARD_ROW,DISPOSITION
        FROM dbo.ULIST_IMPORT_SOURCE_RESULT WHERE BATCH_ID=@batch AND (@source='all' OR PROVIDER=@source) ORDER BY SOURCE_ROW_ID;
        SELECT I.SOURCE_ROW_ID,CODE,COLUMN_NAME,MESSAGE,I.DISPOSITION,LEGACY_TABLE,LEGACY_FORM,LEGACY_KIND,CHECK_ID,REPORT_ELIGIBILITY
        FROM dbo.ULIST_IMPORT_ISSUE I JOIN dbo.ULIST_IMPORT_SOURCE_RESULT S ON S.BATCH_ID=I.BATCH_ID AND S.SOURCE_ROW_ID=I.SOURCE_ROW_ID
        WHERE I.BATCH_ID=@batch AND (@source='all' OR S.PROVIDER=@source) ORDER BY I.ISSUE_NUMBER;
        """ + string.Join('\n', ErrorReportSqlProjections.All.Select(p =>
            effectiveExpertise && p.Id == "ExpertiseErrorList"
                ? Resource("ExpertiseEffectiveErrorList") : Resource("Scope") + Resource(p.Id)))
        + Resource("UrlReview");

    public async Task<ErrorReportSnapshot> ReadAsync(ErrorReportRequest request, CancellationToken cancellationToken = default)
    {
        SqlMaterialQueryService.Validate(new(request.Scope, request.Source));
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        await using var capability = new SqlCommand("SELECT CASE WHEN OBJECT_ID(N'dbo.QC_EXPERTISE_EFFECTIVE_RESULT',N'V') IS NULL THEN 0 ELSE 1 END", connection, transaction);
        var effectiveExpertise = (int)(await capability.ExecuteScalarAsync(cancellationToken))! == 1;
        // Materialize once: joining the ranked view into all batch-scope CTEs can
        // otherwise cause SQL Server to repeatedly expand the same case set.
        var sql = (effectiveExpertise ? """
            SELECT * INTO #ExpertiseEffectiveResult FROM dbo.QC_EXPERTISE_EFFECTIVE_RESULT;
            CREATE INDEX IX_ExpertiseEffectiveCase ON #ExpertiseEffectiveResult(QC_RPT_SEQ);
            """ : "") + Sql(effectiveExpertise);
        await using var command = new SqlCommand(sql, connection, transaction) { CommandTimeout = 180 };
        command.Parameters.Add("@batch", SqlDbType.NVarChar, 128).Value = request.Scope.BatchId;
        command.Parameters.Add("@year", SqlDbType.Int).Value = request.Scope.Year;
        command.Parameters.Add("@semester", SqlDbType.Int).Value = request.Scope.Semester;
        command.Parameters.Add("@section", SqlDbType.VarChar, 6).Value = request.Scope.Section;
        command.Parameters.Add("@source", SqlDbType.VarChar, 8).Value = request.Source;
        ErrorReportSnapshot snapshot;
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            async Task Next() { if (!await reader.NextResultAsync(cancellationToken)) throw new InvalidDataException("IncompleteErrorReportSnapshot"); }
            string Text(int i) => reader.IsDBNull(i) ? "" : Convert.ToString(reader.GetValue(i), CultureInfo.InvariantCulture)!.Trim();
            string? NullableText(int i) => reader.IsDBNull(i) ? null : reader.GetString(i);
            if (!await reader.ReadAsync(cancellationToken)) throw new ArgumentException("ImportBatchNotFoundForScope");
            var fingerprint = reader.GetString(0);
            var archive = (byte[])reader.GetValue(1);
            var archiveHash = reader.GetString(2);
            await Next();
            var providers = new List<string>();
            while (await reader.ReadAsync(cancellationToken))
            {
                if (reader.GetInt32(1) != 1) throw new ImportConflictException("ImportBatchNotSelected");
                providers.Add(reader.GetString(0));
            }
            if (providers.Count == 0) throw new ArgumentException("ImportProviderMissing");
            await Next(); var schools = new List<ErrorReportSchool>();
            while (await reader.ReadAsync(cancellationToken)) schools.Add(new(Text(0), Text(1), Text(2), Text(3), Text(4), Text(5)));
            await Next(); var sources = new List<ErrorReportSource>();
            while (await reader.ReadAsync(cancellationToken)) sources.Add(new(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetInt32(4), reader.GetString(5), reader.IsDBNull(6) ? null : reader.GetInt32(6), reader.GetString(7)));
            await Next(); var issues = new List<CandidateIssue>();
            while (await reader.ReadAsync(cancellationToken)) issues.Add(new(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetString(4), NullableText(5), NullableText(6), NullableText(7), NullableText(8), NullableText(9)));
            var rows = new List<ErrorReportDataRow>();
            foreach (var projection in ErrorReportSqlProjections.All)
            {
                await Next();
                while (await reader.ReadAsync(cancellationToken))
                {
                    var schoolKey = Text(reader.GetOrdinal("__SchoolKey"));
                    var provider = Text(reader.GetOrdinal("__Provider"));
                    rows.Add(new(provider, schoolKey, projection.Id, projection.Cells.Select(c => c.Column is null
                        ? provider == "TVEDB" ? projection.TvedbLabel : projection.HedbLabel
                        : Text(reader.GetOrdinal(c.Column)) + c.Suffix).ToArray()));
                }
            }
            await Next();
            var urlReviews = new List<ErrorReportUrlReview>();
            while (await reader.ReadAsync(cancellationToken)) urlReviews.Add(new(Text(0), Text(1), Text(2)));
            if (urlReviews.Any(r => r.Active is not ("Y" or "N"))
                || urlReviews.Select(r => r.SourceRowId).Distinct(StringComparer.Ordinal).Count() != urlReviews.Count)
                throw new InvalidDataException("ErrorReportUrlReviewConflict");
            var urls = ReadArchivedUrls(archive, archiveHash, request.Scope, fingerprint);
            var hash = ExpertisePlanner.Hash(new { request, fingerprint, archiveHash, providers, schools, sources, issues, rows,
                urlReviews, Rules = new { Sql = sql, Projections = ErrorReportSqlProjections.All } });
            snapshot = new(request, fingerprint, archiveHash, providers, schools, sources, issues, rows, urls, hash) { UrlReviews = urlReviews };
        }
        await transaction.CommitAsync(cancellationToken);
        return snapshot;
    }

    private static ImportUrlInspection? ReadArchivedUrls(byte[] archive, string expectedHash, ImportScope scope, string fingerprint)
    {
        if (Convert.ToHexStringLower(SHA256.HashData(archive)) != expectedHash) throw new InvalidDataException("ImportArchiveHashMismatch");
        using var bytes = new MemoryStream(archive, writable: false);
        using var zip = new ZipArchive(bytes, ZipArchiveMode.Read);
        var entry = zip.Entries.SingleOrDefault(e => e.FullName == "import-result.json") ?? throw new InvalidDataException("ImportArchiveSummaryMissing");
        using var stream = entry.Open(); using var json = JsonDocument.Parse(stream);
        var root = json.RootElement;
        if (root.GetProperty("Scope").Deserialize<ImportScope>() != scope || root.GetProperty("ContentFingerprint").GetString() != fingerprint)
            throw new InvalidDataException("ImportArchiveScopeMismatch");
        return root.TryGetProperty("UrlInspection", out var urls) && urls.ValueKind != JsonValueKind.Null
            ? urls.Deserialize<ImportUrlInspection>(new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } }) : null;
    }
}
