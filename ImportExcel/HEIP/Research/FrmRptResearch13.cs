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
    public partial class FrmRptResearch13 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmRptResearch13()
        {
            InitializeComponent();
        }
        public FrmRptResearch13(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }
        private void FrmRptResearch13_Load(object sender, EventArgs e)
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
                        if (headerRow.GetCell(j).ToString().Trim() == "作者順序")
                        {
                            dr["SEQUENCE"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "期刊/學報之論文名稱")
                        {
                            dr["THESIS_NAME"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "期刊/學報名稱")
                        {
                            dr["PERIODICAL_NAME"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "發表年月")
                        {
                            dr["PUBLISH_DATE"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "期刊/學報年")
                        {
                            dr["PUBLISH_DATE"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "期刊/學報月")
                        {
                            dr["PUBLISH_DATE"] = dr["PUBLISH_DATE"] + "/" + crow.GetCell(j).ToString().Trim().Replace("'", "''").PadLeft(2, '0');
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "發表卷數")
                        {
                            dr["PUBLISH_COUNT"] =crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "發表期數")
                        {
                            dr["PUBLISH_PERIOD"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "論文發表型式")
                        {
                            dr["PUBLISH_KIND"] = Public.GetCombolist_DataID(crow.GetCell(j).ToString().Trim().Replace("'", "''"), "RESEARCH13");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "論文發表型式代碼")
                        {
                            dr["PUBLISH_KIND"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "論文期刊/學報出版地國別/地區")
                        {
                            dr["PUBLISH_NATION"] = Public.GetNationid(crow.GetCell(j).ToString().Trim().Replace("'", "''"));
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "論文期刊/學報出版地國別/地區代碼")
                        {
                            dr["PUBLISH_NATION"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "期刊/學報是否具審稿制度")
                        {
                            dr["EXAMINE"] = Public.GetCombolist_DataID(crow.GetCell(j).ToString().Trim().Replace("'", "''"), "YN");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "期刊/學報是否具審稿制度代碼")
                        {
                            dr["EXAMINE"] = crow.GetCell(j).ToString().Trim();
                        }

                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && !string.IsNullOrEmpty(dr["TEACHER_NAME"].ToString().Trim()))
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
INSERT INTO SYS_RPT_RESEARCH13
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,TEACHER_NAME
,SEQUENCE,THESIS_NAME,PERIODICAL_NAME
,PUBLISH_COUNT,PUBLISH_PERIOD,PUBLISH_DATE,PUBLISH_KIND,PUBLISH_NATION,EXAMINE
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}',N'{6}','{7}',N'{8}',N'{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["TEACHER_NAME"], dr["SEQUENCE"], dr["THESIS_NAME"], dr["PERIODICAL_NAME"]
                    , dr["PUBLISH_COUNT"], dr["PUBLISH_PERIOD"], dr["PUBLISH_DATE"], dr["PUBLISH_KIND"], dr["PUBLISH_NATION"], dr["EXAMINE"]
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
            obj.Columns.Add("SEQUENCE");
            obj.Columns.Add("THESIS_NAME");
            obj.Columns.Add("PERIODICAL_NAME");
            obj.Columns.Add("PUBLISH_COUNT");
            obj.Columns.Add("PUBLISH_PERIOD");
            obj.Columns.Add("PUBLISH_DATE");
            obj.Columns.Add("PUBLISH_KIND");
            obj.Columns.Add("PUBLISH_NATION");
            obj.Columns.Add("EXAMINE");
            return obj;
        }
    }
}
