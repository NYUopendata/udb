using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Teacher;

if (args.Length != 4)
{
    Console.Error.WriteLine("Usage: VerifySourceFlat <114-source.xlsx> <normalized.xlsx> <manifest.json> <normalization.json>");
    return 64;
}
var (source, normalized, manifest, config) = (args[0], args[1], args[2], args[3]);
var stage = new TeacherStudentRatioReadSourceStage();
var rows = stage.VerifyManifest(normalized, manifest, config);
using var document = JsonDocument.Parse(File.ReadAllText(manifest));
var root = document.RootElement;
if (!Path.GetFullPath(source).Equals(Path.GetFullPath(root.GetProperty("sourcePath").GetString()!), StringComparison.Ordinal))
    throw new InvalidDataException("Supplied original path differs from verified manifest.");
var reader = new TeacherClassHourWorksheetReader();
stage.VerifyWorkbook(reader.Read(source, "工作表1"), reader.Read(normalized, "工作表1"),
    root.GetProperty("sourceDataChecksum").GetString()!);
static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
Console.WriteLine(JsonSerializer.Serialize(new {
    schema = "teacher5.real-source-flat-check.v1", result = "PASS", verifiedRows = rows.Count,
    sourceSha256 = Hash(source), normalizedSha256 = Hash(normalized),
    manifestSha256 = Hash(manifest), configSha256 = Hash(config),
    sourceDataChecksum = root.GetProperty("sourceDataChecksum").GetString()
}));
return 0;
