using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;

namespace ImportExcel
{
    public partial class FrmQueryBook : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        private string universityid, depid, detid;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmQueryBook()
        {
            InitializeComponent();
        }

        public FrmQueryBook(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool ProcessSummary()
        {
            SaveFileDialog sf = new SaveFileDialog
            {
                DefaultExt = "docx",
                Filter = "Word Documents|*.docx|Excel Worksheets|*.xls|PowerPoint Presentations|*.ppt|Office Files|*.doc;*.xls;*.ppt|All Files|*.*",
                AddExtension = true,
                RestoreDirectory = true,
                SupportMultiDottedExtensions = true,
                OverwritePrompt = true
            };//使用存檔的對話框
            sf.AddExtension = true;
            sf.Title = "另存新檔";
            sf.InitialDirectory = @"C:/";
            Word._Application word_app = new Microsoft.Office.Interop.Word.Application
            {
                Visible = false
            };
            Word._Document word_document;
            Object oEndOfDoc = "\\endofdoc";
            object path;//設定一些object宣告
            object oMissing = System.Reflection.Missing.Value;
            object oSaveChanges = Word.WdSaveOptions.wdSaveChanges;
            object oformat = Word.WdSaveFormat.wdFormatDocumentDefault;//wdFormatDocument97為Word 97-2003 文件 (*.doc)
            object start = 0, end = 0;
            if (word_app == null)//若無office程式則無法使用
                MessageBox.Show("無法建立word檔案!!");
            else
            {
                if (sf.ShowDialog() == DialogResult.OK)
                {
                    path = sf.FileName;
                    word_app.Visible = false;//不顯示word程式

                    word_app.DisplayAlerts = Word.WdAlertLevel.wdAlertsNone;//不顯示警告或彈跳視窗。如果出現彈跳視窗，將選擇預設值繼續執行。

                    word_document = word_app.Documents.Add(ref oMissing, ref oMissing, ref oMissing, ref oMissing);//新增檔案
                    word_document.ShowSpellingErrors = false;
                    word_app.Selection.Font.Name = "新細明體";//設定選取的資料字型
                    word_document.PageSetup.TopMargin = word_app.CentimetersToPoints(0.8f);       //需為1.2cm
                    word_document.PageSetup.BottomMargin = word_app.CentimetersToPoints(0.8f);      //    1.2cm
                    word_document.PageSetup.LeftMargin = word_app.CentimetersToPoints(1.5f);       //    1
                    word_document.PageSetup.RightMargin = word_app.CentimetersToPoints(1.1f);      //    1.5

                    DataTable UniData = SelectUni();
                    int Num =171;
                    string University_id, University_key = string.Empty;
                    foreach (DataRow dr in UniData.Rows)
                    {
                        //#region 學校基本資料
                        University_id = dr["UNIVERSITY_ID"].ToString();
                        University_key = dr["UNIVERSITY_KEY"].ToString();
                        Word.Paragraph oPara;
                        object oRng = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                        oPara = word_document.Content.Paragraphs.Add(ref oRng);
                        oPara.Range.Text = Num.ToString() + "." + dr["UNIVERSITY_NAME"].ToString();
                        oPara.Range.Font.Name = "新細明體";
                        oPara.Range.Font.Size = 14;
                        oPara.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevel1;
                        oPara.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphLeft;
                        //oPara.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;//固定行高
                        //oPara.Range.ParagraphFormat.LineSpacing = 18;//18 point
                        //oPara.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;
                        //oPara.Range.ParagraphFormat.LineSpacing = 11;
                        oPara.Range.ListFormat.RemoveNumbers(oMissing);
                        oPara.Range.InsertParagraphAfter();

                        //網址

                        Word.Paragraph WebAddressPara;
                        object oWebAddressPara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                        WebAddressPara = word_document.Content.Paragraphs.Add(ref oWebAddressPara);
                        WebAddressPara.Range.Text = "網址：" + dr["WEB_ADDRESS"].ToString();
                        WebAddressPara.Range.Font.Name = "新細明體";
                        WebAddressPara.Range.Font.Size = 10;
                        //oPara.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;//固定行高
                        //oPara.Range.ParagraphFormat.LineSpacing = 13;//18 point
                        WebAddressPara.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevelBodyText;
                        WebAddressPara.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphLeft;
                        WebAddressPara.Range.ListFormat.RemoveNumbers(oMissing);
                        WebAddressPara.Range.InsertParagraphAfter();
                        WebAddressPara.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;
                        WebAddressPara.Range.ParagraphFormat.LineSpacing = 11;
                        //創校/改制年月：
                        Word.Paragraph HistrotyPara;
                        object oHistrotyPara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                        HistrotyPara = word_document.Content.Paragraphs.Add(ref oHistrotyPara);
                        HistrotyPara.Range.Text = "創校/改制年月：" + SelectDetail(University_key);
                        HistrotyPara.Range.Font.Name = "新細明體";
                        HistrotyPara.Range.Font.Size = 10;
                        //HistrotyPara.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;//固定行高
                        //HistrotyPara.Range.ParagraphFormat.LineSpacing = 13;//18 point
                        HistrotyPara.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevelBodyText;
                        HistrotyPara.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphLeft;
                        HistrotyPara.Range.ListFormat.RemoveNumbers(oMissing);
                        HistrotyPara.Range.InsertParagraphAfter();
                        HistrotyPara.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;
                        HistrotyPara.Range.ParagraphFormat.LineSpacing = 11;

                        #region 校區
                        DataTable Area = SelectArea(University_key);
                        foreach (DataRow drArea in Area.Rows)
                        {
                            //校區名稱
                            Word.Paragraph AreaPara;
                            object oAreaPara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                            AreaPara = word_document.Content.Paragraphs.Add(ref oAreaPara);
                            AreaPara.Range.Text = "校區：" + drArea["AREA_NAME"].ToString();
                            AreaPara.Range.Font.Name = "新細明體";
                            AreaPara.Range.Font.Size = 10;
                            AreaPara.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevelBodyText;
                            //AreaPara.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;//固定行高
                            //AreaPara.Range.ParagraphFormat.LineSpacing = 13;//18 point
                            AreaPara.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphLeft;
                            AreaPara.Range.ListFormat.RemoveNumbers(oMissing);
                            AreaPara.Range.InsertParagraphAfter();
                            AreaPara.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;
                            AreaPara.Range.ParagraphFormat.LineSpacing = 11;

                            //地址
                            Word.Paragraph AddressPara;
                            object oAddressPara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                            AddressPara = word_document.Content.Paragraphs.Add(ref oAddressPara);
                            AddressPara.Range.Text = "地址：" + "(" + drArea["ADDRESS_NUMBER"].ToString() + ")" + drArea["ADDRESS"].ToString();
                            AddressPara.Range.Font.Name = "新細明體";
                            AddressPara.Range.Font.Size = 10;
                            //AddressPara.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;//固定行高
                            //AddressPara.Range.ParagraphFormat.LineSpacing = 13;//18 point
                            AddressPara.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevelBodyText;
                            AddressPara.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphLeft;
                            AddressPara.Range.ListFormat.RemoveNumbers(oMissing);
                            AddressPara.Range.InsertParagraphAfter();
                            AddressPara.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;
                            AddressPara.Range.ParagraphFormat.LineSpacing = 11;
                            //電話
                            Word.Paragraph PhonePara;
                            object oPhonePara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                            PhonePara = word_document.Content.Paragraphs.Add(ref oPhonePara);
                            string Ext = string.Empty;
                            if (!string.IsNullOrEmpty(drArea["EXTENSION"].ToString()))
                            {
                                if (!drArea["EXTENSION"].ToString().Contains("無"))
                                    Ext = "#" + drArea["EXTENSION"].ToString();
                            }
                            PhonePara.Range.Text = "電話：" + "(" + drArea["AREA_PHONE_NUMBER"].ToString() + ")" + drArea["PHONE"].ToString() + Ext;
                            PhonePara.Range.Font.Name = "新細明體";
                            PhonePara.Range.Font.Size = 10;
                            //PhonePara.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;//固定行高
                            //PhonePara.Range.ParagraphFormat.LineSpacing = 13;//18 point
                            PhonePara.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevelBodyText;
                            PhonePara.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphLeft;
                            PhonePara.Range.ListFormat.RemoveNumbers(oMissing);
                            PhonePara.Range.InsertParagraphAfter();
                            PhonePara.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;
                            PhonePara.Range.ParagraphFormat.LineSpacing = 11;
                            //傳真
                            Word.Paragraph FaxPara;
                            object oFaxPara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                            FaxPara = word_document.Content.Paragraphs.Add(ref oFaxPara);
                            if (drArea["AREA_FAX_NUMBER"].ToString().Contains("無") | drArea["FAX"].ToString().Contains("無"))
                                FaxPara.Range.Text = "傳真：無";
                            else
                                FaxPara.Range.Text = "傳真：" + "(" + drArea["AREA_FAX_NUMBER"].ToString() + ")" + drArea["FAX"].ToString();
                            FaxPara.Range.Font.Name = "新細明體";
                            FaxPara.Range.Font.Size = 10;
                            //FaxPara.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;//固定行高
                            //FaxPara.Range.ParagraphFormat.LineSpacing = 13;//18 point
                            FaxPara.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevelBodyText;
                            FaxPara.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphLeft;
                            FaxPara.Range.ListFormat.RemoveNumbers(oMissing);
                            FaxPara.Range.InsertParagraphAfter();
                            FaxPara.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;
                            FaxPara.Range.ParagraphFormat.LineSpacing = 11;
                        }
                        #endregion
                        System.Threading.Thread.Sleep(1000);
                        //學校簡史
                        Word.Paragraph CommentTitlePara;
                        object oCommentTitlePara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                        CommentTitlePara = word_document.Content.Paragraphs.Add(ref oCommentTitlePara);
                        CommentTitlePara.Range.Text = "學校簡史：";
                        CommentTitlePara.Range.Font.Name = "新細明體";
                        CommentTitlePara.Range.Font.Size = 12;
                        CommentTitlePara.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevelBodyText;
                        CommentTitlePara.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphThaiJustify;
                        CommentTitlePara.Range.ListFormat.RemoveNumbers(oMissing);
                        CommentTitlePara.Range.InsertParagraphAfter();

                        Word.Paragraph CommentPara;
                        object oCommentPara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                        CommentPara = word_document.Content.Paragraphs.Add(ref oCommentPara);
                        CommentPara.Range.Text = dr["COMMENT"].ToString();
                        CommentPara.Range.Font.Name = "新細明體";
                        CommentPara.Range.Font.Size = 10;
                        //CommentPara.Range.ParagraphFormat.IndentFirstLineCharWidth(2);
                        //CommentPara.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;//固定行高
                        //CommentPara.Range.ParagraphFormat.LineSpacing = 13;//18 point
                        CommentPara.Range.ParagraphFormat.TabIndent(2);
                        CommentPara.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevelBodyText;
                        CommentPara.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphJustify;
                        CommentPara.Range.ListFormat.RemoveNumbers(oMissing);
                        CommentPara.Range.InsertParagraphAfter();

                        #region 一、校長及一級行政單位主管

                        Word.Paragraph UniManagerPara;
                        object oUniManagerPara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                        UniManagerPara = word_document.Content.Paragraphs.Add(ref oUniManagerPara);
                        UniManagerPara.Range.Text = "一、校長及一級行政單位主管";
                        UniManagerPara.Range.Font.Name = "新細明體";
                        UniManagerPara.Range.Font.Size = 12;
                        //UniManagerPara.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevelBodyText;
                        //UniManagerPara.Range.ParagraphFormat.SpaceBefore = float.Parse("9");
                        UniManagerPara.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphLeft;
                        UniManagerPara.Range.ParagraphFormat.SpaceBefore = float.Parse("10");//段前間距
                        UniManagerPara.Range.ListFormat.RemoveNumbers(oMissing);
                        UniManagerPara.Range.InsertParagraphAfter();

                        DataTable UuiManagerDt = SelectUniManager(University_key);
                        Word.Range UuiManagerrng = word_document.Range(oMissing, oMissing);
                        int RowCount = UuiManagerDt.Rows.Count + 1;
                        int ColCount = UuiManagerDt.Columns.Count;
                        Word.Table UuiManagertable = word_document.Tables.Add(UniManagerPara.Range, RowCount, ColCount, ref oMissing, ref oMissing);//設定表格
                        UuiManagertable.AutoFitBehavior(Word.WdAutoFitBehavior.wdAutoFitWindow);
                        UuiManagertable.Borders.InsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;//內框線
                        UuiManagertable.Borders.OutsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;//外框線
                        UuiManagertable.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevelBodyText;
                        UuiManagertable.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;
                        UuiManagertable.Range.ParagraphFormat.LineSpacing = 11;
                        UuiManagertable.Range.Rows.First.HeadingFormat = -1;
                        UuiManagertable.Range.Rows.AllowBreakAcrossPages = 0;
                        UuiManagertable.Range.ListFormat.RemoveNumbers(oMissing);
                        UuiManagertable.Columns.PreferredWidthType = Word.WdPreferredWidthType.wdPreferredWidthPoints;
                        UuiManagertable.Select();//選取指令
                        word_app.Selection.Font.Name = "新細明體";//設定選取的資料字型
                        word_app.Selection.Font.Size = 10;//設定文字大小
                        word_app.Selection.Cells.VerticalAlignment = Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter; //將其設為靠中間
                        for (int i = 1; i <= RowCount; i++)//將表格的資料寫入word檔案裡,第一列的值為1,第一行的值為1
                            for (int j = 1; j <= ColCount; j++)
                            {
                                System.Threading.Thread.Sleep(1000);
                                if (i == 1)
                                {
                                    string[] Header = { "職稱", "姓名", "電話號碼", "分機", "傳真號碼", "E-Mail" };
                                    UuiManagertable.Cell(i, j).Range.Text = Header[j - 1];
                                    UuiManagertable.Cell(i, j).Range.Font.Name = "新細明體";
                                    UuiManagertable.Cell(i, j).Range.Font.Size = 10;
                                    UuiManagertable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                    UuiManagertable.Cell(i, j).VerticalAlignment = Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                                    switch (Header[j - 1])
                                    {
                                        case "職稱":
                                            UuiManagertable.Columns[j].Width = word_app.CentimetersToPoints(5.22f);
                                            break;

                                        case "姓名":
                                            UuiManagertable.Columns[j].Width = word_app.CentimetersToPoints(2.0f);
                                            break;

                                        case "電話號碼":
                                            UuiManagertable.Columns[j].Width = word_app.CentimetersToPoints(2.40f);
                                            break;

                                        case "分機":
                                            UuiManagertable.Columns[j].Width = word_app.CentimetersToPoints(1.54f);
                                            break;

                                        case "傳真":
                                            UuiManagertable.Columns[j].Width = word_app.CentimetersToPoints(2.40f);
                                            break;

                                        case "E-Mail":
                                            UuiManagertable.Columns[j].Width = word_app.CentimetersToPoints(4.88f);
                                            break;
                                    }
                                }
                                else
                                {
                                    if (j == 3 || j == 5 || j == 4)
                                    {
                                        if (string.IsNullOrEmpty(UuiManagerDt.Rows[i - 2][j - 1].ToString())
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("NULL")
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString() == "-"
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("無")
                                            )
                                            UuiManagertable.Cell(i, j).Range.Text = "無";
                                        else
                                        {
                                            string[] Number = UuiManagerDt.Rows[i - 2][j - 1].ToString().Split('-');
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

                                            UuiManagertable.Cell(i, j).Range.Text = NewNumber;
                                        }
                                    }
                                    else if (j == 1)
                                    {
                                        if (UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("主任秘書") || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("秘書室主任"))
                                            UuiManagertable.Cell(i, j).Range.Text = "主任秘書";
                                        else if (UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("教務長")
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("教務處處長")
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("教務處主任")
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("教務處上校處長"))
                                            UuiManagertable.Cell(i, j).Range.Text = "教務長";
                                        else if (UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("學務長")
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("學生事務處處長")
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("學務處上校處長")
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("學務處處長")
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("學務處主任"))
                                            UuiManagertable.Cell(i, j).Range.Text = "學務長";
                                        else if (UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("總務長")
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("總務處處長")
                                             || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("總務處主任")
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("總務處上校處長"))
                                            UuiManagertable.Cell(i, j).Range.Text = "總務長";
                                        else if (UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("研發長")
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("研究處處長")
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("研究處主任")
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("研究發展處處長")
                                            || UuiManagerDt.Rows[i - 2][j - 1].ToString().Contains("研究發展室研發室主任"))
                                            UuiManagertable.Cell(i, j).Range.Text = "研發長";
                                        else
                                            UuiManagertable.Cell(i, j).Range.Text = UuiManagerDt.Rows[i - 2][j - 1].ToString();
                                    }
                                    else
                                        UuiManagertable.Cell(i, j).Range.Text = UuiManagerDt.Rows[i - 2][j - 1].ToString();
                                    UuiManagertable.Cell(i, j).Range.Font.Name = "新細明體";
                                    UuiManagertable.Cell(i, j).Range.Font.Size = 10;
                                    switch (j)
                                    {
                                        case 1:
                                            UuiManagertable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                                            break;

                                        case 2:
                                            UuiManagertable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                            break;

                                        case 3:
                                            UuiManagertable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                            UuiManagertable.Cell(i, j).Range.ParagraphFormat.LeftIndent = 0.2f;
                                            break;

                                        case 4:
                                            UuiManagertable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                            UuiManagertable.Cell(i, j).Range.ParagraphFormat.LeftIndent = 0.2f;
                                            break;

                                        case 5:
                                            UuiManagertable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                            UuiManagertable.Cell(i, j).Range.ParagraphFormat.LeftIndent = 0.2f;
                                            break;

                                        case 6:
                                            UuiManagertable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                                            UuiManagertable.Cell(i, j).Range.ParagraphFormat.LeftIndent = 0.2f;
                                            break;
                                    }
                                    UuiManagertable.Cell(i, j).VerticalAlignment = Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                                }
                            }

                        #endregion 一、校長及一級行政單位主管

                        Word.Paragraph BreakPagePara;
                        object oBreakPagePara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                        BreakPagePara = word_document.Content.Paragraphs.Add(ref oBreakPagePara);
                        object uniType = Word.WdBreakType.wdPageBreak;//分頁符號 wdSectionBreakNextPage可以換
                        BreakPagePara.Range.InsertBreak(ref uniType);

                        #region 學術單位
                        Word.Paragraph CollegePara;
                        object oCollegePara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                        CollegePara = word_document.Content.Paragraphs.Add(ref oCollegePara);
                        CollegePara.Range.Text = "二、學術單位及主管";
                        CollegePara.Range.Font.Name = "新細明體";//設定選取的資料字型
                        CollegePara.Range.Font.Size = 12;
                        //CollegePara.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevelBodyText;
                        //CollegePara.Range.ParagraphFormat.SpaceBefore = float.Parse("9");
                        CollegePara.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphLeft;
                        CollegePara.Range.ParagraphFormat.SpaceBefore = float.Parse("10");//段前間距
                        CollegePara.Range.ListFormat.RemoveNumbers(oMissing);
                        CollegePara.Range.InsertParagraphAfter();

                        DataTable CollegeDt = SelectCollege(University_key);
                        foreach (DataRow drCollege in CollegeDt.Rows)
                        {
                            System.Threading.Thread.Sleep(1000);
                            DataTable ColegeDetailDt = NewSelectCollegeDetail(University_key, drCollege["COLLEGE_KEY"].ToString());
                            if (ColegeDetailDt.Rows.Count == 0)
                                continue;
                            int CollegeCount = 1;

                            Word.ListGallery gall = word_app.ListGalleries[Word.WdListGalleryType.wdNumberGallery];
                            object idx = 1;
                            Word.ListTemplate temp = gall.ListTemplates.get_Item(ref idx);
                            object bContinuePrevList = false;
                            object applyTo = Word.WdListApplyTo.wdListApplyToWholeList;
                            object defBehavior = Word.WdDefaultListBehavior.wdWord10ListBehavior;
                            //foreach (Word.ListLevel lev in temp.ListLevels)
                            //{
                            //    lev.LinkedStyle = string.Format("({0})", lev.Index);
                            Word.ListLevel level = temp.ListLevels[1];
                            level.NumberFormat = "(%1)";
                            level.NumberStyle = Word.WdListNumberStyle.wdListNumberStyleTradChinNum1;
                            level.TrailingCharacter = Word.WdTrailingCharacter.wdTrailingSpace;
                            //}

                            object ItemNumber = 1;
                            object listFormat = Word.WdDefaultListBehavior.wdWord10ListBehavior;
                            Word.ListTemplate listTemp = word_app.ListGalleries[Word.WdListGalleryType.wdNumberGallery].ListTemplates.get_Item(ref ItemNumber);
                            object bContinuousPrev = true;

                            #region 建置學術單位資料
                            Word.Paragraph CollegeDetailPara;
                            object oCollegeDetailPara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                            CollegeDetailPara = word_document.Content.Paragraphs.Add(ref oCollegeDetailPara);
                            CollegeDetailPara.Range.Text = drCollege["COLLEGE_NAME"].ToString();
                            CollegeDetailPara.Range.Font.Name = "新細明體";//設定選取的資料字型
                            CollegeDetailPara.Range.Font.Size = 10;
                            CollegeDetailPara.Range.ParagraphFormat.SpaceBefore = float.Parse("10");//段前間距
                            CollegeDetailPara.Range.ParagraphFormat.SpaceBeforeAuto = 0;//
                            CollegeDetailPara.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevelBodyText;
                            //if (CollegeCount > 1)
                            //    CollegeDetailPara.Range.ParagraphFormat.SpaceBefore = float.Parse("0.5");
                            CollegeDetailPara.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphLeft;
                            CollegeDetailPara.Range.ListFormat.ApplyListTemplate(temp, ref bContinuePrevList, ref applyTo, ref defBehavior);
                            CollegeDetailPara.Range.InsertParagraphAfter();

                            string[] ColumnValue = { "DEPARTMENT_NAME", "DEP_DET_NAME", "JOB_TITLE", "TEACHER_NAME", "PHONE", "EXTENSION", "FAX", "EMAIL" };
                            string[] Header = { "院系所名稱", "學制", "職稱", "姓名", "電話號碼", "分機", "傳真號碼", "E-Mail" };
                            Word.Range ColegeDetailrng = word_document.Range(oMissing, oMissing);
                            int ColRowCount = ColegeDetailDt.Rows.Count + 1;
                            int ColColCount = Header.Count();
                            Word.Table ColegeDetailtable = word_document.Tables.Add(CollegeDetailPara.Range, ColRowCount, ColColCount, ref oMissing, ref oMissing);//設定表格
                            ColegeDetailtable.AutoFitBehavior(Word.WdAutoFitBehavior.wdAutoFitWindow);
                            ColegeDetailtable.Borders.InsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;//內框線
                            ColegeDetailtable.Borders.OutsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;//外框線
                            ColegeDetailtable.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevelBodyText;
                            ColegeDetailtable.Range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceExactly;
                            ColegeDetailtable.Range.ParagraphFormat.LineSpacing = 8;
                            ColegeDetailtable.Range.Rows.First.HeadingFormat = -1;
                            ColegeDetailtable.Range.Rows.AllowBreakAcrossPages = 0;
                            ColegeDetailtable.Range.ListFormat.RemoveNumbers(oMissing);
                            //ColegeDetailtable.Range.Font.Spacing = float.Parse("1");
                            ColegeDetailtable.Columns.PreferredWidthType = Word.WdPreferredWidthType.wdPreferredWidthPoints;
                            ColegeDetailtable.Select();//選取指令
                            word_app.Selection.Font.Name = "新細明體";//設定選取的資料字型
                            word_app.Selection.Font.Size = 10;//設定文字大小

                            word_app.Selection.Cells.VerticalAlignment = Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter; //將其設為靠中間
                            ColegeDetailtable.AutoFitBehavior(Word.WdAutoFitBehavior.wdAutoFitWindow);

                            for (int i = 1; i <= ColRowCount; i++)//將表格的資料寫入word檔案裡,第一列的值為1,第一行的值為1
                                for (int j = 1; j <= ColColCount; j++)
                                {
                                    System.Threading.Thread.Sleep(1000);
                                    if (i == 1)
                                    {
                                        switch (Header[j - 1])
                                        {
                                            case "系所名稱":
                                                ColegeDetailtable.Columns[j].SetWidth(word_app.CentimetersToPoints(3.08f), Word.WdRulerStyle.wdAdjustSameWidth);
                                                break;
                                            case "學制":
                                                ColegeDetailtable.Columns[j].Width = word_app.CentimetersToPoints(2.83f);
                                                break;
                                            case "職稱":
                                                ColegeDetailtable.Columns[j].Width = word_app.CentimetersToPoints(1.3f);
                                                break;
                                            case "姓名":
                                                ColegeDetailtable.Columns[j].Width = word_app.CentimetersToPoints(1.75f);
                                                break;
                                            case "電話":
                                                ColegeDetailtable.Columns[j].Width = word_app.CentimetersToPoints(2.33f);
                                                break;
                                            case "分機":
                                                ColegeDetailtable.Columns[j].Width = word_app.CentimetersToPoints(1.47f);
                                                break;
                                            case "傳真":
                                                ColegeDetailtable.Columns[j].Width = word_app.CentimetersToPoints(2.33f);
                                                break;
                                            case "E-Mail":
                                                ColegeDetailtable.Columns[j].SetWidth(word_app.CentimetersToPoints(3.39f), Word.WdRulerStyle.wdAdjustSameWidth);
                                                break;
                                        }
                                        ColegeDetailtable.Cell(i, j).Range.Text = Header[j - 1];
                                        ColegeDetailtable.Cell(i, j).Range.Font.Name = "新細明體";
                                        ColegeDetailtable.Cell(i, j).Range.Font.Size = 10;
                                        ColegeDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                        ColegeDetailtable.Cell(i, j).VerticalAlignment = Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                                    }
                                    else
                                    {
                                        if (j == 5 || j == 7 || j == 6)
                                        {
                                            if (string.IsNullOrEmpty(ColegeDetailDt.Rows[i - 2][ColumnValue[j - 1].ToString()].ToString())
                                                || ColegeDetailDt.Rows[i - 2][ColumnValue[j - 1].ToString()].ToString().Contains("NULL")
                                                || ColegeDetailDt.Rows[i - 2][ColumnValue[j - 1].ToString()].ToString().Trim() == "-"
                                                || ColegeDetailDt.Rows[i - 2][ColumnValue[j - 1].ToString()].ToString().Contains("無"))
                                                ColegeDetailtable.Cell(i, j).Range.Text = "無";
                                            else
                                            {
                                                string[] Number = ColegeDetailDt.Rows[i - 2][ColumnValue[j - 1].ToString()].ToString().Split('-');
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
                                                ColegeDetailtable.Cell(i, j).Range.Text = NewNumber;
                                            }
                                        }
                                        //else if (j == 2)
                                        //{
                                        //    DataTable SystemDt = new DataTable();
                                        //    if (dr["UNIVERSITY_TYPE"].ToString() != "Tech")
                                        //        SystemDt = RegSelectSystem(ColegeDetailDt.Rows[i - 2]["DEPARTMENT_KEY"].ToString());
                                        //    else
                                        //        SystemDt = SelectSystem(ColegeDetailDt.Rows[i - 2]["DEPARTMENT_KEY"].ToString());
                                        //    string SystemName = ColegeDetailDt.Rows[i - 2]["DEP_DET_NAME"].ToString();
                                        //    string SystemNameTemp = string.Empty;
                                        //    SystemNameTemp = ColegeDetailDt.Rows[i - 2]["DEP_DET_NAME"].ToString();
                                        //    if (SystemDt.Rows.Count > 0)
                                        //    {
                                        //        if (string.IsNullOrEmpty(SystemNameTemp))
                                        //        {
                                        //            SystemNameTemp = SystemDt.Rows[0]["DEP_DET_NAME"].ToString();
                                        //        }
                                        //        else
                                        //        {
                                        //            foreach (DataRow Sysdr in SystemDt.Rows)
                                        //            {
                                        //                if (Sysdr["DEP_DET_NAME"].ToString() == "")
                                        //                    continue;
                                        //                string[] syslist = Sysdr["DEP_DET_NAME"].ToString().Split('、');
                                        //                foreach (string sys in syslist)
                                        //                {
                                        //                    if (!SystemNameTemp.Contains(sys.ToString()))
                                        //                    {
                                        //                        SystemNameTemp = SystemNameTemp + "、" + sys;
                                        //                    }
                                        //                }

                                        //            }
                                        //        }
                                        //    }
                                        //    ColegeDetailtable.Cell(i, j).Range.Text = SystemNameTemp;
                                        //    string[] SystemArray;
                                        //    SystemArray = SystemNameTemp.Split('、').ToArray();
                                        //    ArrayList NewSystem = new ArrayList();
                                        //    foreach (string obj in SystemArray)
                                        //    {
                                        //        string Temp = string.Format("'{0}'", obj);
                                        //        NewSystem.Add(Temp);
                                        //    }
                                        //    DataTable dt = SortingSystemName(string.Join(",", NewSystem.ToArray()));
                                        //    NewSystem.Clear();
                                        //    foreach (DataRow objdr in dt.Rows)
                                        //    {
                                        //        NewSystem.Add(objdr["DEP_DET_NAME"].ToString());
                                        //    }

                                        //    ColegeDetailtable.Cell(i, j).Range.Text = string.Join("、", NewSystem.ToArray());
                                        //}
                                        else
                                            ColegeDetailtable.Cell(i, j).Range.Text = ColegeDetailDt.Rows[i - 2][ColumnValue[j - 1].ToString()].ToString();
                                        ColegeDetailtable.Cell(i, j).Range.Font.Name = "新細明體";
                                        ColegeDetailtable.Cell(i, j).Range.Font.Size = 10;
                                        switch (j)
                                        {
                                            case 1:
                                                ColegeDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                                                ColegeDetailtable.Cell(i, j).VerticalAlignment = Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                                                break;
                                            case 2:
                                                ColegeDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphJustify;
                                                break;
                                            case 3:
                                                ColegeDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                                break;
                                            case 4:
                                                ColegeDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                                break;
                                            case 5:
                                                ColegeDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                                ColegeDetailtable.Cell(i, j).Range.ParagraphFormat.LeftIndent = 0.2f;
                                                break;
                                            case 6:
                                                ColegeDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                                ColegeDetailtable.Cell(i, j).Range.ParagraphFormat.LeftIndent = 0.2f;
                                                break;
                                            case 7:
                                                ColegeDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                                ColegeDetailtable.Cell(i, j).Range.ParagraphFormat.LeftIndent = 0.2f;
                                                break;
                                            case 8:
                                                ColegeDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                                                ColegeDetailtable.Cell(i, j).Range.ParagraphFormat.LeftIndent = 0.2f;
                                                break;
                                        }

                                        ColegeDetailtable.Cell(i, j).VerticalAlignment = Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                                    }
                                }
                            #endregion
                            CollegeCount++;
                            Word.Paragraph collegeBreakPagePara;
                            object ocollegeBreakPagePara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                            collegeBreakPagePara = word_document.Content.Paragraphs.Add(ref ocollegeBreakPagePara);
                            object collegeBreakType = Word.WdBreakType.wdSectionBreakContinuous;//分頁符號 wdSectionBreakNextPage可以換
                            collegeBreakPagePara.Range.InsertBreak(ref collegeBreakType);
                        }
                        #endregion
                        #region 其他學術單位及各類中心
                        Word.ListGallery ungall = word_app.ListGalleries[Word.WdListGalleryType.wdNumberGallery];
                        object unidx = 1;
                        Word.ListTemplate untemp = ungall.ListTemplates.get_Item(ref unidx);
                        object unbContinuePrevList = false;
                        object unapplyTo = Word.WdListApplyTo.wdListApplyToWholeList;
                        object undefBehavior = Word.WdDefaultListBehavior.wdWord10ListBehavior;
                        //foreach (Word.ListLevel lev in temp.ListLevels)
                        //{
                        //    lev.LinkedStyle = string.Format("({0})", lev.Index);
                        Word.ListLevel unlevel = untemp.ListLevels[1];
                        unlevel.NumberFormat = "(%1)";
                        unlevel.NumberStyle = Word.WdListNumberStyle.wdListNumberStyleTradChinNum1;
                        unlevel.TrailingCharacter = Word.WdTrailingCharacter.wdTrailingSpace;
                        //}

                        object unItemNumber = 1;
                        object unlistFormat = Word.WdDefaultListBehavior.wdWord10ListBehavior;
                        Word.ListTemplate unlistTemp = word_app.ListGalleries[Word.WdListGalleryType.wdNumberGallery].ListTemplates.get_Item(ref unItemNumber);
                        object unbContinuousPrev = true;

                        DataTable UnitDt = SelectUnitDetail(University_key);
                        if (UnitDt.Rows.Count == 0)
                            continue;
                        Word.Paragraph UnitPara;
                        object oUnitPara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                        UnitPara = word_document.Content.Paragraphs.Add(ref oUnitPara);
                        UnitPara.Range.Text = "其他學術單位及各類中心";
                        UnitPara.Range.Font.Name = "新細明體";//設定選取的資料字型
                        UnitPara.Range.Font.Size = 10;
                        UnitPara.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevelBodyText;
                        UnitPara.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphLeft;
                        UnitPara.Range.ListFormat.ApplyListTemplate(untemp, ref unbContinuePrevList, ref unapplyTo, ref undefBehavior);
                        UnitPara.Range.InsertParagraphAfter();

                        string[] UnitColumnValue = { "ORGAN", "JOB_TITLE", "TEACHER_NAME", "PHONE", "EXTENSION", "FAX", "EMAIL" };
                        string[] UnitHeader = { "單位名稱", "職稱", "姓名", "電話號碼", "分機", "傳真號碼", "E-Mail" };
                        Word.Range UnitDetailrng = word_document.Range(oMissing, oMissing);
                        int UnitRowCount = UnitDt.Rows.Count + 1;
                        int UnitColCount = UnitHeader.Count();
                        Word.Table UnitDetailtable = word_document.Tables.Add(UnitPara.Range, UnitRowCount, UnitColCount, ref oMissing, ref oMissing);//設定表格
                        UnitDetailtable.AutoFitBehavior(Word.WdAutoFitBehavior.wdAutoFitWindow);
                        UnitDetailtable.Borders.InsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;//內框線
                        UnitDetailtable.Borders.OutsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;//外框線
                        UnitDetailtable.Range.ParagraphFormat.OutlineLevel = Word.WdOutlineLevel.wdOutlineLevelBodyText;
                        UnitDetailtable.Range.ListFormat.RemoveNumbers(oMissing);
                        UnitDetailtable.Columns.PreferredWidthType = Word.WdPreferredWidthType.wdPreferredWidthPoints;
                        UnitDetailtable.Select();//選取指令
                        word_app.Selection.Font.Name = "新細明體";//設定選取的資料字型
                        word_app.Selection.Font.Size = 10;//設定文字大小

                        word_app.Selection.Cells.VerticalAlignment = Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter; //將其設為靠中間
                        UnitDetailtable.AutoFitBehavior(Word.WdAutoFitBehavior.wdAutoFitWindow);

                        for (int i = 1; i <= UnitRowCount; i++)//將表格的資料寫入word檔案裡,第一列的值為1,第一行的值為1
                            for (int j = 1; j <= UnitColCount; j++)
                            {
                                System.Threading.Thread.Sleep(1000);
                                if (i == 1)
                                {
                                    switch (UnitHeader[j - 1])
                                    {
                                        case "單位名稱":
                                            UnitDetailtable.Columns[j].SetWidth(word_app.CentimetersToPoints(3.08f), Word.WdRulerStyle.wdAdjustSameWidth);
                                            break;
                                        case "學制":
                                            UnitDetailtable.Columns[j].Width = word_app.CentimetersToPoints(2.83f);
                                            break;
                                        case "職稱":
                                            UnitDetailtable.Columns[j].Width = word_app.CentimetersToPoints(1.3f);
                                            break;
                                        case "姓名":
                                            UnitDetailtable.Columns[j].Width = word_app.CentimetersToPoints(1.75f);
                                            break;
                                        case "電話":
                                            UnitDetailtable.Columns[j].Width = word_app.CentimetersToPoints(2.33f);
                                            break;
                                        case "分機":
                                            UnitDetailtable.Columns[j].Width = word_app.CentimetersToPoints(1.47f);
                                            break;
                                        case "傳真":
                                            UnitDetailtable.Columns[j].Width = word_app.CentimetersToPoints(2.33f);
                                            break;
                                        case "E-Mail":
                                            UnitDetailtable.Columns[j].SetWidth(word_app.CentimetersToPoints(3.39f), Word.WdRulerStyle.wdAdjustSameWidth);
                                            break;
                                    }
                                    UnitDetailtable.Cell(i, j).Range.Text = UnitHeader[j - 1];
                                    UnitDetailtable.Cell(i, j).Range.Font.Name = "新細明體";
                                    UnitDetailtable.Cell(i, j).Range.Font.Size = 10;
                                    UnitDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                    UnitDetailtable.Cell(i, j).VerticalAlignment = Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                                }
                                else
                                {
                                    if (j == 5 || j == 7)
                                    {
                                        if (string.IsNullOrEmpty(UnitDt.Rows[i - 2][UnitColumnValue[j - 1].ToString()].ToString())
                                            || UnitDt.Rows[i - 2][UnitColumnValue[j - 1].ToString()].ToString().Contains("NULL")
                                            || UnitDt.Rows[i - 2][UnitColumnValue[j - 1].ToString()].ToString().Trim() == "-"
                                            || UnitDt.Rows[i - 2][UnitColumnValue[j - 1].ToString()].ToString().Contains("無"))
                                            UnitDetailtable.Cell(i, j).Range.Text = "無";
                                        else
                                        {
                                            string[] Number = UnitDt.Rows[i - 2][UnitColumnValue[j - 1].ToString()].ToString().Split('-');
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
                                            UnitDetailtable.Cell(i, j).Range.Text = NewNumber;
                                        }
                                    }
                                    else
                                    {
                                        UnitDetailtable.Cell(i, j).Range.Text = UnitDt.Rows[i - 2][UnitColumnValue[j - 1].ToString()].ToString();
                                        UnitDetailtable.Cell(i, j).Range.Font.Name = "新細明體";
                                        UnitDetailtable.Cell(i, j).Range.Font.Size = 10;
                                        switch (j)
                                        {
                                            case 1:
                                                UnitDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                                                break;
                                            case 2:
                                                UnitDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                                break;
                                            case 3:
                                                UnitDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                                break;
                                            case 4:
                                                UnitDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                                                break;
                                            case 5:
                                                UnitDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                                UnitDetailtable.Cell(i, j).Range.ParagraphFormat.LeftIndent = 0.2f;
                                                break;
                                            case 6:
                                                UnitDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                                                UnitDetailtable.Cell(i, j).Range.ParagraphFormat.LeftIndent = 0.2f;
                                                break;
                                            case 7:
                                                UnitDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                                                UnitDetailtable.Cell(i, j).Range.ParagraphFormat.LeftIndent = 0.2f;
                                                break;
                                            case 8:
                                                UnitDetailtable.Cell(i, j).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                                                UnitDetailtable.Cell(i, j).Range.ParagraphFormat.LeftIndent = 0.2f;
                                                break;
                                        }

                                        UnitDetailtable.Cell(i, j).VerticalAlignment = Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                                    }
                                }
                            }
                        #endregion
                        Word.Range BreakNextPagePara;

                        object oBreakNextPagePara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                        BreakNextPagePara = word_document.Bookmarks.get_Item(ref oEndOfDoc).Range;
                        //BreakNextPagePara = word_document.Content.Paragraphs.Add(ref oBreakNextPagePara);
                        object oCollapseEnd = Microsoft.Office.Interop.Word.WdCollapseDirection.wdCollapseEnd;
                        object oPageBreak = Microsoft.Office.Interop.Word.WdBreakType.wdPageBreak;//分页符
                        object Type = Word.WdBreakType.wdSectionBreakNextPage;//分頁符號 wdSectionBreakNextPage可以換
                        BreakNextPagePara.Collapse(ref oCollapseEnd);
                        BreakNextPagePara.InsertBreak(ref oPageBreak);
                        BreakNextPagePara.Collapse(ref oCollapseEnd);
                        Num++;
                    }
                    word_document.SaveAs(ref path, ref oformat, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing
                  , ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing);//存檔
                    word_document.Close(true, ref oMissing, ref oMissing);//關閉
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(word_document);//釋放
                    word_document = null;
                    word_app.Quit(ref oMissing, ref oMissing, ref oMissing);//結束
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(word_app);//釋放
                    word_app = null;
                }
                sf.Dispose();//釋放
                sf = null;
            }
            return true;
        }
        public DataTable SelectUni()
        {
            DataTable dt = new DataTable();
            string sql = @"
SELECT * FROM (
SELECT ROW_NUMBER() OVER(ORDER BY SORTING_CODE,SORTING_CODE2,SORTING_CODE3,UNIVERSITY_ID) AS ROWID
,* FROM (
SELECT U.*,0 AS SORTING_CODE,CL1.SORTING_CODE AS SORTING_CODE2, 0 AS SORTING_CODE3 
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_PERIOD P ON U.RPT_MST_KEY=P.PERIOD_KEY
INNER JOIN SSYS_COMBOBOX_LIST CL ON CL.DATA_ID=U.UNIVERSITY_TYPE AND CL.DATA_TYPE='UNIVERSITY_TYPE'
INNER JOIN SSYS_COMBOBOX_LIST CL1 ON CL1.DATA_ID=U.UNIVERSITY_KIND AND CL1.DATA_TYPE='BUILD_TYPE'
WHERE U.UNIVERSITY_TYPE IN ('Reg','Rel') AND U.UNIVERSITY_KIND='Public' AND U.IMPORT_TYPE='SECOND' AND P.YEAR=106

UNION ALL
SELECT U.*,1 AS SORTING_CODE,CL1.SORTING_CODE AS SORTING_CODE2,1 AS SORTING_CODE3 
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_PERIOD P ON U.RPT_MST_KEY=P.PERIOD_KEY
INNER JOIN SSYS_COMBOBOX_LIST CL ON CL.DATA_ID=U.UNIVERSITY_TYPE AND CL.DATA_TYPE='UNIVERSITY_TYPE'
INNER JOIN SSYS_COMBOBOX_LIST CL1 ON CL1.DATA_ID=U.UNIVERSITY_KIND AND CL1.DATA_TYPE='BUILD_TYPE'
WHERE  U.UNIVERSITY_TYPE IN ('Tech') AND U.UNIVERSITY_KIND='Public'  AND U.IMPORT_TYPE='SECOND' AND P.YEAR=106

UNION ALL
SELECT U.*,2 AS SORTING_CODE,CL1.SORTING_CODE AS SORTING_CODE2,1 AS SORTING_CODE3 
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_PERIOD P ON U.RPT_MST_KEY=P.PERIOD_KEY
INNER JOIN SSYS_COMBOBOX_LIST CL ON CL.DATA_ID=U.UNIVERSITY_TYPE AND CL.DATA_TYPE='UNIVERSITY_TYPE'
INNER JOIN SSYS_COMBOBOX_LIST CL1 ON CL1.DATA_ID=U.UNIVERSITY_KIND AND CL1.DATA_TYPE='BUILD_TYPE'
WHERE  U.UNIVERSITY_TYPE IN ('Reg','Rel') AND U.UNIVERSITY_KIND='Private' AND U.IMPORT_TYPE='SECOND' AND P.YEAR=106

UNION ALL

SELECT U.*,3 AS SORTING_CODE,CL1.SORTING_CODE AS SORTING_CODE2,1 AS SORTING_CODE3 
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_PERIOD P ON U.RPT_MST_KEY=P.PERIOD_KEY
INNER JOIN SSYS_COMBOBOX_LIST CL ON CL.DATA_ID=U.UNIVERSITY_TYPE AND CL.DATA_TYPE='UNIVERSITY_TYPE'
INNER JOIN SSYS_COMBOBOX_LIST CL1 ON CL1.DATA_ID=U.UNIVERSITY_KIND AND CL1.DATA_TYPE='BUILD_TYPE'
WHERE  U.UNIVERSITY_TYPE IN ('Tech') AND U.UNIVERSITY_KIND='Private'  AND U.IMPORT_TYPE='SECOND' AND P.YEAR=106

UNION ALL

SELECT U.*,4 AS SORTING_CODE,CL1.SORTING_CODE AS SORTING_CODE2,1 AS SORTING_CODE3 
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_PERIOD P ON U.RPT_MST_KEY=P.PERIOD_KEY
INNER JOIN SSYS_COMBOBOX_LIST CL ON CL.DATA_ID=U.UNIVERSITY_TYPE AND CL.DATA_TYPE='UNIVERSITY_TYPE'
INNER JOIN SSYS_COMBOBOX_LIST CL1 ON CL1.DATA_ID=U.UNIVERSITY_KIND AND CL1.DATA_TYPE='BUILD_TYPE'
WHERE  U.UNIVERSITY_TYPE IN ('Mil','Air') AND U.IMPORT_TYPE='SECOND' AND P.YEAR=106
)A)B
WHERE ROWID BETWEEN 171 AND 180
ORDER BY B.SORTING_CODE,B.SORTING_CODE2,B.SORTING_CODE3,B.UNIVERSITY_ID
";
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "SYS_B_UNIVERSITY");
            return dt;
        }

