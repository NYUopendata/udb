using System.Globalization;
using System.Text;
using GemBox.Document;
using GemBox.Document.Tables;
using IPWeb.Ulist.Application;
namespace IPWeb.Ulist.Documents;

public sealed record BookLayout(string SchemaVersion, string FontName)
{
    public static BookLayout Legacy { get; } = new("ulist.book-layout.v1","PMingLiU");
}

/// <summary>只將已組合的BookModel轉成舊版版型；不查資料、不選校、不改變業務欄位。</summary>
public sealed class GemBoxBookRenderer
{
    private readonly BookLayout layout;
    private readonly FontFile[] fonts;
    public GemBoxBookRenderer(BookLayout layout, string license, string? fontDirectory)
    {
        ValidateLayout(layout);
        if(string.IsNullOrWhiteSpace(license))throw new ArgumentException("BookLicenseMissing");
        ComponentInfo.SetLicense(license);
        if(fontDirectory is not null)
        {
            if(!Directory.Exists(fontDirectory))throw new ArgumentException("BookFontDirectoryMissing");
            FontSettings.FontsBaseDirectory=Path.GetFullPath(fontDirectory);
        }
        fonts=FontSettings.Fonts.Where(f=>string.Equals(f.FamilyName,layout.FontName,StringComparison.OrdinalIgnoreCase)).ToArray();
        if(fonts.Length==0)throw new ArgumentException("BookFontUnavailable");
        this.layout=layout;
    }
    public void Render(BookFilePlan file,string output)
    {
        var document=CreateDocument(file,layout);
        foreach(var rune in document.Content.ToString().EnumerateRunes().Distinct())
            if(!Rune.IsWhiteSpace(rune) && Rune.GetUnicodeCategory(rune) is not (UnicodeCategory.Control or UnicodeCategory.Format)
                && !fonts.Any(f=>f.ContainsCharacter(rune.Value)))throw new ArgumentException("BookFontMissingGlyph");
        document.Save(output,SaveOptions.DocxDefault);
    }
    private static void ValidateLayout(BookLayout layout)
    {
        if(layout.SchemaVersion!="ulist.book-layout.v1" || string.IsNullOrWhiteSpace(layout.FontName))throw new ArgumentException("InvalidBookLayout");
    }

