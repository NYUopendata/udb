using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NPOI.XSSF.UserModel;
using System.IO;
using NPOI.SS.UserModel;

namespace ImportExcel
{
    public partial class FrmRptResearch15 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmRptResearch15()
        {
            InitializeComponent();
        }

        public FrmRptResearch15(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool ProcessSummary()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return false;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);

                    DataTable table = Data();
                    if (ISheet == null)
                        continue;
                    StudentImport(ISheet, ref table);
                }


                workbook = null;
                ISheet = null;
            }
            return true;
        }

        public bool StudentImport(ISheet ISheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref ISheet))
            //{
            //    return false;
            //}
            string SheetName = ISheet.SheetName;
            string GradeCol = string.Empty;
            string GradeValue = string.Empty;
            string GenderCol = string.Empty;
            string GenderValue = string.Empty;
            string strYear = string.Empty;
            for (int i = startRowCnt; i < ISheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = ISheet.GetRow(i);
                IRow headerRow = ISheet.GetRow(0);
                if (crow == null)
                    continue;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString().Trim() == "年度")
                        {
                            strYear = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "單位代碼")
                        {
                            dr["DEPARTMENT_ID"] = Public.Hedb_Department_ID_Transfer(crow.GetCell(j).ToString().Trim());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "教師姓名")
                        {
                            dr["TEACHER_NAME"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "專書名稱")
                        {
                            dr["BOOK_NAME"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "專書類別")
                        {
                            dr["BOOK_KIND"] = Public.GetCombolist_DataID(crow.GetCell(j).ToString().Trim().Replace("'", "''"), "RESEARCH15");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "專書類別代碼")
                        {
                            dr["BOOK_KIND"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "使用語文")
                        {

                            dr["LANGUAGE"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "使用語文代碼")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "中文":
                                    dr["LANGUAGE"] = "C";
                                    break;
                                case "外文":
                                    dr["LANGUAGE"] = "F";
                                    break;
                                case "中文及外文":
                                    dr["LANGUAGE"] = "CF";
                                    break;
                                default:
                                    dr["LANGUAGE"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                            dr["LANGUAGE"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "出版年月")
                        {
                            dr["PUBLISH_DATE"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "出版年")
                        {
                            dr["PUBLISH_DATE"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "出版月")
                        {
                            dr["PUBLISH_DATE"] =  dr["PUBLISH_DATE"]+"/"+crow.GetCell(j).ToString().Trim().Replace("'", "''").PadLeft(2,'0');
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "發表處所名稱")
                        {
                            dr["PRESS_NAME"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "專書有無ISBN編號")
                        {
                            dr["HAVE_ISBN"] = Public.GetCombolist_DataID(crow.GetCell(j).ToString().Trim().Replace("'", "''"), "YN");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "專書有無ISBN編號代碼")
                        {
                            dr["HAVE_ISBN"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "教師是否為通訊作者")
                        {
                            dr["IS_AUTHOR"] = Public.GetCombolist_DataID(crow.GetCell(j).ToString().Trim().Replace("'", "''"),"YN");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "教師是否為通訊作者代碼")
                        {
                            dr["IS_AUTHOR"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "專書是否經外部審稿程序及公開發行出版")
                        {
                            dr["IS_EXAMINE"] = Public.GetCombolist_DataID(crow.GetCell(j).ToString().Trim().Replace("'", "''"),"YN");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "專書是否經外部審稿程序及公開發行出版代碼")
                        {
                            dr["IS_EXAMINE"] = crow.GetCell(j).ToString().Trim();
                        }

                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                {
                    dt.Rows.Add(dr);
                }
                if (TempUniName == string.Empty)
                    TempUniName = UniName;
                else if (TempUniName != string.Empty && TempUniName != UniName)
                {
                    SqlExecute(dt);
                    dt.Rows.Clear();
                    TempUniName = UniName;
                }
            }
            SqlExecute(dt);
            return true;
        }

        public void SqlExecute(DataTable data)
        {
            string Mstkey = Public.GetRptMstKey((int.Parse(this.strYear)).ToString(), this.strSemester);
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in data.Rows)
            {

                string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_RESEARCH15
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,TEACHER_NAME
,BOOK_NAME,BOOK_KIND,LANGUAGE
,PUBLISH_DATE,PRESS_NAME,HAVE_ISBN,IS_AUTHOR,IS_EXAMINE
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}',N'{6}',N'{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["TEACHER_NAME"], dr["BOOK_NAME"], dr["BOOK_KIND"], dr["LANGUAGE"]
                    , dr["PUBLISH_DATE"], dr["PRESS_NAME"], dr["HAVE_ISBN"], dr["IS_AUTHOR"], dr["IS_EXAMINE"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("TEACHER_NAME");
            obj.Columns.Add("BOOK_NAME");
            obj.Columns.Add("BOOK_KIND");
            obj.Columns.Add("LANGUAGE");
            obj.Columns.Add("PUBLISH_DATE");
            obj.Columns.Add("PRESS_NAME");
            obj.Columns.Add("HAVE_ISBN");
            obj.Columns.Add("IS_AUTHOR");
            obj.Columns.Add("IS_EXAMINE");
            return obj;
        }

        private void FrmRptResearch15_Load(object sender, EventArgs e)
        {
            if (strAuto != "Y") return;
            try
            {
                ProcessSummary();
            }
            catch (Exception ex)
            {
            }
        }
    }
}
