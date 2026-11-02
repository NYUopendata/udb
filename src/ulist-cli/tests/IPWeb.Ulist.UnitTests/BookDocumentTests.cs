using System.IO.Compression;
using System.Text.Json;
using System.Xml.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Documents;
namespace IPWeb.Ulist.UnitTests;

public sealed class BookDocumentTests
{
    private static readonly XNamespace W="http://schemas.openxmlformats.org/wordprocessingml/2006/main";
    private static string Root()
    {var root=Path.Combine(Path.GetTempPath(),"ulist-book-test-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);return root;}
    private static XDocument Read(string file,string part)
    {using var archive=ZipFile.OpenRead(file);using var stream=archive.GetEntry(part)!.Open();return XDocument.Load(stream);}
    private static BookPlan Fixture()=>JsonSerializer.Deserialize<BookPlan>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures","book-legacy-layout","plan.json")))!;

    [Fact]
    public void UnsupportedLayoutVersionIsRejectedBeforeWriting()
    {
        var error=Assert.Throws<ArgumentException>(()=>new OpenXmlBookRenderer(new("invalid","PMingLiU")));
        Assert.Equal("InvalidBookLayout",error.Message);
    }
    [Fact]
    public void SyntheticDocxPreservesLegacyStylesAndStructureWithoutClaimingFontRendering()
    {
        var root=Root();
        try
        {
            var path=Path.Combine(root,"book.docx");var plan=new BookAssemblyService().Build(BookAssemblyTests.Snapshot(1));
            new OpenXmlBookRenderer(BookLayout.Legacy).Render(plan.Files[0],path);
            var xml=Read(path,"word/document.xml");var text=string.Join("",xml.Descendants(W+"t").Select(t=>t.Value));
            Assert.Contains("1.測試學校0",text);Assert.Contains("一、校長及一級行政單位主管",text);Assert.Contains("二、學術單位及主管",text);
            Assert.DoesNotContain("三、其他學術單位及各類中心",text);
            Assert.Single(xml.Descendants(W+"tbl"));Assert.Single(xml.Descendants(W+"tblHeader"));Assert.Single(xml.Descendants(W+"cantSplit"));
            Assert.Contains(xml.Descendants(W+"br"),b=>(string?)b.Attribute(W+"type")=="page");
            var paper=Assert.Single(xml.Descendants(W+"pgSz"));Assert.Equal("11907",(string?)paper.Attribute(W+"w"));Assert.Equal("16839",(string?)paper.Attribute(W+"h"));
            var styles=Read(path,"word/styles.xml");Assert.Contains(styles.Descendants(W+"rFonts"),f=>(string?)f.Attribute(W+"ascii")=="PMingLiU");
            Assert.Contains(xml.Descendants(W+"shd"),s=>(string?)s.Attribute(W+"fill")=="D9D9D9");
        }
        finally{Directory.Delete(root,true);}
    }

    [Fact]
    public void ElevenSchoolDocxMatchesIndependentLegacyContentFormattingAndSectionBoundaries()
    {
        var root=Root();
        try
        {
            var plan=Fixture();Assert.Equal(11,plan.Files.Sum(f=>f.Schools.Count));
            var renderer=new OpenXmlBookRenderer(BookLayout.Legacy);
            foreach(var file in plan.Files)
            {
                var path=Path.Combine(root,file.FileName);renderer.Render(file,path);
                var actual=Read(path,"word/document.xml").Root!.Element(W+"body")!;
                var expected=XDocument.Load(Path.Combine(AppContext.BaseDirectory,"Fixtures","book-legacy-layout",Path.ChangeExtension(file.FileName,"xml"))).Root!.Element(W+"body")!;
                Assert.Equal(Normalize(expected).ToString(),Normalize(actual).ToString());
                using var document=WordprocessingDocument.Open(path,false);
                var errors=new OpenXmlValidator(FileFormatVersions.Office2013).Validate(document).Take(10).Select(e=>e.Description+" at "+e.Path?.XPath).ToArray();
                Assert.True(errors.Length==0,string.Join("\n",errors));
            }
        }
        finally{Directory.Delete(root,true);}
    }
    private static XElement Normalize(XElement input)
    {
        // Schema-order corrections, explicit default autofit and empty runs/grid do not change legacy content or formatting.
        var children=input.Elements().Where(e=>!(e.Name==W+"r"&&!e.HasElements)&&!(e.Name==W+"tblGrid"&&!e.HasElements)&&!(e.Name==W+"tblLayout"&&(string?)e.Attribute(W+"type")=="autofit")).Select(Normalize);
        if(new[]{"pPr","tblPr","tcPr","trPr","sectPr"}.Contains(input.Name.LocalName))children=children.OrderBy(e=>e.Name.LocalName,StringComparer.Ordinal);
        return new(input.Name,input.Attributes().Where(a=>!a.IsNamespaceDeclaration).OrderBy(a=>a.Name.ToString(),StringComparer.Ordinal)
            .Select(a=>new XAttribute(a)),input.HasElements?children:input.Value);
    }

    [Fact]
    public void RealRendererFailureInSecondFileCleansFirstDocumentAndRetryProducesCompleteSet()
    {
        var root=Root();
        try
        {
            var plan=Fixture();var calls=0;var renderer=new OpenXmlBookRenderer(BookLayout.Legacy);var target=Path.Combine(root,"result");
            Assert.Throws<UnauthorizedAccessException>(()=>new BookArtifactWriter().Write(plan,BookLayout.Legacy,target,(file,path)=>
            {
                if(++calls==2)Directory.CreateDirectory(path);
                renderer.Render(file,path);
            }));
            Assert.Equal(2,calls);Assert.Empty(Directory.EnumerateFileSystemEntries(root));
            var result=new BookArtifactWriter().Write(plan,BookLayout.Legacy,target,renderer.Render);
            Assert.Equal(11,result.Schools);Assert.Equal(2,result.Files.Count);
            foreach(var file in plan.Files)Assert.True(File.Exists(Path.Combine(target,file.FileName)));
            using var manifest=JsonDocument.Parse(File.ReadAllText(Path.Combine(target,"manifest.json")));
            Assert.False(manifest.RootElement.GetProperty("FontRenderingVerified").GetBoolean());
            Assert.Equal("DocumentFormat.OpenXml",manifest.RootElement.GetProperty("Renderer").GetString());
            Assert.Equal("ulist.book-result.v2",manifest.RootElement.GetProperty("SchemaVersion").GetString());
        }
        finally{Directory.Delete(root,true);}
    }
}
