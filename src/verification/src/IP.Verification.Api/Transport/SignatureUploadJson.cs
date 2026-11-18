using System.Globalization;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using Microsoft.Net.Http.Headers;

namespace IP.Verification.Api.Transport;

internal enum SignatureUploadBodyFailure { Invalid, TooLarge, UnsupportedMediaType }
internal sealed record SignatureUploadParseResult(SignatureUploadRequest? Request, SignatureUploadBodyFailure? Failure = null);

internal static class SignatureUploadJson
{
    // Transport budget, separate from the confirmed 4,194,394 decoded-byte group limit.
    public const int MaximumBodyBytes = 6 * 1024 * 1024;
    private static readonly HashSet<string> Inputs = ["signatureRequirementRevision", "summaryEtag", "files"];
    private static readonly HashSet<string> Outputs = ["name", "actor", "createTime", "state"];
    private static readonly HashSet<string> FileInputs = ["displayName", "contentType", "content"];
    private static readonly HashSet<string> FileOutputs = ["attachmentId", "sizeBytes", "sha256"];

    public static async Task<SignatureUploadParseResult> ReadAsync(HttpRequest http, string school, Guid? requestId, CancellationToken ct)
    {
        if (!MediaTypeHeaderValue.TryParse(http.ContentType, out var type) || type.MediaType.Value is not string media
            || !(media.Equals("application/json", StringComparison.OrdinalIgnoreCase)
                || media.StartsWith("application/", StringComparison.OrdinalIgnoreCase) && media.EndsWith("+json", StringComparison.OrdinalIgnoreCase))
            || type.Charset.HasValue && !string.Equals(type.Charset.Value?.Trim('"'), "utf-8", StringComparison.OrdinalIgnoreCase)
            || http.Headers.ContentEncoding.Any(x => !string.Equals(x, "identity", StringComparison.OrdinalIgnoreCase)))
            return new(null, SignatureUploadBodyFailure.UnsupportedMediaType);
        if (http.ContentLength > MaximumBodyBytes) return new(null, SignatureUploadBodyFailure.TooLarge);
        using var buffer = new MemoryStream(); var chunk = new byte[64 * 1024];
        while (true)
        {
            // Read at most one byte over the limit, including when Content-Length is absent or inaccurate.
            var read = await http.Body.ReadAsync(chunk.AsMemory(0, Math.Min(chunk.Length, MaximumBodyBytes + 1 - (int)buffer.Length)), ct);
            if (read == 0) break;
            if (buffer.Length + read > MaximumBodyBytes) return new(null, SignatureUploadBodyFailure.TooLarge);
            buffer.Write(chunk, 0, read);
        }
        try
        {
            using var json = JsonDocument.Parse(buffer.GetBuffer().AsMemory(0, (int)buffer.Length), new JsonDocumentOptions { MaxDepth = 32 });
            var root = json.RootElement; Fields(root, Inputs, Outputs);
            var revision = root.GetProperty("signatureRequirementRevision");
            long value;
            if (!(revision.ValueKind == JsonValueKind.Number ? revision.TryGetInt64(out value)
                : long.TryParse(revision.GetString(), NumberStyles.None, CultureInfo.InvariantCulture, out value)) || value <= 0) throw Invalid();
            var summary = Text(root, "summaryEtag"); var files = root.GetProperty("files");
            if (files.ValueKind != JsonValueKind.Array || files.GetArrayLength() is < 1 or > SignatureUploadLimits.MaximumFiles) throw Invalid();
            var result = new List<SignatureGroupFile>(); long total = 0;
            foreach (var file in files.EnumerateArray())
            {
                Fields(file, FileInputs, FileOutputs);
                var name = Text(file, "displayName"); var contentType = Text(file, "contentType");
                if (!file.GetProperty("content").TryGetBytesFromBase64(out var content) || content is null
                    || content.Length is <= 0 or > SignatureUploadLimits.MaximumFileBytes) throw Invalid();
                total += content.Length; if (total > SignatureUploadLimits.MaximumGroupBytes) throw Invalid();
                result.Add(new(name, contentType, content));
            }
            return new(new(school, value, summary, result.AsReadOnly(), requestId));
        }
        catch (Exception e) when (e is JsonException or FormatException or InvalidOperationException or KeyNotFoundException)
        { return new(null, SignatureUploadBodyFailure.Invalid); }
    }

    private static void Fields(JsonElement value, HashSet<string> inputs, HashSet<string> outputs)
    {
        if (value.ValueKind != JsonValueKind.Object) throw Invalid();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var field in value.EnumerateObject())
        {
            // AIP-203: clear output-only values rather than validating or trusting them.
            if (outputs.Contains(field.Name)) continue;
            if (!inputs.Contains(field.Name) || !seen.Add(field.Name)) throw Invalid();
        }
    }
    private static string Text(JsonElement value, string name)
        => value.GetProperty(name).GetString() is string text && !string.IsNullOrWhiteSpace(text) ? text : throw Invalid();
    private static FormatException Invalid() => new("Invalid signature upload body.");
}
