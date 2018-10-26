using GemBox.Document;
using GemBox.Document.Tables;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
                string UniversityKey = university["UNIVERSITY_KEY"].ToString();
                // Then set Paragraph.ListFormat.Style and ParagraphListFormat.ListLevelNumber.
                Paragraph UniversityTitle = new Paragraph(DocumentDmodel, university["UNIVERSITY_NAME"].ToString());
                UniversityTitle.ListFormat.Style = numberList;
                UniversityTitle.ParagraphFormat.NoSpaceBetweenParagraphsOfSameStyle = true;
                ParagraphList.Add(UniversityTitle);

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
                ParagraphList.Add(WebAddress);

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

                    ParagraphList.Add(new Paragraph(DocumentDmodel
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
                ParagraphList.Add(CommentTitle);

                Paragraph Comment = new Paragraph(DocumentDmodel, new SpecialCharacter(DocumentDmodel, SpecialCharacterType.Tab));
                Comment.Content.LoadText(university["COMMENT"].ToString());
                ParagraphList.Add(Comment);

                Paragraph AdminManager = new Paragraph(DocumentDmodel, new SpecialCharacter(DocumentDmodel, SpecialCharacterType.LineBreak),
                new Run(DocumentDmodel, "一、校長及一級行政單位主管:"));
                ParagraphList.Add(AdminManager);

                DataTable dtAdmin = GetAdminManager(UniversityKey);
                int tableRowCount = dtAdmin.Rows.Count;
                int tableColumnCount = dtAdmin.Columns.Count;

                Table table = new Table(DocumentDmodel);
                table.TableFormat.PreferredWidth = new TableWidth(100, TableWidthUnit.Percentage);

                TableRow Titlerow = new TableRow(DocumentDmodel);
                //職稱 姓名  電話號碼 分機  傳真號碼 E-Mail
                string[] AdminRowTtile = { "職稱", "姓名", "電話號碼", "分機", "傳真號碼", "E-Mail" };
                table.Rows.Add(Titlerow);

                for (int i = 0; i < tableRowCount; i++)
                {
                    TableRow row = new TableRow(DocumentDmodel);

                    table.Rows.Add(row);

                    for (int j = 0; j < tableColumnCount; j++)
                    {
                        Paragraph para = new Paragraph(DocumentDmodel, dtAdmin.Rows[i][j].ToString());

                        row.Cells.Add(new TableCell(DocumentDmodel, para));
                    }
                }

                Section UniversitySection = new Section(DocumentDmodel, ParagraphList.ToArray());
                UniversitySection.Blocks.Add(table);
                DocumentDmodel.Sections.Add(UniversitySection);

                ///換頁
                //                Section PageBreakasection = new Section(DocumentDmodel,
                //new Paragraph(DocumentDmodel,
                //new SpecialCharacter(DocumentDmodel, SpecialCharacterType.PageBreak)));
                //                DocumentDmodel.Sections.Add(PageBreakasection);
                ParagraphList.Clear();
            }
            DocumentDmodel.Save("book.docx");
            return DocumentDmodel;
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
SELECT A.G_ORGAN,A.TEACHER_NAME,A.PHONE,A.EXTENSION,A.FAX,A.EMAIL FROM (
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
    }
}