    // Public to permit structure verification without requiring a paid license or deployed font.
    public static DocumentModel CreateDocument(BookFilePlan file,BookLayout layout)
    {
        ValidateLayout(layout);
        var document=new DocumentModel();document.DefaultCharacterFormat.FontName=layout.FontName;
        foreach(var size in new[]{14,12,10})
        {
            var style=new ParagraphStyle("FontSize"+size);style.CharacterFormat.Size=size;document.Styles.Add(style);
        }
        ParagraphStyle Style(int size)=>(ParagraphStyle)document.Styles["FontSize"+size];
        var tableStyle=new TableStyle("UlistBookTable");
        tableStyle.ParagraphFormat.Style=Style(10);tableStyle.ParagraphFormat.SpaceBefore=0;tableStyle.ParagraphFormat.SpaceAfter=1;
        tableStyle.ParagraphFormat.LineSpacing=12;tableStyle.ParagraphFormat.LineSpacingRule=LineSpacingRule.Exactly;
        tableStyle.ParagraphFormat.Alignment=HorizontalAlignment.Center;
        tableStyle.TableFormat.AutomaticallyResizeToFitContents=true;
        tableStyle.TableFormat.Borders.SetBorders(MultipleBorderTypes.All,BorderStyle.Single,Color.Black,0.5);
        tableStyle.ConditionalFormats[TableStyleFormatType.FirstRow].CharacterFormat.Bold=true;
        tableStyle.ConditionalFormats[TableStyleFormatType.FirstRow].CellFormat.BackgroundColor=new Color(217,217,217);
        document.Styles.Add(tableStyle);
        Paragraph Paragraph(string text,int size,double before,double after,double line)
            =>new(document,text){ParagraphFormat=new(){Style=Style(size),SpaceBefore=before,SpaceAfter=after,LineSpacing=line,LineSpacingRule=LineSpacingRule.Exactly}};
        foreach(var school in file.Schools)
        {
            var section=new Section(document);section.PageSetup.PaperType=PaperType.A4;
            if(document.Sections.Count>0){section.PageSetup.LineNumberRestartSetting=LineNumberRestartSetting.NewPage;section.PageSetup.SectionStart=SectionStart.NewPage;}
            var title=Paragraph($"{school.RowId}.{school.Name}",14,10,3,11);
            title.ParagraphFormat.LeftIndentation=0;title.ParagraphFormat.SpecialIndentation=0;title.ParagraphFormat.NoSpaceBetweenParagraphsOfSameStyle=true;
            section.Blocks.Add(title);
            var contact=new List<Inline>{new Run(document,"網址: "),new Run(document,school.Website),new SpecialCharacter(document,SpecialCharacterType.LineBreak),
                new Run(document,"創校/改制年月："),new Run(document,school.HistoryDates),new SpecialCharacter(document,SpecialCharacterType.LineBreak)};
            for(var i=0;i<school.Campuses.Count;i++)
            {
                var campus=school.Campuses[i];
                contact.Add(new Run(document,"校區: "));contact.Add(new Run(document,campus.Name));contact.Add(new SpecialCharacter(document,SpecialCharacterType.LineBreak));
                contact.Add(new Run(document,"地址:"));contact.Add(new Run(document,campus.Address));contact.Add(new SpecialCharacter(document,SpecialCharacterType.LineBreak));
                contact.Add(new Run(document,"電話:"));contact.Add(new Run(document,campus.Phone));contact.Add(new SpecialCharacter(document,SpecialCharacterType.LineBreak));
                contact.Add(new Run(document,"傳真:"));contact.Add(new Run(document,campus.Fax));
                if(i<school.Campuses.Count-1)contact.Add(new SpecialCharacter(document,SpecialCharacterType.LineBreak));
            }
            section.Blocks.Add(new Paragraph(document,contact.ToArray()){ParagraphFormat=new(){Style=Style(10),SpaceBefore=1,SpaceAfter=0,LineSpacing=14,LineSpacingRule=LineSpacingRule.Exactly}});
            section.Blocks.Add(Paragraph("學校簡史:",12,2,1,11));
            var history=Paragraph("",10,1,0,14);history.ParagraphFormat.SpecialIndentation=-24;history.ParagraphFormat.NoSpaceBetweenParagraphsOfSameStyle=true;
            history.Content.LoadText(school.Comment);section.Blocks.Add(history);
            section.Blocks.Add(Paragraph("一、校長及一級行政單位主管",12,10,2,11));section.Blocks.Add(Table(school.Administrators));
            section.Blocks.Add(Paragraph("二、學術單位及主管",12,10,2,11));
            for(var i=0;i<school.Colleges.Count;i++)
            {
                var college=school.Colleges[i];var heading=Paragraph($"({CollegeNumber(i+1)}){college.Name}",10,10,2,11);
                heading.ParagraphFormat.SpecialIndentation=24;section.Blocks.Add(heading);section.Blocks.Add(Table(college.Managers));
            }
            if(school.OtherUnits.Rows.Count!=0){section.Blocks.Add(Paragraph("三、其他學術單位及各類中心",12,10,2,11));section.Blocks.Add(Table(school.OtherUnits));}
            section.Blocks.Add(new Paragraph(document,new SpecialCharacter(document,SpecialCharacterType.PageBreak)));
            document.Sections.Add(section);
        }
        return document;
        Table Table(BookTable source)
        {
            var table=new Table(document){TableFormat=new(){PreferredWidth=new TableWidth(100,TableWidthUnit.Percentage),Style=tableStyle,StyleOptions=TableStyleOptions.FirstRow|TableStyleOptions.BandedRows}};
            var header=new TableRow(document){RowFormat=new(){AllowBreakAcrossPages=false,RepeatOnEachPage=true}};
            foreach(var text in source.Headers)header.Cells.Add(new TableCell(document,new Paragraph(document,text){ParagraphFormat=new(){Style=Style(10),Alignment=HorizontalAlignment.Center}})
            {CellFormat=new(){VerticalAlignment=VerticalAlignment.Center,BackgroundColor=new Color(217,217,217)}});
            table.Rows.Add(header);
            foreach(var values in source.Rows)
            {
                var row=new TableRow(document){RowFormat=new(){AllowBreakAcrossPages=false}};
                foreach(var value in values)
                {
                    var inlines=new List<Inline>();var lines=value.Text.Split('\n');
                    for(var i=0;i<lines.Length;i++){if(i!=0)inlines.Add(new SpecialCharacter(document,SpecialCharacterType.LineBreak));inlines.Add(new Run(document,lines[i]));}
                    var paragraph=new Paragraph(document,inlines.ToArray()){ParagraphFormat=new(){Style=Style(10),Alignment=value.Alignment=="Left"?HorizontalAlignment.Left:HorizontalAlignment.Center}};
                    row.Cells.Add(new TableCell(document,paragraph){CellFormat=new(){VerticalAlignment=VerticalAlignment.Center}});
                }
                table.Rows.Add(row);
            }
            return table;
        }
    }
    private static string CollegeNumber(int value)
    {
        // Positive college ordinals use the same decimal groups as legacy IntExtension.ToChineseNumber.
        string Within(int n)
        {
            const string digits="零一二三四五六七八九";string[] units=["","十","百","千"];var text="";var i=0;
            while(n>0){var digit=n%10;text=digits[digit]+(digit==0?"":units[i])+text;i++;n/=10;}
            text=System.Text.RegularExpressions.Regex.Replace(text,"零+","零").TrimEnd('零');
            return text.StartsWith("一十",StringComparison.Ordinal)?text[1..]:text;
        }
        string[] groups=["","萬","億"];var result="";var group=0;
        while(value>0){var remainder=value%10000;if(remainder!=0){result=Within(remainder)+groups[group]+result;if(remainder<1000 && remainder!=value)result="零"+result;}group++;value/=10000;}
        return result;
    }
}
