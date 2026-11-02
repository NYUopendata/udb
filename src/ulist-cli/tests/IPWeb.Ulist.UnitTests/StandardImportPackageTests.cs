using System.Security.Cryptography;
using System.Text.Json.Nodes;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;

namespace IPWeb.Ulist.UnitTests;

public sealed class StandardImportPackageTests
{
    private static readonly ImportScope Scope = new(114, 1, "third", "synthetic-cli");
    private sealed class PackageFixture : IDisposable
    {
        internal string Folder { get; } = Path.Combine(Path.GetTempPath(), "ulist-package-test-" + Guid.NewGuid().ToString("N"));
        internal string Workbook => Path.Combine(Folder, "standard.xlsx");
        internal string Manifest => Path.Combine(Folder, "manifest.json");
        internal PackageFixture()
        {
            Directory.CreateDirectory(Folder);
            foreach (var file in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Fixtures/standard-package")))
                File.Copy(file, Path.Combine(Folder, Path.GetFileName(file)));
        }
        internal VerifiedImportPackage Read() => new StandardImportPackageReader().Read(Workbook, Manifest, Scope);
        internal void UpdateManifest(Action<JsonObject> update)
        {
            var manifest = JsonNode.Parse(File.ReadAllText(Manifest))!.AsObject();
            update(manifest); File.WriteAllText(Manifest, manifest.ToJsonString());
        }
        internal void Rehash(string artifact) => UpdateManifest(m =>
            m["artifacts"]![artifact] = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(Folder, artifact)))));
        internal void EditWorkbook(Action<WorkbookPart> edit)
        {
            using (var document = SpreadsheetDocument.Open(Workbook, true)) edit(document.WorkbookPart!);
            Rehash("standard.xlsx");
        }
        public void Dispose() => Directory.Delete(Folder, true);
    }
    private static WorksheetPart Sheet(WorkbookPart part, string name)
    {
        var sheet = part.Workbook!.Sheets!.Elements<Sheet>().Single(s => s.Name == name);
        return (WorksheetPart)part.GetPartById(sheet.Id!);
    }
    private static Cell Cell(WorkbookPart part, string name, string reference) => Sheet(part, name).Worksheet!.Descendants<Cell>().Single(c => c.CellReference == reference);
    private static void SetText(Cell cell, string text)
    {
        cell.RemoveAllChildren(); cell.DataType = CellValues.InlineString;
        cell.InlineString = new InlineString(new Text(text));
    }

    [Fact]
    public void PythonProducedPackage_PreservesEveryDispositionAndDuplicateTeacherRow()
    {
        using var fixture = new PackageFixture();
        var package = fixture.Read();
        Assert.Equal(12, package.Tables.Count);
        Assert.Equal(12, package.Tables.Sum(t => t.Rows.Count));
        Assert.Equal(25, package.Origins.Count);
        Assert.Single(package.Origins.Values, r => r.Disposition == "rejected");
        Assert.Empty(package.Tables.Single(t => t.Schema.Name == "沿革").Rows);
        var teachers = package.Tables.Single(t => t.Schema.Name == "系聘教師").Rows;
        Assert.Equal(2, teachers.Count);
        Assert.Equal("same-id", teachers[0].Text("校庫人員唯一識別碼"));
        Assert.Equal(teachers[0].Text("校庫人員唯一識別碼"), teachers[1].Text("校庫人員唯一識別碼"));
        Assert.NotEqual(teachers[0].SourceRowId, teachers[1].SourceRowId);
        Assert.Equal("=literal(\"甲\")", teachers[0].Text("學術專長"));
        var program = Assert.Single(package.Tables.Single(t => t.Schema.Name == "學制").Rows);
        Assert.Equal("12345678901234567890123456789", program.Text("畢業學分"));
        Assert.Equal("1.5", program.Text("一般修業年限"));
        Assert.Equal("-", program.Text("最高修業年限"));
        Assert.Equal("0001", program.Text("校庫學校唯一識別碼"));
    }

    [Theory]
    [InlineData("missing-sheet", "WorkbookSheetsMismatch")]
    [InlineData("header", "WorkbookHeadersMismatch")]
    [InlineData("formula", "FormulaNotAllowed")]
    [InlineData("numeric-text", "CellEncodingMismatch")]
    [InlineData("duplicate-cell", "DuplicateCell")]
    [InlineData("row-gap", "NonContiguousRows")]
    [InlineData("merged", "MergedCellsNotAllowed")]
    [InlineData("identity", "DuplicateSourceRowId")]
    [InlineData("batch", "RowScopeMismatch")]
    [InlineData("shared-string", "InvalidSharedString")]
    public void RehashedWorkbook_StillRejectsStructuralCorruption(string change, string expected)
    {
        using var fixture = new PackageFixture();
        fixture.EditWorkbook(part =>
        {
            switch (change)
            {
                case "missing-sheet": part.Workbook!.Sheets!.LastChild!.Remove(); break;
                case "header": SetText(Cell(part, "學校", "A1"), "額外欄名"); break;
                case "formula": Cell(part, "學校", "H2").CellFormula = new CellFormula("1+1"); break;
                case "numeric-text":
                    var cell = Cell(part, "學校", "H2"); cell.RemoveAllChildren(); cell.DataType = CellValues.Number; cell.CellValue = new CellValue("1"); break;
                case "duplicate-cell":
                    var original = Cell(part, "學校", "H2"); original.Parent!.AppendChild(original.CloneNode(true)); break;
                case "row-gap": Sheet(part, "學校").Worksheet!.Descendants<Row>().Last().RowIndex = 3; break;
                case "merged": Sheet(part, "學校").Worksheet!.AppendChild(new MergeCells(new MergeCell { Reference = "A2:B2" })); break;
                case "identity": SetText(Cell(part, "系聘教師", "E3"), Cell(part, "系聘教師", "E2").InnerText); break;
                case "batch": SetText(Cell(part, "學校", "D2"), "another-batch"); break;
                case "shared-string":
                    var shared = Cell(part, "學校", "H2"); shared.RemoveAllChildren(); shared.DataType = CellValues.SharedString; shared.CellValue = new CellValue("999999"); break;
            }
        });
        Assert.Equal(expected, Assert.Throws<ImportPackageException>(() => fixture.Read()).Code);
    }

    [Fact]
    public void ChangedWorkbook_WithoutUpdatingArtifactHash_IsRejected()
    {
        using var fixture = new PackageFixture();
        File.AppendAllText(fixture.Workbook, "tamper");
        Assert.Equal("ArtifactHashMismatch", Assert.Throws<ImportPackageException>(() => fixture.Read()).Code);
    }

    [Theory]
    [InlineData("contract_sha256", "ManifestContractMismatch")]
    [InlineData("section", "ManifestScopeMismatch")]
    [InlineData("content_fingerprint", "ContentFingerprintMismatch")]
    [InlineData("semantic_sha256", "SemanticHashMismatch")]
    public void ManifestMismatch_IsNotAccepted(string property, string expected)
    {
        using var fixture = new PackageFixture();
        fixture.UpdateManifest(m => m[property] = "incorrect");
        Assert.Equal(expected, Assert.Throws<ImportPackageException>(() => fixture.Read()).Code);
    }

    [Fact]
    public void MissingOrigin_IsRejectedEvenWhenSidecarHashWasUpdated()
    {
        using var fixture = new PackageFixture();
        var path = Path.Combine(fixture.Folder, "provenance.jsonl");
        var lines = File.ReadAllLines(path).ToList();
        var index = lines.FindIndex(line => JsonNode.Parse(line)!["disposition"]!.GetValue<string>() == "emitted");
        lines.RemoveAt(index); File.WriteAllLines(path, lines); fixture.Rehash("provenance.jsonl");
        Assert.Equal("MissingProvenanceRows", Assert.Throws<ImportPackageException>(() => fixture.Read()).Code);
    }

    [Fact]
    public void RejectedNormalizationRow_CannotDisappearFromSummary()
    {
        using var fixture = new PackageFixture();
        var path = Path.Combine(fixture.Folder, "normalization-result.json");
        var summary = JsonNode.Parse(File.ReadAllText(path))!;
        summary["counts"]!["系聘教師"]!["rejected"] = 0;
        File.WriteAllText(path, summary.ToJsonString()); fixture.Rehash("normalization-result.json");
        Assert.Equal("SourceDispositionCountMismatch", Assert.Throws<ImportPackageException>(() => fixture.Read()).Code);
    }

    [Fact]
    public void EmptySheet_RequiresExplicitDeclaration()
    {
        using var fixture = new PackageFixture();
        fixture.UpdateManifest(m => m["sheets"]!.AsArray().Single(s => s!["name"]!.GetValue<string>() == "沿革")!["declared_empty"] = false);
        Assert.Equal("ManifestRowCountMismatch", Assert.Throws<ImportPackageException>(() => fixture.Read()).Code);
    }

    [Fact]
    public void MissingDeclaredArtifact_IsAStructuralFailure()
    {
        using var fixture = new PackageFixture();
        File.Delete(Path.Combine(fixture.Folder, "normalization-errors.xlsx"));
        Assert.Equal("MissingArtifact", Assert.Throws<ImportPackageException>(() => fixture.Read()).Code);
    }
}
