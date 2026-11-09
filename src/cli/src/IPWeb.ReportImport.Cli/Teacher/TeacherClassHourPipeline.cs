using IPWeb.AccountingImport.Contracts.Accounting;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Queries;

namespace IPWeb.ReportImport.Cli.Teacher;

public enum TeacherClassHourSourceKind { Tvedb, Hedb }

public sealed record TeacherClassHourNormalizedSource(
    TeacherClassHourSourceKind Kind,
    SourceWorkbook Workbook,
    string OriginalPath,
    string OriginalSha256,
    IReadOnlyList<int> OriginalRowNumbers);

public sealed record TeacherClassHourRow(
    int OriginalRowNumber,
    string Year,
    string Semester,
    string UniversityId,
    string Name,
    string Gender,
    string Nation,
    string InOut,
    string Position,
    string IscedId,
    string HostHires,
    string? GathersHiresId,
    string? GathersHires,
    string TeacherKind,
    string Temporarily,
    string ContractRank,
    string ClassHour,
    string Status,
    string? ExternalTeacherId,
    string? AppointmentStatus,
    string? HostHiresKind);

public sealed record TeacherClassHourTargetRow(
    int OriginalRowNumber,
    string Year,
    string Semester,
    string DataSource,
    string UniversityId,
    string Name,
    decimal ClassHour,
    string ExternalTeacherId,
    string AppointmentStatus,
    string Active,
    string? UniversityKey = null,
    string? RptMstKey = null,
    TeacherClassHourRow? Source = null,
    IReadOnlyDictionary<string, object?>? Columns = null);

public sealed record TeacherClassHourWritePlan(
    string TableName,
    string Year,
    string Semester,
    string DataSource,
    string SourceSha256,
    IReadOnlyList<TeacherClassHourTargetRow> Rows,
    string? SourceSheet = null);

public sealed record TeacherClassHourResult(bool Success, int SourceRowCount, int WrittenRowCount, string SourceSha256, string? SourceSheet);

// The seven stage boundaries are kept explicit so behavior can be reviewed before persistence exists.
public sealed record TeacherClassHourSourcePolicy(string TvedbSha256, string HedbSha256, string ConfigSha256)
{
    public static TeacherClassHourSourcePolicy Approved { get; } = new(
        "c5d49c4dc9ffeba7b7b81780bff2454b4f3635338ef532433a20480697300b53",
        "2e29dc732ae903d5cce1d2cca4d2a803c6a71a95ba6ddc607734e31ed9453dad",
        "8b0be8c283611a51ea5eab44563bea7af4464fbcf8b6c930143f230add4e5f0c");
}

