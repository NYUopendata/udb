using System.IO.Compression;
using System.Xml.Linq;
using GemBox.Document;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Documents;
namespace IPWeb.Ulist.UnitTests;

public sealed class BookDocumentTests
{
    [Fact]
    public void MissingFontIsRejectedInsteadOfSilentlyUsingSubstitution()
    {
        var layout=new BookLayout("ulist.book-layout.v1","MissingBookFont-"+Guid.NewGuid().ToString("N"));
        var error=Assert.Throws<ArgumentException>(()=>new GemBoxBookRenderer(layout,"FREE-LIMITED-KEY",null));
        Assert.Equal("BookFontUnavailable",error.Message);
    }
    [Fact]
    public void SmallSyntheticDocxPreservesLegacyStylesAndStructureWithoutClaimingFontRendering()
    {
        ComponentInfo.SetLicense("FREE-LIMITED-KEY");
        var plan=new BookAssemblyService().Build(BookAssemblyTests.Snapshot(1));
        var document=GemBoxBookRenderer.CreateDocument(plan.Files[0],BookLayout.Legacy);
        using var bytes=new MemoryStream();document.Save(bytes,GemBox.Document.SaveOptions.DocxDefault);bytes.Position=0;
        using var archive=new ZipArchive(bytes,ZipArchiveMode.Read);using var stream=archive.GetEntry("word/document.xml")!.Open();
        var xml=XDocument.Load(stream);XNamespace w="http://schemas.openxmlformats.org/wordprocessingml/2006/main";
        var text=string.Join("",xml.Descendants(w+"t").Select(t=>t.Value));
        Assert.Contains("1.測試學校0",text);Assert.Contains("一、校長及一級行政單位主管",text);Assert.Contains("二、學術單位及主管",text);
        Assert.DoesNotContain("三、其他學術單位及各類中心",text);
        Assert.Single(xml.Descendants(w+"tbl"));Assert.Single(xml.Descendants(w+"tblHeader"));Assert.Single(xml.Descendants(w+"cantSplit"));
        Assert.Contains(xml.Descendants(w+"br"),b=>(string?)b.Attribute(w+"type")=="page");
        var paper=Assert.Single(xml.Descendants(w+"pgSz"));Assert.InRange(int.Parse(paper.Attribute(w+"w")!.Value),11900,11910);
        Assert.InRange(int.Parse(paper.Attribute(w+"h")!.Value),16830,16840);
        using var styleStream=archive.GetEntry("word/styles.xml")!.Open();var styles=XDocument.Load(styleStream);
        Assert.Contains(styles.Descendants(w+"rFonts"),f=>(string?)f.Attribute(w+"ascii")=="PMingLiU");
        Assert.Contains(xml.Descendants(w+"shd"),s=>(string?)s.Attribute(w+"fill")=="D9D9D9");
    }

    [Fact]
    public void FailureInSecondFileNeverPublishesPartialDirectoryOrKeepsTemporaryFiles()
    {
        var root=Path.Combine(Path.GetTempPath(),"ulist-book-test-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        try
        {
            var plan=new BookAssemblyService().Build(BookAssemblyTests.Snapshot(11));var calls=0;
            Assert.Throws<IOException>(()=>new BookArtifactWriter().Write(plan,BookLayout.Legacy,Path.Combine(root,"result"),(file,path)=>
            {if(++calls==2)throw new IOException("InjectedSecondFileFailure");File.WriteAllText(path,"Synthetic renderer output");}));
            Assert.Equal(2,calls);Assert.Empty(Directory.EnumerateFileSystemEntries(root));
        }
        finally{Directory.Delete(root,true);}
    }
}
