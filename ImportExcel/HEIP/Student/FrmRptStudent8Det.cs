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
using NPOI.SS.Util;
namespace ImportExcel
{
    public partial class FrmRptStudent8Det : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;

        XSSFWorkbook workbook;
        ISheet sheet;

        public FrmRptStudent8Det()
        {
            InitializeComponent();
        }
        public FrmRptStudent8Det(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }
        private void FrmRptStudent8Det_Load(object sender, EventArgs e)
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
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = Data();
                    if (sheet == null)
                        continue;
                    StudentImport(sheet, ref table);
                }


                workbook = null;
                sheet = null;
            }
            return true;
        }

        public bool StudentImport(ISheet sheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref sheet))
            //{
            //    return false;
            //}
            string sheetName = sheet.SheetName;
            string GradeCol = string.Empty;
            string GradeValue = string.Empty;
            string GenderCol = string.Empty;
            string GenderValue = string.Empty;
            string strYear = string.Empty;
            for (int i = startRowCnt; i < sheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = sheet.GetRow(i);
                IRow headerRow = sheet.GetRow(0);
                if (crow == null)
                    continue;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        dr["SEMESTER"] = "0";
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學制代碼")
                        {
                            dr["DEP_DET_ID"] =Public.GetSchoolSystembyID(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學制名稱")
                        {
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyName(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "實習場所")
                            dr["TRAINING_AREA"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "證明文件類型")
                            dr["PROOF_DATA"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "實習時數")
                        {
                            Decimal Hours = 0;
                            Decimal.TryParse(crow.GetCell(j).ToString(), out Hours);
                            dr["HOURS"] = Hours.ToString();
                        }


                    }
                }
                try
                {
                    if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && Decimal.Parse(dr["HOURS"].ToString()) > 0)
                    {
                        DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}'AND DEPARTMENT_ID='{1}' AND DEPARTMENT_NAME='{2}' AND
DEP_DET_ID='{3}' AND TRAINING_AREA='{4}' AND PROOF_DATA='{5}'"
                           , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["DEPARTMENT_NAME"].ToString(), dr["DEP_DET_ID"].ToString()
                           , dr["TRAINING_AREA"].ToString(), dr["PROOF_DATA"].ToString()));
                        if (drold.Length > 0)
                            drold[0]["HOURS"] = Decimal.Parse(drold[0]["HOURS"].ToString()) + Decimal.Parse(dr["HOURS"].ToString());
                        else
                            dt.Rows.Add(dr);
                    }
                }
                catch (Exception ex)
                {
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
            if (data.Rows.Count == 0)
                return;
            string Mstkey = Public.GetRptMstKey(data.Rows[0]["YEAR"].ToString(), data.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in data.Rows)
            {

                string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT8_DET
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID
,TRAINING_AREA,PROOF_DATA,HOURS
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"], dr["TRAINING_AREA"], dr["PROOF_DATA"], dr["HOURS"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("TRAINING_AREA");
            obj.Columns.Add("PROOF_DATA");
            obj.Columns.Add("HOURS");
            return obj;
        }
    }
}
