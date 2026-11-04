using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using IPWeb.Ulist.Domain.ExpertiseReview;
namespace IPWeb.Ulist.Application.ExpertiseReview;

public sealed record ReviewDecisionSettings(string Method, string Model, double? Threshold = null);
public sealed record ReviewRemarkSettings(string Method, string Model);
public sealed record ReviewExecutionSettings(int TimeoutSeconds = 45, int MaxAttempts = 3, int ResponsesWorkers = 8);
public sealed record ReviewSettings(int SchemaVersion, ReviewDecisionSettings Decision, ReviewRemarkSettings Remarks,
    ReviewExecutionSettings Execution, int ProtocolVersion = 2, int LengthCheckVersion = 2);
public sealed record ReviewRules(int SchemaVersion, string Context, IReadOnlyDictionary<string,string> Options,
    IReadOnlyDictionary<string,string> Standards);
public sealed record ReviewScope(int Year, string Section, string Source, IReadOnlyList<string> BatchIds, int ExpectedCount,
    string? ResolvedPeriodKey = null, int? ResolvedSemester = null);
public sealed record ReviewCase(int QcRptSeq, string BatchId, string Provider, string DataSource, int Year, string Section,
    string PeriodKey, string UniversityKey, string TeacherKey, string? TeacherName, string? TeacherSourceId,
    string? UniversityName, string PreviousText, string CurrentText, string Active, string CheckStatus, string? SourceRowId = null, string? UnitName = null, string? UniversityCode = null);
public sealed record ReviewApiInput(string PreviousExpertise, string CurrentExpertise);
public sealed record FrozenReviewCase(string CaseId, ReviewCase Source, ReviewApiInput ApiInput, string InputHash, string ApiInputHash);
public sealed record PreparedReview(string RunKey, string InputHash, string RulesHash, string SettingsHash,
    string ScopeJson, string RulesJson, string SettingsJson, ReadOnlyCollection<FrozenReviewCase> Cases);

