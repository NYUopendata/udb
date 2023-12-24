using GemBox.Document;
using GemBox.Document.Tables;
using Infrastructure.Helper.Extension;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;

namespace ImportExcel.Ulist
{
    public class GemBoxDocument
    {
        public DocumentModel DocumentDmodel { get; set; }

        public GemBoxDocument()
        {
            ComponentInfo.SetLicense("DTFX-JTJQ-6R97-ZTWA");
            DocumentDmodel = new DocumentModel();
            RegisterParagraphStyle();
            RegisterTableStyle();
        }

        private int ItemCount = 1;

        public DocumentModel ExportUlistBook(string path)
        {
            DataTable UniversityList = GetUniversityList();

            int fileItemSize = 10;
            int fileTotalItem = (int)Math.Ceiling(((double)UniversityList.Rows.Count) / fileItemSize);
            for (int fileIndex = 1; fileIndex <= fileTotalItem; fileIndex++)
            {
                DocumentDmodel.Sections.Clear();
                int numberToSkip = (fileIndex - 1) * fileItemSize;
                IEnumerable<DataRow> selectedDataRow = UniversityList.AsEnumerable().Skip(numberToSkip).Take(fileItemSize);
                string firstFileId = selectedDataRow.FirstOrDefault()["ROWID"].ToString();
                string lastFileId = selectedDataRow.LastOrDefault()["ROWID"].ToString();

                foreach (DataRow university in selectedDataRow)
                {
                    DocumentDmodel.DefaultCharacterFormat.FontName = "PMingLiU";
                    Section UniversitySection = new Section(DocumentDmodel);

                    UniversitySection.PageSetup.PaperType = PaperType.A4;
                    if (ItemCount > 1)
                    {
                        UniversitySection.PageSetup.LineNumberRestartSetting = LineNumberRestartSetting.NewPage;
                        UniversitySection.PageSetup.SectionStart = SectionStart.NewPage;
                    }

                    CreateUniversityTtile(ref UniversitySection, university);

                    CreateUniversityArea(ref UniversitySection, university);

                    CreateUniversityHistory(ref UniversitySection, university);

                    CreateAdminiManager(ref UniversitySection, university);

                    CreateScienceAdminiManager(ref UniversitySection, university);

                    CreateOtherAdminManager(ref UniversitySection, university);

                    UniversitySection.Blocks.Add(new Paragraph(DocumentDmodel, new SpecialCharacter(DocumentDmodel, SpecialCharacterType.PageBreak)));

                    DocumentDmodel.Sections.Add(UniversitySection);

                    ItemCount++;
                }
                string[] filePath = path.Split('\\');
                string NewfilePath = $@"{string.Join(@"\\", filePath.Take(filePath.Length - 1))}\\{firstFileId}-{lastFileId}.docx";
                DocumentDmodel.Save(NewfilePath);
            }

            return DocumentDmodel;
        }

        public void RegisterParagraphStyle()
        {
            ParagraphStyle FontSize14 = new ParagraphStyle("FontSize14");
            FontSize14.CharacterFormat.Size = 14;
            DocumentDmodel.Styles.Add(FontSize14);

            ParagraphStyle FontSize12 = new ParagraphStyle("FontSize12");
            FontSize12.CharacterFormat.Size = 12;
            DocumentDmodel.Styles.Add(FontSize12);

            ParagraphStyle FontSize10 = new ParagraphStyle("FontSize10");
            FontSize10.CharacterFormat.Size = 10;
            DocumentDmodel.Styles.Add(FontSize10);
        }

        public ParagraphStyle GetParagraphStyle(string Name)
        {
            return DocumentDmodel.Styles.Where(x => x.Name.Equals(Name)).SingleOrDefault() as ParagraphStyle;
        }

        public void RegisterTableStyle()
        {
            DocumentDmodel.Styles.Add(SetDocumentAllTable());
        }

        public TableStyle GetTableStyle(string Name)
        {
            return DocumentDmodel.Styles.Where(x => x.Name.Equals(Name)).SingleOrDefault() as TableStyle;
        }

        public TableStyle SetDocumentAllTable()
        {
            TableStyle custom = new TableStyle("UlistBookTable")
            {
                ParagraphFormat =
            {
                    Style = GetParagraphStyle("FontSize10"),
                    SpaceBefore=0,
                    SpaceAfter = 1,
                    LineSpacing = 12,
                    LineSpacingRule = LineSpacingRule.Exactly,
                    Alignment=HorizontalAlignment.Center
            },
                TableFormat =
                {
                    //RowBandSize = 2,
                    //ColumnBandSize = 1,
                    //IndentFromLeft = 0d,
                    //DefaultCellPadding = new Padding(108 / 20d, 0d)
                }
            };
            custom.TableFormat.AutomaticallyResizeToFitContents = true;
            custom.TableFormat.Borders.SetBorders(MultipleBorderTypes.All, BorderStyle.Single, Color.Black, 0.5);

            var firstRowFormat = custom.ConditionalFormats[TableStyleFormatType.FirstRow];
            firstRowFormat.CharacterFormat.Bold = true;
            firstRowFormat.CellFormat.BackgroundColor = new Color(217, 217, 217);

            return custom;
        }

