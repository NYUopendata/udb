using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Validation;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
namespace IPWeb.Ulist.UnitTests;

public sealed class MaterialReportTests
{
    [Fact]
    public async Task PreviewPreservesExcludedRejectedAndLiteralFields_WithoutClaimingCommit()
    {
        var plan=TeacherMaterialPlannerTests.Plan(TeacherMaterialPlannerTests.Row("selected",expertise:"=1+1"),
            TeacherMaterialPlannerTests.Row("rejected",expertise:new string('文',251)),
            TeacherMaterialPlannerTests.Row("excluded") with {Facts=new("Manager","Department",true,true,1,1,1)});
        var report=new MaterialReport();var archive=await report.BuildAsync(plan,null,[]);
        var root=Path.Combine(Path.GetTempPath(),"ulist-material-unit-"+Guid.NewGuid().ToString("N"));
        try
        {
            await report.PublishAsync(archive,Convert.ToHexStringLower(SHA256.HashData(archive)),root);
            using var document=SpreadsheetDocument.Open(Path.Combine(root,"teacher-material.xlsx"),false);
            Assert.Empty(new OpenXmlValidator().Validate(document));var wb=document.WorkbookPart!;
            Assert.Equal(new[]{"Summary","Selected","Excluded","Rejected","Issues"},wb.Workbook!.Sheets!.Elements<Sheet>().Select(s=>s.Name!.Value));
            Assert.All(wb.WorksheetParts.SelectMany(p=>p.Worksheet!.Descendants<Cell>()),c=>Assert.Null(c.CellFormula));
            Assert.Contains(wb.WorksheetParts.SelectMany(p=>p.Worksheet!.Descendants<Cell>()),c=>c.InnerText=="=1+1");
            using var summary=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"run-result.json")));
            Assert.False(summary.RootElement.GetProperty("Committed").GetBoolean());Assert.Equal(3,summary.RootElement.GetProperty("Projections").GetInt32());
        }
        finally{if(Directory.Exists(root))Directory.Delete(root,true);}
    }
}