public static class ReviewPreparation
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull };
    private static readonly HashSet<string> KnownCodes = ["A", "B", "C", "D", "E", "F1", "F2", "F3", "G", "H", "Ｉ", "J", "K"];

    public static ReviewSettings ParseSettings(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = Object(doc.RootElement, ["schemaVersion", "decision", "remarks", "execution", "protocolVersion", "lengthCheckVersion"]);
            var decision = Object(root["decision"], ["method", "model", "threshold"]);
            var remarks = Object(root["remarks"], ["method", "model"]);
            var execution = root.TryGetValue("execution", out var e)
                ? Object(e, ["timeoutSeconds", "maxAttempts", "responsesWorkers"]) : [];
            double? threshold = decision.TryGetValue("threshold", out var t) ? t.GetDouble() : null;
            var settings = new ReviewSettings(root["schemaVersion"].GetInt32(),
                new(decision["method"].GetString()!, decision["model"].GetString()!, threshold),
                new(remarks["method"].GetString()!, remarks["model"].GetString()!),
                new(IntOr(execution, "timeoutSeconds", 45), IntOr(execution, "maxAttempts", 3), IntOr(execution, "responsesWorkers", 8)),
                IntOr(root, "protocolVersion", 2), IntOr(root, "lengthCheckVersion", 2));
            ValidateSettings(settings);
            return settings;
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException or OverflowException or ArgumentException)
        {
            throw new ArgumentException("ExpertiseReview.SettingsInvalid");
        }
    }

    public static PreparedReview Prepare(ReviewScope scope, IEnumerable<ReviewCase> cases, ReviewSettings settings,
        ReviewRules rules)
    {
        ValidateInputs(scope, settings, rules);
        var batches = scope.BatchIds.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        var rows = cases.OrderBy(c => c.QcRptSeq).ToArray();
        if (rows.Length != scope.ExpectedCount || rows.Select(c => c.QcRptSeq).Distinct().Count() != rows.Length
            || rows.Select(c => c.PeriodKey).Distinct(StringComparer.Ordinal).Count() > 1)
            throw new ArgumentException("ExpertiseReview.CaseSetMismatch");
        foreach (var row in rows)
        {
            if (row.QcRptSeq <= 0 || row.Year != scope.Year || row.Section != scope.Section
                || !batches.Contains(row.BatchId, StringComparer.Ordinal) || row.Provider is not ("HEDB" or "TVEDB")
                || scope.Source != "all" && row.Provider != scope.Source
                || row.DataSource is not ("SYS_B_TEACHER" or "SYS_B_TEACHER_WRONG")
                || !Token(row.PeriodKey, 12) || !Token(row.UniversityKey, 12) || !Token(row.TeacherKey, 12)
                || scope.ResolvedPeriodKey is not null && scope.ResolvedPeriodKey != row.PeriodKey
                || row.SourceRowId is not null && !Token(row.SourceRowId, 64)
                || row.PreviousText is null || row.CurrentText is null || row.Active != "Y" || row.CheckStatus != "N")
                throw new ArgumentException("ExpertiseReview.CaseOutsideScope");
        }
        var frozen = rows.Select((row, index) =>
        {
            var input = new ReviewApiInput(
                ExpertiseRemarkRules.Redact(row.PreviousText, row.TeacherName, row.TeacherSourceId, row.UniversityName, settings.ProtocolVersion == 1 ? null : row.TeacherKey),
                ExpertiseRemarkRules.Redact(row.CurrentText, row.TeacherName, row.TeacherSourceId, row.UniversityName, settings.ProtocolVersion == 1 ? null : row.TeacherKey));
            return new FrozenReviewCase("case-" + (index + 1).ToString("D6", System.Globalization.CultureInfo.InvariantCulture),
                row, input, Hash(CanonicalJson(row)), Hash(CanonicalJson(input)));
        }).ToArray();
        var scopeJson = CanonicalJson(scope with { BatchIds = batches });
        var rulesJson = CanonicalJson(rules);
        var settingsJson = CanonicalJson(settings);
        var inputHash = Hash(CanonicalJson(rows));
        var rulesHash = Hash(rulesJson);
        var settingsHash = Hash(settingsJson);
        var key = Hash(CanonicalJson(new { SchemaVersion = 1, Scope = JsonSerializer.Deserialize<JsonElement>(scopeJson), InputHash = inputHash, RulesHash = rulesHash, SettingsHash = settingsHash }));
        return new(key, inputHash, rulesHash, settingsHash, scopeJson, rulesJson, settingsJson, Array.AsReadOnly(frozen));
    }

    public static void ValidateInputs(ReviewScope scope, ReviewSettings settings, ReviewRules rules)
    {
        ValidateSettings(settings);
        if (scope.Year <= 0 || scope.Section is not ("first" or "second" or "third")
            || scope.Source is not ("HEDB" or "TVEDB" or "all") || scope.ExpectedCount < 0
            || scope.BatchIds is null || scope.BatchIds.Count == 0
            || scope.BatchIds.Any(b => !Token(b, 128))
            || (scope.ResolvedPeriodKey is null) != (scope.ResolvedSemester is null)
            || scope.ResolvedPeriodKey is not null && !Token(scope.ResolvedPeriodKey, 12))
            throw new ArgumentException("ExpertiseReview.ScopeInvalid");
        if (rules.SchemaVersion != 1 || string.IsNullOrWhiteSpace(rules.Context)
            || rules.Options is null || rules.Standards is null || !rules.Options.ContainsKey("A")
            || !rules.Standards.TryGetValue("REVIEW", out var review) || string.IsNullOrWhiteSpace(review)
            || rules.Options.Any(x => !KnownCodes.Contains(x.Key) || string.IsNullOrWhiteSpace(x.Value)
                || !rules.Standards.TryGetValue(x.Key, out var rule) || string.IsNullOrWhiteSpace(rule)))
            throw new ArgumentException("ExpertiseReview.RulesInvalid");
    }

    public static string CanonicalJson<T>(T value)
    {
        using var doc = JsonDocument.Parse(JsonSerializer.Serialize(value, JsonOptions));
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream)) { WriteCanonical(writer, doc.RootElement); }
        return Encoding.UTF8.GetString(stream.ToArray());
    }
    public static string Hash(string value) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    private static void WriteCanonical(Utf8JsonWriter writer, JsonElement value)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.Object:
                writer.WriteStartObject();
                foreach (var p in value.EnumerateObject().OrderBy(p => p.Name, StringComparer.Ordinal))
                { writer.WritePropertyName(p.Name); WriteCanonical(writer, p.Value); }
                writer.WriteEndObject(); break;
            case JsonValueKind.Array:
                writer.WriteStartArray(); foreach (var item in value.EnumerateArray()) WriteCanonical(writer, item);
                writer.WriteEndArray(); break;
            default: value.WriteTo(writer); break;
        }
    }
    private static Dictionary<string,JsonElement> Object(JsonElement value, HashSet<string> allowed)
    {
        if (value.ValueKind != JsonValueKind.Object) throw new ArgumentException("ObjectRequired");
        var result = new Dictionary<string,JsonElement>(StringComparer.Ordinal);
        foreach (var p in value.EnumerateObject())
            if (!allowed.Contains(p.Name) || !result.TryAdd(p.Name, p.Value)) throw new ArgumentException("UnknownOrDuplicateField");
        return result;
    }
    private static int IntOr(Dictionary<string,JsonElement> values, string key, int fallback)
        => values.TryGetValue(key, out var v) ? v.GetInt32() : fallback;
    private static bool Token(string? text, int capacity) => !string.IsNullOrWhiteSpace(text)
        && text == text.Trim() && text.Length <= capacity && !text.Any(char.IsControl);
    private static void ValidateSettings(ReviewSettings settings)
    {
        if (settings.SchemaVersion != 1 || settings.ProtocolVersion is not (1 or 2) || settings.LengthCheckVersion != 2
            || settings.Decision is null || settings.Remarks is null || settings.Execution is null
            || settings.Decision.Method is not ("choice" or "predicate") || settings.Remarks.Method is not ("single" or "per-option")
            || !Token(settings.Decision.Model, 200) || !Token(settings.Remarks.Model, 200)
            || settings.Decision.Model.IndexOfAny(['<','>']) >= 0 || settings.Remarks.Model.IndexOfAny(['<','>']) >= 0
            || settings.Execution.TimeoutSeconds is < 1 or > 600 || settings.Execution.MaxAttempts is < 1 or > 10
            || settings.Execution.ResponsesWorkers is < 1 or > 32)
            throw new ArgumentException("ExpertiseReview.SettingsInvalid");
        if (settings.Decision.Method == "choice" && settings.Decision.Threshold is not null)
            throw new ArgumentException("ExpertiseReview.ChoiceThresholdForbidden");
        if (settings.Decision.Method == "predicate")
        {
            if (settings.Decision.Threshold is not double threshold || settings.Remarks.Method == "single")
                throw new ArgumentException("ExpertiseReview.PredicateSettingsInvalid");
            ExpertiseReviewRules.ValidateThreshold(threshold);
        }
    }
}
