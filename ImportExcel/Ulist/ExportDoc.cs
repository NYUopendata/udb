using GemBox.Document;
using GemBox.Document.Tables;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ImportExcel.Ulist
{
    public class GemBoxDocument
    {
        public DocumentModel DocumentDmodel { get; set; }

        public GemBoxDocument()
        {
            ComponentInfo.SetLicense("DTFX-JTJQ-6R97-ZTWA");
        }

        public DocumentModel ExportUlistBook()
        {
            DocumentDmodel = new DocumentModel();

            // First create list style.
            ListStyle numberList = new ListStyle(ListTemplateType.NumberWithDot);
            List<Paragraph> ParagraphList = new List<Paragraph>();
            DataTable UniversityList = GetUniversityList();
            foreach (DataRow university in UniversityList.Rows)
            {
                Section UniversitySection = new Section(DocumentDmodel);
                string UniversityKey = university["UNIVERSITY_KEY"].ToString();
                // Then set Paragraph.ListFormat.Style and ParagraphListFormat.ListLevelNumber.
                Paragraph UniversityTitle = new Paragraph(DocumentDmodel, university["UNIVERSITY_NAME"].ToString());
                UniversityTitle.ListFormat.Style = numberList;
                UniversityTitle.ParagraphFormat.NoSpaceBetweenParagraphsOfSameStyle = true;
                UniversitySection.Blocks.Add(UniversityTitle);

                Paragraph WebAddress = new Paragraph(DocumentDmodel, new Run(DocumentDmodel, "網址: "),
                    new Run(DocumentDmodel, university["WEB_ADDRESS"].ToString())
                    {
                        CharacterFormat = new CharacterFormat()
                        {
                            UnderlineColor = Color.Blue,
                            UnderlineStyle = UnderlineType.Single
                        }
                    },
                    new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak),
                    new Run(DocumentDmodel, "創校/改制年月："),
                    new Run(DocumentDmodel, GetUniversityDetail(UniversityKey))
                    {
                        CharacterFormat = new CharacterFormat()
                        {
                            //Bold = true
                        }
                    });
                UniversitySection.Blocks.Add(WebAddress);

                DataTable Area = GetUniversityArea(UniversityKey);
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

                    UniversitySection.Blocks.Add(new Paragraph(DocumentDmodel
                        , new Run(DocumentDmodel, "校區: "),
                    new Run(DocumentDmodel, drArea["AREA_NAME"].ToString())
                    {
                        CharacterFormat = new CharacterFormat()
                        {
                            //UnderlineColor = Color.Blue,
                            //UnderlineStyle = UnderlineType.Single
                        }
                    },
                    new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak),
                    new Run(DocumentDmodel, "地址:"),
                    new Run(DocumentDmodel, string.Format("({0}){1}", drArea["ADDRESS_NUMBER"].ToString(), drArea["ADDRESS"].ToString()))
                    {
                        CharacterFormat = new CharacterFormat()
                        {
                            //Bold = true
                        }
                    },
                    new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak),
                    new Run(DocumentDmodel, "電話:"),
                    new Run(DocumentDmodel, string.Format("({0}){1}", drArea["AREA_PHONE_NUMBER"].ToString(), drArea["PHONE"].ToString() + Ext))
                    {
                        CharacterFormat = new CharacterFormat()
                        {
                            //Bold = true
                        }
                    },
                    new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak),
                    new Run(DocumentDmodel, "傳真:"),
                    new Run(DocumentDmodel, Fax)
                    {
                        CharacterFormat = new CharacterFormat()
                        {
                            //Bold = true
                        }
                    }));
                }

                Paragraph CommentTitle = new Paragraph(DocumentDmodel, new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak),
                    new Run(DocumentDmodel, "學校簡史:"));
                UniversitySection.Blocks.Add(CommentTitle);

                Paragraph Comment = new Paragraph(DocumentDmodel, new SpecialCharacter(DocumentDmodel, SpecialCharacterType.Tab));
                Comment.Content.LoadText(university["COMMENT"].ToString());
                UniversitySection.Blocks.Add(Comment);

                CreateAdminiManager(ref UniversitySection, UniversityKey);

                CreateScienceAdminiManager(ref UniversitySection, UniversityKey);

                CreateOtherAdminManager(ref UniversitySection, UniversityKey);

                DocumentDmodel.Sections.Add(UniversitySection);
                ///換頁
                //                Section PageBreakasection = new Section(DocumentDmodel,
                //new Paragraph(DocumentDmodel,
                //new SpecialCharacter(DocumentDmodel, SpecialCharacterType.PageBreak)));
                //                DocumentDmodel.Sections.Add(PageBreakasection);
                ParagraphList.Clear();
                break;
            }
            DocumentDmodel.Save("book.docx");
            return DocumentDmodel;
        }

        public void CreateAdminiManager(ref Section TargetSection, string UniversityKey)
        {
            Paragraph AdminManager = new Paragraph(DocumentDmodel, new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak),
             new Run(DocumentDmodel, "一、校長及一級行政單位主管:"));
            TargetSection.Blocks.Add(AdminManager);
            DataTable dtAdmin = GetAdminManager(UniversityKey);
            ////職稱 姓名  電話號碼 分機  傳真號碼 E-Mail
            string[] AdminRowTtile = { "職稱", "姓名", "電話號碼", "分機", "傳真號碼", "E-Mail" };
            string[] AdminColumn = { "ORGAN", "TEACHER_NAME", "PHONE", "EXTENSION", "FAX", "EMAIL" };
            Table Test = CreateTableCell(dtAdmin, AdminRowTtile, AdminColumn);
            TableStyle customTableStyle = new TableStyle("GemBox Table Style")
            {
                ParagraphFormat =
            {
                SpaceAfter = 0,
                LineSpacing = 1,
                LineSpacingRule = LineSpacingRule.Multiple
            },
                TableFormat =
            {
                RowBandSize = 2,
                ColumnBandSize = 1,
                IndentFromLeft = 0d,
                DefaultCellPadding = new Padding(108 / 20d, 0d)
            }
            };
            var firstRowFormat = customTableStyle.ConditionalFormats[TableStyleFormatType.FirstRow];
            firstRowFormat.CharacterFormat.Bold = true;
            Test.TableFormat.Style = customTableStyle;
            TargetSection.Blocks.Add(CreateTableCell(dtAdmin, AdminRowTtile, AdminColumn));
        }

        public void CreateScienceAdminiManager(ref Section TargetSection, string UniversityKey)
        {
            Paragraph ScienceManager = new Paragraph(DocumentDmodel, new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak),
           new Run(DocumentDmodel, "二、學術單位及主管:"));
            TargetSection.Blocks.Add(ScienceManager);

            DataTable CollegeDt = GetCollege(UniversityKey);
            foreach (DataRow drCollege in CollegeDt.Rows)
            {
                Paragraph College = new Paragraph(DocumentDmodel, new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak),
                    new Run(DocumentDmodel, drCollege["COLLEGE_NAME"].ToString())
                    {
                        CharacterFormat = new CharacterFormat()
                        {
                            //Bold = true
                        }
                    });
                TargetSection.Blocks.Add(College);

                DataTable DtColegeAdmin = GetCollegeAdminManager(UniversityKey, drCollege["COLLEGE_KEY"].ToString());
                //院系所名稱 學制  職稱 姓名  電話號碼 分機  傳真號碼 E-Mail
                string[] ColegeAdminRowTtile = { "院系所名稱", "學制", "職稱", "姓名", "電話號碼", "分機", "傳真號碼", "E-Mail" };
                string[] ColegeAdminColumn = { "DEPARTMENT_NAME", "DEP_DET_NAME", "JOB_TITLE", "TEACHER_NAME", "PHONE", "EXTENSION", "FAX", "EMAIL" };
                TargetSection.Blocks.Add(CreateTableCell(DtColegeAdmin, ColegeAdminRowTtile, ColegeAdminColumn));
            }
        }

        public void CreateOtherAdminManager(ref Section TargetSection, string UniversityKey)
        {
            DataTable DtUnitAdmin = GetUnitAdminManager(UniversityKey);
            if (DtUnitAdmin.Rows.Count == 0)
                return;
            Paragraph OtherScienceManager = new Paragraph(DocumentDmodel, new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak),
                    new Run(DocumentDmodel, "二、其他學術單位及各類中心:"));
            TargetSection.Blocks.Add(OtherScienceManager);
            string[] UnitColumnValue = { "ORGAN", "JOB_TITLE", "TEACHER_NAME", "PHONE", "EXTENSION", "FAX", "EMAIL" };
            string[] UnitAdminHeader = { "單位名稱", "職稱", "姓名", "電話號碼", "分機", "傳真號碼", "E-Mail" };
            TargetSection.Blocks.Add(CreateTableCell(DtUnitAdmin, UnitAdminHeader, UnitColumnValue));
        }

        public Table CreateTableCell(DataTable TargetData, string[] Header, string[] Column)
        {
            Table table = new Table(DocumentDmodel);
            table.TableFormat.AutomaticallyResizeToFitContents = false;
            table.TableFormat.PreferredWidth = new TableWidth(100, TableWidthUnit.Percentage);
            int tableRowCount = TargetData.Rows.Count;
            int tableColumnCount = Column.Length;

            ///Create Header
            TableRow Titlerow = new TableRow(DocumentDmodel);
            Titlerow.RowFormat.Height = new TableRowHeight(100, TableRowHeightRule.AtLeast);
            foreach (string title in Header)
            {
                Paragraph para = new Paragraph(DocumentDmodel, title)
                {
                    ParagraphFormat = new ParagraphFormat()
                    {
                        Alignment = HorizontalAlignment.Center
                    }
                };
                Titlerow.Cells.Add(new TableCell(DocumentDmodel, para)
                {
                    CellFormat = new TableCellFormat()
                    {
                        VerticalAlignment = VerticalAlignment.Center
                    }
                });
            }
            table.Rows.Add(Titlerow);

            ///Create Content
            for (int RowIndex = 0; RowIndex < tableRowCount; RowIndex++)
            {
                TableRow row = new TableRow(DocumentDmodel);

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
                    }
                    Paragraph para = new Paragraph(DocumentDmodel, Value);
                    row.Cells.Add(new TableCell(DocumentDmodel, para));
                }
            }
            return table;
        }

        public DataTable GetUniversityList()
        {
            DataTable dt = new DataTable();
            string sql = @"SELECT * FROM ULISTBOOK_UNIVERSITY_LIST ORDER BY UNIVERSITY_TYPE_SEQ,BUILD_TYPE_SEQ";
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
            string sql = string.Format(@"
SELECT A.G_ORGAN AS ORGAN ,A.TEACHER_NAME,A.PHONE,A.EXTENSION,A.FAX,A.EMAIL FROM (
SELECT A.G_ORGAN,A.TEACHER_NAME,A.EMAIL,A.PHONE,A.EXTENSION,A.FAX,A.SEQ FROM (

SELECT DISTINCT RRA.UNIVERSITY_KEY,RRA.UNIVERSITY_ID,RRA.UNIVERSITY_TYPE,RRA.UNIVERSITY_NAME,RRA.JOB_TITLE,RRA.ORGAN,RE.ORGANE AS R_ORGAN,RRA.SEQ,RE.ORGAN_SEQ,RRA.COUNT
,RRA.G_ORGAN,RRA.TEACHER_NAME,RRA.EMAIL,RRA.PHONE,RRA.EXTENSION,RRA.FAX
 FROM ORAGAN_RELATION RE

 LEFT JOIN (

SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,RE.ORGANE AS R_ORGAN,
CASE WHEN T.JOB_TITLE LIKE '%副%' THEN  RE.SEQ+1 ELSE RE.SEQ END AS SEQ
,COUNT(*) AS COUNT
,T.ORGAN+T.JOB_TITLE AS G_ORGAN,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX
FROM ORAGAN_RELATION RE
LEFT OUTER JOIN SYS_B_TEACHER T ON RE.R_ORGAN=T.ORGAN
INNER JOIN SYS_B_UNI_TEA UT ON T.TEACHER_KEY=UT.TEACHER_KEY
INNER JOIN SYS_B_UNIVERSITY U ON UT.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE T.TEACHER_TYPE='Manager' AND U.IMPORT_TYPE='{1}'
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,RE.ORGANE,RE.SEQ,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER,T.PHONE,T.EXTENSION,T.AREA_FAX_NUMBER,T.FAX
 HAVING COUNT(*) > 0) RRA ON RE.ORGANE =RRA.R_ORGAN

UNION ALL

SELECT A.UNIVERSITY_KEY,A.UNIVERSITY_ID,A.UNIVERSITY_TYPE,A.UNIVERSITY_NAME,A.JOB_TITLE,A.ORGAN,'校長' AS R_ORGAN,0 AS SEQ,0 AS ORGAN_SEQ,A.COUNT
,A.G_ORGAN,A.TEACHER_NAME,A.EMAIL,A.PHONE,A.EXTENSION,A.FAX
FROM (
SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,COUNT(*) AS COUNT
,T.JOB_TITLE AS G_ORGAN,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON T.TEACHER_KEY=UT.TEACHER_KEY
WHERE T.TEACHER_TYPE='President' AND U.IMPORT_TYPE='{1}'
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN
,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER,T.PHONE,T.EXTENSION,T.AREA_FAX_NUMBER,T.FAX
 HAVING COUNT(*) > 0) A

UNION ALL

SELECT B.UNIVERSITY_KEY,B.UNIVERSITY_ID,B.UNIVERSITY_TYPE,B.UNIVERSITY_NAME,B.JOB_TITLE,B.ORGAN,'副校長' AS R_ORGAN,1 AS SEQ,1 AS ORGAN_SEQ,B.COUNT
,B.G_ORGAN,B.TEACHER_NAME,B.EMAIL,B.PHONE,B.EXTENSION,B.FAX
FROM (
SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,COUNT(*) AS COUNT
,T.JOB_TITLE AS G_ORGAN,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON T.TEACHER_KEY=UT.TEACHER_KEY
WHERE T.TEACHER_TYPE='V_President'  AND U.IMPORT_TYPE='{1}'
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN
,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER,T.PHONE,T.EXTENSION,T.AREA_FAX_NUMBER,T.FAX HAVING COUNT(*) > 0)B
) A
WHERE A.UNIVERSITY_KEY='{0}'

UNION ALL

SELECT T.ORGAN+T.JOB_TITLE AS ORGAN,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX,99 AS SEQ
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON UT.TEACHER_KEY =T.TEACHER_KEY
LEFT JOIN SYS_B_UNIT UU ON U.UNIVERSITY_KEY=UU.UNIVERSITY_KEY AND T.ORGAN=UU.UNIT_NAME
WHERE
T.TEACHER_TYPE='Manager' AND U.UNIVERSITY_KEY='{0}' AND U.IMPORT_TYPE='{1}' AND UNIT_TYPE='Admin' AND ORGAN NOT IN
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
T.TEACHER_TYPE='Manager' AND U.IMPORT_TYPE='{1}'
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,RE.ORGANE,RE.SEQ HAVING COUNT(*) > 0) RRA ON RE.ORGANE =RRA.R_ORGAN

UNION ALL

SELECT A.UNIVERSITY_KEY,A.UNIVERSITY_ID,A.UNIVERSITY_TYPE,A.UNIVERSITY_NAME,A.JOB_TITLE,A.ORGAN,'校長' AS R_ORGAN,0 AS SEQ,0 AS ORGAN_SEQ,A.COUNT FROM (
SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,COUNT(*) AS COUNT
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON T.TEACHER_KEY=UT.TEACHER_KEY
WHERE T.TEACHER_TYPE='Manager' AND U.IMPORT_TYPE='{1}'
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
WHERE T.TEACHER_TYPE='Manager' AND U.IMPORT_TYPE='{1}'
AND (
T.JOB_TITLE LIKE '%副校長%'
)
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN HAVING COUNT(*) > 0)B
) A
WHERE A.UNIVERSITY_KEY='{0}'
)
)A
ORDER BY A.SEQ, A.G_ORGAN COLLATE Chinese_PRC_Stroke_ci_as
", UNIID, "SECOND");
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "UNI_MANAGER");
            return dt;
        }

        public DataTable GetCollege(string UNIID)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@"       SELECT * FROM (
    SELECT C.*,CASE WHEN C.COLLEGE_NAME='不分院' THEN 99 ELSE 0 END AS SEQ
    FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_COLLEGE C ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
 WHERE U.UNIVERSITY_KEY='{0}' AND U.IMPORT_TYPE='SECOND')A
 ORDER BY A.SEQ,A.CUSTOMIEZ_COLLEGE_ID", UNIID);
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "SYS_B_COLLEGE");
            return dt;
        }

        public DataTable GetCollegeAdminManager(string UNIID, string COLKEY)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@"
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
,T.JOB_TITLE,T.TEACHER_NAME,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX,T.EMAIL
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_COLLEGE C ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
INNER JOIN SYS_B_COL_TEA CT ON C.COLLEGE_KEY=CT.COLLEGE_KEY
INNER JOIN SYS_B_TEACHER T ON CT.TEACHER_KEY=T.TEACHER_KEY AND T.TEACHER_TYPE='Manager'
WHERE U.UNIVERSITY_KEY = '{0}' AND C.COLLEGE_KEY='{1}' AND U.IMPORT_TYPE ='{2}'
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
 ,T.JOB_TITLE,T.TEACHER_NAME,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER +'-'+T.FAX AS FAX,T.EMAIL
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
U.UNIVERSITY_KEY = '{0}' AND C.COLLEGE_KEY='{1}' AND
DD.STATUS='Y' AND U.IMPORT_TYPE ='{2}'
) N
ORDER BY N.UNIVERSITY_ID,N.COLLEGE_NAME,N.DEPARTMENT_ID
", UNIID, COLKEY, "SECOND");
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "COLLEGE_DETAIL");
            return dt;
        }

        public DataTable GetUnitAdminManager(string UNIID)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@"SELECT ORGAN,T.TEACHER_NAME
,T.JOB_TITLE
,CASE WHEN T.AREA_PHONE_NUMBER='無' OR T.PHONE='無' THEN '無' ELSE T.AREA_PHONE_NUMBER+'-'+T.PHONE END AS PHONE
,T.EXTENSION
,CASE WHEN T.AREA_FAX_NUMBER='無' OR T.FAX='無' THEN '無' ELSE T.AREA_FAX_NUMBER+'-'+T.FAX END AS FAX,T.EMAIL
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON UT.TEACHER_KEY =T.TEACHER_KEY
LEFT JOIN SYS_B_UNIT UU ON U.UNIVERSITY_KEY=UU.UNIVERSITY_KEY AND T.ORGAN=UU.UNIT_NAME
WHERE
T.TEACHER_TYPE='Manager' AND U.IMPORT_TYPE='SECOND'
AND UNIT_TYPE IN ('Science','Other')
AND U.UNIVERSITY_KEY='{0}'", UNIID);
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "UNIT_DETAIL");
            return dt;
        }
    }
}