        public string SelectDetail(string UNIID)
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

        public DataTable SelectArea(string UNIID)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@"  SELECT A.*  FROM SYS_B_UNIVERSITY U
 INNER JOIN SYS_B_UNIVERSITY_AREA A ON U.UNIVERSITY_KEY=A.UNIVERSITY_KEY
 WHERE U.UNIVERSITY_KEY='{0}' AND U.IMPORT_TYPE='SECOND'
 ORDER BY A.UNIVERSITY_TYPE ", UNIID);
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "SYS_B_UNIVERSITY_AREA");
            return dt;
        }

        public DataTable SelectUniManager(string UNIID)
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
", UNIID,"SECOND");
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "UNI_MANAGER");
            return dt;
        }

        public DataTable SelectCollege(string UNIID)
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

        public DataTable SelectUnit(string UNIID)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@" SELECT U.UNIT_NAME,U.UNIT_TYPE,U.AREA_PHONE_NUMBER+'-'+U.PHONE AS PHONE,U.EXTENSION,U.AREA_FAX_NUMBER+'-'+U.FAX AS FAX,U.E_MAIL,U.WEB_ADDRESS

FROM SYS_B_UNIT U

WHERE UNIVERSITY_KEY='{0}", UNIID);
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "SYS_B_UNI_UNIT");
            return dt;
        }

        public DataTable SelectUnitDetail(string UNIID)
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

        public DataTable SelectCollegeDetail(string UNIID, string COLKEY)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@"SELECT
