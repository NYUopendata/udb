using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.Accounting;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class MemberOfTheBoardRelativesByBloodSourceTests : IDisposable
{
    private readonly string dir = Path.Combine(Path.GetTempPath(), "school16-" + Guid.NewGuid().ToString("N"));
    [Theory]
    [InlineData("高教.xlsx")]
    [InlineData("技專.xlsx")]
    [InlineData("統計處.xlsx")]
    [InlineData("plain.xlsx")]
    public void Batch_source_always_MOE_not_filename_classification(string name) { var q = Workbook(name); var s = new MemberOfTheBoardRelativesByBloodReadSourceStage(new(q)).Execute(q); Assert.Equal("MOE", s.DataSource); Assert.Equal(2,s.Rows.Count); Assert.Equal("113", s.Rows[0].Cells[0].Value); }
    [Theory]
    [InlineData("hash")]
    [InlineData("missing")]
    [InlineData("symlink")]
    [InlineData("path")]
    public void Manifest_integrity_precedes_read(string mode) { var q = Workbook(); if (mode == "hash") File.AppendAllText(q.FilePath, "bad"); if (mode == "missing") q = q with { SourceManifestPath = null }; if (mode == "path") q = q with { FilePath = q.SourceManifestPath! }; if (mode == "symlink") { Directory.CreateDirectory(dir);var link = Path.Combine(dir, "link.xlsx"); File.CreateSymbolicLink(link, q.FilePath); q = q with { FilePath = link }; } Assert.Throws<AccountingImportException>(() => new MemberOfTheBoardRelativesByBloodReadSourceStage(new(q)).Execute(q)); }
    [Theory]
    [InlineData("formula")]
    [InlineData("merged")]
    [InlineData("dateformat")]
    public void Unsupported_shapes_require_other_profile(string mode) { var q = Workbook(mode: mode); Assert.Throws<AccountingImportException>(() => new MemberOfTheBoardRelativesByBloodReadSourceStage(new(q)).Execute(q)); }
    [Theory]
    [InlineData("numeric", "100")]
    [InlineData("grouped", "1,000")]
    [InlineData("textformat", "100")]
    public void Normalized_display_text_is_consumed_without_source_numeric_formatting(string mode, string expected) { var q = Workbook(mode: mode); var s = new MemberOfTheBoardRelativesByBloodReadSourceStage(new(q)).Execute(q); Assert.Equal(expected, s.Rows[0].Cells.Single(c => c.Column == 2).Value); }
    [Fact] public void Physical_blank_stops_at_first_row() { var q = Workbook(mode: "stop"); Assert.Equal(2,new MemberOfTheBoardRelativesByBloodReadSourceStage(new(q)).Execute(q).Rows.Count); }
    internal ImportRequest Workbook(string name="source.xlsx",string mode="") => IPWeb.AccountingImport.Tests.School16NormalizedFixture.Create(name,mode);
    public void Dispose() { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
}