public sealed class TeacherClassHourReadSourceStage(TeacherClassHourSourcePolicy? policy = null)
{
    private readonly TeacherClassHourSourcePolicy _policy = policy ?? TeacherClassHourSourcePolicy.Approved;
    public TeacherClassHourNormalizedSource Execute(SourceWorkbook workbook, string manifestPath)
    {
        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(manifestPath));
            var root = document.RootElement;
            if (root.GetProperty("schema").GetString() != "ipweb.teacher.normalized-sheet.v1")
                throw new InvalidDataException("Unsupported normalized manifest schema.");
            var currentProfile = root.GetProperty("configId").GetString() is "teacher-class-hour-tvedb-current" or "teacher-class-hour-hedb-current";
            var kind = root.GetProperty("configId").GetString() switch
            {
                "teacher-class-hour-tvedb-current" => TeacherClassHourSourceKind.Tvedb,
                "teacher-class-hour-hedb-current" => TeacherClassHourSourceKind.Hedb,
                "teacher-class-hour-114-tvedb" => TeacherClassHourSourceKind.Tvedb,
                "teacher-class-hour-114-hedb" => TeacherClassHourSourceKind.Hedb,
                _ => throw new InvalidDataException("Unapproved class hour normalization profile.")
            };
            if (currentProfile && root.TryGetProperty("validationReportPath", out _))
            {
                var verified = Infrastructure.Normalization.NormalizedWorkbookProvenance.Verify(workbook.FilePath, manifestPath, null, "teacher", workbook.Headers);
                var expectedColumns = kind == TeacherClassHourSourceKind.Tvedb ? 20 : 21;
                if (verified.Headers.Count != expectedColumns || verified.Rows.Any(row => row.OriginalRows.Count != 1))
                    throw new InvalidDataException("Class hour standard width or original row cardinality differs.");
                var standard = new SourceWorkbook(verified.OutputPath, verified.OutputSheet, verified.Headers,
                    verified.Rows.Select(row => new WorksheetRow(row.RowNumber, row.Cells)).ToArray(), manifestPath);
                return new(kind, standard, verified.OriginalPath, Hash(verified.OriginalPath), verified.Rows.Select(row => row.OriginalRows[0].RowNumber).ToArray());
            }
            var sheet = kind == TeacherClassHourSourceKind.Tvedb ? "教4-1" : "教1";
            var fileName = kind == TeacherClassHourSourceKind.Tvedb ? "教職類.xlsx" : "114【校庫】教職類.xls";
            var approvedSourceSha = kind == TeacherClassHourSourceKind.Tvedb ? _policy.TvedbSha256 : _policy.HedbSha256;
            var sourceStart = currentProfile || kind == TeacherClassHourSourceKind.Tvedb ? 2 : 4;
            var headerRow = currentProfile || kind == TeacherClassHourSourceKind.Tvedb ? 1 : 3;
            var originalPath = root.GetProperty("sourcePath").GetString() ?? "";
            var normalizedPath = root.GetProperty("outputPath").GetString() ?? "";
            if (root.GetProperty("sourceSheet").GetString() != sheet || workbook.SheetName != sheet
                || (!currentProfile && Path.GetFileName(originalPath) != fileName)
                || !Path.IsPathFullyQualified(originalPath) || !Path.IsPathFullyQualified(normalizedPath)
                || !PathEquals(normalizedPath, workbook.FilePath) || PathEquals(originalPath, normalizedPath)
                || !File.Exists(originalPath) || !File.Exists(normalizedPath)
                || (!currentProfile && !string.Equals(Hash(originalPath), approvedSourceSha, StringComparison.OrdinalIgnoreCase))
                || !string.Equals(Hash(originalPath), root.GetProperty("sourceSha256").GetString(), StringComparison.OrdinalIgnoreCase)
                || !string.Equals(Hash(normalizedPath), root.GetProperty("outputSha256").GetString(), StringComparison.OrdinalIgnoreCase)
                || (!currentProfile && !string.Equals(root.GetProperty("configSha256").GetString(), _policy.ConfigSha256, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidDataException("Class hour source or normalized file does not match the manifest.");
            if (currentProfile)
            {
                var configPath = root.GetProperty("configPath").GetString() ?? "";
                if (!Path.IsPathFullyQualified(configPath) || !File.Exists(configPath)
                    || !string.Equals(Hash(configPath), root.GetProperty("configSha256").GetString(), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Current class hour config hash mismatch.");
                using var config = JsonDocument.Parse(File.ReadAllText(configPath));
                var mappings = config.RootElement.GetProperty("mappings").EnumerateArray()
                    .Where(m => m.GetProperty("id").GetString() == root.GetProperty("configId").GetString()).ToArray();
                if (config.RootElement.GetProperty("schema").GetString() != "ipweb.teacher.normalization-config.v1"
                    || mappings.Length != 1 || !JsonElement.DeepEquals(mappings[0], root.GetProperty("configMapping")))
                    throw new InvalidDataException("Current class hour config binding differs.");
                var original = new TeacherClassHourWorksheetReader().Read(originalPath, sheet);
                if (!original.Headers.SequenceEqual(workbook.Headers) || original.Rows.Count != workbook.Rows.Count
                    || original.Rows.Where((r, i) => r.RowNumber != workbook.Rows[i].RowNumber
                        || !r.Cells.Concat(Enumerable.Repeat("", Math.Max(0, workbook.Headers.Count-r.Cells.Count)))
                            .SequenceEqual(workbook.Rows[i].Cells)).Any())
                    throw new InvalidDataException("Current class hour original cells differ from normalized cells.");
            }
            var count = root.GetProperty("dataRowCount").GetInt32();
            var mapping = root.GetProperty("sourceRowMapping");
            var expectedWidth = kind == TeacherClassHourSourceKind.Tvedb ? 20 : 21;
            var manifestHeaders = root.GetProperty("headers").EnumerateArray().Select(x => x.GetString()).ToArray();
            var columnMapping = root.GetProperty("columnMapping").EnumerateArray().Select(x => x.GetInt32()).ToArray();
            var sourceChecksum = root.GetProperty("sourceDataChecksum").GetString();
            var dataChecksum = root.GetProperty("dataChecksum").GetString();
            var expectedChecksum = root.GetProperty("expectedDataChecksum").GetString();
            if (count < 1 || workbook.Rows.Count != count
                || workbook.Rows.Where((row, index) => row.RowNumber != index + 2).Any()
                || workbook.Headers.Count != expectedWidth
                || !manifestHeaders.SequenceEqual(workbook.Headers, StringComparer.Ordinal)
                || !columnMapping.SequenceEqual(Enumerable.Range(1, expectedWidth))
                || string.IsNullOrWhiteSpace(sourceChecksum)
                || !string.Equals(sourceChecksum, dataChecksum, StringComparison.Ordinal)
                || !string.Equals(dataChecksum, expectedChecksum, StringComparison.Ordinal)
                || root.GetProperty("sourceDataStartRow").GetInt32() != sourceStart
                || root.GetProperty("sourceDataEndRow").GetInt32() != sourceStart + count - 1
                || !root.GetProperty("sourceHeaderRows").EnumerateArray().Select(x => x.GetInt32()).SequenceEqual([headerRow])
                || mapping.GetProperty("kind").GetString() != "contiguous"
                || mapping.GetProperty("outputStartRow").GetInt32() != 2
                || mapping.GetProperty("sourceStartRow").GetInt32() != sourceStart
                || mapping.GetProperty("count").GetInt32() != count
                || root.GetProperty("allowedDataRowTransforms").EnumerateArray().Any()
                || root.GetProperty("appliedDataRowTransforms").EnumerateArray().Any())
                throw new InvalidDataException("Class hour source row mapping is not the approved contiguous mapping.");
            var reportPath = manifestPath.EndsWith(".manifest.json", StringComparison.Ordinal)
                ? manifestPath[..^".manifest.json".Length] + ".validation-report.json"
                : Path.Combine(Path.GetDirectoryName(manifestPath) ?? "", "validation-report.json");
            if (!File.Exists(reportPath)
                || !string.Equals(Hash(reportPath), root.GetProperty("validationReportSha256").GetString(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Class hour normalization validation report hash mismatch.");
            using (var report = JsonDocument.Parse(File.ReadAllText(reportPath)))
            {
                var reportRoot = report.RootElement;
                if (reportRoot.GetProperty("schema").GetString() != "ipweb.teacher.normalization-validation.v1"
                    || !reportRoot.GetProperty("success").GetBoolean()
                    || !PathEquals(reportRoot.GetProperty("manifestPath").GetString() ?? "", manifestPath))
                    throw new InvalidDataException("Class hour normalization report did not pass or does not match the manifest.");
            }
            var hasConversion = root.TryGetProperty("sourceConversion", out var conversion);
            if (hasConversion != (kind == TeacherClassHourSourceKind.Hedb && !currentProfile))
                throw new InvalidDataException("Class hour XLS conversion provenance is required only for HEDB.");
            if (hasConversion)
            {
                var convertedPath = conversion.GetProperty("convertedPath").GetString() ?? "";
                if (kind != TeacherClassHourSourceKind.Hedb
                    || conversion.GetProperty("kind").GetString() != "libreoffice_xls_to_xlsx"
                    || string.IsNullOrWhiteSpace(conversion.GetProperty("toolVersion").GetString())
                    || !Path.IsPathFullyQualified(convertedPath) || !File.Exists(convertedPath)
                    || !string.Equals(Hash(convertedPath), conversion.GetProperty("convertedSha256").GetString(), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Class hour XLS conversion provenance does not match the manifest.");
            }
            return new(kind, workbook, originalPath, Hash(originalPath), Enumerable.Range(sourceStart, count).ToArray());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or KeyNotFoundException or InvalidOperationException or ArgumentException or FormatException)
        {
            throw new InvalidDataException("Invalid class hour normalization manifest.", ex);
        }
    }

    private static bool PathEquals(string left, string right)
        => string.Equals(Path.GetFullPath(left), Path.GetFullPath(right), StringComparison.Ordinal);
    private static string Hash(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream));
    }
}

public sealed class TeacherClassHourValidateStage
{
    private static readonly string[] TvedbHeaders = ["學年度", "學期", "學校代碼(統計處)", "學校名稱", "姓名", "性別", "國籍/地區代碼", "國籍/地區", "編制內/編制外", "專兼任", "主聘單位代碼(統計處)", "主聘單位", "合聘單位代碼(統計處)", "合聘單位", "教師分類", "借調", "聘書職級", "每周授課時數", "任職狀態", "資料庫教師識別碼"];
    private static readonly string[] HedbHeaders = ["學年度", "學期", "學校代碼(統計處)", "學校名稱", "姓名", "性別", "國籍/地區代碼", "國籍/地區", "編制內/外", "專兼任", "主聘單位代碼(統計處)", "主聘單位", "合聘單位代碼(統計處)", "合聘單位", "教師分類", "借調", "聘書職級", "每周授課時數", "任職狀態", "教師聘任情形", "主聘單位類別"];

    public IReadOnlyList<TeacherClassHourRow> Execute(TeacherClassHourNormalizedSource source)
    {
        var headers = source.Kind == TeacherClassHourSourceKind.Tvedb ? TvedbHeaders : HedbHeaders;
        var expectedSheet = source.Kind == TeacherClassHourSourceKind.Tvedb ? "教4-1" : "教1";
        if (source.Workbook.SheetName != expectedSheet || !source.Workbook.Headers.SequenceEqual(headers, StringComparer.Ordinal))
            throw new InvalidDataException("Normalized class hour sheet or headers do not match the approved source profile.");
        if (source.OriginalRowNumbers.Count != source.Workbook.Rows.Count)
            throw new InvalidDataException("Source row mapping count does not match normalized rows.");
        var rows = new List<TeacherClassHourRow>(source.Workbook.Rows.Count);
        for (var i = 0; i < source.Workbook.Rows.Count; i++)
        {
            var cells = source.Workbook.Rows[i].Cells;
            if (cells.Count != headers.Length)
                throw new InvalidDataException($"Normalized row {source.Workbook.Rows[i].RowNumber} has {cells.Count} cells; expected {headers.Length}.");
            if (source.OriginalRowNumbers[i] < 2)
                throw new InvalidDataException("Invalid original row number.");
            rows.Add(new TeacherClassHourRow(source.OriginalRowNumbers[i], cells[0], cells[1], cells[2], cells[4], cells[5], cells[6], cells[8], cells[9], cells[10], cells[11], cells[12], cells[13], cells[14], cells[15], cells[16], cells[17], cells[18],
                source.Kind == TeacherClassHourSourceKind.Tvedb ? cells[19] : null,
                source.Kind == TeacherClassHourSourceKind.Hedb ? cells[19] : null,
                source.Kind == TeacherClassHourSourceKind.Hedb ? cells[20] : null));
        }
        return rows;
    }
}

public sealed class TeacherClassHourApplyBusinessRulesStage
{
    public IReadOnlyList<TeacherClassHourTargetRow> Execute(IReadOnlyList<TeacherClassHourRow> rows, TeacherClassHourSourceKind kind)
    {
        var result = new List<TeacherClassHourTargetRow>(rows.Count);
        foreach (var row in rows)
        {
            if (!int.TryParse(row.Year, NumberStyles.None, CultureInfo.InvariantCulture, out var year) || year <= 0)
                throw new InvalidDataException($"Invalid academic year at original row {row.OriginalRowNumber}.");
            var semester = row.Semester switch { "上" or "1" => "1", "下" or "2" => "2", _ => throw new InvalidDataException($"Invalid semester at original row {row.OriginalRowNumber}.") };
            if (!decimal.TryParse(row.ClassHour, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var hours))
                throw new InvalidDataException($"Invalid class hours at original row {row.OriginalRowNumber}.");
            if (decimal.Round(hours, 2) != hours || hours < 0 || hours > 99999999.99m)
                throw new InvalidDataException($"Class hours exceed decimal(10,2) at original row {row.OriginalRowNumber}.");
            result.Add(new TeacherClassHourTargetRow(row.OriginalRowNumber, row.Year, semester,
                kind == TeacherClassHourSourceKind.Tvedb ? "TVEDB" : "HEDB", row.UniversityId.PadLeft(4, '0'), row.Name, hours,
                kind == TeacherClassHourSourceKind.Tvedb ? row.ExternalTeacherId ?? "N" : "N",
                kind == TeacherClassHourSourceKind.Hedb ? row.AppointmentStatus ?? "-" : "-", "N", Source: row));
        }
        return result;
    }
}

public sealed class TeacherClassHourShapeTargetStage
{
    public IReadOnlyList<TeacherClassHourTargetRow> Execute(IReadOnlyList<TeacherClassHourTargetRow> rows)
        => rows.Select(Shape).ToArray();

    private static TeacherClassHourTargetRow Shape(TeacherClassHourTargetRow target)
    {
        var raw = target.Source ?? throw new InvalidDataException("Source row is required for full class hour projection.");
        var gender = raw.Gender switch { "男" => "Male", "女" => "Female", _ => raw.Gender };
        var position = raw.Position switch { "專任" => "Full", "兼任" => "Part", _ => raw.Position };
        var inOut = raw.InOut switch { "編制內" => "IN", "編制外" => "OUT", _ => raw.InOut };
        var status = raw.Status switch
        {
            "新任" or "續聘" or "續聘/再聘" => "001",
            "留職停薪_因育嬰" or "留職停薪_因進修、研究、學術交流" or "留職停薪_其他因素" or "留職停薪_因侍親" => "003",
            "帶職帶薪_因進修、研究、學術交流" or "帶職帶薪_其他因素" => "002",
            _ => raw.Status.PadLeft(3, '0')
        };
        var appointment = target.DataSource == "HEDB" ? raw.AppointmentStatus switch
        {
            "再聘" or "續聘/再聘" => "Rehire",
            "新聘" => "Newhire",
            null => "-",
            var value => value
        } : "-";
        var columns = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["RPT_SEQ"] = null, ["TEACHER_KEY"] = null, ["TEACHER_SERIAL_KEY"] = 1,
            ["RPT_MST_KEY"] = target.RptMstKey, ["DATA_SOURCE"] = target.DataSource,
            ["UNIVERSITY_KEY"] = target.UniversityKey, ["EXTERNAL_TEACHER_ID"] = target.ExternalTeacherId,
            ["NAME"] = target.Name, ["GENDER"] = gender, ["BIRTH_DATE"] = "-",
            ["NATION"] = raw.Nation, ["POSITION"] = position,
            ["ISCED_ID"] = raw.IscedId ?? "-",
            ["EXTERNAL_DEPARTMENT_ID"] = "N", ["HOST_HIRES_ID"] = null,
            ["HOST_HIRES"] = raw.HostHires, ["GATHERS_HIRES_ID"] = raw.GathersHiresId,
            ["GATHERS_HIRES"] = raw.GathersHires, ["TEACHER_KIND"] = raw.TeacherKind,
            ["SUBJECT_CLASSIFICATION"] = "-", ["CONTRACT_RANK"] = raw.ContractRank,
            ["CONTRACT_ID"] = "-", ["EDU_RANK"] = "-", ["IN_OUT"] = inOut,
            ["TEMPORARILY"] = raw.Temporarily,
            ["HIGHEST_BACKGROUND"] = "-", ["HIGHEST_DEPARTMENT"] = "-",
            ["HIGHEST_DEGREE"] = "-", ["CLASS_HOUR"] = target.ClassHour,
            ["ELASTICITY_PAY"] = "-", ["STATUS"] = status,
            ["ADJUNT_TEACHER_APPOINTMENT_STATUS"] = appointment,
            ["LANGUAGE_OF_TEACHING"] = "-", ["QUALIFY"] = "-",
            ["IS_BOOK"] = "-", ["IS_MANAGER"] = "-", ["ONLY_TEACHING_DCE"] = "-",
            ["FIRST_FULL_A"] = "-", ["HAVE_PERMANENT_JOB"] = "-", ["IS_NATIVE"] = "-",
            ["HAVE_DATA"] = "Y", ["ACTIVE"] = "N", ["TRX_DATE"] = null,
            ["TRX_USER_KEY"] = "Robot", ["TRX_USER_SERIAL_KEY"] = 1
        };
        if (columns.Count != 45) throw new InvalidOperationException("Class hour projection must have 45 columns.");
        return target with { AppointmentStatus = appointment, Columns = columns };
    }
}

public interface ITeacherClassHourReportMasterQuery
{
    string? GetReportMasterKey(string year, string semester);
}

public sealed class TeacherClassHourPrepareWriteStage(IUniversityQueryService? universities = null, ITeacherClassHourReportMasterQuery? reportMasters = null)
{
    public TeacherClassHourWritePlan Execute(IReadOnlyList<TeacherClassHourTargetRow> rows, string sourceSha256)
    {
        if (universities is null || reportMasters is null)
            throw new InvalidOperationException("Class hour reference services are required.");
        if (rows.Count == 0) throw new InvalidDataException("Class hour import has no rows.");
        var first = rows[0];
        if (rows.Any(row => row.Year != first.Year || row.Semester != first.Semester || row.DataSource != first.DataSource))
            throw new InvalidDataException("Class hour rows contain mixed import batches.");
        var reportMasterKey = reportMasters.GetReportMasterKey(first.Year, first.Semester);
        if (string.IsNullOrWhiteSpace(reportMasterKey))
            throw new InvalidDataException("No unique active report master exists for this year and semester.");
        var schoolKeys = new Dictionary<string, string>(StringComparer.Ordinal);
        var resolved = new List<TeacherClassHourTargetRow>(rows.Count);
        foreach (var row in rows)
        {
            if (!schoolKeys.TryGetValue(row.UniversityId, out var universityKey))
            {
                var university = universities.GetUniversityKey(row.UniversityId);
                if (string.IsNullOrWhiteSpace(university?.UNIVERSITY_KEY))
                    throw new InvalidDataException($"No unique active source master university for {row.UniversityId} at source row {row.OriginalRowNumber}.");
                universityKey = university.UNIVERSITY_KEY;
                schoolKeys.Add(row.UniversityId, universityKey);
            }
            var columns = row.Columns is null ? null : new Dictionary<string, object?>(row.Columns, StringComparer.Ordinal)
            {
                ["UNIVERSITY_KEY"] = universityKey,
                ["RPT_MST_KEY"] = reportMasterKey
            };
            resolved.Add(row with { UniversityKey = universityKey, RptMstKey = reportMasterKey, Columns = columns });
        }
        return new("SIRD_TEACHER_STATISTICS", first.Year, first.Semester, first.DataSource, sourceSha256, resolved);
    }
}

public interface ITeacherClassHourPersistence
{
    int Commit(TeacherClassHourWritePlan plan);
}

public sealed class TeacherClassHourCommitStage(ITeacherClassHourPersistence persistence)
{
    public int Execute(TeacherClassHourWritePlan plan) => persistence.Commit(plan);
}

public sealed class TeacherClassHourProjectResultStage
{
    public TeacherClassHourResult Execute(TeacherClassHourWritePlan plan, int writtenRows)
        => new(true, plan.Rows.Count, writtenRows, plan.SourceSha256, plan.SourceSheet);
}
