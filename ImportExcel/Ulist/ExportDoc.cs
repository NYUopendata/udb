using GemBox.Document;
using System;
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

            DataTable UniversityList = GetUniversityList();
            foreach (DataRow university in UniversityList.Rows)
            {
                // Then set Paragraph.ListFormat.Style and ParagraphListFormat.ListLevelNumber.
                Paragraph UniversityTitle = new Paragraph(DocumentDmodel, university["UNIVERSITY_NAME"].ToString());
                UniversityTitle.ListFormat.Style = numberList;
                UniversityTitle.ParagraphFormat.NoSpaceBetweenParagraphsOfSameStyle = true;
                Section UniversityTitleSection = new Section(DocumentDmodel, UniversityTitle);
                DocumentDmodel.Sections.Add(UniversityTitleSection);

                ///換頁
                Section PageBreakasection = new Section(DocumentDmodel,
new Paragraph(DocumentDmodel,
    new SpecialCharacter(DocumentDmodel, SpecialCharacterType.PageBreak)));
                DocumentDmodel.Sections.Add(PageBreakasection);
            }
            DocumentDmodel.Save("C:/book.docx");
            return DocumentDmodel;
        }

        public DataTable GetUniversityList()
        {
            DataTable dt = new DataTable();
            string sql = @"SELECT * FROM ULISTBOOK_UNIVERSITY_LIST ORDER BY UNIVERSITY_TYPE_SEQ,BUILD_TYPE_SEQ";
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "SYS_B_UNIVERSITY");
            return dt;
        }
    }
}