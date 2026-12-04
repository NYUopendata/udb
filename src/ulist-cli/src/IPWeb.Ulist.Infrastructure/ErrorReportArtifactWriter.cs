using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Application;
namespace IPWeb.Ulist.Infrastructure;

/// <summary>整批Excel及清單寫入私人暫存目錄，全部完成後才發布。</summary>
public sealed class ErrorReportArtifactWriter
{
    public void Write(ErrorReportPlan plan, string destination)
    {
        var target = Path.GetFullPath(destination);
        if (File.Exists(target) || Directory.Exists(target)) throw new ArgumentException("ErrorReportOutputExists");
        var parent = Path.GetDirectoryName(target)!;
        Directory.CreateDirectory(parent);
        var temporary = Path.Combine(parent, ".ulist-error-reports-" + Guid.NewGuid().ToString("N"));
        if (OperatingSystem.IsWindows()) Directory.CreateDirectory(temporary);
        else Directory.CreateDirectory(temporary, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        try
        {
            var files = new List<object>();
            foreach (var report in plan.Files)
            {
                var path = Path.GetFullPath(Path.Combine(temporary, report.RelativePath));
                if (!path.StartsWith(temporary + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                    throw new ArgumentException("ErrorReportPathOutsideOutput");
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                if (!new ErrorReportWorkbookWriter().Write(path, report.Sheets)) continue;
                using var stream = File.OpenRead(path);
                files.Add(new { Path = report.RelativePath, Sha256 = Convert.ToHexStringLower(SHA256.HashData(stream)),
                    Sheets = report.Sheets.Where(s => s.Rows.Count > 0).Select(s => new { s.Definition.Id, s.Definition.SheetName, Rows = s.Rows.Count }).ToArray() });
            }
            var summaryPath = Path.Combine(temporary, "error-export.json");
            File.WriteAllText(summaryPath, JsonSerializer.Serialize(new { SchemaVersion = "ulist.error-export.v1", Status = "Created", Committed = false,
                plan.Request, plan.SnapshotHash, plan.InputFingerprint, plan.Issues, plan.RejectedSources, plan.FailedUrls, Files = files }, new JsonSerializerOptions { WriteIndented = true }));
            if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(summaryPath, UnixFileMode.UserRead | UnixFileMode.UserWrite);
            Directory.Move(temporary, target);
        }
        finally { if (Directory.Exists(temporary)) Directory.Delete(temporary, recursive: true); }
    }
}