        public void CreateUniversityTtile(ref Section TargetSection, DataRow University)
        {
            //ListStyle numberList = new ListStyle(ListTemplateType.NumberWithDot);
            Paragraph UniversityTitle = new Paragraph(DocumentDmodel, string.Format("{0}.{1}", University["ROWID"].ToString(), University["UNIVERSITY_NAME"].ToString()))
            {
                ParagraphFormat = new ParagraphFormat()
                {
                    LeftIndentation = 0,
                    SpecialIndentation = 0,
                    Style = GetParagraphStyle("FontSize14"),
                    SpaceBefore = 10,
                    SpaceAfter = 3,
                    LineSpacing = 11,
                    LineSpacingRule = LineSpacingRule.Exactly
                }
            };
            //UniversityTitle.ListFormat.Style = numberList;
            UniversityTitle.ParagraphFormat.NoSpaceBetweenParagraphsOfSameStyle = true;
            TargetSection.Blocks.Add(UniversityTitle);
        }

        public void CreateUniversityArea(ref Section TargetSection, DataRow University)
        {
            List<Inline> itemList = new List<Inline>()
                {
                    new Run(DocumentDmodel, "網址: "),
                    new Run(DocumentDmodel, University["WEB_ADDRESS"].ToString()),
                    new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak),
                    new Run(DocumentDmodel, "創校/改制年月："),
                    new Run(DocumentDmodel, GetUniversityDetail(University["UNIVERSITY_KEY"].ToString())),
                        new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak)
                };
            DataTable Area = GetUniversityArea(University["UNIVERSITY_KEY"].ToString());
            int AreaCount = 1;
            foreach (DataRow drArea in Area.Rows)
            {
                string Ext = string.Empty;
                if (!string.IsNullOrEmpty(drArea["EXTENSION"].ToString()))
                {
                    if (!drArea["EXTENSION"].ToString().Contains("無"))
                        Ext = "#" + drArea["EXTENSION"].ToString();
                }
                string Fax = string.Empty;
                if (drArea["AREA_FAX_NUMBER"].ToString().Contains("無") | drArea["FAX"].ToString().Contains("無"))
                    Fax = "無";
                else
                    Fax = string.Format("({0}){1}", drArea["AREA_FAX_NUMBER"].ToString(), drArea["FAX"].ToString());

                itemList.Add(new Run(DocumentDmodel, "校區: "));
                itemList.Add(new Run(DocumentDmodel, drArea["AREA_NAME"].ToString()));
                itemList.Add(new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak));
                itemList.Add(new Run(DocumentDmodel, "地址:"));
                itemList.Add(new Run(DocumentDmodel, string.Format("({0}){1}", drArea["ADDRESS_NUMBER"].ToString(), drArea["ADDRESS"].ToString())));
                itemList.Add(new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak));
                itemList.Add(new Run(DocumentDmodel, "電話:"));
                itemList.Add(new Run(DocumentDmodel, string.Format("({0}){1}", drArea["AREA_PHONE_NUMBER"].ToString(), drArea["PHONE"].ToString() + Ext)));
                itemList.Add(new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak));
                itemList.Add(new Run(DocumentDmodel, "傳真:"));
                itemList.Add(new Run(DocumentDmodel, Fax));
                if (AreaCount < Area.Rows.Count)
                    itemList.Add(new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak));
                else
                    break;
                AreaCount++;
            }
            TargetSection.Blocks.Add(new Paragraph(DocumentDmodel, itemList.ToArray())
            {
                ParagraphFormat = new ParagraphFormat()
                {
                    Style = GetParagraphStyle("FontSize10"),
                    SpaceBefore = 1,
                    SpaceAfter = 0,
                    LineSpacing = 14,
                    LineSpacingRule = LineSpacingRule.Exactly
                }
            }
            );
        }

        public void CreateUniversityHistory(ref Section TargetSection, DataRow University)
        {
            Paragraph CommentTitle = new Paragraph(DocumentDmodel, new Run(DocumentDmodel, "學校簡史:"))
            {
                ParagraphFormat = new ParagraphFormat()
                {
                    Style = GetParagraphStyle("FontSize12"),
                    SpaceBefore = 2,
                    SpaceAfter = 1,
                    LineSpacing = 11,
                    LineSpacingRule = LineSpacingRule.Exactly
                }
            };
            TargetSection.Blocks.Add(CommentTitle);

            Paragraph Comment = new Paragraph(DocumentDmodel)
            {
                ParagraphFormat = new ParagraphFormat()
                {
                    Style = GetParagraphStyle("FontSize10"),
                    SpecialIndentation = -24,
                    SpaceBefore = 1,
                    SpaceAfter = 0,
                    LineSpacing = 14,
                    LineSpacingRule = LineSpacingRule.Exactly,
                    NoSpaceBetweenParagraphsOfSameStyle = true
                }
            };
            Comment.Content.LoadText(University["COMMENT"].ToString());
            TargetSection.Blocks.Add(Comment);
        }

        public void CreateAdminiManager(ref Section TargetSection, DataRow University)
        {
            Paragraph AdminManager = new Paragraph(DocumentDmodel, new Run(DocumentDmodel, "一、校長及一級行政單位主管"))
            { ParagraphFormat = new ParagraphFormat() { Style = GetParagraphStyle("FontSize12"), SpaceBefore = 10, SpaceAfter = 2, LineSpacing = 11, LineSpacingRule = LineSpacingRule.Exactly } }; ;
            TargetSection.Blocks.Add(AdminManager);
            DataTable dtAdmin = GetAdminManager(University["UNIVERSITY_KEY"].ToString());
            ////職稱 姓名  電話號碼 分機  傳真號碼 E-Mail
            string[] AdminRowTtile = { "職稱", "姓名", "電話號碼", "分機", "傳真號碼", "E-Mail" };
            string[] AdminColumn = { "ORGAN", "TEACHER_NAME", "PHONE", "EXTENSION", "FAX", "EMAIL" };
            HorizontalAlignment[] ContentAlignment = { HorizontalAlignment.Left
                    , HorizontalAlignment.Center, HorizontalAlignment.Center
                    , HorizontalAlignment.Center, HorizontalAlignment.Center
                    , HorizontalAlignment.Left };
            TargetSection.Blocks.Add(CreateTableCell(dtAdmin, AdminRowTtile, AdminColumn, ContentAlignment, false));
        }

        public void CreateScienceAdminiManager(ref Section TargetSection, DataRow University)
        {
            Paragraph ScienceManager = new Paragraph(DocumentDmodel, new Run(DocumentDmodel, "二、學術單位及主管"))
            { ParagraphFormat = new ParagraphFormat() { Style = GetParagraphStyle("FontSize12"), SpaceBefore = 10, SpaceAfter = 2, LineSpacing = 11, LineSpacingRule = LineSpacingRule.Exactly } };
            TargetSection.Blocks.Add(ScienceManager);

            DataTable CollegeDt = GetCollege(University["UNIVERSITY_KEY"].ToString());
            int CollegeCount = 1;
            foreach (DataRow drCollege in CollegeDt.Rows)
            {
                string test = "123";
                ListStyle list = new ListStyle("123", ListTemplateType.NumberWithBracket);
                Paragraph College = new Paragraph(DocumentDmodel, new Run(DocumentDmodel, string.Format("({0}){1}", CollegeCount.ToChineseNumber(), drCollege["COLLEGE_NAME"].ToString())) { CharacterFormat = new CharacterFormat() })
                {
                    ParagraphFormat = new ParagraphFormat()
                    {
                        Style = GetParagraphStyle("FontSize10"),
                        SpecialIndentation = 24,
                        SpaceBefore = 10,
                        SpaceAfter = 2,
                        LineSpacing = 11,
                        LineSpacingRule = LineSpacingRule.Exactly
                    }
                };
                //College.ListFormat.Style = list;
                TargetSection.Blocks.Add(College);

                DataTable DtColegeAdmin = GetCollegeAdminManager(University["UNIVERSITY_KEY"].ToString(), drCollege["COLLEGE_KEY"].ToString());
                //院系所名稱 學制  職稱 姓名  電話號碼 分機  傳真號碼 E-Mail
                string[] ColegeAdminRowTtile = { "院系所名稱", "學制", "職稱", "姓名", "電話號碼", "分機", "傳真號碼", "E-Mail" };
                string[] ColegeAdminColumn = { "DEPARTMENT_NAME", "DEP_DET_NAME", "JOB_TITLE", "TEACHER_NAME", "PHONE", "EXTENSION", "FAX", "EMAIL" };
                HorizontalAlignment[] ContentAlignment = { HorizontalAlignment.Left
                    , HorizontalAlignment.Left, HorizontalAlignment.Center
                    , HorizontalAlignment.Center, HorizontalAlignment.Center
                     , HorizontalAlignment.Center, HorizontalAlignment.Center
                    , HorizontalAlignment.Left };
                TargetSection.Blocks.Add(CreateTableCell(DtColegeAdmin, ColegeAdminRowTtile, ColegeAdminColumn, ContentAlignment, true));
                CollegeCount++;
            }
        }

        public void CreateOtherAdminManager(ref Section TargetSection, DataRow University)
        {
            DataTable DtUnitAdmin = GetUnitAdminManager(University["UNIVERSITY_KEY"].ToString());
            if (DtUnitAdmin.Rows.Count == 0)
                return;
            Paragraph OtherScienceManager = new Paragraph(DocumentDmodel,
                    new Run(DocumentDmodel, "三、其他學術單位及各類中心"))
            { ParagraphFormat = new ParagraphFormat() { Style = GetParagraphStyle("FontSize12"), SpaceBefore = 10, SpaceAfter = 2, LineSpacing = 11, LineSpacingRule = LineSpacingRule.Exactly } };
            TargetSection.Blocks.Add(OtherScienceManager);
            string[] UnitColumnValue = { "ORGAN", "JOB_TITLE", "TEACHER_NAME", "PHONE", "EXTENSION", "FAX", "EMAIL" };
            string[] UnitAdminHeader = { "單位名稱", "職稱", "姓名", "電話號碼", "分機", "傳真號碼", "E-Mail" };
            HorizontalAlignment[] ContentAlignment = { HorizontalAlignment.Left
                     , HorizontalAlignment.Center
                    , HorizontalAlignment.Center, HorizontalAlignment.Center
                     , HorizontalAlignment.Center, HorizontalAlignment.Center
                    , HorizontalAlignment.Left };
            TargetSection.Blocks.Add(CreateTableCell(DtUnitAdmin, UnitAdminHeader, UnitColumnValue, ContentAlignment, true));
        }

        public Table CreateTableCell(DataTable TargetData, string[] Header, string[] Column, HorizontalAlignment[] ParagraphAlignment, bool FaxLineBreak)
        {
            Table table = new Table(DocumentDmodel)
            {
                TableFormat = new TableFormat()
                {
                    PreferredWidth = new TableWidth(100, TableWidthUnit.Percentage),
                    Style = GetTableStyle("UlistBookTable"),
                    StyleOptions = TableStyleOptions.FirstRow | TableStyleOptions.BandedRows
                }
            };
            int tableRowCount = TargetData.Rows.Count;
            int tableColumnCount = Column.Length;

            ///Create Header
            TableRow Titlerow = new TableRow(DocumentDmodel) { RowFormat = new TableRowFormat() { AllowBreakAcrossPages = false, RepeatOnEachPage = true } };
            foreach (string title in Header)
            {
                Paragraph para = new Paragraph(DocumentDmodel, title)
                {
                    ParagraphFormat = new ParagraphFormat()
                    {
                        Style = GetParagraphStyle("FontSize10"),
                        Alignment = HorizontalAlignment.Center
                    }
                };
                Titlerow.Cells.Add(new TableCell(DocumentDmodel, para)
                {
                    CellFormat = new TableCellFormat()
                    {
                        VerticalAlignment = VerticalAlignment.Center,
                        BackgroundColor = new Color(217, 217, 217)
                    }
                });
            }
            table.Rows.Add(Titlerow);

            ///Create Content
            for (int RowIndex = 0; RowIndex < tableRowCount; RowIndex++)
            {
                TableRow row = new TableRow(DocumentDmodel) { RowFormat = new TableRowFormat() { AllowBreakAcrossPages = false } };
                Paragraph para;
                table.Rows.Add(row);
                for (int ColumnIndex = 0; ColumnIndex < tableColumnCount; ColumnIndex++)
                {
                    string Value = TargetData.Rows[RowIndex][Column[ColumnIndex].ToString()].ToString();
                    if (Header[ColumnIndex].ToString().Contains("電話") || Header[ColumnIndex].ToString().Contains("分機") || Header[ColumnIndex].ToString().Contains("傳真"))
                    {
                        if (string.IsNullOrEmpty(Value)
                            || Value.Contains("NULL")
                            || Value == "-"
                            || Value.Contains("無")
                            )
                            Value = "無";
                        else
                        {
                            string[] Number = Value.Split('-');
                            if (Number[0].Length == 1)
                                Number[0] = Number[0].ToString().PadLeft(2, '0');
                            string NewNumber = string.Empty;
                            foreach (string obj in Number)
                            {
                                if (obj.Length > 0)
                                {
                                    if (string.IsNullOrEmpty(NewNumber))
                                        NewNumber = NewNumber + obj;
                                    else
                                        NewNumber = NewNumber + "-" + obj;
                                }
                            }
                            Value = NewNumber;
                        }
                        if (Header[ColumnIndex].ToString().Contains("傳真") && FaxLineBreak)
                        {
                            if (Value.Contains("轉"))
                            {
                                string[] FaxArray = Value.Split('轉');
                                para = new Paragraph(DocumentDmodel, new Run(DocumentDmodel, FaxArray[0]), new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak), new Run(DocumentDmodel, string.Format("轉{0}", FaxArray[1]))) { ParagraphFormat = new ParagraphFormat() { Alignment = ParagraphAlignment[ColumnIndex], Style = GetParagraphStyle("FontSize10") } };
                            }
                            else
                                para = new Paragraph(DocumentDmodel, Value) { ParagraphFormat = new ParagraphFormat() { Alignment = ParagraphAlignment[ColumnIndex], Style = GetParagraphStyle("FontSize10") } };
                        }
                        else
                            para = new Paragraph(DocumentDmodel, Value) { ParagraphFormat = new ParagraphFormat() { Alignment = ParagraphAlignment[ColumnIndex], Style = GetParagraphStyle("FontSize10") } };
                    }
                    else
                        para = new Paragraph(DocumentDmodel, Value) { ParagraphFormat = new ParagraphFormat() { Alignment = ParagraphAlignment[ColumnIndex], Style = GetParagraphStyle("FontSize10") } };
                    if (Header[ColumnIndex].ToString().Contains("職稱"))
                    {
                        if (Value.Contains("教務長"))
                            Value = "教務長";
                        if (Value.Contains("學務長"))
                            Value = "學務長";
                        if (Value.Contains("總務長"))
                            Value = "總務長";
                        if (Value.Contains("研發長"))
                            Value = "研發長";
                        if (Value.Contains("主任秘書"))
                            Value = "主任秘書";
                        para = new Paragraph(DocumentDmodel, Value) { ParagraphFormat = new ParagraphFormat() { Alignment = ParagraphAlignment[ColumnIndex], Style = GetParagraphStyle("FontSize10") } };
                    }
                    row.Cells.Add(new TableCell(DocumentDmodel, para) { CellFormat = new TableCellFormat() { VerticalAlignment = VerticalAlignment.Center } });
                }
            }
            return table;
        }

        public DataTable GetUniversityList()
        {
            DataTable dt = new DataTable();
            string sql = @"SELECT * FROM ULISTBOOK_UNIVERSITY_LIST
ORDER BY UNIVERSITY_TYPE_SEQ,BUILD_TYPE_SEQ";
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "SYS_B_UNIVERSITY");
            return dt;
        }

        public string GetUniversityDetail(string UNIID)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@" SELECT DISTINCT  U.UNIVERSITY_ID,UD.MODFIY_TYPE,UD.DATE  FROM SYS_B_UNIVERSITY U
 INNER JOIN SYS_B_UNIVERSITY_DETAIL UD ON U.UNIVERSITY_KEY=UD.UNIVERSITY_KEY
 WHERE U.UNIVERSITY_KEY IN ('{0}') AND U.IMPORT_TYPE='SECOND'
 ORDER BY UD.DATE

 ", UNIID);
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "SYS_B_UNIVERSITY_DETAIL");
            var names = from DataRow row in dt.Rows
                        select (string)row["DATE"];
            string[] arr = names.ToArray();
            string str = string.Join("、", arr);
            return str;
        }

        public DataTable GetUniversityArea(string UNIID)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@"  SELECT A.*  FROM SYS_B_UNIVERSITY U
 INNER JOIN SYS_B_UNIVERSITY_AREA A ON U.UNIVERSITY_KEY=A.UNIVERSITY_KEY
 WHERE U.UNIVERSITY_KEY='{0}' AND U.IMPORT_TYPE='SECOND'
 ORDER BY A.UNIVERSITY_TYPE ", UNIID);
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "SYS_B_UNIVERSITY_AREA");
            return dt;
        }

        public DataTable GetAdminManager(string UNIID)
        {
            DataTable dt = new DataTable();
            string sql = $@"
SELECT
CASE WHEN A.IS_AGENT ='Y' THEN '代理'+A.G_ORGAN ELSE A.G_ORGAN END AS ORGAN
,A.TEACHER_NAME
,A.PHONE
,A.EXTENSION
,A.FAX,A.EMAIL
,A.IS_AGENT

FROM (
SELECT A.G_ORGAN,A.TEACHER_NAME,A.EMAIL,A.PHONE,A.EXTENSION,A.FAX,A.SEQ,A.IS_AGENT FROM (

SELECT DISTINCT RRA.UNIVERSITY_KEY,RRA.UNIVERSITY_ID,RRA.UNIVERSITY_TYPE,RRA.UNIVERSITY_NAME,RRA.JOB_TITLE,RRA.ORGAN,RE.ORGANE AS R_ORGAN,RRA.SEQ,RE.ORGAN_SEQ,RRA.COUNT
,RRA.G_ORGAN,RRA.TEACHER_NAME,RRA.EMAIL,RRA.PHONE,RRA.EXTENSION,RRA.FAX,RRA.IS_AGENT
 FROM ORAGAN_RELATION RE

 LEFT JOIN (

SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,RE.ORGANE AS R_ORGAN,
CASE WHEN T.JOB_TITLE LIKE '%副%' THEN  RE.SEQ+1 ELSE RE.SEQ END AS SEQ
,COUNT(*) AS COUNT
,T.ORGAN+T.JOB_TITLE AS G_ORGAN,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX,T.IS_AGENT
FROM ORAGAN_RELATION RE
LEFT OUTER JOIN SYS_B_TEACHER T ON RE.R_ORGAN=T.ORGAN
INNER JOIN SYS_B_UNI_TEA UT ON T.TEACHER_KEY=UT.TEACHER_KEY
INNER JOIN SYS_B_UNIVERSITY U ON UT.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE T.TEACHER_TYPE='Manager' AND U.IMPORT_TYPE='SECOND'
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,RE.ORGANE,RE.SEQ,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER,T.PHONE,T.EXTENSION,T.AREA_FAX_NUMBER,T.FAX,T.IS_AGENT
 HAVING COUNT(*) > 0) RRA ON RE.ORGANE =RRA.R_ORGAN

UNION ALL

SELECT A.UNIVERSITY_KEY,A.UNIVERSITY_ID,A.UNIVERSITY_TYPE,A.UNIVERSITY_NAME,A.JOB_TITLE,A.ORGAN,'校長' AS R_ORGAN,0 AS SEQ,0 AS ORGAN_SEQ,A.COUNT
,A.G_ORGAN,A.TEACHER_NAME,A.EMAIL,A.PHONE,A.EXTENSION,A.FAX,A.IS_AGENT
FROM (
SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,COUNT(*) AS COUNT
,T.JOB_TITLE AS G_ORGAN,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX,T.IS_AGENT
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON T.TEACHER_KEY=UT.TEACHER_KEY
WHERE T.TEACHER_TYPE='President' AND U.IMPORT_TYPE='SECOND'
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,T.IS_AGENT
,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER,T.PHONE,T.EXTENSION,T.AREA_FAX_NUMBER,T.FAX
 HAVING COUNT(*) > 0) A

UNION ALL

SELECT B.UNIVERSITY_KEY,B.UNIVERSITY_ID,B.UNIVERSITY_TYPE,B.UNIVERSITY_NAME,B.JOB_TITLE,B.ORGAN,'副校長' AS R_ORGAN,1 AS SEQ,1 AS ORGAN_SEQ,B.COUNT
,B.G_ORGAN,B.TEACHER_NAME,B.EMAIL,B.PHONE,B.EXTENSION,B.FAX,B.IS_AGENT
FROM (
SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,COUNT(*) AS COUNT
,T.JOB_TITLE AS G_ORGAN,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX,T.IS_AGENT
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON T.TEACHER_KEY=UT.TEACHER_KEY
WHERE T.TEACHER_TYPE='V_President'  AND U.IMPORT_TYPE='SECOND'
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN
,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER,T.PHONE,T.EXTENSION,T.AREA_FAX_NUMBER,T.FAX,T.IS_AGENT HAVING COUNT(*) > 0)B
) A
WHERE A.UNIVERSITY_KEY='{UNIID}'

UNION ALL

SELECT T.ORGAN+T.JOB_TITLE AS ORGAN,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX,99 AS SEQ,T.IS_AGENT
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON UT.TEACHER_KEY =T.TEACHER_KEY
LEFT JOIN SYS_B_UNIT UU ON U.UNIVERSITY_KEY=UU.UNIVERSITY_KEY AND T.ORGAN=UU.UNIT_NAME
WHERE
T.TEACHER_TYPE='Manager' AND U.UNIVERSITY_KEY='{UNIID}' AND U.IMPORT_TYPE='SECOND' AND UNIT_TYPE='Admin' AND ORGAN NOT IN
(
SELECT A.ORGAN FROM (

SELECT DISTINCT RRA.UNIVERSITY_KEY,RRA.UNIVERSITY_ID,RRA.UNIVERSITY_TYPE,RRA.UNIVERSITY_NAME,RRA.JOB_TITLE,RRA.ORGAN,RE.ORGANE AS R_ORGAN,RRA.SEQ,RE.ORGAN_SEQ,RRA.COUNT
 FROM ORAGAN_RELATION RE

 LEFT JOIN (

SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,RE.ORGANE AS R_ORGAN,
CASE WHEN T.JOB_TITLE LIKE '%副%' THEN  RE.SEQ+1 ELSE RE.SEQ END AS SEQ
,COUNT(*) AS COUNT
FROM ORAGAN_RELATION RE
LEFT OUTER JOIN SYS_B_TEACHER T ON RE.R_ORGAN=T.ORGAN
INNER JOIN SYS_B_UNI_TEA UT ON T.TEACHER_KEY=UT.TEACHER_KEY
INNER JOIN SYS_B_UNIVERSITY U ON UT.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE
T.TEACHER_TYPE='Manager' AND U.IMPORT_TYPE='SECOND'
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,RE.ORGANE,RE.SEQ HAVING COUNT(*) > 0) RRA ON RE.ORGANE =RRA.R_ORGAN

UNION ALL

SELECT A.UNIVERSITY_KEY,A.UNIVERSITY_ID,A.UNIVERSITY_TYPE,A.UNIVERSITY_NAME,A.JOB_TITLE,A.ORGAN,'校長' AS R_ORGAN,0 AS SEQ,0 AS ORGAN_SEQ,A.COUNT FROM (
SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,COUNT(*) AS COUNT
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON T.TEACHER_KEY=UT.TEACHER_KEY
WHERE T.TEACHER_TYPE='Manager' AND U.IMPORT_TYPE='SECOND'
AND (
T.JOB_TITLE LIKE '%校長%'
AND T.JOB_TITLE NOT LIKE '%副校長%'
)
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN HAVING COUNT(*) > 0) A

UNION ALL

SELECT B.UNIVERSITY_KEY,B.UNIVERSITY_ID,B.UNIVERSITY_TYPE,B.UNIVERSITY_NAME,B.JOB_TITLE,B.ORGAN,'副校長' AS R_ORGAN,1 AS SEQ,1 AS ORGAN_SEQ,B.COUNT FROM (
SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,COUNT(*) AS COUNT
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON T.TEACHER_KEY=UT.TEACHER_KEY
WHERE T.TEACHER_TYPE='Manager' AND U.IMPORT_TYPE='SECOND'
AND (
T.JOB_TITLE LIKE '%副校長%'
)
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN HAVING COUNT(*) > 0)B
) A
WHERE A.UNIVERSITY_KEY='{UNIID}'
)
)A
ORDER BY A.SEQ, A.G_ORGAN COLLATE Chinese_PRC_Stroke_ci_as";
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "UNI_MANAGER");
            return dt;
        }

        public DataTable GetCollege(string UNIID)
        {
            string sql = $@"SELECT distinct C.*,CASE WHEN C.COLLEGE_NAME='不分院' THEN 99 ELSE 0 END AS SEQ
    FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_COLLEGE C ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
inner join SYS_B_COLLEGE_GROUP cg on c.COLLEGE_KEY=cg.COLLEGE_KEY
inner join SYS_B_DEPARTMENT d on cg.DEPARTMENT_KEY=d.DEPARTMENT_KEY
inner join SYS_B_DEP_DET dd on d.DEPARTMENT_KEY=dd.DEPARTMENT_KEY
 WHERE U.UNIVERSITY_KEY='{UNIID}' AND U.IMPORT_TYPE='SECOND' and dd.STATUS='y'
 order by c.COLLEGE_KEY
";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "SYS_B_COLLEGE");
            return dt;
        }

        public DataTable GetCollegeAdminManager(string UNIID, string COLKEY)
        {
            DataTable dt = new DataTable();
            string sql = $@"

SELECT
DISTINCT

DEPARTMENT_NAME
,DEP_DET_NAME
,JOB_TITLE
,TEACHER_NAME
,PHONE
,EXTENSION
,FAX
,EMAIL
,N.UNIVERSITY_ID,N.COLLEGE_NAME,N.DEPARTMENT_ID
FROM
(

SELECT U.UNIVERSITY_ID,U.UNIVERSITY_NAME,C.COLLEGE_KEY,C.COLLEGE_NAME,'' AS DEPARTMENT_KEY,''AS DEPARTMENT_ID,C.COLLEGE_NAME AS DEPARTMENT_NAME
,''AS DEP_DET_NAME
	,CASE WHEN T.IS_AGENT='Y' THEN '代理'+T.JOB_TITLE ELSE T.JOB_TITLE END AS JOB_TITLE
	,T.TEACHER_NAME,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX,T.EMAIL,T.IS_AGENT
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_COLLEGE C ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
INNER JOIN SYS_B_COL_TEA CT ON C.COLLEGE_KEY=CT.COLLEGE_KEY
INNER JOIN SYS_B_TEACHER T ON CT.TEACHER_KEY=T.TEACHER_KEY AND T.TEACHER_TYPE='Manager'
WHERE U.UNIVERSITY_KEY = '{UNIID}' AND C.COLLEGE_KEY='{COLKEY}' AND U.IMPORT_TYPE ='SECOND'
UNION ALL
SELECT DISTINCT U.UNIVERSITY_ID, UNIVERSITY_NAME, C.COLLEGE_KEY
 , COLLEGE_NAME, DEP.DEPARTMENT_KEY, DEP.DEPARTMENT_ID, DEPARTMENT_NAME
  ,STUFF ((SELECT '、' +QUERY_EDU_SYSTEM FROM (
  SELECT DISTINCT TOP 20  A.QUERY_EDU_SYSTEM,A.SORING_CODE FROM
  (
   SELECT DISTINCT TOP 20  QE.QUERY_EDU_SYSTEM,QE.SORING_CODE
  FROM SYS_B_DEP_DET S
  LEFT JOIN SYS_SYSTEM_DET D ON S.DEP_DET_ID=D.SYSTEM_DET_KEY
  LEFT JOIN SYS_QUERY_EDU_SYSTEM QE ON D.SCHOOL_SYSTEM=QE.BASIC_EDU_SYSTEM
  WHERE S.DEPARTMENT_KEY =DEP.DEPARTMENT_KEY  AND S.STATUS='Y'
 )A ORDER BY A.SORING_CODE)A
  FOR XML PATH('')),1,1,'') AS DEP_DET_NAME
		  ,CASE WHEN T.IS_AGENT='Y' THEN '代理'+T.JOB_TITLE ELSE T.JOB_TITLE END AS JOB_TITLE
		 ,T.TEACHER_NAME,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER +'-'+T.FAX AS FAX,T.EMAIL,T.IS_AGENT
 FROM SYS_B_UNIVERSITY U
 INNER JOIN SYS_B_COLLEGE C ON U.UNIVERSITY_KEY = C.UNIVERSITY_KEY
 INNER JOIN SYS_B_COLLEGE_GROUP CG ON C.COLLEGE_KEY = CG.COLLEGE_KEY
 INNER JOIN SYS_B_DEPARTMENT DEP ON CG.DEPARTMENT_KEY = DEP.DEPARTMENT_KEY
 LEFT JOIN
 (SELECT D.DEPARTMENT_KEY,T.* FROM SYS_B_TEACHER T
 INNER JOIN SYS_B_DEP_TEA DT ON T.TEACHER_KEY=DT.TEACHER_KEY
 INNER JOIN SYS_B_DEPARTMENT D ON DT.DEPARTMENT_KEY=D.DEPARTMENT_KEY
 WHERE T.TEACHER_TYPE='Manager') T ON DEP.DEPARTMENT_KEY=T.DEPARTMENT_KEY
 LEFT JOIN SYS_B_DEP_DET DD ON DEP.DEPARTMENT_KEY = DD.DEPARTMENT_KEY
 LEFT JOIN SYS_SYSTEM_DET SD on DD.DEP_DET_ID = SD.SYSTEM_DET_KEY
WHERE
U.UNIVERSITY_KEY = '{UNIID}' AND C.COLLEGE_KEY='{COLKEY}' AND
DD.STATUS='Y' AND U.IMPORT_TYPE ='SECOND'
) N
ORDER BY N.UNIVERSITY_ID,N.COLLEGE_NAME,N.DEPARTMENT_ID";
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "COLLEGE_DETAIL");
            return dt;
        }

        public DataTable GetUnitAdminManager(string UNIID)
        {
            DataTable dt = new DataTable();
            string sql = $@"SELECT ORGAN,T.TEACHER_NAME
		  ,CASE WHEN T.IS_AGENT='Y' THEN '代理'+T.JOB_TITLE ELSE T.JOB_TITLE END AS JOB_TITLE
,CASE WHEN T.AREA_PHONE_NUMBER='無' OR T.PHONE='無' THEN '無' ELSE T.AREA_PHONE_NUMBER+'-'+T.PHONE END AS PHONE
,T.EXTENSION
,CASE WHEN T.AREA_FAX_NUMBER='無' OR T.FAX='無' THEN '無' ELSE T.AREA_FAX_NUMBER+'-'+T.FAX END AS FAX,T.EMAIL
, T.IS_AGENT
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON UT.TEACHER_KEY =T.TEACHER_KEY
LEFT JOIN SYS_B_UNIT UU ON U.UNIVERSITY_KEY=UU.UNIVERSITY_KEY AND T.ORGAN=UU.UNIT_NAME
WHERE
T.TEACHER_TYPE='Manager' AND U.IMPORT_TYPE='SECOND'
AND UNIT_TYPE IN ('Science','Other')
AND U.UNIVERSITY_KEY='{UNIID}'";
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "UNIT_DETAIL");
            return dt;
        }
    }
}