DISTINCT UNIVERSITY_ID, UNIVERSITY_NAME, COLLEGE_KEY
, COLLEGE_NAME, DEPARTMENT_KEY,DEPARTMENT_ID, DEPARTMENT_NAME,
DEP_DET_NAME
,JOB_TITLE,TEACHER_NAME,PHONE,EXTENSION,FAX,EMAIL
FROM
(

SELECT U.UNIVERSITY_ID,U.UNIVERSITY_NAME,C.COLLEGE_KEY,C.COLLEGE_NAME,'' AS DEPARTMENT_KEY,''AS DEPARTMENT_ID,C.COLLEGE_NAME AS DEPARTMENT_NAME
,''AS DEP_DET_NAME
,T.JOB_TITLE,T.TEACHER_NAME,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX,T.EMAIL
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_COLLEGE C ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
INNER JOIN SYS_B_COL_TEA CT ON C.COLLEGE_KEY=CT.COLLEGE_KEY
INNER JOIN SYS_B_TEACHER T ON CT.TEACHER_KEY=T.TEACHER_KEY AND T.TEACHER_TYPE='Manager'
WHERE U.UNIVERSITY_KEY = '{0}' AND C.COLLEGE_KEY='{1}' AND U.IMPORT_TYPE ='FIRST'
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
DD.STATUS='Y' AND U.IMPORT_TYPE ='FIRST'
) N
ORDER BY N.UNIVERSITY_ID,N.COLLEGE_NAME,N.DEPARTMENT_ID", UNIID, COLKEY);
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "COLLEGE_DETAIL");
            return dt;
        }

        public DataTable NewSelectCollegeDetail(string UNIID, string COLKEY)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@"SELECT
