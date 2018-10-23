using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ImportExcel
{
    public partial class FrmRptResearch4 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptResearch4()
        {
            InitializeComponent();
        }

        public FrmRptResearch4(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptResearch4_Load(object sender, EventArgs e)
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

        public DataTable Research4()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("DIRECTOR_TYPE");
            obj.Columns.Add("DIRECTOR");
            obj.Columns.Add("PROJECT_ID");
            obj.Columns.Add("PROJECT_NAME");
            obj.Columns.Add("G_DOLLAR", typeof(int));
            obj.Columns.Add("E_DOLLAR", typeof(int));
            obj.Columns.Add("O_DOLLAR", typeof(int));
            obj.Columns.Add("S_DOLLAR", typeof(int));
            obj.Columns.Add("TOTAL_DOLLAR", typeof(int));
            return obj;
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

                    DataTable table = Research4();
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
                        if (headerRow.GetCell(j).ToString() == "學校名稱")
                        {
                            UniName = crow.GetCell(j).ToString();
                        }
                        //if (headerRow.GetCell(j).ToString().Trim() == "單位代碼")
                        //{
                        //    dr["DEPARTMENT_ID"] = Public.Hedb_Department_ID_Transfer(crow.GetCell(j).ToString().Trim());
                        //}
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "計畫主持人類別")
                        {
                            dr["DIRECTOR_TYPE"] = Public.GetCombolist_DataID(crow.GetCell(j).ToString().Trim(), "RESEARCH4");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "計畫主持人類別代碼")
                        {
                            dr["DIRECTOR_TYPE"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "計畫主持人姓名")
                        {
                            dr["DIRECTOR"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "計畫編號")
                        {
                            dr["PROJECT_ID"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "計畫名稱")
                        {
                            dr["PROJECT_NAME"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "政府資助金額")
                        {
                            int G_DOLLAR = 0;
                            int.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out G_DOLLAR);
                            dr["G_DOLLAR"] = G_DOLLAR;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "企業資助金額")
                        {
                            int E_DOLLAR = 0;
                            int.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out E_DOLLAR);
                            dr["E_DOLLAR"] = E_DOLLAR;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "其他單位資助金額")
                        {
                            int O_DOLLAR = 0;
                            int.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out O_DOLLAR);
                            dr["O_DOLLAR"] = O_DOLLAR;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校自籌金額")
                        {
                            int S_DOLLAR = 0;
                            int.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out S_DOLLAR);
                            dr["S_DOLLAR"] = S_DOLLAR;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "計畫總金額")
                        {
                            int TOTAL_DOLLAR = 0;
                            int.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out TOTAL_DOLLAR);
                            dr["TOTAL_DOLLAR"] = TOTAL_DOLLAR;
                        }
                        //dr["DIRECTOR_TYPE"] = "D";
                    }
                }
                //if (TempUniName == string.Empty)
                //    TempUniName = UniName;
                //else if (TempUniName != string.Empty && TempUniName != UniName)
                //{
                //    SqlExecute(dt);
                //    dt.Rows.Clear();
                //    TempUniName = UniName;
                //}
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && strYear == this.strYear)
                {
                    dt.Rows.Add(dr);
                }
                else
                {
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
INSERT INTO SYS_RPT_RESEARCH4
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME
,DIRECTOR_TYPE,DIRECTOR,PROJECT_ID,PROJECT_NAME
,G_DOLLAR,E_DOLLAR,O_DOLLAR,S_DOLLAR,TOTAL_DOLLAR
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}',N'{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DIRECTOR_TYPE"], dr["DIRECTOR"], dr["PROJECT_ID"], dr["PROJECT_NAME"]
                    , dr["G_DOLLAR"], dr["E_DOLLAR"], dr["O_DOLLAR"], dr["S_DOLLAR"], dr["TOTAL_DOLLAR"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public DataTable Data()
        {
            throw new NotImplementedException();
        }
    }
}