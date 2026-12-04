using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using IPWeb.Ulist.Application;

namespace IPWeb.Ulist.Documents;

public sealed record BookLayout(string SchemaVersion,string FontName)
{
    public static BookLayout Legacy { get; }=new("ulist.book-layout.v1","PMingLiU");
}

/// <summary>將BookModel寫成指定字型與原版型的DOCX；不查資料庫、不代換字型，也不宣稱已渲染頁面。</summary>
public sealed class OpenXmlBookRenderer
{
    private static readonly XNamespace W="http://schemas.openxmlformats.org/wordprocessingml/2006/main";
    private readonly BookLayout layout;
    public OpenXmlBookRenderer(BookLayout layout)
    {
        if(layout.SchemaVersion!="ulist.book-layout.v1" || string.IsNullOrWhiteSpace(layout.FontName))throw new ArgumentException("InvalidBookLayout");
        this.layout=layout;
    }
    public void Render(BookFilePlan file,string output)
    {
        using var document=WordprocessingDocument.Create(output,WordprocessingDocumentType.Document);
        var main=document.AddMainDocumentPart();
        Feed(main,CreateBody(file));
        var styles=Resource("styles.xml");
        foreach(var font in styles.Descendants(W+"rFonts"))
            foreach(var name in new[]{"ascii","eastAsia","hAnsi"})font.SetAttributeValue(W+name,layout.FontName);
        // Legacy table style has a redundant paragraph-style reference not permitted in style pPr.
        // Its font size is explicitly set on every cell paragraph; retain all actual formatting.
        styles.Descendants(W+"style").Where(s=>(string?)s.Attribute(W+"type")=="table")
            .Elements(W+"pPr").Elements(W+"pStyle").Remove();
        styles.Descendants(W+"style").Elements(W+"tblPr").Elements(W+"tblLayout").Remove();
        Feed(main.AddNewPart<StyleDefinitionsPart>(),styles);
        Feed(main.AddNewPart<DocumentSettingsPart>(),Resource("settings.xml"));
        Feed(main.AddNewPart<WebSettingsPart>(),Resource("webSettings.xml"));
        Feed(main.AddNewPart<ThemePart>(),Resource("theme1.xml"));
        var fonts=Resource("fontTable.xml");
        foreach(var font in fonts.Descendants(W+"font").Where(f=>(string?)f.Attribute(W+"name")=="PMingLiU"))
            font.SetAttributeValue(W+"name",layout.FontName);
        Feed(main.AddNewPart<FontTablePart>(),fonts);
    }
    private static XDocument Resource(string name)
    {
        using var stream=typeof(OpenXmlBookRenderer).Assembly.GetManifestResourceStream("BookWord."+name)
            ?? throw new InvalidOperationException("BookLayoutResourceMissing");
        return XDocument.Load(stream);
    }
    private static void Feed(OpenXmlPart part,XDocument xml)
    {using var stream=part.GetStream(FileMode.Create,FileAccess.Write);xml.Save(stream,SaveOptions.DisableFormatting);}
    private static XElement E(string name,params object?[] content)=>new(W+name,content);
    private static XAttribute A(string name,object value)=>new(W+name,value);
    private static XElement Value(string name,string value)=>E(name,A("val",value));
    private static XElement Properties(int size,int before,int after,int line,params object?[] extra)
        =>E("pPr",Value("pStyle","FontSize"+size),E("spacing",A("before",before),A("after",after),A("lineRule","exact"),A("line",line)),extra);
    private static XElement Paragraph(string text,XElement properties)=>E("p",properties,Runs(text));
    private static XElement Break(string? type=null)=>E("r",E("br",type is null?null:A("type",type)));
    private static IEnumerable<XElement> Runs(string text)
    {
        // Match the legacy text loader's line/tab handling while preserving ordinary whitespace.
        var index=0;
        foreach(Match match in Regex.Matches(text,"\r\n|[\r\n\t\v\f]"))
        {
            if(match.Index>index)yield return Text(text[index..match.Index]);
            yield return match.Value=="\t"?E("r",E("tab")):Break(match.Value=="\f"?"page":null);
            index=match.Index+match.Length;
        }
        if(index<text.Length)yield return Text(text[index..]);
        static XElement Text(string value)=>E("r",E("t",char.IsWhiteSpace(value[0])||char.IsWhiteSpace(value[^1])
            ?new XAttribute(XNamespace.Xml+"space","preserve"):null,value));
    }
    private static XElement Section(bool afterFirst)=>E("sectPr",
        E("pgSz",A("w",11907),A("h",16839),A("code",9)),
        E("pgMar",A("top",1417),A("right",1417),A("bottom",1417),A("left",1417),A("header",708),A("footer",708),A("gutter",0)),
        afterFirst?E("lnNumType"):null,E("cols",A("space",708)),E("docGrid",A("linePitch",360)));
    private static XDocument CreateBody(BookFilePlan file)
    {
        var body=E("body");
        for(var schoolIndex=0;schoolIndex<file.Schools.Count;schoolIndex++)
        {
            var school=file.Schools[schoolIndex];
            body.Add(Paragraph(school.RowId.ToString(CultureInfo.InvariantCulture)+"."+school.Name,
                Properties(14,200,60,220,E("ind",A("left",0),A("hanging",0)),E("contextualSpacing"))));
            var contact=E("p",Properties(10,20,0,280),Runs("網址: "),Runs(school.Website),Break(),
                Runs("創校/改制年月："),Runs(school.HistoryDates),Break());
            for(var i=0;i<school.Campuses.Count;i++)
            {
                var c=school.Campuses[i];
                contact.Add(Runs("校區: "),Runs(c.Name),Break(),Runs("地址:"),Runs(c.Address),Break(),
                    Runs("電話:"),Runs(c.Phone),Break(),Runs("傳真:"),Runs(c.Fax));
                if(i<school.Campuses.Count-1)contact.Add(Break());
            }
            body.Add(contact,Paragraph("學校簡史:",Properties(12,40,20,220)),
                Paragraph(school.Comment,Properties(10,20,0,280,E("ind",A("firstLine",480)),E("contextualSpacing"))),
                Heading("一、校長及一級行政單位主管"),Table(school.Administrators),Heading("二、學術單位及主管"));
            for(var i=0;i<school.Colleges.Count;i++)
            {
                var college=school.Colleges[i];
                body.Add(Paragraph($"({CollegeNumber(i+1)}){college.Name}",Properties(10,200,40,220,E("ind",A("left",480),A("hanging",480)))),Table(college.Managers));
            }
            if(school.OtherUnits.Rows.Count!=0)body.Add(Heading("三、其他學術單位及各類中心"),Table(school.OtherUnits));
            body.Add(E("p",E("pPr",schoolIndex<file.Schools.Count-1?Section(schoolIndex>0):null),Break("page")));
        }
        body.Add(Section(file.Schools.Count>1));
        return new(new XDeclaration("1.0","utf-8","yes"),E("document",new XAttribute(XNamespace.Xmlns+"w",W),body));
    }
    private static XElement Heading(string text)=>Paragraph(text,Properties(12,200,40,220));
    private static XElement Table(BookTable table)
    {
        var result=E("tbl",E("tblPr",Value("tblStyle","UlistBookTable"),E("tblW",A("w",5000),A("type","pct")),
            E("tblLayout",A("type","autofit")),E("tblLook",A("firstRow",1),A("lastRow",0),A("firstColumn",0),A("lastColumn",0),A("noHBand",0),A("noVBand",1),A("val","0420"))),E("tblGrid"));
        result.Add(Row(table.Headers.Select(h=>new BookCell(h,"Center")),true));
        foreach(var row in table.Rows)result.Add(Row(row,false));
        return result;
        static XElement Row(IEnumerable<BookCell> cells,bool header)
        {
            var flag=header?"100000000000":"000000000000";
            return E("tr",E("trPr",Value("cnfStyle",flag),E("cantSplit"),header?E("tblHeader"):null),
                cells.Select(cell=>E("tc",E("tcPr",Value("cnfStyle",flag),header?E("shd",A("val","clear"),A("fill","D9D9D9")):null,Value("vAlign","center")),
                    E("p",E("pPr",Value("pStyle","FontSize10"),Value("jc",cell.Alignment=="Left"?"left":"center"),Value("cnfStyle",flag)),Runs(cell.Text)))));
        }
    }
    private static string CollegeNumber(int value)
    {
        // The original IntExtension decimal-group convention is retained.
        string Within(int n)
        {
            const string digits="零一二三四五六七八九";string[] units=["","十","百","千"];var text="";var i=0;
            while(n>0){var digit=n%10;text=digits[digit]+(digit==0?"":units[i])+text;i++;n/=10;}
            text=Regex.Replace(text,"零+","零").TrimEnd('零');
            return text.StartsWith("一十",StringComparison.Ordinal)?text[1..]:text;
        }
        string[] groups=["","萬","億"];var result="";var group=0;
        while(value>0){var remainder=value%10000;if(remainder!=0){result=Within(remainder)+groups[group]+result;if(remainder<1000&&remainder!=value)result="零"+result;}group++;value/=10000;}
        return result;
    }
}