DISTINCT UNIVERSITY_ID, UNIVERSITY_NAME, COLLEGE_KEY
, COLLEGE_NAME, DEPARTMENT_KEY,DEPARTMENT_ID, DEPARTMENT_NAME,
DEP_DET_NAME
,JOB_TITLE,TEACHER_NAME,PHONE,EXTENSION,FAX,EMAIL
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
", UNIID, COLKEY,"SECOND");
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "COLLEGE_DETAIL");
            return dt;
        }

        public DataTable SelectSystem(string DEPKEY)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@"SELECT DISTINCT DEPARTMENT_NAME,U.UNIVERSITY_ID,
stuff ((
SELECT '、' + S.DEP_DET_NAME
FROM SYS_B_DEP_DET S
LEFT JOIN SYS_SYSTEM_DET D ON S.DEP_DET_ID=D.SYSTEM_DET_KEY
LEFT JOIN SSYS_COMBOBOX_LIST SS ON SS.DATA_ID=D.DATA_ID AND SS.DATA_TYPE='LEVEL'
WHERE S.DEPARTMENT_KEY = D1.DEPARTMENT_KEY  AND S.STATUS='Y'
ORDER BY  D.SORTING
FOR XML PATH('')),1,1,'') AS DEP_DET_NAME
 FROM  SYS_B_DEP_DEP DP
 INNER JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY = DP.UNIVERSITY_KEY
 INNER JOIN SYS_B_COLLEGE C ON C.UNIVERSITY_KEY = U.UNIVERSITY_KEY
 INNER JOIN SYS_B_COLLEGE_GROUP CG ON C.COLLEGE_KEY=CG.COLLEGE_KEY
 INNER JOIN SYS_B_DEPARTMENT D1 ON DP.DEP_NAME = D1 .DEPARTMENT_NAME AND CG.DEPARTMENT_KEY=D1.DEPARTMENT_KEY
 INNER JOIN SYS_B_DEP_DET DD ON D1.DEPARTMENT_KEY = DD.DEPARTMENT_KEY
 INNER JOIN SYS_SYSTEM_DET SD on DD.DEP_DET_ID = SD.SYSTEM_DET_KEY
 WHERE DP.DEPARTMENT_KEY='{0}' AND DD.STATUS='Y'", DEPKEY);
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "DEP_DETAIL");
            return dt;
        }

        public DataTable RegSelectSystem(string DEPKEY)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@" SELECT DISTINCT DEPARTMENT_NAME,U.UNIVERSITY_ID,
stuff ((
SELECT '、' + D.SYSTEM_NAME
FROM SYS_B_DEP_DET S
LEFT JOIN SYS_SYSTEM_DET D ON S.DEP_DET_ID=D.SYSTEM_DET_KEY
LEFT JOIN SSYS_COMBOBOX_LIST SS ON SS.DATA_ID=D.DATA_ID AND SS.DATA_TYPE='LEVEL'
WHERE S.DEPARTMENT_KEY = D1.DEPARTMENT_KEY  AND S.STATUS='Y'
ORDER BY  D.SORTING
FOR XML PATH('')),1,1,'') AS DEP_DET_NAME
 FROM SYS_B_UNIVERSITY U
  INNER JOIN SYS_B_COLLEGE C ON C.UNIVERSITY_KEY = U.UNIVERSITY_KEY
 INNER JOIN SYS_B_COLLEGE_GROUP CG ON C.COLLEGE_KEY=CG.COLLEGE_KEY
 INNER JOIN SYS_B_DEPARTMENT D1 ON  CG.DEPARTMENT_KEY=D1.DEPARTMENT_KEY
 INNER JOIN SYS_B_DEP_DET DD ON D1.DEPARTMENT_KEY = DD.DEPARTMENT_KEY
 INNER JOIN SYS_SYSTEM_DET SD on DD.DEP_DET_ID = SD.SYSTEM_DET_KEY
  WHERE D1.DEPARTMENT_KEY='{0}' AND DD.STATUS='Y'", DEPKEY);
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "DEP_DETAIL");
            return dt;
        }

        public DataTable SortingSystemName(string System)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@"    SELECT DISTINCT DEP_DET_NAME,D.SORTING FROM SYS_B_DEP_DET S
  LEFT JOIN SYS_SYSTEM_DET D ON S.DEP_DET_ID=D.SYSTEM_DET_KEY
  LEFT JOIN SYS_QUERY_EDU_SYSTEM HE ON D.SCHOOL_SYSTEM=HE.BASIC_EDU_SYSTEM
  LEFT JOIN SSYS_COMBOBOX_LIST SS ON SS.DATA_ID=HE.HEIP_EDU_SYSTEM AND SS.DATA_TYPE='EDU_SYSTEM'
    WHERE S.DEP_DET_NAME IN ({0})
      ORDER BY  D.SORTING", System);
            dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "SYS_HEIP_EDU_SYSTEM");
            return dt;
        }

        public bool StudentImport(ISheet ISheet, ref DataTable dt)
        {
            throw new NotImplementedException();
        }

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            throw new NotImplementedException();
        }
    }
}